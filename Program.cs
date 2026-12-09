using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MinimalAPI;
using MinimalAPI.Data;
using MinimalAPI.Model;
using MinimalAPI.EmployeeBackgroundService;
using System.Data;
using System.Text;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.OpenApi;
using MinimalAPI.Repositories;

var builder = WebApplication.CreateBuilder(args); //Creates the web application.

builder.Services.AddEndpointsApiExplorer();//Swagger - UI to test API endpoints.
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat ="JWT",
        In = ParameterLocation.Header,
        Description = "JWT Token"
    });
    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = []
    });

});


builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
builder.Services.AddScoped<EmployeeService>(); //Dependency Injection type - one object per HTTP requests.

builder.Services.AddDbContext<EmployeeDbContext>(options => options.UseSqlServer(
    builder.Configuration.GetConnectionString("EmployeeDB"))); //Creating the DB connection and setting the option to use SQL and..
                                                               //getting the configuration from appsettings.

builder.Services.AddHostedService<EmployeeBackgroundService>(); //Background service is registered using AddHostedService.

//JWT Authentication
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme) //Authentication-who the user is.
    .AddJwtBearer(options => //Token Based authentication. After successful login, the server returns the signed token.
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
        };
    });
builder.Services.AddAuthorization();//Authorization- what is allowed to access.

var app = builder.Build(); //creates the app.

app.UseAuthentication();
app.UseAuthorization();

app.UseSwagger();
app.UseSwaggerUI();

app.MapPost("/login", (LoginModel login, IConfiguration configuration) =>
    {
        if(login.Username != "Divya" || login.Password != "test@123")
        {
            return Results.Unauthorized();
        }
        var claims = new[] //jwt token has Header.claims.signature, We are adding the claims to have Name and Role.
        {
            new Claim(ClaimTypes.Name,login.Username),
            new Claim(ClaimTypes.Role,"Admin")
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);//signing algorithm.

        var token = new JwtSecurityToken(
            issuer: configuration["Jwt:Issuer"],
            audience: configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(30),
            signingCredentials: credentials);

        var tokenString = new JwtSecurityTokenHandler().WriteToken(token);//converting the token to string.

        return Results.Ok(new
        {
            token = tokenString
        });
    });

app.MapGet("/employee/{id}",async (int id, EmployeeService employee) =>
{
    var emp = await employee.GetEmployee(id );
    return emp is null ? Results.NotFound("Employee Not found") : Results.Ok(emp);
}).RequireAuthorization();

app.MapPost("/employee", async (EmployeeDto employee1, EmployeeService employee) =>
{
    var emp = await employee.AddEmployee(employee1);
    return Results.Ok(emp);
}).RequireAuthorization();

app.MapPut("/employee/{id}", async (int id, EmployeeDto emp, EmployeeService employee) =>
{
    var updateemp = await employee.UpdateEmployee(id, emp);
    if (updateemp == null)
    {
        return Results.NotFound("Employee Not found");
    }
    return Results.Ok(updateemp);

}).RequireAuthorization();

app.MapDelete("/employee/{id}", async (int id, EmployeeService employee) =>
{
    var delemp = await employee.DeleteEmployee(id);
    if (!delemp)
    {
        return Results.NotFound("Employee Not found");
    }
    return Results.Ok("Deleted Successfully");
}).RequireAuthorization(policy => policy.RequireRole("Admin"));

app.MapPost("/department", async (CreateDepartmentDto request, EmployeeDbContext context) =>
{
    var department = new DepartmentModel
    {
        Name = request.Name,
    };
    context.department.Add(department);
    await context.SaveChangesAsync();
    return Results.Created($"/department/{department.Id}", department);

});
app.Run();
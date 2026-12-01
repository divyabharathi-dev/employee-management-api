namespace MinimalAPI.EmployeeBackgroundService
{
    public class EmployeeBackgroundService: BackgroundService //Background service used to run the long-running background work
                                                              //while the application is running without any HTTP requests.
    {
        //We implement the background service in ExecuteAsync.
        protected override async Task ExecuteAsync(CancellationToken stoppingToken) //cancellation token stops the background service
                                                                                    //when the application stops running.
        {
            while(!stoppingToken.IsCancellationRequested)
            {
                Console.WriteLine("Background service is running");
                await Task.Delay(5000, stoppingToken);
            }
        }

    }
}

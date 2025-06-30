namespace Light.Easy.Tools.App
{
    using Light.Easy.Tools.App.Base;
    using Serilog;
    using System;
    using System.Threading.Tasks;

    internal class Program
    {
        private static void Main(string[] args) => MainAsync(args).Wait();

        private static async Task MainAsync(string[] args)
        {
            try
            {
#if DEBUG
                if (args.Length == 0)
                {
                    // args = new string[]
                    // {
                    //    "SyncContractSumsTask",
                    //    "Server=tcp:easy4-srv.database.windows.net,1433;Initial Catalog=easy4_test;Persist Security Info=False;User ID=easy4_admin;Password=41d0bf74f49a026961367e4e5b9efaa45648e5407e9504c12a75c4d755c8edc!b;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;",
                    //    @"C:\Users\KRASTANP\Desktop\cs-exported2\",
                    //    "0",
                    //    "true"
                    // };
                }
#endif
                Log.Logger = new LoggerConfiguration()
                    .WriteTo.Console()
                    .WriteTo.File("log-.log", rollingInterval: RollingInterval.Day)
                    .CreateLogger();

                if (args.Length == 0)
                {
                    throw new EasyTaskException("Atleast provide a task name you notty boy");
                }

                string taskName = args[0];
                var type = Type.GetType($"Light.Easy.Tools.App.Tasks.{taskName}");
                if (type == null)
                {
                    throw new EasyTaskException("Task not found");
                }

                EasyTask task = (EasyTask)Activator.CreateInstance(type);
                Log.Information(task.Describe());

                await task.Execute(args);
            }
            catch (Exception ex)
            {
                Log.Error(ex.ToString());
                throw;
            }
            finally
            {
                Log.CloseAndFlush();
            }
        }
    }
}

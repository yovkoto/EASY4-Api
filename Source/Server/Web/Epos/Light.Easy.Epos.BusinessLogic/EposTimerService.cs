namespace Light.Easy.Epos.BusinessLogic
{
    using Light.Easy.Essentials.Epos.Domain.Web;
    using Microsoft.Extensions.Hosting;
    using System;
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;
    using Timer = System.Threading.Timer;

    public class EposTimerService : IHostedService
    {
        private readonly EposContext eposContext;
        private Timer _timer;

        public EposTimerService(EposContext eposContext)
        {
            this.eposContext = eposContext;
        }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            this._timer = new Timer(this.OnTimerElapsed, null, TimeSpan.Zero, TimeSpan.FromMinutes(1));
            return Task.CompletedTask;
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            this._timer?.Dispose();
            return Task.CompletedTask;
        }

        private void OnTimerElapsed(object state)
        {
            // 2025-01-28 sm: app will crash if there is no mongo.
            try
            {
                var failedFiles = this.eposContext.GetRejectedFilesAsync().Result;

                this.SendAllRejectedFiles(failedFiles).ConfigureAwait(true);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }

        /// <summary>
        /// Will send all the files that have status Rejected = 8
        /// </summary>
        private async Task SendAllRejectedFiles(IEnumerable<EposFile> files)
        {
            foreach (var file in files)
            {
                await this.eposContext.ModifyFileAsync(file.Id, (x) =>
                {
                    x.Status = (int)EEposFileStatus.Retry;
                });

                await this.eposContext.UploadAsync(file);
            }
        }
    }
}

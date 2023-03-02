namespace Light.Easy.Cron.BusinessLogic
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Cron.BusinessLogic.Abstractions;
    using Light.Easy.Cron.BusinessLogic.Models;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using System;
    using System.Threading.Tasks;

    public class CronService : ICronService
    {
        private readonly IBrandApiService brandApiService;

        public CronService(
            IBrandApiService brandApiService
            )
        {
            this.brandApiService = brandApiService;
        }


        public async Task<object> StartEVAimport()
        {

            var url = ContainerContext.Current.Configuration.VFDealerInfo;

            var resp =  this.brandApiService.Run<EVAGetOteloSubscriptionsResponse, DataRaw>(new EVAGetOteloSubscriptionsRequest());






            return null;
        }

        public object StartNBAimport() => throw new NotImplementedException();
    }
}

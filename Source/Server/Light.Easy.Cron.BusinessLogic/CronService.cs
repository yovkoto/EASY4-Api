namespace Light.Easy.Cron.BusinessLogic
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Cron.BusinessLogic.Abstractions;
    using Light.Easy.Cron.BusinessLogic.Models;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Light.Easy.Web.Am.Abstractions;
    using Light.Easy.Web.Otelo.BusinessLogic;
    using Light.Easy.Web.Otelo.Domain.Model;
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Net;
    using System.Threading.Tasks;

    public class CronService : BaseService, ICronService
    {
        private readonly IBrandApiService brandApiService;

        public CronService(
            IBrandApiService brandApiService
            )
        {
            this.brandApiService = brandApiService;
        }


        public async Task<object> StartEVAimport(string token)
        {

            var url = ContainerContext.Current.Configuration.VFDealerInfo;
            //does not work with our net helper
            // var resp = this.brandApiService.Run<EVAGetOteloSubscriptionsResponse, DataRaw>(this.PrepareRequest(new EVAGetOteloSubscriptionsRequest(url)));

            HttpWebRequest objRequest = (HttpWebRequest)WebRequest.Create(url);
            HttpWebResponse objResponse = (HttpWebResponse)objRequest.GetResponse();
            string result = "";

            using (StreamReader sr =
                new StreamReader(objResponse.GetResponseStream()))
            {
                result = sr.ReadToEnd();

                sr.Close();
            }

            var voidsData = JsonConvert.DeserializeObject<DataRaw>(result);
            //var token = await this.tokenRepository.Get(operation, true);

            foreach (var item in voidsData.data)
            {
                // string amURL = "http://localhost:5009/account/" + item.vodafoneId;
                string amURL = "http://localhost:5009/account/" + "99999999";
                var respAM = this.brandApiService.Run<DealerFromProvisResponse, AccountDTO>(this.PrepareRequest(new DealerFromProvisRequest(amURL, token, true)));

                if (respAM != null && respAM.Error == null && (respAM.Data != null && respAM.Data.Void != null)) //goto step AddShopManager
                {
                    string amUsersEndpoint = "http://localhost:5009/account/" + "99999999" + "/users";
                    var respAllUsers = this.brandApiService.Run<GetAllUsersAMResponse, List<UserDTO>>(this.PrepareRequest(new GetAllUsersAMRequest(amUsersEndpoint, token)));
                    if (respAllUsers.Error == null && respAllUsers.Data == null && respAllUsers.Result != null)
                    {
                        respAllUsers.Data = JsonConvert.DeserializeObject<List<UserDTO>>(respAllUsers.Result.Raw);
                        var atLeastOne = respAllUsers.Data.Find(x => x.Roles.Contains(Roles.ShopManager));
                        if (atLeastOne != null)
                        {
                            continue;
                        }
                        else
                        {
                            //create new user assign roles  add via AM, am will send the email etc
                        }
                    }
                }
                else // does not exist in AM so ask provis in order to receive info
                {
                    string easy3ProvisEndpoint = "https://api-local.tradelight.net/api/account/provis?void=" + item.vodafoneId;
                    var easy3ProvisResponse = this.brandApiService.Run<DealerFromProvisResponse, AccountDTO>(this.PrepareRequest(new DealerFromProvisRequest(easy3ProvisEndpoint, "", false)));

                    if (easy3ProvisResponse.Error == null && easy3ProvisResponse.Data.Void != null)
                    {
                        string amURLAdd = "http://localhost:5009/account/add";
                        var amResponse = this.brandApiService.Run<DealerFromProvisResponse, AccountDTO>(this.PrepareRequest(new AddAccountRequest(easy3ProvisResponse.Data, amURLAdd, token)));
                        //check the amresponse fully when it is ok and when it is broken
                        await this.PublishJournalAsync(new Domain.Security.OperationContext(), ERequestState.done, EJournalType.addAccountFromProvis, $"{easy3ProvisResponse.Data.Void}/{DateTime.Now}");
                    }
                    else
                    {
                        //continue with next void and log this error
                        //option one void does not exist in provis too
                        //or general server error that needs to be loged 
                    }

                }
            }

            return null;
        }

        public object StartNBAimport() => throw new NotImplementedException();
    }
}

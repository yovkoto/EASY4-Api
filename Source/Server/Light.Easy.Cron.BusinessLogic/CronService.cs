namespace Light.Easy.Cron.BusinessLogic
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Net;
    using System.Threading.Tasks;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Bridge.Abstractions;
    using Light.Easy.Bridge.Domain.Model;
    using Light.Easy.Cache.BusinessLogic;
    using Light.Easy.Cron.BusinessLogic.Abstractions;
    using Light.Easy.Cron.BusinessLogic.Models;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Web.Otelo.BusinessLogic;
    using MassTransit;
    using Microsoft.Extensions.Logging;
    using Light.Easy.Domain.Shared.Utils;
    using Newtonsoft.Json;
    using static Light.Easy.Domain.Common.Constants;


    public class CronService : BaseService, ICronService
    {
        private readonly IBrandApiService brandApiService;
        private readonly IDealerCache dealerCache;
        private DataRaw evaData;
        private DateTime executionDate;
        private Guid processId;
        private List<LogData> logData;
        private readonly IBus bus;
        private List<string> failedVoids;
        private readonly ILogger logger;

        public CronService(
            IBrandApiService brandApiService,
            IBus bus,
            IDealerCache dealerCache,
            ILogger<CronService> logger)
        {
            this.brandApiService = brandApiService;
            this.bus = bus;
            this.dealerCache = dealerCache;
            this.logger = logger;
        }

        public async Task<object> StartEVAimport(string token)
        {
            this.executionDate = DateTime.Now;
            this.processId = Guid.NewGuid();
            this.logData = new List<LogData>();
            this.failedVoids = new List<string>();

            this.FetchDealersEVA();

            if (this.evaData != null)
            {
                foreach (var item in this.evaData.data)
                {
                    try
                    {
                        LogData log = new LogData();
                        log.dealer = item.vodafoneId + "/" + item.contact_forename + " " + item.contact_lastname;
                        log.steps = new Dictionary<string, int>()
                    {
                        { DefaultsEVA.AddAccount, (int)EStepStatus.undefined },
                        { DefaultsEVA.AddUser, (int)EStepStatus.undefined },
                        { DefaultsEVA.CheckIfAccountExists, (int)EStepStatus.undefined },
                        { DefaultsEVA.FetchAllUsers, (int)EStepStatus.undefined },
                        { DefaultsEVA.FetchEasy3Provis, (int)EStepStatus.undefined }
                    };

                        var baseURL = ContainerContext.Current.Configuration.Local.Interfaces.Where(x => x.Id == InterfaceKeys.AMBase).First();
                        string amURLGet = baseURL.Url + "account/" + item.vodafoneId;
                        var respAM = this.brandApiService.Run<DealerFromProvisResponse, AccountDTO>(this.PrepareRequest(new DealerFromProvisRequest(amURLGet, token, true)));

                        this.logger.LogInformation("working on void---> " + item.vodafoneId);

                        if (respAM != null && respAM.Error == null && respAM.Data != null && respAM.Data.Id != null) // goto step AddShopManager
                        {
                            await this.AccountExistAddShopManager(item.vodafoneId, token, item, log.steps);
                        }
                        else if (respAM != null && respAM.Error != null && respAM.Error.Detail.Code == ErrorCodes.Container.Am.AccountNotFound)
                        {
                            await this.TransferFromProvis(item.vodafoneId, token, log.steps, item);
                        }
                        else
                        {
                            log.steps[DefaultsEVA.CheckIfAccountExists] = (int)EStepStatus.failed;
                        }

                        this.logData.Add(log);
                    }
                    catch (Exception e)
                    {
                        this.logger.LogError(e.ToString());
                        this.failedVoids.Add(item.vodafoneId);
                        continue;
                    }
                }

                await this.SendMail(this.logData, this.executionDate, this.processId, this.failedVoids.Count() > 0 ? ("Problem with voids -> " + string.Join(",", this.failedVoids)) : null);

            }
            else
            {
                // log error that we dont have data to work with
                await this.SendMail(this.logData, this.executionDate, this.processId);
            }

            return null;
        }

        public object StartNBAimport() => throw new NotImplementedException();

        private void FetchDealersEVA()
        {
            // var urlEVA = "https://api3.tradelight.net/r/api/account/getfakeevadata";
            // does not work with our net helper
            // var resp = this.brandApiService.Run<EVAGetOteloSubscriptionsResponse, DataRaw>(this.PrepareRequest(new EVAGetOteloSubscriptionsRequest(urlEVA)));
            var urlEVA = ContainerContext.Current.Configuration
                    .Local.Interfaces.Where(x => x.Id == InterfaceKeys.EVAEndpoint).First();

            DateTime yesterday = DateTime.Today.AddDays(-7);
            var urlOneDayBefore = urlEVA.Url.Replace("@date", yesterday.ToString("yyyy-MM-dd"));

            HttpWebRequest objRequest = (HttpWebRequest)WebRequest.Create(urlOneDayBefore);
            objRequest.Method = "GET";
            objRequest.Headers = new WebHeaderCollection();
            objRequest.Headers.Add("Authorization", "Bearer eyJhbGciOiJodHRwOi8vd3d3LnczLm9yZy8yMDAxLzA0L3htbGRzaWctbW9yZSNobWFjLXNoYTI1NiIsInR5cCI6IkpXVCJ9.eyJodHRwOi8vc2NoZW1hcy54bWxzb2FwLm9yZy93cy8yMDA1LzA1L2lkZW50aXR5L2NsYWltcy9uYW1lIjoic3lzIiwiaHR0cDovL3NjaGVtYXMub3RlbG8uZGUvY2xhaW1zL3Byb2ZpbGUvdm8vcmV0YWlsZXJOYW1lIjoibGlnaHRkcyIsImh0dHA6Ly9zY2hlbWFzLm90ZWxvLmRlL2NsYWltcy9wcm9maWxlL3ZvL3ZvaWQiOiI5OTk5OTk5OSIsImh0dHA6Ly9zY2hlbWFzLm90ZWxvLmRlL2NsYWltcy9wcm9maWxlL3ZvL3Zwa24iOiI5OTk5OTk5OSIsImh0dHA6Ly9zY2hlbWFzLm90ZWxvLmRlL2NsYWltcy9wcm9maWxlL3ZvL2Zudm9pZCI6Ijk5OTk5OTk5IiwiaHR0cDovL3NjaGVtYXMubWljcm9zb2Z0LmNvbS93cy8yMDA4LzA2L2lkZW50aXR5L2NsYWltcy9yb2xlIjoiUG9ydGFsQWRtaW5pc3RyYXRvciJ9.sY6ioMuD6DolvtS7HJubtTcSYLY-odPlUT6tW2fQo0s");

            HttpWebResponse objResponse = (HttpWebResponse)objRequest.GetResponse();
            string result = string.Empty;

            using (StreamReader sr =
                new StreamReader(objResponse.GetResponseStream()))
            {
                result = sr.ReadToEnd();

                sr.Close();
            }

            var voidsData = JsonConvert.DeserializeObject<DataRaw>(result);
            // keep for testing
            // voidsData.data.RemoveAll(x => x.vodafoneId != "90714850");
            this.evaData = voidsData;
        }

        private async Task AccountExistAddShopManager(string voId, string token, Data item, Dictionary<string, int> steps)
        {
            var baseURL = ContainerContext.Current.Configuration.Local.Interfaces.Where(x => x.Id == InterfaceKeys.AMBase).First();
            string amUsersEndpoint = baseURL.Url + "account/" + item.vodafoneId + "/users";
            var respAllUsers = this.brandApiService.Run<GetAllUsersAMResponse, List<UserDTO>>(this.PrepareRequest(new GetAllUsersAMRequest(amUsersEndpoint, token)));

            if (respAllUsers.Error == null && (respAllUsers.Data == null || respAllUsers.Data.Count() == 0) && respAllUsers.Result != null)
            {
                steps[DefaultsEVA.FetchAllUsers] = (int)EStepStatus.ok;
                respAllUsers.Data = JsonConvert.DeserializeObject<List<UserDTO>>(respAllUsers.Result.Raw);
                var atLeastOne = respAllUsers.Data.Find(x => x.Roles.Contains(Roles.ShopManager));
                if (atLeastOne == null) // if we already have a SM do nothing
                {
                    UserDTO newUser = this.PrepareUser(item);
                    string amUserAddEndpoint = baseURL.Url + "user/Add";
                    var respUserAdd = this.brandApiService.Run<SaveUserToAMresponse, UserDTO>(this.PrepareRequest(new SaveUserToAMrequest(newUser, amUserAddEndpoint, token)));

                    if (respUserAdd.Error == null && respUserAdd.Data != null && respUserAdd.Data.Username != null)
                    {
                        steps[DefaultsEVA.AddUser] = (int)EStepStatus.ok;
                    }
                    else
                    {
                        steps[DefaultsEVA.AddUser] = (int)EStepStatus.failed;
                    }
                }
                else
                {
                    steps[DefaultsEVA.AddUser] = (int)EStepStatus.notNeeded;
                }
            }
            else
            {
                steps[DefaultsEVA.FetchAllUsers] = (int)EStepStatus.failed;
            }

            await Task.Delay(1000);
            return;
        }

        private async Task TransferFromProvis(string voId, string token, Dictionary<string, int> steps, Data item)
        {
            var baseURL = ContainerContext.Current.Configuration.Local.Interfaces.Where(x => x.Id == InterfaceKeys.Easy3Provis).First();
            string easy3ProvisEndpoint = baseURL.Url + voId;
            var easy3ProvisResponse = this.brandApiService.Run<DealerFromProvisResponse, AccountDTO>(this.PrepareRequest(new DealerFromProvisRequest(easy3ProvisEndpoint, string.Empty, false)));

            if (easy3ProvisResponse.Error == null && easy3ProvisResponse.Data.Void != null)
            {
                steps[DefaultsEVA.FetchEasy3Provis] = (int)EStepStatus.ok;

                if (easy3ProvisResponse.Data.Properties == null)
                {
                    // in general creating an account with no address info from structure import is a no no
                    // but since we create one only with bookOtelo info this is not na issue
                    // the address is part of the printing process only in dsl  and vf
                    easy3ProvisResponse.Data.Properties = new AccountPropertiesDTO();
                    if (string.IsNullOrEmpty(item.otelo))
                    {
                        easy3ProvisResponse.Data.Properties.BookOtelo = false;
                    }
                    else
                    {
                        easy3ProvisResponse.Data.Properties.BookOtelo = item.otelo.CustomConvert();
                    }
                }

                var baseURLAM = ContainerContext.Current.Configuration.Local.Interfaces.Where(x => x.Id == InterfaceKeys.AMBase).First();
                string amURLAdd = baseURLAM.Url + "account/add";
                easy3ProvisResponse.Data.Id = easy3ProvisResponse.Data.Void;
                var amResponse = this.brandApiService.Run<DealerFromProvisResponse, AccountDTO>(this.PrepareRequest(new AddAccountRequest(easy3ProvisResponse.Data, amURLAdd, token)));
                if (amResponse.Error == null && amResponse.Data != null && amResponse.Data.Id != null)
                {
                    steps[DefaultsEVA.AddAccount] = (int)EStepStatus.ok;

                    UserDTO newUser = this.PrepareUser(item);
                    string amUserAddEndpoint = baseURLAM.Url + "user/Add";
                    var respUserAdd = this.brandApiService.Run<SaveUserToAMresponse, UserDTO>(this.PrepareRequest(new SaveUserToAMrequest(newUser, amUserAddEndpoint, token)));

                    if (respUserAdd.Error == null && respUserAdd.Data != null && respUserAdd.Data.Username != null)
                    {
                        steps[DefaultsEVA.AddUser] = (int)EStepStatus.ok;
                    }
                    else
                    {
                        steps[DefaultsEVA.AddUser] = (int)EStepStatus.failed;
                    }
                }
                else
                {
                    steps[DefaultsEVA.AddAccount] = (int)EStepStatus.failed;
                }


                await Task.Delay(1000);
                return;
            }
            else
            {
                steps[DefaultsEVA.FetchEasy3Provis] = (int)EStepStatus.failed;
                await Task.Delay(1000);
                return;
            }
        }

        private class LogData
        {
            public string dealer { get; set; }

            public Dictionary<string, int> steps { get; set; }
        }

        private class DefaultsEVA
        {
            public const string FetchEasy3Provis = "FetchEasy3Provis";
            public const string CheckIfAccountExists = "CheckIfAccountExists";
            public const string AddAccount = "AddAccount";
            public const string FetchAllUsers = "FetchAllUsers";
            public const string AddUser = "AddUser";
        }

        private enum EStepStatus
        {
            undefined = 0,
            ok = 1,
            failed = 2,
            notNeeded = 3
        }

        private async Task<bool> SendMail(List<LogData> logData, DateTime executed, Guid processId, string exception = null)
        {
            try
            {
                string html = @"<!doctype html><html lang=""en""><head><meta charset = ""UTF-8"">
                    <style>
                        body { font-family: Calibri; font-size: 12px; }
                        table tr.head  td { background: #191970; color: #ffffff; }
                        table tr.ok    td { color: #3CB371; }
                        table tr.error td { background: #DC143C; color: #ffffff; }
                        table tr.warn td { background: #FF4500; color: #ffffff; }
                    </style>
                  </head>
                  <body>
                    @table
                    <br/><br/><br/>
                    @errors
                  </body>
                 </html>";

                string table = @"<table width=100%>
                                <tr class=""head""><td colspan=2>Void Whiteliste Transfer: " + executed.ToString() + @" / " + processId + @"</td></tr>
                                <tr class=""head"">
                                    <td width=40%>Record</td>
                                    <td width=60%>Status</td>
                                </tr>";

                foreach (var l in logData)
                {
                    string cl = "ok";

                    if (l.steps.ContainsValue((int)EStepStatus.failed))
                    {
                        cl = "error";
                    }

                    table += @"<tr class=""" + cl + @""">
                            <td width = 40 %>" + l.dealer + @"</td>
                            <td width = 60 %>" + string.Join(Environment.NewLine, l.steps) + @" </td>
                          </tr>";
                }

                // foreach (var l in failed)
                // {
                //    string cl = "ok";

                // if (l.EStatus.HasFlag(EVoidWhitelistStatus.AlreadyWorked))
                //        cl = "warn";
                //    else
                //        cl = "error";

                // table += @"<tr class=""" + cl + @""">
                //        <td width = 40 %>" + l.VoId + "/" + (l.Firstname ?? "") + (l.Surname ?? "") + @"</td>
                //        <td width = 60 %>" + l.EStatus.ToString() + @" </td>
                //        </tr>";
                // }
                table += "</table>";

                string errorsTable = @"<table width=100%>
                                <tr class=""head""><td>Errors</td></tr>";

                if (logData.Count() == 0 || logData == null)
                {
                    string cl = "error";

                    errorsTable += @"<tr class=""" + cl + @""">
                            <td>" + "Problem with eva import endpoint. No data to work with." + @"</td>
                          </tr>";
                }

                if (!string.IsNullOrEmpty(exception))
                {
                    string cl = "error";

                    errorsTable += @"<tr class=""" + cl + @""">
                            <td>" + exception + @"</td>
                          </tr>";
                }

                errorsTable += "</table>";
                html = html.Replace("@table", table);
                html = html.Replace("@errors", errorsTable);

                var bridge = this.bus.CreateRequestClient<IBridgeEmailRequest>();

                try
                {
                    using var request = bridge.Create(new
                    {
                        Model = new List<Email>
                        {
                                new Email
                                        {
                                           Properties = new Dictionary<string, string>() { { "raw", html } },
                                           Target = "vf.support@lightds.de",
                                           Template = TemplateNames.Raw
                                        }
                        }
                    });

                    var response = await request.GetResponse<IBridgeResponse>();
                }
                catch (Exception e)
                {
                    throw new EasyException(ErrorCodes.Container.Am.EVAlogMailFailed, e);
                }
            }
            catch
            {
                // LogWrapper(ELog4NetLevel.Error, ex);
            }

            return true;
        }

        public UserDTO PrepareUser(Data item)
        {
            UserDTO newUser = new UserDTO();
            newUser.Email = item.mail;

            // newUser.Email = "vladislavg@lightds.de";
            newUser.Firstname = item.contact_forename;
            newUser.Surname = item.contact_lastname;
            newUser.StatusId = (int)EUserStatus.@new;
            newUser.Name = item.contact_lastname;
            newUser.TypeId = (int)EUserType.dealer;
            newUser.Void = item.vodafoneId;
            newUser.Roles = new List<string>() { Roles.ShopManager, Roles.E3User };
            newUser.PositionId = 7;
            newUser.Created = DateTime.Now;
            newUser.SalutationId = item.contact_salutation.Contains(SalutationDe.Mr) ? 1 : 2; // na . ka is missing in db and code logic
            newUser.Mobile = item.cell;
            newUser.ManagerId = null;
            newUser.IsSuperuser = false;
            newUser.ControllerId = null;
            newUser.IsSuperuser = false;
            newUser.AutoActivate = true;

            return newUser;
        }

        public void ResetDealers() => this.dealerCache.ResetDealersCache();
    }
}

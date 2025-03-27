namespace Light.Easy.Fraud.BusinessLogic
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common.Configuration;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Models;
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using Light.Easy.Fraud.Abstractions;
    using Light.Easy.Fraud.Domain.Model;
    using Light.Easy.Fraud.Domain.Mongo;
    using Light.Easy.Osf.Domain.ServicePin;
    using MongoDB.Driver;
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.Linq;
    using System.Net.Http;
    using System.Threading.Tasks;
    using static Light.Easy.Domain.Common.Constants;

    public class FraudService : IFraudService
    {
        private readonly IMongoService mongo;
        private readonly ICache cache;
        private readonly IBrandApiService apiService;
        private readonly EasyContainer osfBase = ContainerContext.Current.Configuration.Global.Containers.First(connection => connection.Key == Easy.Domain.Common.Constants.Containers.Osf);
        private readonly EasyContainer amBase = ContainerContext.Current.Configuration.Global.Containers.First(connection => connection.Key == Easy.Domain.Common.Constants.Containers.Am);

        public FraudService(
            IMongoService mongo,
            ICache cache,
            IBrandApiService apiService)
        {
            this.mongo = mongo;

            this.cache = cache;

            this.apiService = apiService;
        }

        public async Task<IEnumerable<CustomerPasswordMG>> List() => await CustomerPasswordMG.ToListAsync(this.mongo);

        public async Task<BaseWrapperResponse> CreateAsync(OperationContextTyped<PasswordMaskCreate> context)
        {
            var model = context.GetModel();

            return await BaseWrapperResponse.CreateAsync(context, async (c) =>
            {
                var item = MappingProfile.MapperInstance.Map<PasswordMaskCreate, CustomerPassword>(model);

                CustomerPasswordMG mg = await CustomerPasswordMG.LoadAsync(this.mongo, model.Key);

                if (mg != null)
                {
                    // recreaation not possible - if blocked then error.
                    if (mg.Model.IsBlocked)
                    {
                        throw new EasyException(ErrorCodes.Fraud.CanNotLogin);
                    }

                    mg.Model.Unblock();
                }

                mg = await CustomerPasswordMG.AutoAsync(this.mongo, await this.Mask(context, item));

                return MappingProfile.MapperInstance.Map<CustomerPassword, PasswordMaskResponse>(mg.Current);
            }, System.Net.HttpStatusCode.OK);
        }

        public async Task<BaseWrapperResponse> RemoveAsync(OperationContextTyped<PasswordMaskCreate> context)
        {
            var model = context.GetModel();

            return await BaseWrapperResponse.CreateAsync(context, async (c) =>
            {
                await CustomerPasswordMG.RemoveAsync(this.mongo, model.Key);

                return "";
            }, System.Net.HttpStatusCode.Accepted);
        }

        public async Task<BaseWrapperResponse> ValidateAsync(OperationContextTyped<PasswordMaskValidate> context)
        {
            if (!ContainerContext.Current.Configuration.Fraud.Blocking)
            {
                return BaseWrapperResponse.Ok(new { });
            }

            var model = context.GetModel();

            var mg = await CustomerPasswordMG.LoadAsync(this.mongo, model.Key);

            if (mg == null)
            {
                throw new EasyException(ErrorCodes.Fraud.MaskNotFound);
            }

            return await BaseWrapperResponse.CreateAsync(context, async (c) =>
            {
                Models.DTO.Booking.ProcessDTO process = null;

                // validate the mask. if type is servicepint then the request will go to the osf.
                var check = await this.Validate(context, mg, process);

                if (check.Check)
                {
                    await CustomerPasswordMG.RemoveAsync(this.mongo, model.Key);

                    return new PasswordMaskResponse()
                    {
                        OperationId = context.Id,
                        Token = mg.Model.GetConfirmToken(),
                        Data = check.Process
                    };
                }
                else
                {
                    await CustomerPasswordMG.AutoAsync(this.mongo, mg.Current);

                    if (mg.Model.IsBlocked)
                    {
                        throw new EasyException(ErrorCodes.Fraud.Blocked, new ApiError()
                        {
                            Detail = new ApiErrorDetail()
                            {
                                Text = "Blocked"
                            }
                        });
                    }
                }

                if (model.Brand != BrandKeys.Otelo)
                {
                    await this.Recreate(context, mg);
                }

                await CustomerPasswordMG.UpdateAsync(this.mongo, mg);

                // throw exception and return the new mask 
                throw new EasyException(ErrorCodes.Fraud.InvalidMask, new ApiError()
                {
                    Detail = new ApiErrorDetail()
                    {
                        Text = JsonConvert.SerializeObject(MappingProfile.MapperInstance.Map<CustomerPassword, PasswordMaskResponse>(mg.Current))
                    }
                });
            });
        }

        /// <summary>
        /// Will validate if a given VOID can login the msisdn(model.Username) given.
        /// </summary>
        /// <param name="context">The operation which caused this request.</param>
        /// <returns>Dummy <see cref="BaseWrapperResponse"/>.</returns>
        /// <exception cref="EasyException"></exception>
        public async Task<BaseWrapperResponse> CanLoginAsync(OperationContextTyped<PasswordMaskValidate> context)
        {
            var model = context.GetModel();

            var mg = await CustomerPasswordMG.LoadAsync(this.mongo, model.Key);

            // nothing found => not yet created
            if (mg == null || mg.Data == null)
            {
                return BaseWrapperResponse.Ok(new { });
            }

            return await BaseWrapperResponse.CreateAsync(context, async (c) =>
            {
                if (mg.Model.IsBlocked)
                {
                    throw new EasyException(ErrorCodes.Fraud.CanNotLogin);
                }

                return BaseWrapperResponse.Ok(new { });
            });
        }

        public async Task<BaseWrapperResponse> BlockMsisdnAsync(OperationContextTyped<MsisdnModel> context)
        {
            var model = context.GetModel();

            var mg = await CustomerPasswordMG.LoadAsync(this.mongo, model.Key);

            if (mg == null || mg.Data == null)
            {
                mg = await CustomerPasswordMG.AutoAsync(this.mongo, MappingProfile.MapperInstance.Map<MsisdnModel, CustomerPassword>(model));
            }

            mg.Model.Blocked = new Block();

            mg.Model.Blocked.Start();

            await CustomerPasswordMG.UpdateAsync(this.mongo, mg);

            return BaseWrapperResponse.Ok(new { });
        }

        public async Task<BaseWrapperResponse> CanLoginMsisdnAsync(OperationContextTyped<MsisdnModel> context)
        {
            var model = context.GetModel();

            var mg = await CustomerPasswordMG.LoadAsync(this.mongo, model.Key);

            if (
                mg == null
                || mg.Data == null
                || (mg.Data != null && !mg.Model.IsBlocked))
            {
                return BaseWrapperResponse.Ok(new { });
            }
            else
            {
                throw new EasyException(ErrorCodes.Fraud.MsisdnBlocked);
            }
        }

        public async Task<BaseWrapperResponse> UpdateFraudInfo(OperationContextTyped<MsisdnModel> context)
        {
            var model = context.GetModel();
            var todaysDate = new DateTime(DateTime.Today.Year, DateTime.Today.Month, DateTime.Today.Day);

            var mongoFilter = Builders<FraudModel>.Filter.Eq("_creator", model.Creator) &
                                Builders<FraudModel>.Filter.Eq("_dateCreated", todaysDate);
            var fraudModel = (await this.mongo.FilterAsync(mongoFilter)).FirstOrDefault();

            if (fraudModel == null)
            {
                fraudModel = new FraudModel
                {
                    Id = Guid.NewGuid().ToString(),
                    Creator = model.Creator,
                    LoggedInMsisdns = new List<string> { model.Username },
                    DateCreated = todaysDate,
                    VfLoginsCount = model.Brand == BrandKeys.Vodafone || model.Brand == BrandKeys.VodafoneBusiness ? 1 : 0,
                    OteloLoginsCount = model.Brand == BrandKeys.Otelo ? 1 : 0,
                    DslLoginsCount = model.Brand == BrandKeys.Dsl ? 1 : 0,
                };

                await this.mongo.AddAsync(fraudModel);
            }
            else if (!fraudModel.IsBlocked && !fraudModel.LoggedInMsisdns.Contains(model.Username))
            {
                fraudModel.LoggedInMsisdns.Add(model.Username);

                NetResult res = NetHelper.Run(new NetRequest()
                {
                    Method = HttpMethod.Get,
                    Url = $"{this.amBase.Url}/account/{model.Void}",
                    Headers = EasyPrincipal.GetAuthorization(EasyPrincipal.GetSystem())
                });

                if (res.Raw == null)
                {
                    throw new EasyException(ErrorCodes.Container.Am.AccountNotFound);
                }

                var resRaw = JsonConvert.DeserializeObject<AccountDTO>(res.Raw);
                int maxLoginAttempts = resRaw.Properties != null ? resRaw.Properties.FraudCounter : 0;
                int currentBrandLogins;

                switch (model.Brand)
                {
                    case BrandKeys.Vodafone:
                    case BrandKeys.VodafoneBusiness:
                        currentBrandLogins = ++fraudModel.VfLoginsCount;
                        break;

                    case BrandKeys.Otelo:
                        currentBrandLogins = ++fraudModel.OteloLoginsCount;
                        break;

                    case BrandKeys.Dsl:
                        currentBrandLogins = ++fraudModel.DslLoginsCount;
                        break;

                    default:
                        throw new EasyException(ErrorCodes.Fraud.BrandNotFound);
                }

                if (currentBrandLogins == maxLoginAttempts)
                {
                    fraudModel.IsBlocked = true;
                }

                await this.mongo.UpdateAsync(fraudModel);
            }

            return BaseWrapperResponse.Ok(new { });
        }

        public async Task<BaseWrapperResponse> IsDealerBlocked(OperationContextTyped<FraudEntity> context)
        {
            var model = context.GetModel();
            var todaysDate = new DateTime(DateTime.Today.Year, DateTime.Today.Month, DateTime.Today.Day);

            var mongoFilter = Builders<FraudModel>.Filter.Eq("_creator", model.Creator) &
                                Builders<FraudModel>.Filter.Eq("_dateCreated", todaysDate);
            var fraudModel = (await this.mongo.FilterAsync(mongoFilter)).FirstOrDefault();

            return BaseWrapperResponse.Ok(new { blocked = fraudModel != null && fraudModel.IsBlocked });
        }

        public async Task<BaseWrapperResponse> ServicepinInitiate(OperationContextTyped<PasswordMask> ctx)
        {
            var res = await this.apiService.RunLogAsync(new NetRequest()
            {
                Method = HttpMethod.Get,
                Url = $"{this.osfBase.Url}/servicepin/initiate/{ctx.GetModel().Username}/{ctx.GetModel().CustomerId}",
                Headers = new Dictionary<string, string>
                    {
                        {
                            HttpHeaders.Authorization, $"{AuthTypes.Bearer} {ctx.Principal.OrignalToken}"
                        }
                    },
            });

            if (res.EnsureSuccessStatusThrowable())
            {
                return BaseWrapperResponse.Ok(JsonConvert.DeserializeObject<ServicePinMask>(res.Raw));
            }

            return BaseWrapperResponse.NotAcceptable();
        }

        public async Task<BaseWrapperResponse> ServicepinValidate(OperationContextTyped<PasswordMaskValidate> ctx)
        {
            var res = await this.apiService.RunLogAsync(new NetRequest()
            {
                Method = HttpMethod.Post,
                Data = ServicePinValidateRequest.Parse(ctx.GetModel().Input, CustomerPassword.MaskChar),
                Url = $"{this.osfBase.Url}/servicepin/validate/{ctx.GetModel().Username}/{ctx.GetModel().CustomerId}",
                Headers = new Dictionary<string, string>
                    {
                        {
                            HttpHeaders.Authorization, $"{AuthTypes.Bearer} {ctx.Principal.OrignalToken}"
                        }
                    },
            });

            if (res.EnsureSuccessStatusThrowable())
            {
                return BaseWrapperResponse.Ok(JsonConvert.DeserializeObject<ServicePinValidateResponse>(res.Raw));
            }

            return BaseWrapperResponse.NotAcceptable();
        }

        public async Task<BaseWrapperResponse> ServicepinCheck(OperationContextTyped<PasswordMaskCreate> ctx)
        {
            var res = await this.apiService.RunLogAsync(new NetRequest()
            {
                Method = HttpMethod.Get,
                Url = $"{this.osfBase.Url}/servicepin/check/{ctx.GetModel().Username}/{ctx.GetModel().CustomerId}",
                Headers = new Dictionary<string, string>
                    {
                        {
                            HttpHeaders.Authorization, $"{AuthTypes.Bearer} {ctx.Principal.OrignalToken}"
                        }
                    },
            });

            if (res.EnsureSuccessStatusThrowable())
            {
                return BaseWrapperResponse.Ok(JsonConvert.DeserializeObject<ServicePinActiveResponse>(res.Raw));
            }

            return BaseWrapperResponse.PreconditionFailed();
        }

        private async Task<CustomerPassword> Mask(OperationContextTyped<PasswordMaskCreate> ctx, CustomerPassword item)
        {
            var model = ctx.GetModel();

            if (model.Type == EPasswordMaskType.ServicePin)
            {
                var res = await this.ServicepinInitiate(ctx.Cast<PasswordMask>(MappingProfile.MapperInstance.Map<PasswordMask>(model)));

                if (res.Status == System.Net.HttpStatusCode.OK)
                {
                    var data = (ServicePinMask)res.Data;

                    item.Mask = CustomerPassword.FromServicepin(data).Mask;

                    return item;
                }
                else
                {
                    throw new EasyException(ErrorCodes.Fraud.MaskServicepinFailed);
                }
            }
            else
            {
                return item.Create(model);
            }
        }

        public async Task<BaseWrapperResponse> TryBlockMsisdn(OperationContextTyped<TryBlockModel> context)
        {
            var model = context.GetModel();
            var maxTries = Block.GetMaxTries();

            var msisdnModel = new MsisdnModel
            {
                Username = model.Customer.LoginModel.Ecusername,
                Brand = model.Brand
            };

            var mg = await CustomerPasswordMG.LoadAsync(this.mongo, msisdnModel.Key);

            if (mg == null || mg.Data == null)
            {
                mg = await CustomerPasswordMG.AutoAsync(this.mongo, MappingProfile.MapperInstance.Map<MsisdnModel, CustomerPassword>(msisdnModel));
            }

            if (mg.Model != null && mg.Model.Blocked == null)
            {
                mg.Model.Blocked = new Block();
            }

            // will block automatically if auto block is enabled
            mg.Model.Blocked.Increment();

            var isBlocked = mg.Model.Blocked.TryCounter >= maxTries;

            if (!Block.AutoBlock && mg.Model.Blocked.TryCounter >= maxTries)
            {
                mg.Model.Blocked.Start();
            }

            await CustomerPasswordMG.UpdateAsync(this.mongo, mg);

            return BaseWrapperResponse.Ok(new
            {
                WrongCounter = mg.Model.Blocked.TryCounter,
                IsBlocked = isBlocked,
                Threshold = maxTries,
            });
        }

        public class Dummyto
        {
            public bool Check { get; set; }

            public Models.DTO.Booking.ProcessDTO Process { get; set; }
        }

        private async Task<Dummyto> Validate(
            OperationContextTyped<PasswordMaskValidate> ctx,
            CustomerPasswordMG mg,
            Models.DTO.Booking.ProcessDTO process)
        {
            var model = ctx.GetModel();

            if (model.Type == EPasswordMaskType.ServicePin)
            {
                var sp = await this.ServicepinValidate(ctx);

                if (sp.Status == System.Net.HttpStatusCode.OK)
                {
                    var d = sp.Data as ServicePinValidateResponse;

                    if (d.Verified)
                    {
                        return new Dummyto()
                        {
                            Check = true
                        };
                    }
                }

                return new Dummyto() { Check = false };
            }
            else
            {
                var r = await mg.Model.Validate(this.cache, ctx, (p) =>
                {
                    process = (Models.DTO.Booking.ProcessDTO)p;
                });

                return new Dummyto()
                {
                    Check = r,
                    Process = process
                };
            }
        }

        private async Task Recreate(OperationContextTyped<PasswordMaskValidate> ctx, CustomerPasswordMG mg)
        {
            var model = ctx.GetModel();

            if (model.Type == EPasswordMaskType.ServicePin)
            {
                var sp = await this.ServicepinInitiate(ctx.Cast<PasswordMask>(MappingProfile.MapperInstance.Map<PasswordMask>(model)));

                mg.Model.Mask = CustomerPassword.FromServicepin((ServicePinMask)sp.Data).Mask;
            }
            else
            {
                mg.Model.ReCreate();
            }
        }

        public async Task<BaseWrapperResponse> ResetWrongAttemptsCounter(OperationContextTyped<MsisdnModel> context)
        {
            var model = context.GetModel();
            await CustomerPasswordMG.RemoveAsync(this.mongo, model.Key);

            return BaseWrapperResponse.Ok(new { });
        }
    }
}

namespace Light.Easy.Fraud.BusinessLogic
{
    using Amazon.Auth.AccessControlPolicy;
    using Light.Easy.Domain.Common.Configuration;
    using Light.Easy.Domain.Common.Context;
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
        private readonly EasyContainer amBase = ContainerContext.Current.Configuration.Global.Containers.First(connection => connection.Key == Easy.Domain.Common.Constants.Containers.Am);

        public FraudService(IMongoService mongo)
        {
            this.mongo = mongo;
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
                }
                else
                {
                    // v.g. create better check when there is no fire 
                    mg = await CustomerPasswordMG.AutoAsync(this.mongo, item.Brand == BrandKeys.Otelo && String.IsNullOrEmpty(model.Password) && (!String.IsNullOrEmpty(model.Iban) || !String.IsNullOrEmpty(model.Zip) || !String.IsNullOrEmpty(model.CustomerId) || !String.IsNullOrEmpty(model.Birthday)) ? item : item.Create(model) );
                }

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
                if (mg.Model.Validate(model))
                {
                    await CustomerPasswordMG.RemoveAsync(this.mongo, model.Key);

                    return new PasswordMaskResponse()
                    {
                        OperationId = context.Id,
                        Token = mg.Model.GetConfirmToken()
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

                if (model.OteloFieldsGuess)
                {
                    throw new EasyException(ErrorCodes.Fraud.InvalidMask, new ApiError()
                    {
                        Detail = new ApiErrorDetail()
                        {
                            Text = JsonConvert.SerializeObject(MappingProfile.MapperInstance.Map<CustomerPassword, PasswordMaskResponse>(mg.Current))
                        }
                    });
                }

                mg.Model.ReCreate();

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

            return BaseWrapperResponse.Ok( new { });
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
                    Headers = new Dictionary<string, string>
                    {
                        {
                            HttpHeaders.Authorization,
                            $"{AuthTypes.Bearer} {EasyPrincipal.GetSystem().GetToken()}"
                        }
                    },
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

            return BaseWrapperResponse.Ok(new { blocked = fraudModel != null && fraudModel.IsBlocked});
        }
    }
}

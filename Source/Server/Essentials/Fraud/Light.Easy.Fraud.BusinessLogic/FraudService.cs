namespace Light.Easy.Fraud.BusinessLogic
{
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Common.Models;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using Light.Easy.Fraud.Abstractions;
    using Light.Easy.Fraud.Domain.Model;
    using Light.Easy.Fraud.Domain.Mongo;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using static Light.Easy.Domain.Common.Constants;

    public class FraudService : IFraudService
    {
        private readonly IMongoService mongo;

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
                    mg = await CustomerPasswordMG.AutoAsync(this.mongo, item.Create(model));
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
                if (mg.Model.Validate(model.Input))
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

                throw new EasyException(ErrorCodes.Fraud.InvalidMask, new ApiError()
                {
                    Detail = new ApiErrorDetail()
                    {
                        Text = "Invalid"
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

        //public async Task<BaseWrapperResponse> CanLoginMsisdnAsync(OperationContextTyped<MsisdnModel> context)
        //{
        //    var model = context.GetModel();

        //    var mg = await CustomerPasswordMG.LoadAsync(this.mongo, model.Key);

        //    if (
        //        mg == null 
        //        || mg.Data == null
        //        || (mg.Data != null && !mg.Model.IsBlocked))
        //    {
        //        return BaseWrapperResponse.Ok(new { });
        //    }
        //    else
        //    {
        //        throw new EasyException(ErrorCodes.Fraud.MsisdnBlocked);
        //    }
        //}
    }
}

namespace Light.Easy.Web.AM.BusinessLogic
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Light.Easy.Bridge.Domain.Model;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Extensions;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Web.AM.Abstractions;
    using Light.Easy.Web.Am.Domain;
    using MassTransit;
    using static Light.Easy.Domain.Common.Constants;
    using Light.Easy.Bridge.Abstractions;
    using Light.Easy.Web.AM.BusinessLogic.Extensions;

    public class UserTanService : IUserTanService
    {
        private readonly IUserTanRepository mainRepository;
        private readonly IUserService userService;
        private readonly IBus bus;

        // in minutes
        public static readonly int TanLifetime = 15;

        public UserTanService(
            IUserTanRepository userRepository,
            IUserService userService,
            IBus bus)
        {
            this.mainRepository = userRepository;
            this.userService = userService;
            this.bus = bus;
        }

        public async Task<TanDTO> Add(TanDTO entity)
        {
            var t = MappingProfile.MapperInstance.Map<TanDTO, UserTan>(entity);

            await this.mainRepository.Add(t);

            return MappingProfile.MapperInstance.Map<UserTan, TanDTO>(t);
        }

        public Task<IEnumerable<TanDTO>> AddRange(IEnumerable<TanDTO> entities) => throw new NotImplementedException();

        public void Clear() => throw new NotImplementedException();

        public async Task<TanDTO> CreateTan(TanDTO model)
        {
            User u;

            try
            {
                u = await this.userService.GetByUsername(model.Username);
            }
            catch (EasyException)
            {
                throw new EasyException(ErrorCodes.Container.Am.UserforTanNotFound);
            }

            var t = new UserTan()
            {
                Tan = StringExtensions.RandomNumericString(),
                UserId = u.Id,
                TypeId = model.TypeId,
                Created = DateTime.Now,
                ValidUntil = DateTime.Now.AddMinutes(UserTanService.TanLifetime)
            };

            if (ContainerContext.Current.Configuration.Users != null && ContainerContext.Current.Configuration.Users.Has(model.Username))
            {
                t.Tan = Defaults.TanSm;
            }

            await this.mainRepository.Add(t);

            // todo: sm move to config
            if (t.Tan != Defaults.TanSm)
            {
                var msg = string.Format("Ihre aktuelle mTAN lautet: {0}\nBitte beachten Sie, dass diese mTAN nach 15 Min. verfällt.\nBenutzer: {1}", t.Tan, model.Username);

                await this.bus.SendMessage(new Sms() { Mobile = u.Mobile, Body = msg });
                //await this.bus.SendMessage<Sms, IBridgeSmsRequest, IBridgeResponse>(new Sms() { Mobile = u.Mobile, Body = msg });
            }

            return MappingProfile.MapperInstance.Map<UserTan, TanDTO>(t);
        }

        public async Task<IEnumerable<TanDTO>> Get() =>
            MappingProfile.MapperInstance.Map<IEnumerable<UserTan>, IEnumerable<TanDTO>>(await this.mainRepository.Get());

        public Task<TanDTO> GetByKey(params object[] keyValues) => throw new NotImplementedException();

        public Task Remove(TanDTO entity) => throw new NotImplementedException();

        public Task RemoveByKey(params object[] keyValues) => throw new NotImplementedException();

        public Task Update(TanDTO entity) => throw new NotImplementedException();

        public async Task<TanDTO> ValidateTan(TanDTO model)
        {
            var u = await this.userService.GetByUsername(model.Username);

            if (u.Status == EUserStatus.blockedPw)
            {
                throw new EasyException(ErrorCodes.Container.Am.UserBlockedPassword);
            }

            var t = await this.mainRepository.ValidateTan(model);

            if (t == null || !t.Used.HasValue || t.Used == false)
            {
                // we set penalties only for login tans
                // if (model.TypeId == (int)EUserStatus.active)
                // {
                await this.userService.SetPenalties(u);
                throw EasyException.WithSupport(ErrorCodes.Container.Am.TanWrong, u.GetPenalty());

                // }
                // else
                //    throw new EasyException(ErrorCodes.Container.Am.TanWrong);
            }

            return MappingProfile.MapperInstance.Map<UserTan, TanDTO>(t);
        }
    }
}

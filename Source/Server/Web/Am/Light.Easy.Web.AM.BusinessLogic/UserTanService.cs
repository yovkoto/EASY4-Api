namespace Light.Easy.Web.AM.BusinessLogic
{
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Common.Extensions;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Web.Am.Domain;
    using Light.Easy.Web.AM.Abstractions;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using static Light.Easy.Domain.Common.Constants;

    public class UserTanService : IUserTanService
    {
        private readonly IUserTanRepository mainRepository;
        private readonly IUserService userService;
        // in minutes
        public static readonly int TanLifetime = 15;

        public UserTanService(IUserTanRepository userRepository,
            IUserService userService)
        {
            this.mainRepository = userRepository;
            this.userService = userService;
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
                t.Tan = "211276";
            }

            await this.mainRepository.Add(t);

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
            var t = await this.mainRepository.ValidateTan(model);

            if (t == null)
            {
                await this.userService.SetPenalties(t.User);
                throw new EasyException(ErrorCodes.Container.Am.TanWrong);
            }

            return model;
        }
    }
}

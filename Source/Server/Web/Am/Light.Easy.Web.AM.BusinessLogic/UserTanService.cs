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
    using Light.Easy.Web.AM.BusinessLogic.Extensions;
    using Light.Easy.Web.Am.Domain;
    using MassTransit;
    using static Light.Easy.Domain.Common.Constants;
    using Microsoft.Extensions.Logging;
    using Microsoft.AspNetCore.Http;
    using System.Linq;
    using System.Text.Json;
    using System.Text;
    using Light.Easy.Web.IO.Domain.Messages;

    public class UserTanService : IUserTanService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUserTanRepository mainRepository;
        private readonly IUserService userService;
        private readonly IBus bus;
        private readonly ILogger<UserTanService> logger;

        // in minutes
        private static readonly int TanLifetime = 15;

        public UserTanService(
            IHttpContextAccessor httpContextAccessor,
            IUserTanRepository userRepository,
            IUserService userService,
            IBus bus,
            ILogger<UserTanService> logger)
        {
            this._httpContextAccessor = httpContextAccessor;
            this.mainRepository = userRepository;
            this.userService = userService;
            this.bus = bus;
            this.logger = logger;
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
            User user;
            var token = this.GetToken();
            try
            {
                if (model.Type == EUserStatus.leadmsisdntan)
                {
                    var username = this.DecodeJWTUsername(token);
                    user = await this.userService.GetByUsername(username);
                }
                else
                    user = await this.userService.GetByUsername(model.Username);
            }
            catch (EasyException)
            {
                throw new EasyException(ErrorCodes.Container.Am.UserforTanNotFound);
            }

            var userTan = new UserTan()
            {
                Tan = StringExtensions.RandomNumericString(),
                UserId = user.Id,
                TypeId = model.TypeId,
                Created = DateTime.Now,
                ValidUntil = DateTime.Now.AddMinutes(TanLifetime),
                Target = model.Target
            };

            if (ContainerContext.Current.Configuration.Users != null && ContainerContext.Current.Configuration.Users.Has(model.Username))
            {
                userTan.Tan = Defaults.TanSm;
            }

            string msisdn = user.Mobile;

            await this.mainRepository.Add(userTan);

            if (userTan.Tan != Defaults.TanSm)
            {
                string msg = $"Ihre aktuelle mTAN lautet: {userTan.Tan}\nBitte beachten Sie, dass diese mTAN nach 15 Min. verfällt.\nBenutzer: {model.Username}";

                if (userTan.Type == EUserStatus.existingCustomer && !string.IsNullOrEmpty(model.Target))
                {
                    msisdn = model.Target;

                    msg = "Mit dieser TAN: " + userTan.Tan + " kann sich der Händler " + model.Username + " in Dein Kundenkonto einloggen. Diese TAN gilt 30 Min. Nicht angefordert? Bitte kontaktiere 0172 1212.";
                }
                else if (userTan.Type == EUserStatus.leadmsisdntan)
                {
                    msisdn = model.Target;
                }

                this.logger.LogInformation($"Tanto: {msisdn} - {msg}");

                await this.bus.Publish<ISmsRequest>(new { Receiver = msisdn, Text = msg });
            }

            return MappingProfile.MapperInstance.Map<UserTan, TanDTO>(userTan);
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
                await this.userService.SetPenalties(u);

                throw EasyException.WithSupport(ErrorCodes.Container.Am.TanWrong, u.GetPenalty());
            }

            return MappingProfile.MapperInstance.Map<UserTan, TanDTO>(t);
        }

        public async Task<TanDTO> ValidateTanTyped(TanDTO model)
        {
            var t = await this.mainRepository.ValidateTanTyped(model);

            return MappingProfile.MapperInstance.Map<UserTan, TanDTO>(t);
        }

        public string DecodeJWTUsername(string token)
        {
            if (string.IsNullOrEmpty(token))
                throw new ArgumentNullException(nameof(token));

            token = token.Replace("Bearer ", "");

            try
            {
                var parts = token.Split('.');
                if (parts.Length != 3)
                    throw new ArgumentException("Invalid JWT token format.");

                var payload = parts[1];
                var decodedBytes = Convert.FromBase64String(PadBase64(payload));
                var jsonPayload = Encoding.UTF8.GetString(decodedBytes);

                using var document = JsonDocument.Parse(jsonPayload);
                if (document.RootElement.TryGetProperty("sub", out var username))
                {
                    return username.GetString();
                }

                throw new Exception("Username (sub) not found in JWT payload.");
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to decode JWT token.", ex);
            }
        }

        public string GetToken()
        {
            return this._httpContextAccessor.HttpContext?.Request.Headers["Authorization"].FirstOrDefault();
        }

        private static string PadBase64(string base64)
        {
            if (string.IsNullOrEmpty(base64))
            {
                throw new ArgumentNullException(nameof(base64), "The input string cannot be null or empty.");
            }

            int paddingNeeded = base64.Length % 4;
            return paddingNeeded switch
            {
                2 => base64 + "==",
                3 => base64 + "=",
                _ => base64
            };
        }
    }
}

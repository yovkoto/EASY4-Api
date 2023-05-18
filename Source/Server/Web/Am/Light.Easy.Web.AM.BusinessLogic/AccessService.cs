namespace Light.Easy.Web.AM.BusinessLogic
{
    using AutoMapper.Internal;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Infrastructure;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Web.Am.Abstractions;
    using Light.Easy.Web.AM.Abstractions;
    using Microsoft.EntityFrameworkCore;
    using MongoDB.Driver.Linq;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using static Light.Easy.Domain.Common.Constants;

    public class AccessService : IAccessService
    {
        private readonly IAccessTokenService tokenService;
        private readonly IAccessIpService ipService;
        private readonly IAccountService accountService;
        private readonly IUserService userService;
        private readonly IApplicationTypeRepository typeRepository;

        public AccessService(IAccessTokenService tokenService,
            IAccessIpService ipService,
            IAccountService accountService,
            IUserService userService,
            IApplicationTypeRepository typeRepository)
        {
            this.tokenService = tokenService;
            this.ipService = ipService;
            this.accountService = accountService;
            this.userService = userService;
            this.typeRepository = typeRepository;
        }

        public async Task<IEnumerable<AccountFitLevel>> GetAccounts(EasyPrincipal user, string token, string applicationKey, string ip)
        {
            var userId = await this.userService.GetIdByUsername(user.Username);
            var tokenIsValid = await tokenService.TokenIsValid(userId, token, applicationKey);

            if (!tokenIsValid)
            {
                throw new EasyException(ErrorCodes.Container.Am.AccessTokenIsNotValid, "The access token is invalid");
            }

            var accessIp = await this.ipService.GetByIp(ip);

            if (accessIp.UserId != userId)
            {
                throw new EasyException(ErrorCodes.Container.Am.UserDoesNotMatchIp, "User does not match the ip address");
            }

            var applicationType = await this.typeRepository
                .Query()
                .FirstOrDefaultAsync(a => a.Key == applicationKey)
                ?? throw new EasyException(ErrorCodes.Container.Am.ApplicationTypeNotFound, "Application type was not found");

            if (accessIp.ApplicationId != applicationType.Id)
            {
                throw new EasyException(ErrorCodes.Container.Am.AppTypeDoesNotMatchIp, "Application type does not match the one in ip");
            }


            List<AccountDTO> accounts = new List<AccountDTO>();
            var filteredValues = this.accountService
                .GetAccountFilterTypes()
                .SelectMany(x => x.UserAccountFilter)
                .Where(x => x.UserId == userId)
                .Select(x => x.FilterValue);

            foreach (var value in filteredValues)
            {
                accounts.AddRange(await this.accountService.GetByControllerId(value));
            }

            if (!accounts.Select(a => a.Id).ToList().Contains(accessIp.AccountId.ToString()))
            {
                throw new EasyException(ErrorCodes.Container.Am.ApplicationTypeDoesNotMatchIp, "Application type does not match the one in ip");
            }

            return await this.accountService.GetStructure(user.VoId);
        }
    }
}

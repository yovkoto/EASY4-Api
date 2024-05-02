namespace Light.Easy.Web.AM.BusinessLogic
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Web.Am.Abstractions;
    using Light.Easy.Web.AM.Abstractions;
    using Light.Easy.Web.Am.Domain;
    using Light.Easy.Web.AM.Domain;
    using Microsoft.EntityFrameworkCore;
    using MongoDB.Driver.Linq;
    using static Light.Easy.Domain.Common.Constants;

    public class AccessService : IAccessService
    {
        private readonly IAccessTokenService tokenService;
        private readonly IAccessIpService ipService;
        private readonly IAccountService accountService;
        private readonly IUserService userService;
        private readonly IApplicationTypeRepository typeRepository;

        public AccessService(
            IAccessTokenService tokenService,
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
            var tokenIsValid = await this.tokenService.TokenIsValid(userId, token, applicationKey);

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

            var filteredValues = this.accountService
                .GetAccountFilterTypes()
                .SelectMany(x => x.UserAccountFilter)
                .Where(x => x.UserId == userId)
                .Select(x => x.FilterValue);

            var accountExists = false;

            foreach (var value in filteredValues)
            {
                accountExists = await this.accountService.Exists(accessIp.AccountId.ToString(), value);

                if (accountExists)
                {
                    break;
                }
            }

            if (!accountExists)
            {
                throw new EasyException(ErrorCodes.Container.Am.AppTypeDoesNotMatchIp, "Application type does not match the one in ip");
            }

            return await this.accountService.GetStructure(user.VoId);
        }

        public async Task<CheckExternalCm> CheckCmExternalAccess(string userToken, string userIp)
        {
            var appKey = "cm";

            var appType = await this.typeRepository.GetApplicationByAppKey(appKey);

            if (appType == null)
            {
                throw new EasyException(ErrorCodes.Container.Am.DetailsMissing);
            }

            if (userToken.StartsWith("Bearer "))
            {
                userToken = userToken.Substring("Bearer ".Length);
            }

            var token = appType.AccessTokens
                .FirstOrDefault(x => x.Token == userToken && x.ApplicationId == appType.Id);

            string accountId;
            if (token == null || string.IsNullOrEmpty(token.AccountId))
            {
                throw new EasyException(ErrorCodes.Container.Am.AccountNotFound);
            }
            else
            {
                accountId = token.AccountId;
            }

            var isTokenValid = await this.tokenService.TokenIsValidByAccountId(accountId, userToken, appKey);

            if (!isTokenValid)
            {
                throw new EasyException(ErrorCodes.Container.Am.AccessTokenIsNotValid);
            }

            try
            {
                var matchingIpRecords = await this.ipService.GetByAccountIdAndApplicationId(accountId, appType.Id);
                var ipAddresses = this.ExtractIPAddresses(matchingIpRecords);

                var userIpAddress = IPAddress.Parse(userIp);
                var accountIdAsNum = int.TryParse(accountId, out int result);
                if (result < 0)
                {
                    throw new Exception(ErrorCodes.Container.Am.AccountNotFound);
                }

                if (ipAddresses.Any(ip => ip.Equals(userIpAddress)))
                {
                    // 19-04-24 at: gets the accountId's which have a parent of our accountId and orders them by level ascending 
                    var accountIds = this.accountService.Get()
                       .Result
                       .Where(x => x.ParentId == result.ToString())
                       .OrderBy(x => x.Level)
                       .Select(x => int.Parse(x.Id))
                       .ToList();

                    var externalCm = new CheckExternalCm()
                    {
                        UserAccounts = accountIds
                    };

                    return externalCm;
                }
                else
                {
                    throw new EasyException(
                        ErrorCodes.Container.Am.IpNotFound,
                        $"IP:{userIpAddress} is not in the list of allowed IP addresses");
                }
            }
            catch (EasyException)
            {
                throw;
            }
            catch (Exception)
            {
                throw;
            }
        }

        private List<IPAddress> ExtractIPAddresses(IEnumerable<AccessIp> ipRecords)
        {
            var ipAddresses = new List<IPAddress>();

            foreach (var record in ipRecords)
            {
                string ipString = record.Ip;

                if (ipString.Contains("/"))
                {
                    ipString = ipString.Substring(0, ipString.IndexOf("/"));
                }

                if (IPAddress.TryParse(ipString, out var ipAddress))
                {
                    ipAddresses.Add(ipAddress);
                }
                else
                {
                    throw new EasyException(ErrorCodes.Container.Am.IpNotFound);
                }
            }

            return ipAddresses;
        }
    }
}

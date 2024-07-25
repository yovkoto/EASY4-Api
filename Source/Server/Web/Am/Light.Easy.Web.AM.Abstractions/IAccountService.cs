namespace Light.Easy.Web.Am.Abstractions
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Security.Principal;
    using System.Threading.Tasks;
    using Light.Easy.Cache.Domain;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Shared.Models.Filter;
    using Light.Easy.Web.Am.Domain;
    using Light.Easy.Web.Am.Domain.Filter;
    using Light.Easy.Web.Am.Domain.Models;
    using Light.Easy.Web.AM.Domain.Models;

    public interface IAccountService : IReadWriteService<AccountDTO>
    {
        Task<bool> GetAccountByVoid(string @void);

        Task<AccountPropertiesResponse> GetAllAccountProperties(AccountFilterCriteria model, IList<AccountFitLevel> voidLevels, IPrincipal principal);

        Task<AccountPropertiesDTO> UpdateAccountProperty(string @void);

        Task<AccountRmsResponse> CheckRms(string id);

        Task<bool> Exists(string key);

        Task<DealerDTO> GetDealer(string key);

        Task<List<AccountAddressDTO>> GetParents(string @void);

        Task<int> GetAccountLevel(string targetVoid);

        IQueryable<Account> FilterByLevel(int level);

        Task<IEnumerable<AccountHierarchy>> GetAccountHierarchy();

        Task<AccountFilterResponse> Filter(IPrincipal principal, AccountFilterCriteria model);

        Task<AccountQueryResponse> QueryWhiteListUsers(IPrincipal principal, AccountQueryCriteria model);

        Task<AccountQueryResponse> Query(IPrincipal principal, AccountQueryCriteria model);

        Task<AccountStatusDTO> PatchStatus(string id, string status);

        Task<AccountPropertiesDTO> GetProperties(string id);

        Task<AccountPropertiesDTO> PatchProperties(string id, AccountPropertiesDTO properties);

        Task<AccountPropertiesDTO> PutProperties(string id, AccountPropertiesDTO properties);

        List<AccountBookingPackageType> GetAccountBookingPackageTypes();

        List<AccountFilterType> GetAccountFilterTypes();

        List<AccountRegionType> GetAccountRegionTypes();

        Task<AccountDTO> ApplyProperties(PropertyMapperModel model);

        Task<AccountPropertiesDTO> ApplyPropertiesProperties(PropertyMapperModel model);

        Task<AccountEposDTO> PatchEpos(AccountEposDTO epos);

        Task<AccountEposDTO> PutEpos(AccountEposDTO epos);

        Task<IEnumerable<AccountDTO>> GetChildren(string id);

        Task<IEnumerable<AccountFitStructure>> GetStructure(string id);

        Task<IEnumerable<AccountDTO>> GetByControllerId(string controllerId);

        Task<bool> Exists(string accountId, string controllerId);

        Task<LinqFilterResponse> LinqFilter(IPrincipal principal, AccountFilterCriteria model);

        Task<VAccountBooking> GetAccountBookInfo(string voId);

        Task<IEnumerable<Dealer>> GetAllDealers();

        Task<Dealer> GetSingleDealer(string id);
    }
}

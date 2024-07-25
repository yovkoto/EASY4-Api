namespace Light.Easy.Web.Am.BusinessLogic
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Security.Principal;
    using System.Threading.Tasks;
    using Light.Easy.Cache.Domain;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Models.Filter;
    using Light.Easy.Web.Am.Abstractions;
    using Light.Easy.Web.Am.DataAccess;
    using Light.Easy.Web.Am.Domain;
    using Light.Easy.Web.Am.Domain.Filter;
    using Light.Easy.Web.Am.Domain.Models;
    using Light.Easy.Web.AM.Domain.Models;
    using Microsoft.EntityFrameworkCore;
    using static Light.Easy.Domain.Common.Constants;

    public class AccountService : IAccountService
    {
        private readonly IAccountRepository mainRepository;
        private readonly IAccountPropertiesRepository propertiesRepository;
        private readonly IAccountEposRepository eposRepository;
        private readonly AmDbContext dbContext;

        public AccountService(
            IAccountRepository mainRepository,
            IAccountPropertiesRepository propertiesRepository,
            IAccountEposRepository eposRepository,
            AmDbContext dbContext)
        {
            this.dbContext = dbContext;
            this.mainRepository = mainRepository;
            this.propertiesRepository = propertiesRepository;
            this.eposRepository = eposRepository;
        }

        public async Task<bool> GetAccountByVoid(string @void)
        {
            IEnumerable<AccountProperties> accountProperties = await this.propertiesRepository.Get();
            AccountProperties accountFound = accountProperties.FirstOrDefault(x => x.Id == @void);

            if (accountFound == null)
                return false;

            try
            {
                accountFound.FraudCounter = Defaults.DefaultFraudNumber;
                await this.propertiesRepository.Update(accountFound);
                return true;
            }
            catch (Exception ex)
            {
                throw new EasyException("Invalid operation on DB" + ex);
            }
        }

        public async Task<AccountPropertiesResponse> GetAllAccountProperties(AccountFilterCriteria model, IList<AccountFitLevel> voidLevels, IPrincipal principal)
        {
            return await this.mainRepository.GetAllPropertiesWithoutFraudCounter(model, voidLevels, principal);
        }

        public async Task<AccountPropertiesDTO> UpdateAccountProperty(string @void)
        {
            IEnumerable<AccountProperties> accountProperties = await this.propertiesRepository.Get();
            AccountProperties accountProperty = accountProperties.First(x => x.Id == @void);

            try
            {
                accountProperty.FraudCounter = 100;
                await this.propertiesRepository.Update(accountProperty);
            }
            catch (Exception ex)
            {
                throw new EasyException("Invalid operation on DB" + ex);
            }

            return MappingProfile.MapperInstance.Map<AccountPropertiesDTO>(accountProperty);
        }

        public async Task<AccountDTO> Add(AccountDTO model)
        {
            var entity = MappingProfile.MapperInstance.Map<Account>(model);

            await this.mainRepository.Add(entity);

            return MappingProfile.MapperInstance.Map<AccountDTO>(entity);
        }

        public async Task<IEnumerable<AccountDTO>> AddRange(IEnumerable<AccountDTO> models)
        {
            var entities = MappingProfile.MapperInstance.Map<IEnumerable<AccountDTO>, IEnumerable<Account>>(models);
            await this.mainRepository.AddRange(entities);
            return models;
        }

        public async void Clear() => await this.mainRepository.Clear();

        public async Task<IEnumerable<AccountDTO>> Get()
        {
            var accounts = await this.mainRepository.Get();
            return MappingProfile.MapperInstance.Map<IEnumerable<Account>, IEnumerable<AccountDTO>>(accounts);
        }

        public async Task<IEnumerable<AccountHierarchy>> GetAccountHierarchy()
        {
            var account = await this.mainRepository.Get();
            return MappingProfile.MapperInstance.Map<IEnumerable<Account>, IEnumerable<AccountHierarchy>>(account);
        }

        /// <summary>
        /// In ths case the void is the key.
        /// </summary>
        /// <param name="keyValues">Primary keys.</param>
        /// <returns>Account or null.</returns>
        public async Task<AccountDTO> GetByKey(params object[] keyValues)
        {
            if (keyValues == null || keyValues.Length == 0)
            {
                throw new EasyException(ErrorCodes.Container.Am.KeyNotProvided);
            }

            var all = keyValues
                .Where(x => x != null)
                .Select(x => x.ToString())
                .ToList();

            var account = await this.mainRepository.Query()
                  .Where(x => all.Contains(x.Id))
                  .Include(x => x.RegionType)
                  .Include(x => x.Epos)
                  .Include(x => x.Properties)
                  .FirstOrDefaultAsync();

            return account == null
                ? throw new EasyException(ErrorCodes.Container.Am.AccountNotFound)
                : MappingProfile.MapperInstance.Map<AccountDTO>(account);
        }

        public async Task<List<AccountAddressDTO>> GetParents(string @void)
        {
            List<AccountAddressDTO> res = new List<AccountAddressDTO>();

            var a = await this.GetByKey(@void);

            if (a.Level > (int)Easy.Domain.Common.Enums.EAccountLevel.L1)
            {
                var par = await this.GetByKey(a.ParentId);

                res.Add(MappingProfile.MapperInstance.Map<AccountDTO, AccountAddressDTO>(par));

                if (par.AccountLevel == Easy.Domain.Common.Enums.EAccountLevel.L2)
                {
                    par = await this.GetByKey(par.ParentId);

                    res.Add(MappingProfile.MapperInstance.Map<AccountDTO, AccountAddressDTO>(par));
                }
            }

            return res;
        }

        public async Task Remove(AccountDTO model)
        {
            var account = MappingProfile.MapperInstance.Map<Account>(model);
            await this.mainRepository.Remove(account);
        }

        public async Task<AccountStatusDTO> PatchStatus(string @void, string status)
        {
            var a = await this.mainRepository.Query()
                .Where(x => x.Id == @void).FirstOrDefaultAsync();

            a.StatusCode = status;
            a.Changed = DateTime.Now;

            await this.mainRepository.Update(a);

            return MappingProfile.MapperInstance.Map<Account, AccountStatusDTO>(a);
        }

        public async Task RemoveByKey(params object[] keyValues)
        {
            if (keyValues == null || keyValues.Length == 0)
            {
                throw new EasyException(ErrorCodes.Container.Am.KeyNotProvided);
            }

            var existing = await this.mainRepository.GetByKey(keyValues);

            if (existing == null)
            {
                throw new ArgumentNullException("Brand does not exist!");
            }

            await this.mainRepository.Remove(existing);
        }

        public async Task Update(AccountDTO model)
        {
            if (!await this.Exists(model.Void))
            {
                throw new ArgumentNullException("Brand does not exist!");
            }

            var account = MappingProfile.MapperInstance.Map<Account>(model);
            await this.mainRepository.Update(account);
        }

        public async Task<AccountRmsResponse> CheckRms(string id)
        {
            AccountRmsResponse res = new AccountRmsResponse();

            var a = await this.GetByKey(id);

            if (a != null && !string.IsNullOrEmpty(a.RmsId))
            {
                res.Voids = await this.mainRepository.Query()
                    .Where(x => x.RmsId == a.RmsId)
                    .Select(x => x.Id)
                    .ToListAsync();
            }

            return res;
        }

        public async Task<bool> Exists(string key) => await this.mainRepository.Query().AsNoTracking().AnyAsync(x => x.Id == key);

        public async Task<DealerDTO> GetDealer(string id)
        {
            var a = await this.GetByKey(id);

            var res = MappingProfile.MapperInstance.Map<DealerDTO>(a);

            res.Booking = MappingProfile.MapperInstance.Map<DealerBooking>(await this.GetProperties(id));

            res.Address = a.Address;

            res.Account = a;

            return res;
        }

        public async Task<int> GetAccountLevel(string targetVoid) =>
            (await this.GetByKey(targetVoid)).Level;

        public IQueryable<Account> FilterByLevel(int level) =>
            this.mainRepository.Query().Where(a => a.Level >= level);

        public async Task<AccountFilterResponse> Filter(IPrincipal principal, AccountFilterCriteria model) => await this.mainRepository
            .Filter(principal, model)
            .ContinueWith(x => this.PrepareFilterData(x.Result).Result);

        public async Task<AccountQueryResponse> Query(IPrincipal principal, AccountQueryCriteria model) => await this.mainRepository
            .Query(principal, model)
            .ContinueWith(x => this.PrepareQueryMtanAuthData(x.Result).Result);

        public async Task<AccountQueryResponse> QueryWhiteListUsers(IPrincipal principal, AccountQueryCriteria model) => await this.mainRepository
            .Query(principal, model);

        public async Task<AccountPropertiesDTO> GetProperties(string id) =>
            MappingProfile.MapperInstance.Map<AccountPropertiesDTO>(await this.mainRepository.GetProperties(id));

        public async Task<AccountPropertiesDTO> PatchProperties(string id, AccountPropertiesDTO properties)
        {
            var p = await this.propertiesRepository.GetByKey(id);
            MappingProfile.MapperInstance.Map<AccountPropertiesDTO, AccountProperties>(properties, p);
            await this.propertiesRepository.Update(p);
            return properties;
        }

        public async Task<AccountEposDTO> PatchEpos(AccountEposDTO epos)
        {
            var p = await this.eposRepository.GetByKey(epos.Id);
            MappingProfile.MapperInstance.Map<AccountEposDTO, AccountEposConfig>(epos, p);
            await this.eposRepository.Update(p);
            return epos;
        }

        public async Task<AccountEposDTO> PutEpos(AccountEposDTO epos)
            => MappingProfile.MapperInstance.Map<AccountEposDTO>(await this.eposRepository.Add(MappingProfile.MapperInstance.Map<AccountEposConfig>(epos)));

        private async Task<Account> GetByVoid(string @void)
        {
            var a = await this.mainRepository.GetByVoid(@void);

            if (a == null)
            {
                throw new EasyException(ErrorCodes.Container.Am.AccountNotFound);
            }

            return a;
        }

        public async Task<AccountDTO> ApplyProperties(PropertyMapperModel model)
        {
            var a = await this.GetByVoid(model.Id.ToString());

            a.ApplyPropertyModel(model);

            await this.mainRepository.Update(a);

            return MappingProfile.MapperInstance.Map<AccountDTO>(a);
        }

        public async Task<AccountPropertiesDTO> ApplyPropertiesProperties(PropertyMapperModel model)
        {
            var a = await this.mainRepository.GetProperties(model.Id.ToString());

            if (a == null)
            {
                throw new EasyException(ErrorCodes.Container.Am.AccountDetailsNotFound);
            }

            a.ApplyPropertyModel(model);

            await this.propertiesRepository.Update(a);

            return MappingProfile.MapperInstance.Map<AccountPropertiesDTO>(a);
        }

        public async Task<AccountPropertiesDTO> PutProperties(string id, AccountPropertiesDTO properties)
            => MappingProfile.MapperInstance.Map<AccountPropertiesDTO>(await this.propertiesRepository.Add(MappingProfile.MapperInstance.Map<AccountProperties>(properties)));

        public List<AccountBookingPackageType> GetAccountBookingPackageTypes() => this.dbContext.AccountBookingPackageType.ToList();

        public List<AccountFilterType> GetAccountFilterTypes() => this.dbContext.AccountFilterType.Include(x => x.UserAccountFilter).ToList();

        public List<AccountRegionType> GetAccountRegionTypes() => this.dbContext.AccountRegionType.ToList();

        public async Task<VAccountBooking> GetAccountBookInfo(string voId)
        {
            var result = await this.dbContext.VAccountBooking.Where(x => x.Id == voId).FirstOrDefaultAsync();
            return result;
        }

        /// <summary>
        /// will append the important data filed to the result of the fast procedure
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task<AccountFilterResponse> PrepareFilterData(AccountFilterResponse model)
        {
            var ids = model.TempSet.Select(x => x.Id).ToList();

            model.Accounts = await this.mainRepository.Query()
                .AsNoTracking()
                .Include(u => u.StatusType)
                .Include(u => u.RegionType)
                .Where(x => ids.Contains(x.Id))
                .Select(x => MappingProfile.MapperInstance.Map<Account, AccountFilterResult>(x))
                .ToListAsync();

            model.Accounts.ToList()
                .ForEach(x =>
                {
                    var a = model.TempSet.Where(xx => xx.Id == x.Id).FirstOrDefault();

                    if (a != null)
                    {
                        x.VoidL1 = a.VoidL1;
                        x.VoidL2 = a.VoidL2;
                    }
                });

            return model;
        }

        /// <summary>
        /// will append the important data filed to the result of the fast procedure
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task<AccountQueryResponse> PrepareQueryMtanAuthData(AccountQueryResponse model)
        {
            var ids = model.TempSet.Select(x => x.Id).ToList();

            var d = await this.mainRepository.Query()
                .AsNoTracking()
                .Include(u => u.StatusType)
                .Include(u => u.RegionType)
                .Include(u => u.Properties)
                .Where(x => ids.Contains(x.Id))
                .ToListAsync();

            model.Data = d.Select(x => MappingProfile.MapperInstance
                .Map<Account, AccountFilterResult>(x));

            var temp = model.Data.ToList();

            temp
                .ForEach(x =>
                {
                    var a = model.TempSet.FirstOrDefault(xx => xx.Id == ((AccountFilterResult)x).Id);

                    if (a == null)
                    {
                        return;
                    }

                    ((AccountFilterResult)x).VoidL1 = a.VoidL1;
                    ((AccountFilterResult)x).VoidL2 = a.VoidL2;
                });

            model.Data = temp;

            return model;
        }

        public async Task<IEnumerable<AccountDTO>> GetChildren(string id) => MappingProfile.MapperInstance.Map<List<AccountDTO>>(await this.mainRepository.Query()
                .Where(x => x.ParentId == id)
                .ToListAsync());

        public async Task<IEnumerable<AccountFitStructure>> GetStructure(string id) => await this.mainRepository.GetStructure(id);

        public async Task<IEnumerable<AccountDTO>> GetByControllerId(string controllerId)
        {
            var accounts = await this.mainRepository
                .Query()
                .Where(a => a.ControllerId == controllerId)
                .ToListAsync();

            return MappingProfile.MapperInstance.Map<IEnumerable<Account>, IEnumerable<AccountDTO>>(accounts);
        }

        public async Task<bool> Exists(string accountId, string controllerId)
        {
            return await this.mainRepository
                .Query()
                .AnyAsync(a => a.Id == accountId && a.ControllerId == controllerId);
        }

        public async Task<LinqFilterResponse> LinqFilter(IPrincipal principal, AccountFilterCriteria model)
        {
            return await this.mainRepository.LinqFilter(principal, model);
        }

        public async Task<IEnumerable<Dealer>> GetAllDealers()
        {
            IEnumerable<Account> accounts = await this.mainRepository.Get();
            IEnumerable<Dealer> dealers = MappingProfile.MapperInstance.Map<IEnumerable<Account>, IEnumerable<Dealer>>(accounts);
            return dealers;
        }

        public async Task<Dealer> GetSingleDealer(string id) =>
            MappingProfile.MapperInstance.Map<Account, Dealer>(await this.mainRepository.GetByVoid(id));
    }
}

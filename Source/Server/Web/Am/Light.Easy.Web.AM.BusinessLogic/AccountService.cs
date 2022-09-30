using Light.Easy.Web.Am.Abstractions;
using Light.Easy.Web.Am.DataAccess;
using Light.Easy.Web.Am.Domain;
using Light.Easy.Web.Am.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Light.Easy.Domain.Common.Extensions;

namespace Light.Easy.Web.Am.BusinessLogic
{
    public class AccountService : IAccountService
    {
        private readonly IAccountRepository mainRepository;
        private readonly AmDbContext dbContext;

        public AccountService(IAccountRepository mainRepository,
            AmDbContext dbContext)
        {
            this.dbContext = dbContext;
            this.mainRepository = mainRepository;
        }

        public async Task<Account> Add(Account entity) => await this.mainRepository.Add(entity);

        public Task<IEnumerable<Account>> AddRange(IEnumerable<Account> entities) => throw new NotSupportedException();

        public void Clear() => throw new NotSupportedException();

        public async Task<IEnumerable<Account>> Get() => await this.mainRepository.Get();

        /// <summary>
        /// in ths case the void is the key
        /// </summary>
        /// <param name="keyValues"></param>
        /// <returns></returns>
        public async Task<Account> GetByKey(params object[] keyValues)
        {
            var all = keyValues
                .Where(x => x != null)
                .Select(x => x.ToString())
                .ToList();

            var b = await this.mainRepository.Query()
                  .Where(x => all.Contains(x.Void))
                  .FirstOrDefaultAsync();


            return b;
        }

        public async Task<Account> All()
        {
            var b = await this.mainRepository.Query()
                .FirstOrDefaultAsync();

            return b;
        }

        public async Task Remove(Account entity) => await this.mainRepository.Remove(entity);

        public async Task RemoveByKey(params object[] keyValues)
        {
            var existing = await this.mainRepository.GetByKey(keyValues);

            if (existing == null)
            {
                throw new ArgumentNullException("Brand does not exist!");
            }

            await this.mainRepository.Remove(existing);
        }

        public async Task Update(Account entity)
        {
            var existing = await this.mainRepository.Query().AsNoTracking().FirstOrDefaultAsync(x => x.Id == entity.Id);

            if (existing == null)
            {
                throw new ArgumentNullException("Brand does not exist!");
            }

            await this.mainRepository.Update(entity);
        }

        public async Task<AccountRmsResponse> CheckRms(string id)
        {
            AccountRmsResponse res = new AccountRmsResponse();

            var a = await this.GetByKey(id);

            if (a != null)
            {
                res.Voids = await this.mainRepository.Query()
                    .Where(x => x.RmsId == a.RmsId)
                    .Select(x => x.Void)
                    .ToListAsync();
            }

            return res;
        }
    }
}

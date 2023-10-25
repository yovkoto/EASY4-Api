namespace Light.Easy.Web.IO.BusinessLogic
{
    using System;
    using System.Linq;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Web.IO.Abstractions;
    using Light.Easy.Web.IO.DataAccess;
    using Light.Easy.Web.IO.Domain.Models;
    using Microsoft.EntityFrameworkCore;

    public class ExchangeService : IExchangeService
    {
        private readonly IoDbContext context;

        public ExchangeService(IoDbContext context)
        {
            this.context = context;
        }

        public async Task ImportEmailBlackList(string content, string fileName)
        {
            try
            {
                var all = CsvHelper.ParseScv(content);

                bool isFirstRow = true;

                var existingRecords = await this.context.EmailBlackList.Where(x => x.IsActive == true).ToListAsync();

                if (existingRecords != null)
                {
                    foreach (var record in existingRecords)
                    {
                        record.IsActive = false;
                    }
                }

                foreach (var row in all)
                {
                    if (isFirstRow)
                    {
                        isFirstRow = false;
                        continue; // Skip the first row (header row)
                    }

                    if (row.Count < 2)
                    {
                        continue;
                    }

                    var email = row[0];
                    var reason = row[1];

                    if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(reason))
                    {
                        continue;
                    }

                    var entity = new EmailBlackList
                    {
                        Email = email,
                        Reason = reason,
                        IsActive = true,
                        FileName = fileName,
                    };

                    this.context.EmailBlackList.Add(entity);
                }

                await this.context.SaveChangesAsync();
            }
            catch (EasyException e)
            {
                throw new EasyException(e.Message);
            }
        }

        public async Task<string> EmailValidator(string email)
        {
            var isEmailBlackListed = await this.context.EmailBlackList.FirstOrDefaultAsync(x => x.Email == email && x.IsActive == true);
            if (isEmailBlackListed != null)
            {
                return isEmailBlackListed.Reason;
            }

            return null;
        }
    }
}

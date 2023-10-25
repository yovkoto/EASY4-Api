namespace Light.Easy.Web.IO.BusinessLogic
{
    using System;
    using System.Linq;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Web.IO.Abstractions;
    using Light.Easy.Web.IO.DataAccess;
    using Light.Easy.Web.IO.Domain.Models;

    public class ExchangeService : IExchangeService
    {
        private readonly IoDbContext context;

        public ExchangeService(IoDbContext context)
        {
            this.context = context;
        }

        public async Task<object> ImportEmailBlackList(string content, string fileName)
        {
            try
            {
                var all = CsvHelper.ParseScv(content);

                bool isFirstRow = true;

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

                    // Check if a record with the same email exists in the database
                    var existingRecord = this.context.EmailBlackList.FirstOrDefault(e => e.Email == email);

                    if (existingRecord != null)
                    {
                        existingRecord.Reason = reason;
                        existingRecord.IsActive = false; // Set to false for existing records
                    }
                    else
                    {
                        // Create a new record
                        var entity = new EmailBlackList
                        {
                            Email = email,
                            Reason = reason,
                            IsActive = true,
                            FileName = fileName,
                        };

                        this.context.EmailBlackList.Add(entity);
                    }
                }

                await this.context.SaveChangesAsync();
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }

            return "ok";
        }

    }
}

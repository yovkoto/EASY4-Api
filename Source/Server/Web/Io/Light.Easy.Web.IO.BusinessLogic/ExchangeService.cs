namespace Light.Easy.Web.IO.BusinessLogic
{
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.IO;
    using System.Linq;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Web.IO.Abstractions;
    using Light.Easy.Web.IO.DataAccess;
    using Light.Easy.Web.IO.Domain.Models;
    using Microsoft.Data.SqlClient;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Storage;
    using Microsoft.Extensions.Configuration;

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

                using (IDbContextTransaction transaction = await this.context.Database.BeginTransactionAsync())
                {
                    await this.context.Database.ExecuteSqlRawAsync("UPDATE io.EmailBlackList SET IsActive = 0");

                    var emailBlackList = new List<EmailBlackList>();

                    foreach (var row in all)
                    {
                        if (isFirstRow)
                        {
                            isFirstRow = false;
                            continue; // Skip the first row (header row)
                        }

                        var parts = row[0].Split(';');

                        if (parts.Length == 2)
                        {
                            var email = parts[0].Trim();
                            var reason = parts[1].Trim();

                            if (!string.IsNullOrWhiteSpace(email) && !string.IsNullOrWhiteSpace(reason))
                            {
                                var entity = new EmailBlackList
                                {
                                    Email = email,
                                    Reason = reason,
                                    IsActive = true,
                                    FileName = fileName,
                                };
                                emailBlackList.Add(entity);
                            }
                        }
                    }

                    try
                    {
                        using (var bulkCopy = new SqlBulkCopy(
                            (SqlConnection)this.context.Database.GetDbConnection(),
                            SqlBulkCopyOptions.Default,
                            (SqlTransaction)transaction.GetDbTransaction()))
                        {
                            bulkCopy.BatchSize = 5000;
                            bulkCopy.DestinationTableName = "io.EmailBlackList";

                            bulkCopy.ColumnMappings.Add("Email", "Email");
                            bulkCopy.ColumnMappings.Add("Reason", "Reason");
                            bulkCopy.ColumnMappings.Add("IsActive", "IsActive");
                            bulkCopy.ColumnMappings.Add("FileName", "FileName");
                            bulkCopy.ColumnMappings.Add("Created", "Created");

                            DataTable dt = new DataTable();

                            dt.Columns.Add("Email", typeof(string));
                            dt.Columns.Add("Reason", typeof(string));
                            dt.Columns.Add("IsActive", typeof(bool));
                            dt.Columns.Add("FileName", typeof(string));
                            dt.Columns.Add("Created", typeof(string));

                            foreach (var entity in emailBlackList)
                            {
                                dt.Rows.Add(entity.Email, entity.Reason, entity.IsActive, entity.FileName, entity.Created.ToString());
                            }

                            await bulkCopy.WriteToServerAsync(dt);
                        }

                        await transaction.CommitAsync();
                    }
                    catch (Exception ex)
                    {
                        await transaction.RollbackAsync();
                        throw new EasyException($"Error during data import: {ex.Message}");
                    }

                    await this.context.Database.ExecuteSqlRawAsync("TRUNCATE TABLE io.EmailBlackList");
                }
            }
            catch (EasyException e)
            {
                throw new EasyException(e.Message);
            }
        }

        public async Task<string> EmailValidator(string email)
        {
            var isEmailBlackListed = await this.context.EmailBlackList
                .FirstOrDefaultAsync(x => x.Email == email && x.IsActive == true);
            if (isEmailBlackListed != null)
            {
                return isEmailBlackListed.Reason;
            }

            return null;
        }
    }
}

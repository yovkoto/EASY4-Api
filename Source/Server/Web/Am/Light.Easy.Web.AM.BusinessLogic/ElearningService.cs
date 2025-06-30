namespace Light.Easy.Web.AM.BusinessLogic
{
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Web.Am.DataAccess;
    using Light.Easy.Web.Am.Domain;
    using Light.Easy.Web.AM.Abstractions;
    using Light.Easy.Web.AM.Domain;
    using Microsoft.Data.SqlClient;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Storage;
    using Microsoft.Extensions.Logging;
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Threading.Tasks;
    using static Light.Easy.Domain.Common.Constants;

    public class ElearningService : IElearningService
    {
        private readonly IELearningRepository mainRepository;
        private readonly ILogger<ElearningService> logger;
        private readonly IUserService userService;
        private readonly AmDbContext context;


        public ElearningService(
            IELearningRepository userRepository,
            ILogger<ElearningService> logger,
            IUserService userService,
            AmDbContext context)
        {
            this.mainRepository = userRepository;
            this.logger = logger;
            this.userService = userService;
            this.context = context;
        }

        public async Task<ELearning> Add(ELearning entity)
        {
            throw new System.NotImplementedException();
        }

        public Task<IEnumerable<ELearning>> AddRange(IEnumerable<ELearning> entities)
        {
            throw new System.NotImplementedException();
        }

        public void Clear()
        {
            throw new System.NotImplementedException();
        }

        public Task<IEnumerable<ELearning>> Get()
        {
            throw new System.NotImplementedException();
        }

        public Task<ELearning> GetByKey(params object[] keyValues)
        {
            throw new System.NotImplementedException();
        }

        public async Task<ELearning> HandleActivationCode(User user, string username, string activationCode)
        {
            var eLearningData = await this.GetByActivationCode(activationCode);

            if (eLearningData == null)
            {
                await this.userService.SetPenalties(user);

                throw EasyException.WithSupport(ErrorCodes.Container.Am.ElearningNotFound, user.GetPenalty());
            }

            // If Used == 1, throw an exception
            if (eLearningData.Used == 1)
            {
                throw new EasyException(ErrorCodes.Container.Am.ActivationCodeHasConflicted, "ActivationCode has been used");
            }

            // If Used == 0, update the record
            eLearningData.Used = 1;
            eLearningData.Username = username;
            eLearningData.Timestamp = DateTime.UtcNow;

            await this.mainRepository.Update(eLearningData);

            return eLearningData;
        }

        public async Task<ELearning> GetByActivationCode(string activationCode)
        {
            var eLearningData = await this.mainRepository.Query()
            .FirstOrDefaultAsync(x => x.ActivationCode == activationCode);

            return eLearningData;
        }

        public Task Remove(ELearning entity)
        {
            throw new System.NotImplementedException();
        }

        public Task RemoveByKey(params object[] keyValues)
        {
            throw new System.NotImplementedException();
        }

        public Task Update(ELearning entity)
        {
            throw new System.NotImplementedException();
        }

        public async Task ImportElearning(string content, string fileName)
        {
            try
            {
                // Check if the file has already been imported
                var existingImport = await this.context.ElearningImportHistory
                    .FirstOrDefaultAsync(h => h.FileName == fileName && h.Status == ElearningImportHistoryStatus.COMPLETED);

                if (existingImport != null)
                {
                    throw new EasyException("This file has already been imported successfully.");
                }

                long fileSize = System.Text.Encoding.UTF8.GetByteCount(content);

                // Log new import attempt with "Pending" status
                var importHistory = new ElearningImportHistory
                {
                    FileName = fileName,
                    FileSize = fileSize,
                    RecordCount = 0,
                    Status = ElearningImportHistoryStatus.PENDING,
                    Created = DateTime.Now,
                    Container = "Am",
                    Data = content
                };

                this.context.ElearningImportHistory.Add(importHistory);
                await this.context.SaveChangesAsync();

                // Split the content into rows (one per line)
                var lines = content.Split('\n');
                bool isFirstRow = true;
                var elearningRecords = new List<ELearning>();

                foreach (var line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line))
                        continue; // Skip empty lines

                    var columns = line.Split(';');

                    if (isFirstRow)
                    {
                        isFirstRow = false; // Skip the first row (header row)
                        continue;
                    }

                    if (columns.Length > 0)
                    {
                        var activationCode = columns[0].Trim().Trim('"');

                        if (!string.IsNullOrWhiteSpace(activationCode))
                        {
                            elearningRecords.Add(new ELearning
                            {
                                ActivationCode = activationCode,
                                Used = 0,
                                Username = string.Empty,
                                Timestamp = DateTime.Now,
                                Created = DateTime.Now
                            });
                        }
                    }
                }

                // If no valid records, update status and stop
                if (elearningRecords.Count == 0)
                {
                    importHistory.Status = ElearningImportHistoryStatus.FAILED;
                    importHistory.Data = "No valid records found.";
                    await this.context.SaveChangesAsync();
                    throw new EasyException("No valid records to import.");
                }

                using (IDbContextTransaction transaction = await this.context.Database.BeginTransactionAsync())
                {
                    try
                    {
                        using (var bulkCopy = new SqlBulkCopy(
                            (SqlConnection)this.context.Database.GetDbConnection(),
                            SqlBulkCopyOptions.Default,
                            (SqlTransaction)transaction.GetDbTransaction()))
                        {
                            bulkCopy.BatchSize = 5000;
                            bulkCopy.DestinationTableName = "am.Elearning";

                            bulkCopy.ColumnMappings.Add("ActivationCode", "ActivationCode");
                            bulkCopy.ColumnMappings.Add("Used", "Used");
                            bulkCopy.ColumnMappings.Add("Username", "Username");
                            bulkCopy.ColumnMappings.Add("Timestamp", "Timestamp");
                            bulkCopy.ColumnMappings.Add("Created", "Created");

                            DataTable dt = new DataTable();
                            dt.Columns.Add("ActivationCode", typeof(string));
                            dt.Columns.Add("Used", typeof(int));
                            dt.Columns.Add("Username", typeof(string));
                            dt.Columns.Add("Timestamp", typeof(DateTime));
                            dt.Columns.Add("Created", typeof(DateTime));

                            foreach (var entity in elearningRecords)
                            {
                                dt.Rows.Add(entity.ActivationCode, entity.Used, entity.Username, entity.Timestamp, entity.Created);
                            }

                            await bulkCopy.WriteToServerAsync(dt);
                        }

                        await transaction.CommitAsync();

                        // Update import history with success status
                        importHistory.Status = ElearningImportHistoryStatus.COMPLETED;
                        importHistory.RecordCount = elearningRecords.Count;
                        await this.context.SaveChangesAsync();
                    }
                    catch (Exception ex)
                    {
                        await transaction.RollbackAsync();

                        // Update import history with failure status
                        importHistory.Status = ElearningImportHistoryStatus.FAILED;
                        importHistory.Data = $"Error: {ex.Message}";
                        await this.context.SaveChangesAsync();

                        throw new EasyException($"Error during data import: {ex.Message}");
                    }
                }
            }
            catch (EasyException e)
            {
                throw new EasyException(e.Message);
            }
        }
    }
}

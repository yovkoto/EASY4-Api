namespace Light.Easy.Tools.App.Tasks
{
    using Dapper;
    using Light.Easy.Osf.BusinessLogic;
    using Light.Easy.Tools.App.Base;
    using Microsoft.Data.SqlClient;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;
    using Serilog;
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.IO;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    public class SyncContractSumsTask : EasyTask
    {
        public override string Describe() => @"
Ussage: SyncContractSumsTask [dbConStr] [exportedJsonsPath] [target] [dryRun]

  *** Syncs contracts sums cache => db ; db => cache.
   ** As we cannot connect to redis we use redis-cli with port-forward to export data as .json files in current directory.
  Args:
    dbConStr => database connection string.
    exportedJsonsPath => the exported jsons as files from redis Ex: kubectl exec redis-2 -- redis-cli get osf:dealer:cs#:3437065 > osf_dealer_cs#_3437065.json
    target => 0 for save to Db; 1 for save to cache.
    dryRun => true - skips the transfer only list changes.
";

        public override async Task Execute(string[] args)
        {
            string dbConStr = args[1];
            string jsonsPath = args[2];

            TargetType target = (TargetType)int.Parse(args[3]);
            bool dryRun = bool.Parse(args[4]);

            // osf:dealer:cs#:3437065

            using (var con = new SqlConnection(dbConStr))
            {
                await con.OpenAsync();

                var dict = con.Query<Osf.Domain.Entities.ContractSummary>("select * from osf.ContractSummary").ToDictionary(k => k.ContractSummaryId, v => v);
                var dictCache = new Dictionary<string, ContractSummaryCache>();

                var toUpdate = new List<ContractSummaryCache>(dictCache.Count);
                var toInsert = new List<ContractSummaryCache>(dictCache.Count);

                foreach (var file in new DirectoryInfo(jsonsPath).GetFiles("*.json"))
                {
                    string[] nameSplitted = file.Name.Split(new char[] { '_' }, StringSplitOptions.RemoveEmptyEntries);
                    string key = nameSplitted[^1];
                    key = key.Replace(".json", "");
                    bool exists = dict.ContainsKey(key);
                    var csCache = JsonConvert.DeserializeObject<ContractSummaryCache>(File.ReadAllText(file.FullName, Encoding.UTF8));
                    dictCache.Add(key, csCache);

                    if (exists)
                    {
                        toUpdate.Add(csCache);
                    }
                    else
                    {
                        toInsert.Add(csCache);
                    }
                }

                Log.Information($"ToUpdate: {toUpdate.Count}");
                Log.Information($"ToInsert: {toInsert.Count}");

                if (!dryRun && toInsert.Count > 0)
                {
                    var asParams = toInsert.Select(x => new
                    {
                        x.ProcessId,
                        x.ArchivedContractSummaryId,
                        x.ContractSummaryId,
                        x.FileName,
                        x.VoId,
                        Callback = x.ResponseFromLigCallback,
                        Request = JsonConvert.SerializeObject(x.RequestToLig),
                        Response = x.ResponseFromLig
                    }).Where(x => x.ContractSummaryId != null).ToArray();

                    var insertCnt = con.Execute(@"insert osf.ContractSummary(ProcessId, ArchivedContractSummaryId, ContractSummaryId, Created, FileName, Void, Callback, Request, Response)
                                                  values (@ProcessId, @ArchivedContractSummaryId, @ContractSummaryId, getdate(), @FileName, @Void, @Callback, @Request, @Response)", asParams);

                    Log.Information($"Inserted: {insertCnt}");
                }

                if (!dryRun && toUpdate.Count > 0)
                {
                    var realToUpdate = new List<ContractSummaryCache>(toUpdate.Count);
                    foreach (var item in toUpdate)
                    {
                        var fromDb = dict[item.ContractSummaryId];
                        var fromCache = dictCache[item.ContractSummaryId];

                        if (fromDb.Response != fromCache.ResponseFromLig ||
                            fromDb.Callback != fromCache.ResponseFromLigCallback ||
                            fromDb.VoId != fromCache.VoId ||
                            fromDb.FileName != fromCache.FileName ||
                            fromDb.ArchivedContractSummaryId != fromCache.ArchivedContractSummaryId ||
                            fromDb.Request != JsonConvert.SerializeObject(fromCache.RequestToLig))
                        {
                            realToUpdate.Add(fromCache);
                        }
                    }

                    Log.Information($"RealToUpdate (if they are changed): {realToUpdate.Count}");

                    using IDbTransaction transactionScope = con.BeginTransaction(IsolationLevel.RepeatableRead);
                    try
                    {
                        var asParams = realToUpdate.Select(x => new
                        {
                            x.ProcessId,
                            x.ArchivedContractSummaryId,
                            x.ContractSummaryId,
                            x.FileName,
                            x.VoId,
                            Callback = x.ResponseFromLigCallback,
                            Request = JsonConvert.SerializeObject(x.RequestToLig),
                            Response = x.ResponseFromLig
                        }).Where(x => x.ContractSummaryId != null).ToArray();

                        var updatedCnt = con.Execute(@"update osf.ContractSummary set
                                    ProcessId = @ProcessId, 
                                    ArchivedContractSummaryId = @ArchivedContractSummaryId, 
                                    ContractSummaryId = @ContractSummaryId,
                                    FileName = @FileName, 
                                    Void = @Void, 
                                    Callback = @Callback,
                                    Request = @Request, 
                                    Response = @Response
                                    where ContractSummaryId = @ContractSummaryId", asParams, transactionScope);

                        Log.Information($"Updated: {updatedCnt}");
                        transactionScope.Commit();
                    }
                    catch
                    {
                        transactionScope.Rollback();
                        throw;
                    }
                }
            }
        }
    }

    enum TargetType
    {
        Db = 0,
        Cache = 1
    }
}

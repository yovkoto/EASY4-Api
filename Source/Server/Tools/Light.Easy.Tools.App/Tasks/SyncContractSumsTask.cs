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
    using System.IO;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    public class SyncContractSumsTask : EasyTask
    {
        public override string Describe() => @"
Ussage: SyncContractSumsTask [dbConStr] [exportedJsonsPath] [target] [skipTransfer]

  *** Syncs contracts sums cache => db ; db => cache.
   ** As we cannot connect to redis we use redis-cli with port-forward to export data as .json files in current directory.
  Args:
    dbConStr => database connection string.
    exportedJsonsPath => the exported jsons as files from redis Ex: kubectl exec redis-2 -- redis-cli get osf:dealer:cs#:3437065 > osf_dealer_cs#_3437065.json
    target => 0 for save to Db; 1 for save to cache.
    skipTransfer => true - skips the transfer only list changes.
";

        public override async Task Execute(string[] args)
        {
            string dbConStr = args[1];
            string jsonsPath = args[2];

            TargetType target = (TargetType)int.Parse(args[3]);
            bool skipTransfer = bool.Parse(args[4]);


            // osf:dealer:cs#:3437065

            using (var con = new SqlConnection(dbConStr))
            {
                await con.OpenAsync();

                var dict = con.Query<Osf.Domain.Entities.ContractSummary>("select * from osf.ContractSummary").ToDictionary(k => k.ContractSummaryId, v => v);
                var toUpdate = new List<ContractSummaryCache>();
                var toInsert = new List<ContractSummaryCache>();

                foreach (var file in new DirectoryInfo(jsonsPath).GetFiles("*.json"))
                {
                    string[] nameSplitted = file.Name.Split(new char[] { '_' }, StringSplitOptions.RemoveEmptyEntries);
                    string key = nameSplitted[^1];
                    key = key.Replace(".json", "");
                    bool exists = dict.ContainsKey(key);
                    var csCache = JsonConvert.DeserializeObject<ContractSummaryCache>(File.ReadAllText(file.FullName, Encoding.UTF8));

                    if (exists)
                    {
                        Log.Information($"{key} exists in db UPDATING.");
                        toUpdate.Add(csCache);
                    }
                    else
                    {
                        toInsert.Add(csCache);
                        Log.Information($"{key} DOES NOT exists in db INSERTING.");
                    }
                }

                if (!skipTransfer && toInsert.Count > 0)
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
                    }).ToArray();

                    var insertCnt = con.Execute(@"insert osf.ContractSummary(ProcessId, ArchivedContractSummaryId, ContractSummaryId, Created, FileName, Void, Callback, Request, Response)
                                                  values (@ProcessId, @ArchivedContractSummaryId, @ContractSummaryId, getdate(), @FileName, @Void, @Callback, @Request, @Response)", asParams);

                    Log.Information($"Inserted: {insertCnt}");
                }

                if (!skipTransfer && toUpdate.Count > 0)
                {
                    var asParams = toUpdate.Select(x => new
                    {
                        x.ProcessId,
                        x.ArchivedContractSummaryId,
                        x.ContractSummaryId,
                        x.FileName,
                        x.VoId,
                        Callback = x.ResponseFromLigCallback,
                        Request = JsonConvert.SerializeObject(x.RequestToLig),
                        Response = x.ResponseFromLig
                    }).ToArray();

                    var updatedCnt = con.Execute(@"update osf.ContractSummary set
                        ProcessId = @ProcessId, 
                        ArchivedContractSummaryId = @ArchivedContractSummaryId, 
                        ContractSummaryId = @ContractSummaryId,
                        FileName = @FileName, 
                        Void = @Void, 
                        Callback = @Callback,
                        Request = @Request, 
                        Response = @Response
                        where ContractSummaryId = @ContractSummaryId", asParams);

                    Log.Information($"Updated: {updatedCnt}");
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

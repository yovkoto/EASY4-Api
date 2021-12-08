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
Ussage: SyncContractSumsTask [dbConStr] [cacheConStr] [direction] [skipTransfer]

  *** Syncs contracts sums cache => db ; db => cache.
   ** As we cannot connect to redis we use redis-cli with port-forward to export data as .json files in current directory.
  Args:
    dbConStr => database connection string.
    cacheInstancesCount => redis cache instances count with name redis-{N}.
    direction => 0 for save to Db; 1 for save to cache.
    skipTransfer => true - skips the transfer only list changes.
";

        public override async Task Execute(string[] args)
        {
            string dbConStr = args[1];
            int cacheInstancesCount = int.Parse(args[2]);

            TargetType target = (TargetType)int.Parse(args[3]);
            bool skipTransfer = bool.Parse(args[4]);

            /*
            // osf:dealer:cs#:3437065
            HashSet<string> keys = new HashSet<string>();
            Process process;
            for (int i = 0; i < cacheInstancesCount; i++)
            {
                process = new Process();
                process.StartInfo.FileName = "kubectl.exe";
                process.StartInfo.RedirectStandardInput = true;
                process.StartInfo.RedirectStandardOutput = true;
                process.StartInfo.CreateNoWindow = true;
                process.StartInfo.UseShellExecute = false;
                process.StartInfo.Arguments = $"exec redis-{i} -- redis-cli -c KEYS osf:dealer:cs#:*";
                process.Start();
                process.StandardInput.Flush();
                process.StandardInput.Close();

                string line;
                process.WaitForExit();

                while ((line = process.StandardOutput.ReadLine()) != null)
                {
                    if (line.StartsWith("osf:dealer:cs#:"))
                    {
                        if (!keys.Contains(line))
                        {
                            keys.Add(line);
                            Log.Information(line);
                        }
                    }
                }

                // process.StandardInput.WriteLine($"kubectl exec -it redis-{i} -- redis-cli -c KEYS osf:dealer:cs#:*");

                // Log.Information(redisCli.StandardOutput.ReadToEnd());
                //var csCache = JsonConvert.DeserializeObject<ContractSummaryCache>(json);
            }

            string pathForJsonExport = AppDomain.CurrentDomain.BaseDirectory;

            foreach (var key in keys)
            {
                process = new Process();
                process.StartInfo.FileName = "kubectl.exe";
                process.StartInfo.RedirectStandardInput = true;
                process.StartInfo.RedirectStandardOutput = true;
                process.StartInfo.CreateNoWindow = false;
                process.StartInfo.UseShellExecute = false;
                process.StartInfo.Arguments = $"exec -it redis-0 -- redis-cli -c GET {key}";
                process.Start();
                process.StandardInput.Flush();
                process.StandardInput.Close();
                process.WaitForExit();

                StreamReader reader = process.StandardOutput;
                string output = reader.ReadToEnd();
                File.WriteAllText(Path.Combine(pathForJsonExport, key + ".json"), output);
            }
            */
            using (var con = new SqlConnection(dbConStr))
            {
                await con.OpenAsync();

                var dict = con.Query<Osf.Domain.Entities.ContractSummary>("select * from osf.ContractSummary").ToDictionary(k => k.ContractSummaryId, v => v);
                var toUpdate = new List<ContractSummaryCache>();
                var toInsert = new List<ContractSummaryCache>();

                foreach (var file in new DirectoryInfo(@"C:\Users\KRASTANP\Desktop\exported_csCache").GetFiles("osf_dealer_cs*.json"))
                {
                    string[] nameSplitted = file.Name.Split(new char[] { '_' }, StringSplitOptions.RemoveEmptyEntries);
                    string key = nameSplitted[^1];
                    key = key.Replace(".json", "");
                    bool exists = dict.ContainsKey(key);
                    var bytes = Encoding.UTF8.GetBytes(File.ReadAllText(file.FullName, Encoding.UTF8));
                    var serializer = new StackExchange.Redis.Extensions.Newtonsoft.NewtonsoftSerializer();

                    var oo = serializer.Deserialize<ContractSummaryCache>(bytes);

                    var tt = System.Text.Json.JsonSerializer.Deserialize<JObject>(File.ReadAllText(file.FullName, Encoding.UTF8));

                    string text = File.ReadAllText(file.FullName, Encoding.UTF8);
                    var obj = JsonConvert.DeserializeObject<JObject>(File.ReadAllText(file.FullName, Encoding.UTF8));

                    var csCache = JsonConvert.DeserializeObject<ContractSummaryCache>(File.ReadAllText(file.FullName, Encoding.ASCII));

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

                if (toInsert.Count > 0)
                {
                    var asParams = toInsert.Select(x => new
                    {
                        x.ProcessId,
                        x.ArchivedContractSummaryId,
                        x.ContractSummaryId,
                        DateTime.Now,
                        x.FileName,
                        x.VoId,
                        Callback = x.ResponseFromLigCallback,
                        Request = JsonConvert.SerializeObject(x.RequestToLig),
                        Response = x.ResponseFromLig
                    }).ToArray();

                    var insertCnt = con.Execute(@"insert osf.ContractSummary(ProcessId, ArchivedContractSummaryId, ContractSummaryId, Created, FileName, Void, Callback, Request, Response)
                                                  values (@ProcessId, @ArchivedContractSummaryId, @ContractSummaryId, @Now, @File, @Void, @Callback, @Request, @Response)", asParams);

                    Log.Information($"Inserted: {insertCnt}");
                }

                if (toUpdate.Count > 0)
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

                    var insertCnt = con.Execute(@"update osf.ContractSummary set
                        ProcessId = @ProcessId, 
                        ArchivedContractSummaryId = @ArchivedContractSummaryId, 
                        ContractSummaryId = @ContractSummaryId,
                        FileName = @FileName, 
                        Void = @Void, 
                        Callback = @Callback,
                        Request = @Request, 
                        Response = @Response
                        where ContractSummaryId = @ContractSummaryId", asParams);

                    Log.Information($"Inserted: {insertCnt}");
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

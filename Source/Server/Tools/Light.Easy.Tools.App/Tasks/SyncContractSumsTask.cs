//namespace Light.Easy.Tools.App.Tasks
//{
//    using Dapper;
//    using Light.Easy.Osf.BusinessLogic;
//    using Light.Easy.Tools.App.Base;
//    using Microsoft.Data.SqlClient;
//    using Newtonsoft.Json;
//    using Light.Easy.Osf.Domain.Extensions;
//    using Serilog;
//    using System;
//    using System.Collections.Generic;
//    using System.Data;
//    using System.IO;
//    using System.Linq;
//    using System.Text;
//    using System.Threading.Tasks;
//    using System.Xml;
//    using System.Xml.XPath;

//    public class SyncContractSumsTask : EasyTask
//    {
//        public override string Describe() => @"
//Ussage: SyncContractSumsTask [dbConStr] [exportedJsonsPath] [target] [dryRun]

//  *** Syncs contracts sums cache => db ; db => cache.
//   ** As we cannot connect to redis we use redis-cli with port-forward to export data as .json files in current directory.
//  Args:
//    dbConStr => database connection string.
//    exportedJsonsPath => the exported jsons as files from redis Ex: kubectl exec redis-2 -- redis-cli get osf:dealer:cs#:3437065 > osf_dealer_cs#_3437065.json
//    target => 0 for save to Db; 1 for save to cache.
//    dryRun => true - skips the transfer only list changes.
//";

//        public override async Task Execute(string[] args)
//        {
//            string dbConStr = args[1];
//            string jsonsPath = args[2];

//            TargetType target = (TargetType)int.Parse(args[3]);
//            bool dryRun = bool.Parse(args[4]);

//            // osf:dealer:cs#:3437065

//            using (var con = new SqlConnection(dbConStr))
//            {
//                await con.OpenAsync();

//                var dict = con.Query<Osf.Domain.Entities.ContractSummary>("select * from osf.ContractSummary with(nolock)").ToDictionary(k => k.ContractSummaryId, v => v);
//                var dictCache = new Dictionary<string, ContractSummaryCache>();

//                var toUpdate = new List<ContractSummaryCache>(dictCache.Count);
//                var toInsert = new List<ContractSummaryCache>(dictCache.Count);

//                foreach (var file in new DirectoryInfo(jsonsPath).GetFiles("*.json"))
//                {
//                    string[] nameSplitted = file.Name.Split(new char[] { '-' }, StringSplitOptions.RemoveEmptyEntries);
//                    string key = nameSplitted[^1];
//                    key = key.Replace(".json", "");
//                    bool exists = dict.ContainsKey(key);

//                    var csCache = JsonConvert.DeserializeObject<ContractSummaryCache>(File.ReadAllText(file.FullName, Encoding.UTF8));
//                    bool changedInCache = false;
//                    if (csCache.ContractSummaryId == null)
//                    {
//                        csCache.ContractSummaryId = key;
//                        changedInCache = true;
//                    }

//                    if (string.IsNullOrEmpty(csCache.FileName) && !string.IsNullOrEmpty(csCache.ResponseFromLigCallback))
//                    {
//                        XmlElement xmlElement = csCache.ResponseFromLigCallback.DeserializeFromXmlString<XmlElement>();
//                        XmlDocument doc = new XmlDocument();
//                        doc.LoadXml(xmlElement.OuterXml);

//                        var nav = xmlElement.CreateNavigator();
//                        var nsmgr = this.GetAllNamespaces(doc);

//                        string xPathPrefixOutput = "/*[local-name() = 'Body']/*[local-name() = 'sendDocumentOmCallbackRequest']/*[local-name() = 'BestaetigeVersandEvent']/*[local-name() = 'bestaetigeVersandOutput']";
//                        string contractSummaryId = nav.SelectSingleNode(xPathPrefixOutput + "/*[local-name() = 'auftragId']", nsmgr).Value;
//                        if (contractSummaryId != key)
//                        {
//                            Log.Error($"Diffrent contract summary id in callback found: {contractSummaryId} - {key} while try setting the filename from callback");
//                        }
//                        var errorCheck = nav.SelectSingleNode(xPathPrefixOutput + "/*[local-name() = 'errorText']", nsmgr);
//                        string errorText = "";

//                        if (errorCheck != null)
//                        {
//                            errorText = errorCheck.Value;
//                        }

//                        if (!string.IsNullOrEmpty(errorText))
//                        {
//                            Log.Warning($"Callback error recieved from LIG: {errorText}");
//                        }

//                        string xPathPrefixDocument = xPathPrefixOutput + "/*[local-name() = 'ausgabeDokumente']/*[local-name() = 'dokument']";
//                        string base64Pdf = nav.SelectSingleNode(xPathPrefixDocument + "/*[local-name() = 'inhaltBase64']", nsmgr).Value;
//                        string docName = contractSummaryId + "_" + nav.SelectSingleNode(xPathPrefixDocument + "/*[local-name() = 'name']", nsmgr).Value;

//                        csCache.FileName = docName;

//                        changedInCache = true;
//                    }

//                    if (csCache.ProcessId == Guid.Empty && csCache.Context != null && csCache.Context.Id != Guid.Empty)
//                    {
//                        csCache.ProcessId = csCache.Context.Id;
//                        changedInCache = true;
//                    }

//                    if (changedInCache)
//                    {
//                        Log.Warning($"Fixed file: {file.Name}");
//                        File.WriteAllText(file.FullName, JsonConvert.SerializeObject(csCache), Encoding.UTF8);
//                    }

//                    dictCache.Add(key, csCache);

//                    if (exists)
//                    {
//                        toUpdate.Add(csCache);
//                    }
//                    else
//                    {
//                        toInsert.Add(csCache);
//                    }
//                }

//                Log.Information($"ToUpdate: {toUpdate.Count}");
//                Log.Information($"ToInsert: {toInsert.Count}");

//                if (!dryRun && toInsert.Count > 0)
//                {
//                    var asParams = toInsert.Select(x => new
//                    {
//                        x.ProcessId,
//                        x.ArchivedContractSummaryId,
//                        x.ContractSummaryId,
//                        x.FileName,
//                        x.VoId,
//                        Callback = x.ResponseFromLigCallback,
//                        Request = JsonConvert.SerializeObject(x.RequestToLig),
//                        Response = x.ResponseFromLig,
//                        Context = JsonConvert.SerializeObject(x.Context)
//                    }).Where(x => x.ContractSummaryId != null).ToArray();

//                    var insertCnt = con.Execute(@"insert into osf.ContractSummary(ProcessId, ArchivedContractSummaryId, ContractSummaryId, Created, FileName, Void, Callback, Request, Response, Context)
//                                                  values (@ProcessId, @ArchivedContractSummaryId, @ContractSummaryId, getdate(), @FileName, @Void, @Callback, @Request, @Response, @Context)", asParams);

//                    Log.Information($"Inserted: {insertCnt}");
//                }

//                if (!dryRun && toUpdate.Count > 0)
//                {
//                    var realToUpdate = new List<ContractSummaryCache>(toUpdate.Count);
//                    foreach (var item in toUpdate)
//                    {
//                        var fromDb = dict[item.ContractSummaryId];
//                        var fromCache = dictCache[item.ContractSummaryId];

//                        if (fromDb.Response != fromCache.ResponseFromLig ||
//                            fromDb.Callback != fromCache.ResponseFromLigCallback ||
//                            fromDb.VoId != fromCache.VoId ||
//                            fromDb.FileName != fromCache.FileName ||
//                            fromDb.ArchivedContractSummaryId != fromCache.ArchivedContractSummaryId ||
//                            fromDb.Request != JsonConvert.SerializeObject(fromCache.RequestToLig) ||
//                            fromDb.Context != JsonConvert.SerializeObject(fromCache.Context))
//                        {
//                            realToUpdate.Add(fromCache);
//                        }
//                    }

//                    Log.Information($"RealToUpdate (if they are changed): {realToUpdate.Count}");

//                    using IDbTransaction transactionScope = con.BeginTransaction(IsolationLevel.RepeatableRead);
//                    try
//                    {
//                        var asParams = realToUpdate.Select(x => new
//                        {
//                            x.ProcessId,
//                            x.ArchivedContractSummaryId,
//                            x.ContractSummaryId,
//                            x.FileName,
//                            x.VoId,
//                            Callback = x.ResponseFromLigCallback,
//                            Request = JsonConvert.SerializeObject(x.RequestToLig),
//                            Response = x.ResponseFromLig,
//                            Context = JsonConvert.SerializeObject(x.Context)
//                        }).Where(x => x.ContractSummaryId != null).ToArray();

//                        var updatedCnt = con.Execute(@"update osf.ContractSummary set
//                                    ProcessId = @ProcessId, 
//                                    ArchivedContractSummaryId = @ArchivedContractSummaryId, 
//                                    ContractSummaryId = @ContractSummaryId,
//                                    FileName = @FileName, 
//                                    Void = @Void, 
//                                    Callback = @Callback,
//                                    Request = @Request, 
//                                    Response = @Response,
//                                    Context = @Context
//                                    where ContractSummaryId = @ContractSummaryId", asParams, transactionScope);

//                        Log.Information($"Updated: {updatedCnt}");
//                        transactionScope.Commit();
//                    }
//                    catch
//                    {
//                        transactionScope.Rollback();
//                        throw;
//                    }
//                }
//            }
//        }

//        private XmlNamespaceManager GetAllNamespaces(XmlDocument xDoc)
//        {
//            XmlNamespaceManager result = new XmlNamespaceManager(xDoc.NameTable);
//            XPathNavigator xNav = xDoc.CreateNavigator();
//            while (xNav.MoveToFollowing(XPathNodeType.Element))
//            {
//                IDictionary<string, string> localNamespaces = xNav.GetNamespacesInScope(XmlNamespaceScope.Local);
//                foreach (var localNamespace in localNamespaces)
//                {
//                    string prefix = localNamespace.Key;
//                    if (string.IsNullOrEmpty(prefix))
//                    {
//                        prefix = "DEFAULT";
//                    }

//                    result.AddNamespace(prefix, localNamespace.Value);
//                }
//            }

//            return result;
//        }
//    }

//    enum TargetType
//    {
//        Db = 0,
//        Cache = 1
//    }
//}

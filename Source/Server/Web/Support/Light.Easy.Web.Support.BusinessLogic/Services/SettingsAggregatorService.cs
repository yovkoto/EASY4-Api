namespace Light.Easy.Web.Support.BusinessLogic.Services
{
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.GlobalConfigSettings;
    using Light.Easy.Web.Support.Abstractions;
    using Light.Easy.Web.Support.Domain.Config;
    using Light.Easy.Web.Support.Domain.Models.SettingsAggregation;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Logging;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;
    using System;
    using System.Collections.Concurrent;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Net.Http;
    using System.Net.Http.Json;
    using System.Threading;
    using System.Threading.Tasks;

    public class SettingsAggregatorService : ISettingsAggregatorService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<SettingsAggregatorService> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;

        private string AuthToken => EasyPrincipal.GetTokenValueFromContextAccessor(this._httpContextAccessor);

        public SettingsAggregatorService(IHttpClientFactory httpClientFactory, ILogger<SettingsAggregatorService> logger, IHttpContextAccessor httpContextAccessor)
        {
            this._httpClientFactory = httpClientFactory ?? throw new ArgumentNullException(nameof(httpClientFactory));
            this._logger = logger ?? throw new ArgumentNullException(nameof(logger));
            this._httpContextAccessor = httpContextAccessor ?? throw new ArgumentNullException(nameof(httpContextAccessor));
        }

        public async Task<Dictionary<string, Dictionary<string, string?>>> GetAllSettingsAsync(
            string? containers,
            string? sections,
            string? values)
        {
            var containerFilters = this.ParseContainerFilters(containers);
            var containersList = this.GetContainersFromSharedFile();

            if (!containersList.Any())
            {
                throw new InvalidOperationException("No containers found in configuration.");
            }

            var filteredContainers = this.ApplyContainerFilter(containersList, containerFilters);
            var appSettingsByContainer = await this.FetchAppSettingsFromContainers(filteredContainers);
            var sectionPrefixes = this.ParseListFromQuery(sections);
            var valueFilters = this.ParseHashSetFromQuery(values);
            var sanitizedResults = this.FilterAndSanitizeResults(appSettingsByContainer, sectionPrefixes, valueFilters);
            return sanitizedResults;
        }

        private HashSet<string>? ParseContainerFilters(string? containers)
        {
            if (string.IsNullOrWhiteSpace(containers))
            {
                return null;
            }

            return containers
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Select(c => c.ToLowerInvariant())
                .ToHashSet();
        }

        private List<ContainerSettings> GetContainersFromSharedFile()
        {
            var directoryPath = Path.GetFullPath("../../shared/");
            var file = Directory
                .GetFiles(directoryPath, "*.json")
                .FirstOrDefault(f => Path.GetFileName(f)
                    .Contains("Containers", StringComparison.OrdinalIgnoreCase));

            if (file == null)
            {
                throw new FileNotFoundException("No Containers*.json file found in /shared.");
            }

            try
            {
                var json = File.ReadAllText(file);
                var jObject = JObject.Parse(json);
                var section = jObject.SelectToken("Easy.Global.Containers");

                if (section == null)
                {
                    this._logger.LogError("Section 'Easy:Global:Containers' not found in shared JSON file.");
                    return new List<ContainerSettings>();
                }

                return section.ToObject<List<ContainerSettings>>() ?? new List<ContainerSettings>();
            }
            catch (Exception ex)
            {
                this._logger.LogError(ex, "Failed to read containers from shared configuration file.");
                return new List<ContainerSettings>();
            }
        }

        private List<ContainerSettings> ApplyContainerFilter(List<ContainerSettings> containers, HashSet<string>? filters)
        {
            if (filters == null)
            {
                return containers;
            }

            return containers
                .Where(c => filters.Contains((c.Key ?? "").ToLowerInvariant()))
                .ToList();
        }

        private async Task<Dictionary<string, AppSettingsDTO>> FetchAppSettingsFromContainers(List<ContainerSettings> containers)
        {
            var client = this._httpClientFactory.CreateClient();

            if (!string.IsNullOrWhiteSpace(this.AuthToken))
            {
                client.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", this.AuthToken.Replace("Bearer ", string.Empty));
            }
            else
            {
                this._logger.LogError("Authorization token is missing or empty. Cannot proceed with the request.");
                throw new UnauthorizedAccessException("Missing or invalid authorization token.");
            }

            var results = new ConcurrentDictionary<string, AppSettingsDTO>();
            var semaphore = new SemaphoreSlim(5); // 5 calls max

            var tasks = containers
                .Where(c => !string.IsNullOrWhiteSpace(c.Url))
                .Select(async container =>
                {
                    await semaphore.WaitAsync();
                    try
                    {
                        var dto = await client.GetFromJsonAsync<AppSettingsDTO>($"{ConfigHelper.ApiBaseUrl}/{container.Key}/api/Settings/all");
                        if (dto != null)
                        {
                            results[container.Key ?? container.Url!] = dto;
                        }

                        this._logger.LogInformation($"dto: {dto.ToString()}");
                        this._logger.LogInformation($"container url: {container.Url}");
                    }
                    catch (Exception ex)
                    {
                        this._logger.LogWarning(ex, $"Failed to fetch settings from {container.Url}");
                    }
                    finally
                    {
                        semaphore.Release();
                    }
                });

            await Task.WhenAll(tasks);
            return results.ToDictionary(kvp => kvp.Key, kvp => kvp.Value);
        }


        private List<string>? ParseListFromQuery(string? input)
        {
            return !string.IsNullOrWhiteSpace(input)
                ? input.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList()
                : null;
        }

        private HashSet<string>? ParseHashSetFromQuery(string? input)
        {
            return !string.IsNullOrWhiteSpace(input)
                ? input.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToHashSet(StringComparer.OrdinalIgnoreCase)
                : null;
        }

        private Dictionary<string, Dictionary<string, string?>> FilterAndSanitizeResults(
            Dictionary<string, AppSettingsDTO> input,
            List<string>? sectionFilters,
            HashSet<string>? valueFilters)
        {
            return input.ToDictionary(
                kvp => kvp.Key,
                kvp =>
                {
                    var flat = this.FlattenObject(kvp.Value);
                    if (sectionFilters is { Count: > 0 })
                    {
                        flat = flat
                            .Where(kv => sectionFilters.Any(prefix => kv.Key.Contains(prefix, StringComparison.OrdinalIgnoreCase)))
                            .ToDictionary(kv => kv.Key, kv => kv.Value);
                    }
                    if (valueFilters is { Count: > 0 })
                    {
                        flat = flat
                            .Where(kv => kv.Value != null && valueFilters.Any(val =>
                                kv.Value.Contains(val, StringComparison.OrdinalIgnoreCase)))
                            .ToDictionary(kv => kv.Key, kv => kv.Value);
                    }
                    return this.SanitizeSensitiveData(flat);
                });
        }

        private Dictionary<string, string?> SanitizeSensitiveData(Dictionary<string, string?> input)
        {
            var result = new Dictionary<string, string?>();
            foreach (var (key, value) in input)
            {
                if (key.Contains("password", StringComparison.OrdinalIgnoreCase) ||
                    key.Contains("blobKey", StringComparison.OrdinalIgnoreCase))
                {
                    result[key] = "****";
                    continue;
                }

                if (key.Contains("connectionstring", StringComparison.OrdinalIgnoreCase) && value is string connStr)
                {
                    result[key] = this.MaskPasswordInConnectionString(connStr);
                    continue;
                }

                result[key] = value;
            }

            return result;
        }

        private string MaskPasswordInConnectionString(string connStr)
        {
            try
            {
                var builder = new System.Data.Common.DbConnectionStringBuilder { ConnectionString = connStr };
                if (builder.ContainsKey("Password"))
                {
                    builder["Password"] = "****";
                    return builder.ConnectionString;
                }
            }
            catch
            {
                return System.Text.RegularExpressions.Regex
                    .Replace(connStr, @"(?i)(password\s*=\s*)[^;]+", "$1****");
            }

            return connStr;
        }

        private Dictionary<string, string> FlattenObject(object obj, string prefix = "")
        {
            var result = new Dictionary<string, string>();
            if (obj == null)
            {
                return result;
            }
            var json = JsonConvert.SerializeObject(obj);
            var token = JToken.Parse(json);
            this.FlattenToken(token, prefix, result);
            return result;
        }

        private void FlattenToken(JToken token, string prefix, Dictionary<string, string> result)
        {
            switch (token.Type)
            {
                case JTokenType.Object:
                    foreach (var prop in token.Children<JProperty>())
                    {
                        this.FlattenToken(prop.Value, $"{prefix}{prop.Name}.", result);
                    }

                    break;
                case JTokenType.Array:
                    int index = 0;
                    foreach (var item in token.Children())
                    {
                        this.FlattenToken(item, $"{prefix}[{index++}].", result);
                    }

                    break;
                default:
                    result[prefix.TrimEnd('.')] = token.ToString();
                    break;
            }
        }

        private void FlattenSettings(string service, JObject jObject, List<FlatSettingRow> output, string parentPath = "")
        {
            foreach (var prop in jObject.Properties())
            {
                string path = string.IsNullOrEmpty(parentPath) ? prop.Name : $"{parentPath}.{prop.Name}";
                if (prop.Value.Type == JTokenType.Object)
                {
                    this.FlattenSettings(service, (JObject)prop.Value, output, path);
                }
                else if (prop.Value.Type == JTokenType.Array)
                {
                    int index = 0;
                    foreach (var item in prop.Value)
                    {
                        if (item.Type == JTokenType.Object)
                        {
                            this.FlattenSettings(service, (JObject)item, output, $"{path}[{index}]");
                        }
                        else
                        {
                            output.Add(new FlatSettingRow
                            {
                                Service = service,
                                Path = $"{path}[{index}]",
                                Value = item.ToString()
                            });
                        }

                        index++;
                    }
                }
                else
                {
                    output.Add(new FlatSettingRow
                    {
                        Service = service,
                        Path = path,
                        Value = prop.Value?.ToString()
                    });
                }
            }
        }
    }
}

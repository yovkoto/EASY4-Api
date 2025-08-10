namespace Light.Easy.Web.Support.BusinessLogic.Services
{
    using System;
    using System.Collections.Concurrent;
    using System.Collections.Generic;
    using System.Data.Common;
    using System.Linq;
    using System.Net;
    using System.Net.Http;
    using System.Net.Http.Json;
    using System.Threading;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Common.Configuration;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.GlobalConfigSettings;
    using Light.Easy.Web.Support.Abstractions;
    using Light.Easy.Web.Support.Domain.Models.SettingsAggregation;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Logging;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    public class SettingsAggregatorService : ISettingsAggregatorService
    {
        private static readonly string[] SensitiveKeys =
        {
            "password","pwd","secret","clientsecret","privatekey","accountkey",
            "sharedaccesskey","sas","apikey","token","blobkey","credential","signature"
        };

        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<SettingsAggregatorService> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;

        private string AuthToken => EasyPrincipal.GetTokenValueFromContextAccessor(this._httpContextAccessor);

        public SettingsAggregatorService(
            IHttpClientFactory httpClientFactory,
            ILogger<SettingsAggregatorService> logger,
            IHttpContextAccessor httpContextAccessor)
        {
            _httpClientFactory = httpClientFactory ?? throw new ArgumentNullException(nameof(httpClientFactory));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _httpContextAccessor = httpContextAccessor ?? throw new ArgumentNullException(nameof(httpContextAccessor));
        }

        public async Task<Dictionary<string, Dictionary<string, string?>>> GetAllSettingsAsync(
            string? containers,
            string? sections,
            string? values)
        {
            var containerFilters = ParseContainerFilters(containers);
            var containersList = GetContainersFromConfiguration();
            if (!containersList.Any())
                throw new InvalidOperationException("No containers found in configuration.");

            var filteredContainers = ApplyContainerFilter(containersList, containerFilters);

            var appSettingsByContainer = await FetchAppSettingsFromContainers(filteredContainers);

            var sectionPrefixes = ParseListFromQuery(sections);
            var valueFilters = ParseHashSetFromQuery(values);

            var sanitizedResults = FilterAndSanitizeResults(appSettingsByContainer, sectionPrefixes, valueFilters);
            return sanitizedResults;
        }

        // --------------------------
        // Container discovery/filter
        // --------------------------

        private HashSet<string>? ParseContainerFilters(string? containers)
        {
            if (string.IsNullOrWhiteSpace(containers)) return null;

            return containers
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Select(c => c.ToLowerInvariant())
                .ToHashSet();
        }

        private List<EasyContainer> GetContainersFromConfiguration()
        {
            var containers = ContainerContext.Current.Configuration?.Global?.Containers;

            if (containers == null || containers.Count == 0)
            {
                _logger.LogWarning("No containers found in ContainerContext.Current.Configuration.Global.Containers.");
                return new List<EasyContainer>();
            }

            return containers;
        }

        private List<EasyContainer> ApplyContainerFilter(List<EasyContainer> containers, HashSet<string>? filters)
        {
            if (filters == null) return containers;

            return containers.Where(c =>
            {
                var key = (c.Key ?? string.Empty).ToLowerInvariant();
                var host = (Uri.TryCreate(c.Url, UriKind.Absolute, out var u) ? u.Host : c.Url ?? string.Empty).ToLowerInvariant();
                return filters.Contains(key) || filters.Contains(host);
            }).ToList();
        }

        // --------------------------
        // Fetch via ingress or direct
        // --------------------------

        private static string TrimSuffix(string value, string suffix)
            => value != null && value.EndsWith(suffix, StringComparison.OrdinalIgnoreCase)
                ? value.Substring(0, value.Length - suffix.Length)
                : value;

        private static string CombineUrl(string baseUrl, params string[] parts)
        {
            var u = baseUrl?.TrimEnd('/') ?? throw new ArgumentNullException(nameof(baseUrl));
            foreach (var p in parts)
                u += "/" + (p?.Trim().TrimStart('/').TrimEnd('/') ?? string.Empty);
            return u;
        }

        private static string GetOrigin(string url)
        {
            var u = new Uri(url);
            return u.GetLeftPart(UriPartial.Authority);
        }

        private string GetIngressOriginOrNull()
        {
            var cfg = ContainerContext.Current.Configuration?.Global;
            var srg = cfg?.SRG?.HostedResourcesUrl;
            var tm = cfg?.TransactionManager?.ApiBaseUrl;

            string? source = null;
            if (!string.IsNullOrWhiteSpace(srg)) source = srg;
            else if (!string.IsNullOrWhiteSpace(tm)) source = tm;

            if (string.IsNullOrWhiteSpace(source)) return null;

            // remove /srg or /tm from the end
            source = TrimSuffix(source!, "/srg");
            source = TrimSuffix(source!, "/tm");

            return GetOrigin(source!);
        }

        private string BuildIngressSettingsUrl(EasyContainer c, string ingressOrigin)
        {
            if (string.IsNullOrWhiteSpace(c?.Key))
                throw new InvalidOperationException($"Container has no Key (Url: {c?.Url}).");

            return CombineUrl(ingressOrigin, c.Key!, "api", "settings", "all");
        }

        private string BuildDirectSettingsUrl(EasyContainer c)
        {
            var baseUrl = c.Url?.Trim();
            if (string.IsNullOrWhiteSpace(baseUrl))
                throw new InvalidOperationException($"Container '{c.Key}' has no Url.");

            // If it’s a TM-like URL (ends with /tm), remove it.
            baseUrl = TrimSuffix(baseUrl!, "/tm");

            return CombineUrl(baseUrl!, "api", "settings", "all");
        }

        private async Task<Dictionary<string, AppSettingsDTO>> FetchAppSettingsFromContainers(List<EasyContainer> containers)
        {
            var client = _httpClientFactory.CreateClient();
            client.Timeout = TimeSpan.FromSeconds(5); // short hard timeout

            var token = AuthToken?.Replace("Bearer ", string.Empty, StringComparison.OrdinalIgnoreCase);
            if (string.IsNullOrWhiteSpace(token))
                throw new UnauthorizedAccessException("Missing or invalid authorization token.");

            client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            var results = new ConcurrentDictionary<string, AppSettingsDTO>();
            var semaphore = new SemaphoreSlim(5);

            // small retry helper with 2 retries and exponential backoff
            async Task<T?> WithRetry<T>(Func<Task<T?>> action)
            {
                var delay = 150;
                for (var i = 1; ; i++)
                {
                    try { return await action(); }
                    catch (Exception ex) when (i < 3)
                    {
                        _logger.LogWarning(ex, "Fetch attempt {Attempt} failed. Retrying in {Delay}ms...", i, delay);
                        await Task.Delay(delay);
                        delay *= 2;
                    }
                }
            }

            var ingressOrigin = GetIngressOriginOrNull();

            var tasks = containers
                .Where(c => !string.IsNullOrWhiteSpace(c.Url) || !string.IsNullOrWhiteSpace(c.Key))
                .Select(async c =>
                {
                    await semaphore.WaitAsync();
                    try
                    {
                        // 1) Try through ingress if we have an origin.
                        string? urlTried = null;
                        AppSettingsDTO? dto = null;

                        if (!string.IsNullOrWhiteSpace(ingressOrigin))
                        {
                            var ingressUrl = BuildIngressSettingsUrl(c, ingressOrigin!);
                            urlTried = ingressUrl;

                            dto = await WithRetry(async () =>
                                await client.GetFromJsonAsync<AppSettingsDTO>(ingressUrl));
                        }

                        // 2) If there is no ingress or it goes down - try directly to the container.
                        if (dto == null)
                        {
                            var directUrl = BuildDirectSettingsUrl(c);
                            urlTried = directUrl;

                            dto = await WithRetry(async () =>
                                await client.GetFromJsonAsync<AppSettingsDTO>(directUrl));
                        }

                        if (dto != null)
                        {
                            var key = string.IsNullOrWhiteSpace(c.Key) ? c.Url! : c.Key!;
                            results[key] = dto;
                            _logger.LogInformation("Fetched settings from {Key} -> {Url}", key, urlTried);
                        }
                        else
                        {
                            _logger.LogWarning("Empty settings response from {Key} ({Url})", c.Key ?? c.Url, urlTried);
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "Failed to fetch settings from container {Key} ({Url})", c.Key, c.Url);
                    }
                    finally
                    {
                        semaphore.Release();
                    }
                });

            await Task.WhenAll(tasks);
            return results.ToDictionary(k => k.Key, v => v.Value);
        }

        // --------------------------
        // Filters + sanitize + flatten
        // --------------------------

        private List<string>? ParseListFromQuery(string? input)
            => !string.IsNullOrWhiteSpace(input)
                ? input.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList()
                : null;

        private HashSet<string>? ParseHashSetFromQuery(string? input)
            => !string.IsNullOrWhiteSpace(input)
                ? input.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    .ToHashSet(StringComparer.OrdinalIgnoreCase)
                : null;

        private Dictionary<string, Dictionary<string, string?>> FilterAndSanitizeResults(
            Dictionary<string, AppSettingsDTO> input,
            List<string>? sectionFilters,
            HashSet<string>? valueFilters)
        {
            return input.ToDictionary(
                kvp => kvp.Key,
                kvp =>
                {
                    var flat = FlattenObject(kvp.Value);

                    if (sectionFilters is { Count: > 0 })
                    {
                        flat = flat
                            .Where(kv => sectionFilters.Any(prefix =>
                                kv.Key.Contains(prefix, StringComparison.OrdinalIgnoreCase)))
                            .ToDictionary(kv => kv.Key, kv => kv.Value);
                    }

                    if (valueFilters is { Count: > 0 })
                    {
                        flat = flat
                            .Where(kv => kv.Value != null && valueFilters.Any(val =>
                                kv.Value.Contains(val, StringComparison.OrdinalIgnoreCase)))
                            .ToDictionary(kv => kv.Key, kv => kv.Value);
                    }

                    return SanitizeSensitiveData(flat);
                });
        }

        private Dictionary<string, string?> SanitizeSensitiveData(Dictionary<string, string?> input)
        {
            var result = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);

            foreach (var (key, value) in input)
            {
                var lowerKey = key.ToLowerInvariant();

                if (SensitiveKeys.Any(s => lowerKey.Contains(s)))
                {
                    result[key] = "****";
                    continue;
                }

                if (lowerKey.Contains("connectionstring") && value is string connStr)
                {
                    result[key] = MaskPasswordInConnectionString(connStr);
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
                var builder = new DbConnectionStringBuilder { ConnectionString = connStr };
                if (builder.ContainsKey("Password"))
                {
                    builder["Password"] = "****";
                    return builder.ConnectionString;
                }
            }
            catch
            {
                // fall back to regex
            }

            // mask password=..., accountkey=..., sharedaccesskey=...
            var masked = System.Text.RegularExpressions.Regex
                .Replace(connStr, @"(?i)(password\s*=\s*)[^;]+", "$1****");
            masked = System.Text.RegularExpressions.Regex
                .Replace(masked, @"(?i)(accountkey\s*=\s*)[^;]+", "$1****");
            masked = System.Text.RegularExpressions.Regex
                .Replace(masked, @"(?i)(sharedaccesskey\s*=\s*)[^;]+", "$1****");
            return masked;
        }

        private Dictionary<string, string> FlattenObject(object obj, string prefix = "")
        {
            var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            if (obj == null) return result;

            var json = JsonConvert.SerializeObject(obj);
            var token = JToken.Parse(json);
            FlattenToken(token, prefix, result);
            return result;
        }

        private void FlattenToken(JToken token, string prefix, Dictionary<string, string> result)
        {
            switch (token.Type)
            {
                case JTokenType.Object:
                    foreach (var prop in token.Children<JProperty>())
                        FlattenToken(prop.Value, $"{prefix}{prop.Name}.", result);
                    break;

                case JTokenType.Array:
                    int index = 0;
                    foreach (var item in token.Children())
                        FlattenToken(item, $"{prefix}[{index++}].", result);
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
                    FlattenSettings(service, (JObject)prop.Value, output, path);
                }
                else if (prop.Value.Type == JTokenType.Array)
                {
                    int index = 0;
                    foreach (var item in prop.Value)
                    {
                        if (item.Type == JTokenType.Object)
                            FlattenSettings(service, (JObject)item, output, $"{path}[{index}]");
                        else
                            output.Add(new FlatSettingRow { Service = service, Path = $"{path}[{index}]", Value = item.ToString() });
                        index++;
                    }
                }
                else
                {
                    output.Add(new FlatSettingRow { Service = service, Path = path, Value = prop.Value?.ToString() });
                }
            }
        }
    }
}

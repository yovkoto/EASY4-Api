namespace Light.Easy.Domain.Shared.GlobalConfigSettings
{
    using System.Collections.Generic;

    public class EasySettings
    {
        public string? AppKey { get; set; }

        public bool? UseBus { get; set; }

        public AuthSettings? Auth { get; set; }

        public Fraud? Fraud { get; set; }

        public bool? UseGateway { get; set; }

        public int? tmStrategy { get; set; }

        public EasyLocalSettings? Local { get; set; }

        public EasyGlobalSettings? Global { get; set; }

        public UserSettings? UserSettings { get; set; }

        public SecuritySettings? SecuritySettings { get; set; }

        public EVAinfo? EVAinfo { get; set; }

        public ApiSettings? Api { get; set; }
    }

    public class EasyLocalSettings
    {
        public List<LocalInterface>? Interfaces { get; set; }
    }

    public class LocalInterface
    {
        public string? Id { get; set; }

        public string? Url { get; set; }

        public string? Username { get; set; }

        public string? Password { get; set; }
    }

    public class EasyGlobalSettings
    {
        public BusSettings? Bus { get; set; }

        public CacheSettings? Cache { get; set; }

        public List<ContainerSettings>? Containers { get; set; }
    }

    public class BusSettings
    {
        public string? BrokerType { get; set; }

        public MessageDataSettings? MessageData { get; set; }

        public RepositorySettings? Repository { get; set; }

        public ConnectionSettings? Connection { get; set; }
    }

    public class MessageDataSettings
    {
        public string? Type { get; set; }

        public string? ConString { get; set; }

        public string? ContainerName { get; set; }
    }

    public class RepositorySettings
    {
        public string? Type { get; set; }

        public string? Url { get; set; }
    }

    public class ConnectionSettings
    {
        public string? Url { get; set; }

        public string? Username { get; set; }

        public string? Password { get; set; }
    }

    public class CacheSettings
    {
        public ConnectionSettings? Connection { get; set; }
    }

    public class ContainerSettings
    {
        public string? Key { get; set; }

        public string? Url { get; set; }
    }

    public class UserSettings
    {
        public List<UserRules>? UserRules { get; set; }
    }

    public class UserRules
    {
        public string? Username { get; set; }
    }

    public class SecuritySettings
    {
        public List<IpRules>? UseIpRulesrRules { get; set; }
    }

    public class IpRules
    {
        public string? Key { get; set; }

        public string From { get; set; }

        public List<string> Ip { get; set; }

        public int Type { get; set; }
    }

    public class EVAinfo
    {
        public string? Token { get; set; }
    }

    public class Fraud
    {
        public bool? Blocking { get; set; }
    }

    public class AuthSettings
    {
        public OpenIdConnectSettings? OpenIdConnect { get; set; }
    }

    public class OpenIdConnectSettings
    {
        public string? DiscoveryDocument { get; set; }

        public string? ClientId { get; set; }

        public string? ClientSecret { get; set; }

        public List<string>? Audiences { get; set; }
    }

    public class ApiSettings
    {
        public List<ApiEntry>? Api { get; set; }
    }

    public class ApiEntry
    {
        public string? Key { get; set; }

        public string? Url { get; set; }

        public string? Auth { get; set; }

        public ApiHeaders? Headers { get; set; }
    }

    public class ApiHeaders
    {
        public string? Authorization { get; set; } = string.Empty;
    }
}

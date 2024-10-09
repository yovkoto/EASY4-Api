namespace Light.Easy.Domain.Common.Configuration
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using System.Net.Sockets;
    using Light.Easy.Domain.Common.Extensions;

    public class ContainerSecurtity
    {
        /// <summary>
        /// If 
        /// </summary>
        public SecurityBlacklist Blacklist { get; set; }

        public List<SecurityRuleIp> IpRules { get; set; }
    }

    public class SecurityBlacklist
    {
        public bool User { get; set; }

        public bool Token { get; set; }

        public bool NeedCheck => this.User || this.Token;
    }

    public class SecurityRuleIp
    {
        public string Key { get; set; }

        public string Desctiption { get; set; }

        public List<string> Ip { get; set; }

        public string From { get; set; }

        public string To { get; set; }

        public EIpRuleType Type { get; set; }

        public bool Validate(string ip)
        {
            // parse the rules to list of objects
            var all = this.Parse(this);

            // iteratr trough all of them
            foreach (var a in all)
            {
                var b = a.ValidateInner(ip);

                // if one of them is valid then return true
                if (b)
                {
                    return true;
                }
            }

            return false;
        }

        private bool ValidateInner(string ip)
        {
            if (this.Type == EIpRuleType.single)
            {
                return this.ValidateSingle(ip);
            }
            else if (this.Type == EIpRuleType.range)
            {
                return this.ValidateRange(ip, this.From, this.To);
            }

            return false;
        }

        private List<SecurityRuleIp> Parse(SecurityRuleIp rule)
        {
            if (rule.Ip == null)
            {
                if (!string.IsNullOrEmpty(rule.From) && !string.IsNullOrEmpty(rule.To))
                {
                    return new List<SecurityRuleIp>()
                    {
                        new SecurityRuleIp() { Type = EIpRuleType.range, From = rule.From, To = rule.To }
                    };
                }
                else if (!string.IsNullOrEmpty(rule.From) && string.IsNullOrEmpty(rule.To))
                {
                    return new List<SecurityRuleIp>()
                    {
                        new SecurityRuleIp() { Type = EIpRuleType.single, From = rule.From, Ip = new List<string>() { rule.From } }
                    };
                }
                else
                {
                    return new List<SecurityRuleIp>();
                }
            }

            return this.Parse(string.Join(Defaults.DefaultListSeparator, this.Ip));
        }

        private List<SecurityRuleIp> Parse(string input)
        {
            List<SecurityRuleIp> res = new List<SecurityRuleIp>();

            var sa = input.Split(Defaults.DefaultListSeparator[0]);

            foreach (var s in sa)
            {
                if (s.Contains(Defaults.DefaultRangeSeparator))
                {
                    var sb = s.Split(Defaults.DefaultRangeSeparator[0]);

                    if (sb.Length > 0)
                    {
                        res.Add(new SecurityRuleIp()
                        {
                            From = sb[0],
                            To = sb[1],
                            Type = EIpRuleType.range
                        });
                    }
                }
                else
                {
                    res.Add(new SecurityRuleIp()
                    {
                        From = s,
                        Type = EIpRuleType.single,
                        Ip = new List<string>() { s }
                    });
                }
            }

            return res;
        }

        private bool ValidateSingle(string ip)
        {
            if (this.Ip != null && this.Ip.Contains(ip))
            {
                return true;
            }

            foreach (var s in this.Ip)
            {
                if (s.Contains("-"))
                {
                    var sa = s.Split('-');

                    if (this.ValidateRange(ip, sa[0], sa[1]))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private bool ValidateRange(string ip, string ipFrom, string ipTo)
        {
            IPAddress from, to, check;

            if (IPAddress.TryParse(ipFrom, out from) && IPAddress.TryParse(ipTo, out to) && IPAddress.TryParse(ip, out check))
            {
                var range = new IPAddressRange(from, to);

                return range.IsInRange(check);
            }

            return false;
        }

        public static class Rules
        {
            /// <summary>
            /// for internal light network access.
            /// </summary>
            public const string Light = "light";

            /// <summary>
            /// for alle anonymous partner api calls e.g. temo.
            /// </summary>
            public const string AllPartner = "allpartner";
        }
    }

    public class IPAddressRange
    {
        private readonly AddressFamily addressFamily;
        private readonly byte[] lowerBytes;
        private readonly byte[] upperBytes;

        public IPAddressRange(IPAddress lowerInclusive, IPAddress upperInclusive)
        {
            // Assert that lower.AddressFamily == upper.AddressFamily
            this.addressFamily = lowerInclusive.AddressFamily;
            this.lowerBytes = lowerInclusive.GetAddressBytes();
            this.upperBytes = upperInclusive.GetAddressBytes();
        }

        public bool IsInRange(IPAddress address)
        {
            if (address.AddressFamily != this.addressFamily)
            {
                return false;
            }

            byte[] addressBytes = address.GetAddressBytes();

            bool lowerBoundary = true, upperBoundary = true;

            for (int i = 0; i < this.lowerBytes.Length &&
                (lowerBoundary || upperBoundary); i++)
            {
                if ((lowerBoundary && addressBytes[i] < this.lowerBytes[i]) ||
                    (upperBoundary && addressBytes[i] > this.upperBytes[i]))
                {
                    return false;
                }

                lowerBoundary &= addressBytes[i] == this.lowerBytes[i];
                upperBoundary &= addressBytes[i] == this.upperBytes[i];
            }

            return true;
        }
    }

    public class ContainerUsers
    {
        public List<UserRules> UserRules { get; set; }

        public bool Has(string username)
        {
            if (this.UserRules == null || this.UserRules.Count == 0)
            {
                return false;
            }

            return this.UserRules.Where(x => x.Username == username).Count() > 0;
        }
    }

    // todo: (sm 2024-10-02) -> add roles and options e.g. dont send sms
    public class UserRules
    {
        public string Username { get; set; }

        public string Password { get; set; }
    }

    public enum EIpRuleType
    {
        single = 0,
        range = 1,
        auto = 2
    }
}

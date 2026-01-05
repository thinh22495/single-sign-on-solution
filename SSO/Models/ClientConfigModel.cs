using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SSO.Models
{
    public class ClientConfigModel
    {
        public string ClientId { get; set; }
        public string ClientName { get; set; }
        public bool RequireConsent { get; set; }
        public bool Enabled { get; set; }
        public bool RequirePkce { get; set; }
        public int GrantTypes { get; set; }
        public bool AllowAccessTokensViaBrowser { get; set; }
        public bool AlwaysIncludeUserClaimsInIdToken { get; set; }
        public bool AllowOfflineAccess { get; set; }
        public string ClientSecrets { get; set; }
        public string Url { get; set; }
        public List<string> RedirectUris { get; set; } = new List<string>();
        public List<string> PostLogoutRedirectUris { get; set; } = new List<string>();
        public string FrontChannelLogoutUri { get; set; }
        public List<string> Scopes { get; set; }
    }
}

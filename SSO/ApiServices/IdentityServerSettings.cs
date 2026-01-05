namespace SSO.ApiServices
{
    public class IdentityServerSettings
    {
        public string AuthorityUrl { get; set; }
        public string ClientId { get; set; }
        public string ClientSecret { get; set; }
        public bool UseHttps { get; set; }
    }
}

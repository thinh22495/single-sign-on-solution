namespace Models.Entities
{
    public class AppClient
    {
        public string ClientId { get; set; }
        public string ClientName { get; set; }
        public string Description { get; set; }
        public string ClientUri { get; set; }
        public string RedirectUri { get; set; }
        public string LogoutUri { get; set; }
        public string ClientSecret { get; set; }
        public string Scopes { get; set; }
        public string GrantTypes { get; set; }
        public int GrantType { get; set; }
    }
}

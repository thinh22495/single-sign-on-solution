namespace Repositories.Contracts
{
    public class ClientRequest : BaseRequest
    {
        public int ClientId { get; set; }
        public string StrListIds { get; set; }
        public string StrScopes { get; set; }
        public string StrGrantTypes { get; set; }
        public int GrantType { get; set; }
    }
}

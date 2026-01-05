namespace Repositories.Contracts
{
    public class ApiResourceRequest : BaseRequest
    {
        public int ApiResourceId { get; set; }
        public string StrListIds { get; set; }
        public string StrScopes { get; set; }
    }
}

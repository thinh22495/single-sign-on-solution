namespace Repositories.Contracts
{
    public class ApiScopeRequest : BaseRequest
    {
        public int ClientId { get; set; }
        public int ApiResourceId { get; set; }
    }
}

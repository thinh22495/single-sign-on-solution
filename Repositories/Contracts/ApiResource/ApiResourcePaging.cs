using IdentityServer4.EntityFramework.Entities;
using System.Collections.Generic;

namespace Repositories.Contracts
{
    public class ApiResourcePaging : BasePaging
    {
        public List<ApiResource> ListApiResource { get; set; }
        public List<ApiResourceScope> ListApiScope { get; set; }
    }
}

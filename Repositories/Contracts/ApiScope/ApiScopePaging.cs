using IdentityServer4.EntityFramework.Entities;
using System.Collections.Generic;

namespace Repositories.Contracts
{
    public class ApiScopePaging : BasePaging
    {
        public List<ApiScope> ListApiScope { get; set; }
    }
}

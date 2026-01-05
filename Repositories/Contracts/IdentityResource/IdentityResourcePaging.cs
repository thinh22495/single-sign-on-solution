using IdentityServer4.EntityFramework.Entities;
using System.Collections.Generic;

namespace Repositories.Contracts
{
    public class IdentityResourcePaging : BasePaging
    {
        public List<IdentityResource> ListIdentityResource { get; set; }
    }
}

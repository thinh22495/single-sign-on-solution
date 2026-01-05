using IdentityServer4.EntityFramework.Entities;
using System.Collections.Generic;

namespace Repositories.Contracts
{
    public class ClientPaging : BaseResponse<ClientPaging>
    {
        public List<Client> ListClient { get; set; }
        public List<ClientScope> ListScope { get; set; }
    }
}

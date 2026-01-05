using Models;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SSO.Models
{
    public class AspNetUser : IdentityUser<string>
    {
        public bool IsDeleted { get; set; }
    }
    public class AspNetUserResponse : AspNetUser
    {
        public string Name { get; set; }
        public int STT { get; set; }
    }
    public class AspNetUserPagingResponse : BaseResponse<AspNetUserResponse>
    {

    }
    public class AspNetUserPagingRequest : BaseRequest
    {

    }
}

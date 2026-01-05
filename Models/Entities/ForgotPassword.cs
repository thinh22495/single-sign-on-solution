using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Models.Entities
{
    public class ForgotPassword
    {
        public string TokenValue { get; set; }
        public string UserId { get; set; }
        public string Email { get; set; }
        public DateTime ExpirationTime { get; set; }
        public bool IsProcess { get; set; }
        public int NumOfSubmit { get; set; }
    }

}

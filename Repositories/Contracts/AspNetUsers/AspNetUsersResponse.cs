using Models.Entities;

namespace Repositories.Contracts
{
    public class AspNetUsersResponse : AspNetUsers
    {
        public int STT { get; set; }
        public string Password { get; set; }
        public string PasswordNew { get; set; }
        public bool IsSendEmail { get; set; } = true;
        public string UrlLogin { get; set; }
    }
    public class AspNetUsersPagingResponse : BaseResponse<AspNetUsersResponse>
    {

    }
    public class AspNetUsersPagingRequest : BaseRequest
    {

    }
    public class AspNetUserForgetPassword
    {
        public string Token { get; set; }
        public string PasswordNew { get; set; }

    }
}

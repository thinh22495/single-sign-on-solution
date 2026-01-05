using System;

namespace Repositories.Contracts
{
    public class BasePaging
    {
        public int Total { get; set; }
    }

    public class BaseRequest
    {
        public string Keywords { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int Draw { get; set; }
        public int Start { get; set; }
        public int Length { get; set; }
        public int? Status { get; set; }
        public string UpdateBy { get; set; }
    }
}
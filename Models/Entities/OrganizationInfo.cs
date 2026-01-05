using Models.Abstractions;
using System;

namespace Models.Entities
{
    public class OrganizationInfo : BaseEntity
    {
        public OrganizationInfo()
        {
            id = Guid.NewGuid();
        }
        public string org_name { get; set; }
        public string org_abb_name { get; set; }
        public string email { get; set; }
        public string? tel { get; set; }
        public string? representative { get; set; }
        public string? acc_version { get; set; }
        public bool? status { get; set; }
        public string? disable_note { get; set; }
        public Guid? acc_service_id { get; set; }
    }
}

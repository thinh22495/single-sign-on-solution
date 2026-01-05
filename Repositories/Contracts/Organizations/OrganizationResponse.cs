using Models.Abstractions;
using Models.Entities;
using System;

namespace Repositories.Contracts
{
    public class OrganizationResponse :BaseEntity
    {
        public OrganizationResponse()
        {
            id = Guid.NewGuid();
        }
        public Guid? org_parent_id { get; set; }
        public string org_name { get; set; }
        public string org_abb_name { get; set; }
        //public int acc_startmonth { get; set; } // org_info
        public int cur_acc_year { get; set; } // system_info
        public int start_acc_month { get; set; } // system_info
        public DateTime? backup_date { get; set; } // system_info
        public string? backup_file { get; set; } // system_info
        public Guid cash_acc { get; set; } // system_info
        public string email { get; set; }
        public string? tel { get; set; }
        public string? postno { get; set; }
        public string? representative { get; set; }
        public string? acc_version { get; set; }
        public bool? status { get; set; }
        public string? disable_note { get; set; }
    }
}

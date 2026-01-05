using System;
using Models.Abstractions;

namespace Models.Entities
{
    public class SystemInfo : BaseEntity
    {
        public string org_name { get; set; }
        public int cur_acc_year { get; set; }
        public int start_acc_month { get; set; }
        public DateTime? backup_date { get; set; }
        public string? backup_file { get; set; }
    }
}

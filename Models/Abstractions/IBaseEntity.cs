using System;

namespace Models.Abstractions
{
    public interface IBaseEntity
    {
        Guid id { get; set; }
        DateTime created_at { get; set; }
        Guid created_by { get; set; }
        DateTime? updated_at { get; set; }
        Guid? updated_by { get; set; }
        bool del_flg { get; set; }
    }
}

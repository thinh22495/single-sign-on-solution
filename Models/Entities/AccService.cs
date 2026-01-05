using Models.Abstractions;
using System;

namespace Models.Entities
{
    public class AccService : BaseEntity
    {
        public AccService()
        {
            id = Guid.NewGuid();
        }

        public Guid id { get; set; }
        public string data_name { get; set; }
        public string service_name { get; set; }
        public string ip { get; set; }
        public int port { get; set; }
        public Guid? org_id { get; set; }
    }

}

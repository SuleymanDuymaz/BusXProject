using BusXAPI.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusXAPI.Domain.Entities
{
        public class Journey:BaseEntity
        {
      
       
            public int FromStationId { get; set; } // foreign key
            public Station FromStation { get; set; } // navigation property

            public int ToStationId { get; set; } // foreign key
            public Station ToStation { get; set; } // navigation property

            public DateOnly Date { get; set; }
            public TimeSpan Departure { get; set; }
            public string Provider { get; set; }
            public decimal BasePrice { get; set; }

            public int BusLayoutId { get; set; }       // Hangi otobüs tipi / layout kullanılıyor
            public BusLayout BusLayout { get; set; }    // Navigation property

            public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
    }

}

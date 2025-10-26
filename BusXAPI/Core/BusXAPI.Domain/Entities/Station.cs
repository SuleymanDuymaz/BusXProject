using BusXAPI.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusXAPI.Domain.Entities
{
    public class Station:BaseEntity
    {
        
        public string City { get; set; }
        public string Name { get; set; }

        public ICollection<Journey> Departures { get; set; }
        public ICollection<Journey> Arrivals { get; set; }

    }
}

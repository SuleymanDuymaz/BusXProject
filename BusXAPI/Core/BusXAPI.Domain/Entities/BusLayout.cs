using BusXAPI.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusXAPI.Domain.Entities
{
    public class BusLayout : BaseEntity
    {
        public string Type { get; set; }               // Örn: "2+1 VIP", "2 Katlı", "Standart"
        public int TotalSeats { get; set; }            // Koltuk sayısı
        public int TotalFloors { get; set; }           // Kat sayısı (1 veya 2)

        public ICollection<Journey> Journeys { get; set; }
        public ICollection<SeatCell> SeatCells { get; set; }

    }
}

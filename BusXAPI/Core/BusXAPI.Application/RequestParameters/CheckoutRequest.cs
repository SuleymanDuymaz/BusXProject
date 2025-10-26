using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusXAPI.Application.RequestParameters
{
    public class CheckoutRequest
    {
        public int JourneyId { get; set; }
        [MaxLength(4, ErrorMessage = "En fazla 4 koltuk seçebilirsiniz.")]
        public List<int> SeatIds { get; set; } = new List<int>();
        public string Pnr { get; set; }
        public string Gender { get; set; }
        public string PassengerName { get; set; }
        public DateTime CreatedAt { get; set; }




    }
}

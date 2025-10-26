using BusXAPI.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusXAPI.Domain.Entities
{
    public class Ticket: BaseEntity
    {
      

        public string Pnr { get; set; }               
        public int JourneyId { get; set; }           
        public Journey Journey { get; set; }          

        public int SeatNo { get; set; }            
        public string PassengerName { get; set; }     
        public string Gender { get; set; }            
        public DateTime CreatedAt { get; set; }
    }
}

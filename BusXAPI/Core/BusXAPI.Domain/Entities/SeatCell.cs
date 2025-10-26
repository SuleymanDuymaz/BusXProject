using BusXAPI.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusXAPI.Domain.Entities
{
    public class SeatCell:BaseEntity    
    {
   

        public int JourneyId { get; set; }            //foreign key
        public Journey Journey { get; set; }          // Navigation property

        public int Floor { get; set; }            
        public int Row { get; set; }                 
        public int Col { get; set; }                 
        public int No { get; set; }               

        public string Type { get; set; }            
        public string GenderLock { get; set; }       
        public bool IsSold { get; set; }

        public int BusLayoutId { get; set; }          
        public BusLayout BusLayout { get; set; }
    }
}

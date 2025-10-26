using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusXAPI.Application.RequestParameters
{
    public static class SeatGroupService
    {
     
        private static readonly Dictionary<string, List<int>> SeatGroups = new()
    {
        { "A", new List<int> { 2, 3 } },
        { "B", new List<int> { 5, 6 } },
        { "C", new List<int> { 8, 9 } },
        { "D", new List<int> { 11, 12 } },

        { "E", new List<int> { 14, 15 } },
        { "F", new List<int> { 17, 18 } },
        { "G", new List<int> { 20, 21 } },
         { "H", new List<int> { 23, 24 } },
         { "I", new List<int> { 26, 27 } },
         { "J", new List<int> { 29, 30 } },
         { "K", new List<int> { 32, 33 } },
         { "L", new List<int> { 35, 36 } },
         { "M", new List<int> { 39, 40 } },

    };

        
        public static string GetGroupBySeat(int seatNo)
        {
            return SeatGroups.FirstOrDefault(g => g.Value.Contains(seatNo)).Key;
        }

       
        public static List<int> GetSeatsInSameGroup(int seatNo)
        {
            var group = GetGroupBySeat(seatNo);
            if (group == null) return new List<int>();
            return SeatGroups[group];
        }
    }


}

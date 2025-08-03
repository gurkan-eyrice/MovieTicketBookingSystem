using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieTicketBooking.DAL.Entities
{
    public class Seat
    {
        public int Id { get; set; }
        public string Row { get; set; }
        public int Column { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieTicketBooking.DAL.Entities
{
    public class Reservation
    {
        public int ReservationId { get; set; }
        public int MovieId { get; set; }
        public virtual Movie Movie { get; set; } = null;
        public DateTime Date { get; set; }
        public TimeSpan Time { get; set; }
        public int SeatId { get; set; }
        public virtual Seat Seat { get; set; } = null;
        public int UserId { get; set; }
        public virtual User User { get; set; } = null;
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieTicketBooking.DAL.Entities
{
    public class Movie
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string ImgUrl { get; set; } // Film resminin URL'si
        public int? GenreId { get; set; }
        public virtual Genre Genre { get; set; } = null;
        public string Duration { get; set; } // Dakika cinsinden
        public string Description { get; set; }
        public DateTime EndDate { get; set; } // Filmin vizyondan kalkacağı tarih
        public bool IsActive { get; set; } // Film aktif mi (vizyonda mı?)
        
    }
}

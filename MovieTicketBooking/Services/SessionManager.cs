using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieTicketBooking.Services
{
    public static class SessionManager
    {
        public static int UserId { get; set; }
        public static string UserName { get; set; }
        public static bool IsAuthenticated { get; set; } = false;

        public static void SetUser(int userId, string userName)
        {
            UserId = userId;
            UserName = userName;
            IsAuthenticated = true;
        }

        public static void Logout()
        {
            UserId = 0;
            UserName = string.Empty;
            IsAuthenticated = false;
        }
    }

}

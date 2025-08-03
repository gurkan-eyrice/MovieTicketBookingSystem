using MovieTicketBooking.DAL.Context;
using MovieTicketBooking.DAL.Entities;
using MovieTicketBooking.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;

namespace MovieTicketBooking
{
    public partial class FrmSelectSeat : Form
    {
        private string selectedDay;
        private string selectedTime;
        private int movieId;
        private int totalPrice = 0; // Toplam fiyatı tutacak değişken
        private List<int> selectedSeatIds = new List<int>();
        private List<Seat> userselectedSeats = new List<Seat>();
        private List<Seat> userremovedSeats = new List<Seat>();
        private Button cancelButton = new Button();
        public FrmSelectSeat(string day, string time, int movieId)
        {
            InitializeComponent();
            selectedDay = day;
            selectedTime = time;
            this.movieId = movieId;
        }

        AppDbContext context = new AppDbContext();

        private async void FrmSelectSeat_Load(object sender, EventArgs e)
        {
            await GetSeatsInDatabase();
            AddTotalPriceLabel();
            if(userselectedSeats.Count != 0)
            {
                DisplayUserSelectedSeats();
                AddCancelButton();
            }
            AddCurtainEffect();
        }

        private async Task GetSeatsInDatabase()
        {
            // Tarih ve saat bilgisini DateTime ve TimeSpan türüne çeviriyoruz
            DateTime selectedDateTime = DateTime.Parse(selectedDay);  // Seçilen günü DateTime olarak alıyoruz
            TimeSpan selectedTimeSpan = TimeSpan.Parse(selectedTime); // Seçilen saati TimeSpan olarak alıyoruz

            // Daha önce alınan koltuklar
            userselectedSeats = context.Reservations
                .Where(r => r.UserId == SessionManager.UserId && r.MovieId == movieId && r.Date == selectedDateTime && r.Time == selectedTimeSpan)
                .Select(r => r.Seat)
                .ToList();

            // Veritabanından koltukları al
            var seats = context.Seats.OrderBy(s => s.Row).ThenBy(s => s.Column).ToList();

            int buttonWidth = 43;
            int buttonHeight = 43;
       
            foreach (var seat in seats)
            {
                // Koltuk zaten rezerve edilmişse ve belirtilen film, gün ve saat için, o zaman tıklanamaz
                var isSeatReserved = context.Reservations
                    .Any(r => r.SeatId == seat.Id
                              && r.MovieId == movieId
                              && r.Date == selectedDateTime
                              && r.Time == selectedTimeSpan);

                Button seatButton = new Button();
                seatButton.Width = buttonWidth;
                seatButton.Height = buttonHeight;
                seatButton.Text = $"{seat.Row}{seat.Column}";
                seatButton.FlatStyle = FlatStyle.Flat;

                // Koltuk durumu kontrolü
                if (isSeatReserved)
                {
                    seatButton.BackColor = Color.Gray; // Rezerve edilmiş koltuklar gri olur
                    seatButton.Enabled = false; // Rezerve edilmiş koltuklar tıklanamaz
                }
                else
                {
                    seatButton.BackColor = Color.LightGreen; // Boş koltuklar yeşil olur
                    seatButton.Click += (s, e) =>
                    {
                        // Koltuk zaten seçili ise, seçimden kaldır
                        if (selectedSeatIds.Contains(seat.Id))
                        {
                            selectedSeatIds.Remove(seat.Id);
                            totalPrice -= 200; // Seçilen koltuktan fiyatı düşüyoruz
                            seatButton.BackColor = Color.LightGreen; // Seçili olmayan koltuk rengi
                        }
                        else
                        {
                            selectedSeatIds.Add(seat.Id);
                            totalPrice += 200; // Seçilen koltuk için fiyatı artırıyoruz
                            seatButton.BackColor = Color.Orange; // Seçilen koltuk rengi
                        }

                        // Toplam fiyatı ekrana yazdırıyoruz
                        lblTotalPrice.Text = $"Total Price: {totalPrice} TL"; // label'ın text'ini güncelliyoruz
                    };
                }

                // Koltuğu FlowLayoutPanel'e ekle
                flowLayoutPanel1.Controls.Add(seatButton);
            }

            // Satın al butonunu ekliyoruz
            btnBuyTicket = new Button();
            btnBuyTicket.Text = "Buy Ticket";
            btnBuyTicket.Width = 150;
            btnBuyTicket.Height = 50;
            btnBuyTicket.BackColor = Color.DarkOrange;
            btnBuyTicket.ForeColor = Color.White;
            btnBuyTicket.FlatStyle = FlatStyle.Flat;

            btnBuyTicket.Click += BtnBuyTicket_Click;

            flowLayoutPanel1.Controls.Add(btnBuyTicket);
        }
        private Button btnBuyTicket;
        private void BtnBuyTicket_Click(object sender, EventArgs e)
        {
            if (selectedSeatIds.Count == 0)
            {
                MessageBox.Show("Please select one or more seats.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Koltukları rezervasyon yapıyoruz
            foreach (var seatId in selectedSeatIds)
            {
                var seat = context.Seats.FirstOrDefault(s => s.Id == seatId);
                if (seat != null)
                {
                    var reservation = new Reservation
                    {
                        MovieId = movieId,
                        Date = DateTime.Parse(selectedDay),  // Seçilen günü alıyoruz
                        Time = TimeSpan.Parse(selectedTime), // Seçilen saati alıyoruz
                        SeatId = seat.Id,
                        UserId = SessionManager.UserId
                    };

                    // Reservation tablosuna ekliyoruz
                    context.Reservations.Add(reservation);
                }
            }

            // Değişiklikleri kaydet
            context.SaveChanges();

            MessageBox.Show("The selected seat(s) have been successfully reserved!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Form'u yeniden açmak için:
            this.Hide();
            FrmSelectSeat newForm = new FrmSelectSeat(selectedDay, selectedTime, movieId);
            newForm.Show();
            this.Close();
        }

        // Total Fiyatı gösterecek label'ı ekliyoruz
        private void AddTotalPriceLabel()
        {
            lblTotalPrice = new Label();
            lblTotalPrice.Location = new Point(10, 10);
            lblTotalPrice.Text = $"Total Price: {totalPrice} TL";
            lblTotalPrice.Font = new Font("Arial", 12);
            lblTotalPrice.Size = new Size(250, 30);
            flowLayoutPanel1.Controls.Add(lblTotalPrice);
        }

        private Label lblTotalPrice; // Toplam fiyatı gösterecek label

        private async void DisplayUserSelectedSeats()
        {
            Label lblBlank = new Label();
            Label lblBlank2 = new Label();
            Label lblBlank3= new Label();
            Label lblUserSeats = new Label();
            lblUserSeats.Text = "Your Seats:";
            lblUserSeats.Font = new Font("Arial", 12);
            lblUserSeats.AutoSize = true;
            lblUserSeats.Top = btnBuyTicket.Bottom + 10;
            flowLayoutPanel1.Controls.Add(lblBlank);
            flowLayoutPanel1.Controls.Add(lblBlank2);
            flowLayoutPanel1.Controls.Add(lblBlank3);
            flowLayoutPanel1.Controls.Add(lblUserSeats);

            int buttonWidth = 43;
            int buttonHeight = 43;

            foreach (var seat in userselectedSeats)
            {
                Button seatButton = new Button();
                seatButton.Width = buttonWidth;
                seatButton.Height = buttonHeight;
                seatButton.Text = $"{seat.Row}{seat.Column}";
                seatButton.FlatStyle = FlatStyle.Flat;
                seatButton.BackColor = Color.Red; // Boş koltuklar yeşil olur
                seatButton.Click += (s, e) =>
                {
                    // Koltuk zaten seçili ise, seçimden kaldır
                    if (userremovedSeats.Contains(seat))
                    {
                        userremovedSeats.Remove(seat);
                        seatButton.BackColor = Color.Red; // Seçili olmayan koltuk rengi
                    }
                    else
                    {
                        userremovedSeats.Add(seat);
                        seatButton.BackColor = Color.Orange; // Seçilen koltuk rengi
                    }
                };
                // Koltuğu FlowLayoutPanel'e ekle
                flowLayoutPanel1.Controls.Add(seatButton);
            }
        }

        private void AddCancelButton()
        {
            cancelButton.Text = "Cancel";
            cancelButton.Width = 100;
            cancelButton.Height = 40;
            cancelButton.BackColor = Color.DarkRed;
            cancelButton.ForeColor = Color.White;
            cancelButton.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            cancelButton.Click += async (s, e) => await CancelSelectedSeats();

            cancelButton.Top = lblTotalPrice.Bottom + 20;
            cancelButton.Left = 20;

            flowLayoutPanel1.Controls.Add(cancelButton);
        }

        private async Task CancelSelectedSeats()
        {
            if (userremovedSeats.Count == 0)
            {
                MessageBox.Show("No seats selected for cancellation.");
                return;
            }

            DateTime date = DateTime.Parse(selectedDay);
            TimeSpan time = TimeSpan.Parse(selectedTime);

            DateTime movieDateTime = date.Date + time;
            DateTime now = DateTime.Now;

            // 🎯 Filmin başlamasına 10 dakikadan az kaldıysa iptale izin verme
            if (movieDateTime <= now.AddMinutes(10))
            {
                MessageBox.Show("Seats cannot be canceled as there are less than 10 minutes left before the movie starts.", "Cannot Cancel", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            foreach (var seat in userremovedSeats)
            {
                var reservation = context.Reservations.FirstOrDefault(r =>
                    r.UserId == SessionManager.UserId &&
                    r.MovieId == movieId &&
                    r.SeatId == seat.Id &&
                    r.Date == date &&
                    r.Time == time
                );

                if (reservation != null)
                {
                    context.Reservations.Remove(reservation);
                }
            }

            await context.SaveChangesAsync();

            MessageBox.Show("The selected seats have been successfully canceled.");

            // Form'u yeniden açmak için:
            this.Hide();
            FrmSelectSeat newForm = new FrmSelectSeat(selectedDay, selectedTime, movieId);
            newForm.Show();
            this.Close();
        }

        private void AddCurtainEffect()
        {

            // Sinema perdesi için özel bir Panel oluşturuyoruz
            var screenPanel = new Panel
            {
                Width = flowLayoutPanel1.Width - 40,
                Height = 80,
                BackColor = Color.Transparent,
                Margin = new Padding(10)
            };

            // Panelin çizim olayı
            screenPanel.Paint += (s, e) =>
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;

                // Yarım hilal şekli çizen bir path
                using (GraphicsPath path = new GraphicsPath())
                {
                    int width = screenPanel.Width;
                    int height = screenPanel.Height;

                    // Oval üst kısım
                    path.AddArc(0, 10, width, height, 0, 180); // Üst taraf oval olacak

                    // Alt kenarı düz çizgi
                    path.AddLine(0, height / 2, width, height / 2);

                    // Çizimi doldur
                    g.FillPath(new SolidBrush(Color.Gray), path);
                }

                // Sinema perdesi efekti için "ışık"
                using (LinearGradientBrush brush = new LinearGradientBrush(
                    new Rectangle(0, 0, screenPanel.Width, screenPanel.Height),
                    Color.DarkGray, Color.LightGray, LinearGradientMode.Vertical))
                {
                    g.FillRectangle(brush, 0, screenPanel.Height / 2, screenPanel.Width, 10);
                }

                // Sinema Perdesi Yazısı
                using (Font font = new Font("Arial", 14, FontStyle.Bold))
                using (SolidBrush brush = new SolidBrush(Color.White))
                {
                    string text = "CINEMA SCREEN";
                    SizeF textSize = g.MeasureString(text, font);
                    g.DrawString(text, font, brush, (screenPanel.Width - textSize.Width) / 2, screenPanel.Height / 2);
                }
            };
            flowLayoutPanel1.Controls.Add(screenPanel);
        }

    }
}

using MovieTicketBooking.DAL.Context;
using MovieTicketBooking.DAL.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MovieTicketBooking
{
    public partial class FrmMovieDetails : Form
    {
        public int MovieId { get; set; }
        public FrmMovieDetails(int movieId)
        {
            InitializeComponent();
            MovieId = movieId;
        }

        AppDbContext context = new AppDbContext();

        private async void FrmMovieDetails_Load(object sender, EventArgs e)
        {
            // Üstteki geniş sinema fotoğrafı
            string baseDirectoryy = Path.GetFullPath(Path.Combine(Application.StartupPath, @"..\..\"));

            // Logo ve Sinema Adı için Panel
            var headerPanel = new Panel
            {
                Width = flowLayoutPanel1.Width,
                Height = 80,
            };

            // Logo Resmi
            var logoPictureBox = new PictureBox
            {
                Image = Image.FromFile(Path.Combine(baseDirectoryy, "Images", "cinema_logo.jpg")),
                SizeMode = PictureBoxSizeMode.StretchImage,
                Width = 80,
                Height = 60,
                Left = 10,
                Top = 10
            };
            headerPanel.Controls.Add(logoPictureBox);

            // Sinema Adı (WatchMovie)
            var lblCinemaName = new Label
            {
                Text = "WatchMovie",
                Font = new Font("Arial", 18, FontStyle.Bold),
                ForeColor = Color.Black,
                Left = logoPictureBox.Right + 10,
                Top = 20,
                AutoSize = true
            };
            headerPanel.Controls.Add(lblCinemaName);

            // Paneli FlowLayoutPanel'e ekleme
            flowLayoutPanel1.Controls.Add(headerPanel);

            // ======= KIRMIZI ALAN =======
            var redAreaPanel = new Panel
            {
                Width = flowLayoutPanel1.Width,
                Height = 40, // Çizgiler arasındaki kırmızı alanın yüksekliği
                BackColor = Color.Red,  // Kırmızı renk
                Margin = new Padding(0, 20, 0, 20)  // Üst ve alt boşluk olmadan
            };
            flowLayoutPanel1.Controls.Add(redAreaPanel);

            // MovieId'ye göre film verisi
            var movie = context.Movies
                   .Include(m => m.Genre) // Genre özelliğini de dahil
                   .FirstOrDefault(m => m.Id == MovieId);

            if (movie == null)
            {
                MessageBox.Show("Movie not found.");
                return;
            }

            // Panel oluşturuyoruz
            var panel = new Panel
            {
                Size = new Size(1200, 1200), // Panel boyutunu ayarlıyoruz
                Location = new Point(0, 0),
                AutoScroll = true, // Panel içinde kaydırma çubuğu eklemek için
            };

            this.Controls.Add(panel); // Paneli forma ekliyoruz

            // Film adı
            var lblTitle = new Label
            {
                Text = movie.Title,
                Font = new Font("Arial", 16, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft, // Soldan hizalama
                Width = 500,
                Height = 40
            };
            lblTitle.Top = 20;
            lblTitle.Left = 20; // Sol kenara hizalama
            panel.Controls.Add(lblTitle); // Panelin içine ekleme

            // Film süresi
            var lblDuration = new Label
            {
                Text = $"Duration: {movie.Duration} min",
                Font = new Font("Arial", 12),
                Width = 500,
                Height = 30
            };
            lblDuration.Top = lblTitle.Bottom + 10;
            lblDuration.Left = 20; // Sol kenara hizalama
            panel.Controls.Add(lblDuration);

            // Film resmi
            var pictureBox = new PictureBox
            {
                SizeMode = PictureBoxSizeMode.StretchImage,
                Width = 150,
                Height = 200,
            };
            pictureBox.Top = lblDuration.Bottom + 10;
            pictureBox.Left = 20; // Sol kenara hizalama
            string imgUrl = movie.ImgUrl;

            // Proje kök dizininden doğru yolu oluşturuyoruz
            // Proje kök dizinine doğru yolu alıyoruz
            string baseDirectory = Path.GetFullPath(Path.Combine(Application.StartupPath, @"..\..\"));

            // Resmin tam yolunu oluşturuyoruz
            string imagePath = Path.Combine(baseDirectory, "Images", movie.ImgUrl);

            // Dosya yolunun geçerli olup olmadığını kontrol ediyoruz
            pictureBox.Load(imagePath);
            panel.Controls.Add(pictureBox);

            var genreName = context.Genres.FirstOrDefault(g => g.GenreId == movie.GenreId)?.Name ?? "Unknown Genre";

            // Film türü
            var lblGenre = new Label
            {
                Text = $"Genre: {genreName}",
                Font = new Font("Arial", 12),
                Width = 250, // Genişlik
                Height = 30
            };
            lblGenre.Top = pictureBox.Top; // Resmin üst hizasında
            lblGenre.Left = pictureBox.Right + 10; // Resmin sağında, biraz boşluk bırakıyoruz
            panel.Controls.Add(lblGenre);

            // Film açıklaması
            var lblDescription = new Label
            {
                Text = movie.Description,
                Font = new Font("Arial", 10),
                Width = 600, // Genişlik
                Height = 100,
                TextAlign = ContentAlignment.TopLeft,
                AutoSize = false
            };
            lblDescription.Top = lblGenre.Bottom + 10;
            lblDescription.Left = pictureBox.Right + 10; // Resmin sağında, biraz boşluk bırakıyoruz
            panel.Controls.Add(lblDescription);


            // Seanslar
            var lblShowtimes = new Label
            {
                Text = "Showtimes",
                Font = new Font("Arial", 14, FontStyle.Bold),
                Width = 500,
                Height = 30
            };
            lblShowtimes.Top = pictureBox.Bottom + 30;
            lblShowtimes.Left = 20; // Sol kenara hizalama
            panel.Controls.Add(lblShowtimes);

            // Günler ComboBox
            var daysComboBox = new ComboBox
            {
                Width = 250,
                Height = 35,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Arial", 12, FontStyle.Bold),
                ForeColor = Color.DarkBlue,
                BackColor = Color.White,
                FlatStyle = FlatStyle.Flat // Düz görünüm
            };

            // Bugünün tarihini al
            DateTime today = DateTime.Today;
            DateTime endDate = movie.EndDate;
            int maxDays = (endDate >= today.AddDays(5)) ? 5 : (endDate - today).Days;
            for (int i = 0; i <= maxDays; i++) // Bugün + sonraki 4 gün = toplam 5 gün
            {
                string dayName = (i == 0) ? "Today" : today.AddDays(i).ToString("dddd", new System.Globalization.CultureInfo("en-US"));
                daysComboBox.Items.Add(dayName);
            }

            // İlk elemanı seçili hale getir
            daysComboBox.SelectedIndex = 0;

            // Konumlandırma
            daysComboBox.Top = lblShowtimes.Bottom + 15; // Daha fazla boşluk
            daysComboBox.Left = 20; // Ortalamak için

            // Panel içine ekle
            panel.Controls.Add(daysComboBox);

            // Saatler ComboBox
            var hoursComboBox = new ComboBox
            {
                Width = 250,
                Height = 35,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Arial", 12, FontStyle.Bold),
                ForeColor = Color.DarkBlue,
                BackColor = Color.White,
                FlatStyle = FlatStyle.Flat // Düz görünüm
            };

            void UpdateHours()
            {
                hoursComboBox.Items.Clear(); // Önce saatleri temizle
                DateTime now = DateTime.Now;

                // Mevcut saatleri belirle
                List<string> allHours = new List<string> { "10:00", "14:00", "18:00", "21:00" };

                if (daysComboBox.SelectedIndex == 0) // Eğer "Bugün" seçiliyse
                {
                    // Şu anki saate göre filtreleme yap
                    allHours = allHours.Where(time =>
                    {
                        DateTime hour = DateTime.Parse(time);
                        return hour.TimeOfDay > now.TimeOfDay; // Geçmiş saatleri çıkar
                    }).ToList();
                }

                // Eğer tüm saatler çıkarıldıysa, yine de kullanıcıya gösterilecek en az 1 seçenek koyalım
                if (allHours.Count == 0)
                {
                    allHours.Add("No showtimes available for today");
                }

                // Filtrelenmiş saatleri ekleyelim
                foreach (var hour in allHours)
                {
                    hoursComboBox.Items.Add(hour);
                }

                hoursComboBox.SelectedIndex = 0;
            }

            // Gün değiştiğinde saatleri güncelle
            daysComboBox.SelectedIndexChanged += (s, ev) => UpdateHours();

            hoursComboBox.Top = daysComboBox.Bottom + 15;
            hoursComboBox.Left = 20;
            panel.Controls.Add(hoursComboBox);

            // İlk başta saatleri yükle
            UpdateHours();

            // Seçim yapabilmesi için bir buton
            var btnSelect = new Button
            {
                Text = "Get Selected Showtime",
                Width = 500,
                Height = 40,
                BackColor = Color.DarkOrange,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnSelect.Top = hoursComboBox.Bottom + 10;
            btnSelect.Left = 20; // Sol kenara hizalama

            btnSelect.Click += (s, args) =>
            {
                // Seçilen günü string olarak alıyoruz
                string selectedDayString = daysComboBox.SelectedItem.ToString();

                // Eğer "Bugün" seçildiyse, o günü alıyoruz
                DateTime selectedDate;
                if (selectedDayString == "Today")
                {
                    selectedDate = DateTime.Today;  // Bugünün tarihi
                }
                else
                {
                    // Diğer günler için seçilen tarihi alıyoruz
                    CultureInfo culture = new CultureInfo("tr-TR");
                    int todayDayOfWeek = (int)today.DayOfWeek;
                    int selectedDayOfWeek = (int)Enum.Parse(typeof(DayOfWeek), culture.DateTimeFormat.DayNames.ToList().IndexOf(selectedDayString).ToString());

                    int daysUntilSelected = (selectedDayOfWeek - todayDayOfWeek + 7) % 7;
                    selectedDate = today.AddDays(daysUntilSelected);
                }
                string selectedTime = hoursComboBox.SelectedItem.ToString();

                // MovieId'yi de Form3'e gönderiyoruz
                FrmSelectSeat selectSeat = new FrmSelectSeat(selectedDate.ToString("yyyy-MM-dd"), selectedTime, MovieId);
                selectSeat.Show();
            };

            panel.Controls.Add(btnSelect);
            flowLayoutPanel1.Controls.Add(panel);
        }
    }
}

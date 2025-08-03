using MovieTicketBooking.DAL.Context;
using MovieTicketBooking.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MovieTicketBooking
{
    public partial class FrmMovies : Form
    {
        public FrmMovies()
        {
            InitializeComponent();
        }

        AppDbContext context = new AppDbContext();

        private void FrmMovies_Load(object sender, EventArgs e)
        {
            // Üstteki geniş sinema fotoğrafı
            string baseDirectoryy = Path.GetFullPath(Path.Combine(Application.StartupPath, @"..\..\"));

            // Banner resmi için:
            var bannerPictureBox = new PictureBox
            {
                Image = Image.FromFile(Path.Combine(baseDirectoryy, "Images", "mainPicture.jpg")),
                SizeMode = PictureBoxSizeMode.StretchImage,
                Width = flowLayoutPanel1.Width,
                Height = 200
            };
            flowLayoutPanel1.Controls.Add(bannerPictureBox);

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

            // Paneli FlowLayoutPanel'e ekleyelim
            flowLayoutPanel1.Controls.Add(headerPanel);

            // Kullanıcının ismini gösteren label
            var lblUserName = new Label
            {
                Text = $"Welcome, {SessionManager.UserName}",
                Font = new Font("Arial", 12, FontStyle.Bold),
                ForeColor = Color.Black,
                AutoSize = true
            };
            headerPanel.Controls.Add(lblUserName);

            // Logout butonu
            var btnLogout = new Button
            {
                Text = "Log Out",
                Font = new Font("Arial", 10, FontStyle.Bold),
                BackColor = Color.LightCoral,
                ForeColor = Color.White,
                Width = 100,
                Height = 30
            };

            // Kullanıcı adı label'ının sağ tarafına butonu yerleştir
            lblUserName.Location = new Point(flowLayoutPanel1.Width - lblUserName.Width - btnLogout.Width - 20, 30);
            btnLogout.Location = new Point(lblUserName.Right + 10, 25);

            btnLogout.Click += (s, t) =>
            {
                // Kullanıcı bilgilerini sıfırla
                SessionManager.IsAuthenticated = false;
                SessionManager.UserName = "";
                SessionManager.UserId = 0;

                // Login ekranına yönlendir
                FrmLogin loginForm = new FrmLogin();
                loginForm.Show();

                // Şu anki formu kapat
                Form activeForm = Application.OpenForms["FrmMovies"]; // Ana formun adını kullan
                if (activeForm != null)
                {
                    activeForm.Close();
                }
            };

            headerPanel.Controls.Add(btnLogout);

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

            //Başlık
            var lblHeader = new Label
            {
                Text = "MOVIES IN THEATERS",
                Width = flowLayoutPanel1.Width,
                Height = 40,
                Font = new Font("Arial", 16, FontStyle.Bold),
                ForeColor = Color.Black
            };

            // FlowLayoutPanel içine başlığı ekleme
            flowLayoutPanel1.Controls.Add(lblHeader);

            var movies = context.Movies
                .Where(m => m.IsActive && m.EndDate >= DateTime.Today)
                .ToList();

            foreach (var movie in movies)
            {
                // Panel oluşturuyoruz
                var moviePanel = new Panel
                {
                    Width = 250,
                    Height = 350,  // Panel yüksekliği
                    BorderStyle = BorderStyle.FixedSingle,
                    Padding = new Padding(10),
                    Margin = new Padding(10)
                };

                // Film resmi ekliyoruz
                var pictureBox = new PictureBox
                {
                    SizeMode = PictureBoxSizeMode.StretchImage,
                    Width = 250,
                    Height = 200
                };

                // Veritabanındaki imgUrl'yi alıyoruz
                string imgUrl = movie.ImgUrl;
                pictureBox.Load(imgUrl);


                // Resmi panelde göster
                moviePanel.Controls.Add(pictureBox);


                // Film adı etiketi
                var lblTitle = new Label
                {
                    Text = movie.Title,
                    Width = 230,
                    Height = 20,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Font = new Font("Arial", 12, FontStyle.Bold)
                };
                lblTitle.Top = pictureBox.Bottom + 10;  // Resmin altına ekliyoruz
                moviePanel.Controls.Add(lblTitle);

                // Vizyon bitiş tarihi etiketi
                var startDate = DateTime.Today;  // Bugünün tarihi
                var endDate = movie.EndDate;     // Filmin EndDate'i

                // Ay ismini alıyoruz
                string monthName = startDate.ToString("MMMM", new CultureInfo("en-US"));

                // Günleri almak için bir liste oluşturuyoruz
                var daysInRange = new List<string>();
                int maxDays = 5;  // En fazla 5 gün göstereceğiz
                for (var date = startDate; date <= endDate && daysInRange.Count < maxDays; date = date.AddDays(1))
                {
                    // Listeye o günün tarihini ekliyoruz
                    daysInRange.Add(date.ToString("dd"));
                }

                // Etikette tüm günleri gösterecek şekilde ayarlıyoruz
                var lblShowtimes = new Label
                {
                    Text = $"{monthName}: " + string.Join(" | ", daysInRange),  // Ay ismini ekliyoruz ve günleri '|' ile ayırıyoruz
                    Width = 230,
                    Height = 30,  // Yüksekliği azaltıyoruz çünkü artık tek satırda olacak
                    TextAlign = ContentAlignment.MiddleCenter,  // Bilgiler ortalanmış
                    Font = new Font("Arial", 10)
                };
                lblShowtimes.Top = lblTitle.Bottom + 10;  // Film adı etiketinin altına ekliyoruz
                moviePanel.Controls.Add(lblShowtimes);

                var genreName = context.Genres.FirstOrDefault(g => g.GenreId == movie.GenreId)?.Name ?? "Unknown Genre";

                // Film türü etiketi
                var lblGenre = new Label
                {
                    Text = $"Genre: {genreName}",
                    Width = 230,
                    Height = 20,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Font = new Font("Arial", 10)
                };
                lblGenre.Top = lblShowtimes.Bottom + 10;  // Günler listesinin altına ekleme
                moviePanel.Controls.Add(lblGenre);

                // Satın al butonu
                var btnBuyTicket = new Button
                {
                    Text = "Buy Ticket",
                    Width = 230,
                    Height = 30,
                    BackColor = Color.DarkOrange,
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat
                };
                btnBuyTicket.Top = lblGenre.Bottom + 10;  // Tür etiketinin altına ekleme
                btnBuyTicket.Left = 10;

                btnBuyTicket.Click += (s, args) =>
                {
                    // MovieId'yi alıyoruz
                    int movieId = movie.Id;

                    // Form2'yi movieId ile açıyoruz
                    FrmMovieDetails movieDetails = new FrmMovieDetails(movieId);
                    movieDetails.Show();  // Form2'yi gösteriyoruz
                };

                // Paneli formumuza ekliyoruz
                moviePanel.Controls.Add(btnBuyTicket);

                // Paneli flowLayoutPanel1'e ekliyoruz
                flowLayoutPanel1.Controls.Add(moviePanel);

            }
        }
    }
}

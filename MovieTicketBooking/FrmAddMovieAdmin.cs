using MovieTicketBooking.DAL.Context;
using MovieTicketBooking.DAL.Entities;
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
    public partial class FrmAddMovieAdmin : Form
    {
        public FrmAddMovieAdmin()
        {
            InitializeComponent();
        }

        AppDbContext context = new AppDbContext();

        void GenreList()
        {
            // 📌 Genre tablosundan verileri çekelim
            var genres = context.Genres
                .Select(g => new { g.GenreId, g.Name }) // Id ve Name al
                .ToList();

            // 📌 ComboBox'a bağla
            cmbGenre.DataSource = genres;
            cmbGenre.DisplayMember = "Name";  // Kullanıcıya gözükecek alan
            cmbGenre.ValueMember = "GenreId";      // Arka planda tutulacak değer

            // 📌 Varsayılan olarak ilk öğeyi seçelim (isteğe bağlı)
            if (cmbGenre.Items.Count > 0)
            {
                cmbGenre.SelectedIndex = 0;
            }
        }

        private void FrmAddMovieAdmin_Load(object sender, EventArgs e)
        {
            GenreList();
        }

        private void ListMovies()
        {
            dataGridView1.CellClick -= DataGridView_CellClick;
            // Önce eski sütunları temizleyelim (Tekrar buton eklenmesini önler)
            dataGridView1.Columns.Clear();

            // Verileri çekelim
            var movies = context.Movies
                .Select(m => new
                {
                    m.Id,
                    m.Title,
                    Genre = m.Genre.Name,
                    m.Duration,
                    m.EndDate,
                    m.IsActive,
                    m.Description // Açıklama saklanıyor ama DataGridView'de gösterilmiyor
                })
                .ToList();

            // DataGridView'e verileri aktaralım
            dataGridView1.DataSource = movies;

            // Açıklama sütununu gizle (Görünmesini istemiyoruz)
            dataGridView1.Columns["Description"].Visible = false;

            // "Detayları Gör" butonu ekleyelim
            DataGridViewButtonColumn btnColumn = new DataGridViewButtonColumn
            {
                Name = "Details",
                HeaderText = "Details",
                Text = "See Details",
                UseColumnTextForButtonValue = true,
                Width = 100
            };

            dataGridView1.Columns.Add(btnColumn);

            // Buton tıklanınca açıklamayı göster
            dataGridView1.CellClick += DataGridView_CellClick;
        }


        private void btnList_Click(object sender, EventArgs e)
        {
            ListMovies();
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            try
            {
                // 📌 Resmi kaydetme işlemi
                string projectDirectory = Directory.GetParent(Directory.GetCurrentDirectory()).Parent.Parent.FullName;
                string saveDirectory = Path.Combine(projectDirectory, "MovieTicketBooking", "Images");

                if (!Directory.Exists(saveDirectory))
                {
                    Directory.CreateDirectory(saveDirectory);
                }

                // Resmin adı ve hedef yolu
                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(pictureBox1.Tag?.ToString());
                string savePath = Path.Combine(saveDirectory, fileName);

                int genreId = int.Parse(cmbGenre.SelectedValue.ToString());
                string name = txtName.Text;
                string imgUrl = savePath;
                string duration = txtDuration.Text;
                string endDate = mskEndDate.Text;
                string description = txtDescription.Text;
                bool isActive = rdbActive.Checked;

                // 📌 Validasyon (Eksik alan kontrolü)
                if (string.IsNullOrWhiteSpace(name) ||
                    string.IsNullOrWhiteSpace(duration) ||
                    string.IsNullOrWhiteSpace(description) ||
                    string.IsNullOrWhiteSpace(imgUrl) ||
                    (mskEndDate.Text != " __.__.____" && !DateTime.TryParseExact(mskEndDate.Text, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedDate)))
                {
                    MessageBox.Show("Please fill in all fields!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 📌 Yeni Movie nesnesi oluştur
                Movie newMovie = new Movie
                {
                    Title = name,
                    GenreId = genreId,
                    ImgUrl = imgUrl,
                    Duration = duration,
                    EndDate = DateTime.Parse(endDate),
                    Description = description,
                    IsActive = isActive
                };

                // 📌 Veritabanına ekle
                context.Movies.Add(newMovie);
                context.SaveChanges();
                MessageBox.Show("Movie added successfully!", "Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Resmi hedef dizine kopyala
                File.Copy(pictureBox1.Tag?.ToString(), savePath, true);

                pictureBox1.Image = null;

                ListMovies();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void selectImage_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
                openFileDialog.Title = "Choose an Image";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string selectedPath = openFileDialog.FileName; // Seçilen resmin yolu

                    // Resmin yolunu PictureBox'ın Tag alanında saklayalım
                    pictureBox1.Tag = selectedPath;

                    // Seçilen resmi PictureBox'ta gösterelim
                    pictureBox1.Image = Image.FromFile(selectedPath);
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtMovieId.Text))
            {
                int movieId = int.Parse(txtMovieId.Text);

                // Film veritabanından bul
                var movieToDelete = context.Movies.FirstOrDefault(m => m.Id == movieId);

                if (movieToDelete != null)
                {
                    // Eğer filme ait resim varsa, dosyayı sil
                    if (!string.IsNullOrEmpty(movieToDelete.ImgUrl) && File.Exists(movieToDelete.ImgUrl))
                    {
                        File.Delete(movieToDelete.ImgUrl);
                    }
                    // Filmi sil
                    context.Movies.Remove(movieToDelete);
                    context.SaveChanges();

                    MessageBox.Show("Movie deleted successfully!", "Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    ListMovies();
                }
                else
                {
                    MessageBox.Show("The selected movie was not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Please select a movie to delete.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void DataGridView_CellClick(object sender, DataGridViewCellEventArgs args)
        {
            if (args.ColumnIndex == dataGridView1.Columns["Details"].Index && args.RowIndex >= 0)
            {
                string description = dataGridView1.Rows[args.RowIndex].Cells["Description"].Value.ToString();
                MessageBox.Show(description, "Movie Description", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnAddGenre_Click(object sender, EventArgs e)
        {
            FrmAdminAddGenre addgenreForm = new FrmAdminAddGenre();
            addgenreForm.Show();
            this.Close();
        }

        private void btnLogOut_Click(object sender, EventArgs e)
        {
            // Kullanıcı bilgilerini sıfırla
            SessionManager.IsAuthenticated = false;
            SessionManager.UserName = "";
            SessionManager.UserId = 0;

            // Login ekranına yönlendir
            FrmLogin loginForm = new FrmLogin();
            loginForm.Show();

            // Şu anki formu kapat
            Form activeForm = Application.OpenForms["FrmAddMovieAdmin"]; // Ana formun adını kullan
            if (activeForm != null)
            {
                activeForm.Close();
            }
        }

        private void btnUpdate_Click_1(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtMovieId.Text))
            {
                int movieId = int.Parse(txtMovieId.Text);

                // Film veritabanından bul
                var movieToUpdate = context.Movies.FirstOrDefault(m => m.Id == movieId);

                if (movieToUpdate != null)
                {
                    // Eğer yeni bir resim seçildiyse, eski resmi sil ve yeni resmi kaydet

                    if (!string.IsNullOrEmpty(pictureBox1.Tag?.ToString()))
                    {
                        string imgUrl = movieToUpdate.ImgUrl;
                        File.Delete(imgUrl); // Eski resmi sil
                    }
                    if (pictureBox1.Image != null) // Yeni bir resim seçildiyse
                    {
                        // 📌 Resmi kaydetme işlemi
                        string projectDirectory = Directory.GetParent(Directory.GetCurrentDirectory()).Parent.Parent.FullName;
                        string saveDirectory = Path.Combine(projectDirectory, "MovieTicketBooking", "Images");

                        if (!Directory.Exists(saveDirectory))
                        {
                            Directory.CreateDirectory(saveDirectory);
                        }

                        // Resmin adı ve hedef yolu
                        string fileName = Guid.NewGuid().ToString() + Path.GetExtension(pictureBox1.Tag?.ToString());
                        string savePath = Path.Combine(saveDirectory, fileName);

                        movieToUpdate.ImgUrl = savePath;

                        File.Copy(pictureBox1.Tag?.ToString(), savePath, true);
                    }

                    if (!string.IsNullOrWhiteSpace(txtName.Text)) movieToUpdate.Title = txtName.Text;
                    if (!string.IsNullOrWhiteSpace(txtDuration.Text)) movieToUpdate.Duration = txtDuration.Text;
                    if (mskEndDate.Text != " __.__.____" && DateTime.TryParseExact(mskEndDate.Text, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedDate)) movieToUpdate.EndDate = DateTime.Parse(mskEndDate.Text);
                    if (!string.IsNullOrWhiteSpace(txtDescription.Text)) movieToUpdate.Description = txtDescription.Text;
                    if (cmbGenre.SelectedValue != null) movieToUpdate.GenreId = int.Parse(cmbGenre.SelectedValue.ToString());
                    if (rdbActive.Checked)
                        movieToUpdate.IsActive = true;
                    else if (rdbPassive.Checked)
                        movieToUpdate.IsActive = false;

                    context.SaveChanges();

                    MessageBox.Show("Movie Updated successfully!", "Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    pictureBox1.Image = null;

                    ListMovies();
                }
                else
                {
                    MessageBox.Show("The selected movie was not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Please select a movie to update.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSearch_Click_1(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtName.Text))
            {
                dataGridView1.CellClick -= DataGridView_CellClick;

                dataGridView1.Columns.Clear();

                var movies = context.Movies
                            .Where(m => m.Title.Contains(txtName.Text)) // Title alanında arama yapıyoruz
                            .Select(m => new
                            {
                                m.Id,
                                m.Title,
                                Genre = m.Genre.Name,
                                m.Duration,
                                m.EndDate,
                                m.IsActive,
                                m.Description // Açıklama saklanıyor ama DataGridView'de gösterilmiyor
                            })
                            .ToList();

                // DataGridView'e verileri aktaralım
                dataGridView1.DataSource = movies;

                // Açıklama sütununu gizle (Görünmesini istemiyoruz)
                dataGridView1.Columns["Description"].Visible = false;

                // "Detayları Gör" butonu ekleyelim
                DataGridViewButtonColumn btnColumn = new DataGridViewButtonColumn
                {
                    Name = "Details",
                    HeaderText = "Details",
                    Text = "See Details",
                    UseColumnTextForButtonValue = true,
                    Width = 100
                };

                dataGridView1.Columns.Add(btnColumn);

                // Buton tıklanınca açıklamayı göster
                dataGridView1.CellClick += DataGridView_CellClick;
            }
            else
            {
                MessageBox.Show("Please enter search term.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}

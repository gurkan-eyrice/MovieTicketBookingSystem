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
    public partial class FrmAdminAddGenre : Form
    {
        public FrmAdminAddGenre()
        {
            InitializeComponent();
        }

        AppDbContext context = new AppDbContext();

        private void btnMovieAdd_Click(object sender, EventArgs e)
        {
            FrmAddMovieAdmin adminForm = new FrmAddMovieAdmin();
            adminForm.Show();
            this.Close();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            // Kullanıcı bilgilerini sıfırla
            SessionManager.IsAuthenticated = false;
            SessionManager.UserName = "";
            SessionManager.UserId = 0;

            // Login ekranına yönlendir
            FrmLogin loginForm = new FrmLogin();
            loginForm.Show();

            // Şu anki formu kapat
            Form activeForm = Application.OpenForms["FrmAdminAddGenre"]; // Ana formun adını kullan
            if (activeForm != null)
            {
                activeForm.Close();
            }
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            try
            {
                string name = txtName.Text;
                if (string.IsNullOrWhiteSpace(name))
                {
                    MessageBox.Show("Please fill in all fields!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Genre genre = new Genre
                {
                    Name = name,
                };

                context.Genres.Add(genre);
                context.SaveChanges();
                MessageBox.Show("Genre successfully added!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ListGenres();
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtGenreId.Text))
            {
                int genreId = int.Parse(txtGenreId.Text);

                // Film veritabanından bul
                var genreToUpdate = context.Genres.FirstOrDefault(m => m.GenreId == genreId);

                if (genreToUpdate != null)
                {

                    if (!string.IsNullOrWhiteSpace(txtName.Text)) genreToUpdate.Name = txtName.Text;

                    context.SaveChanges();

                    MessageBox.Show("Genre successfully updated!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    ListGenres();
                }
                else
                {
                    MessageBox.Show("Selected Genre not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Please select a Genre to update.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ListGenres()
        {
            dataGridView1.Columns.Clear();

            // Verileri çekelim
            var genres = context.Genres
                .Select(g => new
                {
                    g.GenreId,
                    g.Name,
                })
                .ToList();

            // DataGridView'e verileri aktaralım
            dataGridView1.DataSource = genres;
        }

        private void btnList_Click(object sender, EventArgs e)
        {
            ListGenres();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtGenreId.Text))
            {
                int genreId = int.Parse(txtGenreId.Text);

                // Genre veritabanından bul
                var genreToDelete = context.Genres.FirstOrDefault(g => g.GenreId == genreId);

                if (genreToDelete != null)
                {
                    // Genre'yi kullanan filmlerin GenreId alanını NULL yap
                    var relatedMovies = context.Movies.Where(m => m.GenreId == genreId).ToList();
                    foreach (var movie in relatedMovies)
                    {
                        movie.GenreId = null;
                    }

                    // Değişiklikleri kaydet
                    context.SaveChanges();

                    // Genre sil
                    context.Genres.Remove(genreToDelete);
                    context.SaveChanges();

                    MessageBox.Show("Genre successfully deleted!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ListGenres();
                }
                else
                {
                    MessageBox.Show("Selected Genre not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Please select a Genre to delete.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtName.Text))
            {
                dataGridView1.Columns.Clear();

                var genres = context.Genres
                            .Where(g => g.Name.Contains(txtName.Text)) // Title alanında arama yapıyoruz
                            .Select(g => new
                            {
                                g.GenreId,
                                g.Name,
                            })
                            .ToList();

                // DataGridView'e verileri aktaralım
                dataGridView1.DataSource = genres;
            }
            else
            {
                MessageBox.Show("Please enter a search term.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}

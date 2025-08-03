using MovieTicketBooking.DAL.Context;
using MovieTicketBooking.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MovieTicketBooking
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
        }

        AppDbContext context = new AppDbContext();

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtpassword.Text))
            {
                MessageBox.Show("Username and Password cannot be empty!", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Veritabanında kullanıcı adıyla eşleşen kaydı bul
            var user = context.Users.FirstOrDefault(u => u.UserName == txtUsername.Text && u.Password == txtpassword.Text);

            if (user == null)
            {
                MessageBox.Show("User not found!", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            // Kullanıcı bilgilerini session'a kaydediyoruz
            SessionManager.SetUser(user.UserId, user.UserName);

            // Başarılı giriş
            MessageBox.Show("Login successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Eğer kullanıcı adı "admin" ise Admin Paneli aç
            if (txtUsername.Text == "Admin")  // Kullanıcı adı adminse
            {
                FrmAddMovieAdmin adminAddMoviePanel = new FrmAddMovieAdmin();
                adminAddMoviePanel.Show();
            }
            else
            {
                // Normal kullanıcı panelini aç
                FrmMovies mainForm = new FrmMovies();
                mainForm.Show();
            }

            // Giriş formunu kapat
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            txtUsername.Text = "";
            txtpassword.Text = "";
            txtUsername.Focus();
        }

        private void checkbxShowPas_CheckedChanged(object sender, EventArgs e)
        {
            txtpassword.PasswordChar = checkbxShowPas.Checked ? '\0' : '•';
        }

        private void label6_Click(object sender, EventArgs e)
        {
            new FrmRegister().Show();
            this.Hide();
        }
    }
}

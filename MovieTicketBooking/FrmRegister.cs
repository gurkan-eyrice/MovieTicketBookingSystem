using MovieTicketBooking.DAL.Context;
using MovieTicketBooking.DAL.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MovieTicketBooking
{
    public partial class FrmRegister : Form
    {
        public FrmRegister()
        {
            InitializeComponent();
        }

        AppDbContext context = new AppDbContext();

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) ||
            string.IsNullOrWhiteSpace(txtpassword.Text) ||
            string.IsNullOrWhiteSpace(txtComPassword.Text))
            {
                MessageBox.Show("Username and Password fields cannot be empty", "Registration Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return; // Hata varsa işlemi durdur
            }

            if (txtpassword.Text != txtComPassword.Text)
            {
                MessageBox.Show("Passwords do not match!", "Registration Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return; // İşlemi durdur
            }

            // Şifre uzunluğu ve karakter kontrolü
            if (txtpassword.Text.Length < 5)
            {
                MessageBox.Show("Password must be at least 5 characters long", "Registration Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Şifrede en az bir büyük harf ve bir küçük harf olmalı
            if (!txtpassword.Text.Any(char.IsUpper) || !txtpassword.Text.Any(char.IsLower))
            {
                MessageBox.Show("Password must contain at least one uppercase and one lowercase letter.", "Registration Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Username daha önce alınmış mı kontrolü
            var existingUser = context.Users.FirstOrDefault(u => u.UserName == txtUsername.Text);
            if (existingUser != null)
            {
                MessageBox.Show("Username is already taken, please choose another one.", "Registration Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return; // İşlemi durdur
            }

            // Kullanıcıyı oluştur ve şifreyi hash'le
            User newUser = new User
            {
                UserName = txtUsername.Text,
                Password = txtpassword.Text,
            };

            // Kullanıcıyı veritabanına ekle
            context.Users.Add(newUser);
            context.SaveChanges();

            // Formu temizle
            txtUsername.Text = "";
            txtpassword.Text = "";
            txtComPassword.Text = "";

            MessageBox.Show("Your Account has been Successfully Created", "Registration Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void checkbxShowPas_CheckedChanged(object sender, EventArgs e)
        {
            txtpassword.PasswordChar = checkbxShowPas.Checked ? '\0' : '•';
            txtComPassword.PasswordChar = checkbxShowPas.Checked ? '\0' : '•';
        }

        private void button2_Click(object sender, EventArgs e)
        {
            txtUsername.Text = "";
            txtpassword.Text = "";
            txtComPassword.Text = "";
            txtUsername.Focus();
        }

        private void label6_Click(object sender, EventArgs e)
        {
            new FrmLogin().Show();
            this.Hide();
        }
    }
}

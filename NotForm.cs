using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace NotHesaplama
{
    public partial class NotForm : Form
    {
        SqlConnection baglanti = new SqlConnection(
        @"Server=.\SQLEXPRESS;
        Database=OgrenciOtomasyon;
        Trusted_Connection=True;");

        public NotForm()
        {
            InitializeComponent();
        }

        private void NotForm_Load(object sender, EventArgs e)
        {
            txtOrtalama.Text = "";
        }

        private void btnHesapla_Click(object sender, EventArgs e)
        {
            if (txtOgrenciNo.Text == "" ||
                txtDersAdi.Text == "" ||
                txtVize.Text == "" ||
                txtFinal.Text == "")
            {
                MessageBox.Show("Tüm alanları doldurunuz!");
                return;
            }

            double vize, final, ortalama;

            try
            {
                vize = Convert.ToDouble(txtVize.Text);
                final = Convert.ToDouble(txtFinal.Text);
            }
            catch
            {
                MessageBox.Show("Lütfen sadece sayı giriniz!");
                return;
            }

            ortalama = (vize * 0.4) + (final * 0.6);

            txtOrtalama.Text = ortalama.ToString("0.00");

            // SQL KAYIT
            baglanti.Open();

            SqlCommand komut = new SqlCommand(
            "UPDATE Ogrenciler SET DersAdi=@dersadi, Vize=@vize, Final=@final, Ortalama=@ortalama WHERE No=@no",
            baglanti);

            komut.Parameters.AddWithValue("@no", txtOgrenciNo.Text);
            komut.Parameters.AddWithValue("@dersadi", txtDersAdi.Text);
            komut.Parameters.AddWithValue("@vize", vize);
            komut.Parameters.AddWithValue("@final", final);
            komut.Parameters.AddWithValue("@ortalama", ortalama);

            komut.ExecuteNonQuery();

            baglanti.Close();

            MessageBox.Show("Not bilgileri kaydedildi");
        }
    }
}
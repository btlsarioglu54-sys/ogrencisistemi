using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace OgrenciiOtomasyon
{
    public partial class OgrenciForm : Form
    {
        SqlConnection baglanti = new SqlConnection(
        @"Server=.\SQLEXPRESS;
        Database=OgrenciOtomasyon;
        Trusted_Connection=True;");

        public OgrenciForm()
        {
            InitializeComponent();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            baglanti.Open();

            SqlCommand komut = new SqlCommand(
            "INSERT INTO Ogrenciler (No,Ad,Soyad,Bolum) VALUES (@no,@ad,@soyad,@bolum)",
            baglanti);

            komut.Parameters.AddWithValue("@no", txtNo.Text);
            komut.Parameters.AddWithValue("@ad", txtAd.Text);
            komut.Parameters.AddWithValue("@soyad", txtSoyad.Text);
            komut.Parameters.AddWithValue("@bolum", txtBolum.Text);

            komut.ExecuteNonQuery();

            baglanti.Close();

            MessageBox.Show("Öğrenci eklendi");
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            SqlDataAdapter getir = new SqlDataAdapter(
            "SELECT * FROM Ogrenciler",
            baglanti);

            DataTable tablo = new DataTable();

            getir.Fill(tablo);

            dataGridView1.DataSource = tablo;
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            baglanti.Open();

            SqlCommand komut = new SqlCommand(
            "DELETE FROM Ogrenciler WHERE No=@no",
            baglanti);

            komut.Parameters.AddWithValue("@no", txtNo.Text);

            komut.ExecuteNonQuery();

            baglanti.Close();

            MessageBox.Show("Silindi");

            btnListele_Click(sender, e);
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            baglanti.Open();

            SqlCommand komut = new SqlCommand(
            "UPDATE Ogrenciler SET Ad=@ad,Soyad=@soyad,Bolum=@bolum WHERE No=@no",
            baglanti);

            komut.Parameters.AddWithValue("@no", txtNo.Text);
            komut.Parameters.AddWithValue("@ad", txtAd.Text);
            komut.Parameters.AddWithValue("@soyad", txtSoyad.Text);
            komut.Parameters.AddWithValue("@bolum", txtBolum.Text);

            komut.ExecuteNonQuery();

            baglanti.Close();

            MessageBox.Show("Güncellendi");

            btnListele_Click(sender, e);
        }
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                txtNo.Text = dataGridView1.CurrentRow.Cells["No"].Value.ToString();
                txtAd.Text = dataGridView1.CurrentRow.Cells["Ad"].Value.ToString();
                txtSoyad.Text = dataGridView1.CurrentRow.Cells["Soyad"].Value.ToString();
                txtBolum.Text = dataGridView1.CurrentRow.Cells["Bolum"].Value.ToString();
            }
        }

        private void btnGeri_Click(object sender, EventArgs e)
        {
            MenuForm frm = new MenuForm();
            frm.Show();
            this.Hide();
        }

        private void OgrenciForm_Load(object sender, EventArgs e)
        {

        }
    }
}
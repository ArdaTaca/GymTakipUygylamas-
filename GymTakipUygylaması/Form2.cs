using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace GymTakipUygylaması
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection(@"Data Source=DESKTOP-RNELQQI\SQL2025;Initial Catalog=GYM.sql;Integrated Security=True;TrustServerCertificate=True");

        // FORM AÇILINCA
        private void Form2_Load(object sender, EventArgs e)
        {
            // üye kutusu
            baglanti.Open();
            SqlCommand komut = new SqlCommand("select * from TBLUYELER", baglanti);
            SqlDataReader dr = komut.ExecuteReader();
            while (dr.Read())
            {
                cmbUye.Items.Add(dr["AD"] + " " + dr["SOYAD"]);
            }
            baglanti.Close();

            // paket kutusu
            baglanti.Open();
            SqlCommand komut2 = new SqlCommand("select * from TBLPAKET", baglanti);
            SqlDataReader dr2 = komut2.ExecuteReader();
            while (dr2.Read())
            {
                cmbPaket.Items.Add(dr2["PAKETAD"].ToString());
            }
            baglanti.Close();

            // alttaki liste
            SqlDataAdapter da = new SqlDataAdapter("execute Uyelik", baglanti);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        // ÜYE EKLE
        private void button1_Click(object sender, EventArgs e)
        {
            if (txtad.Text == "" || txtsoyad.Text == "")
            {
                MessageBox.Show("Ad soyad giriniz..");
                return;
            }

            baglanti.Open();
            SqlCommand komut = new SqlCommand("insert into TBLUYELER (AD, SOYAD, TELEFON, CINSIYET) values (@p1, @p2, @p3, @p4)", baglanti);
            komut.Parameters.AddWithValue("@p1", txtad.Text);
            komut.Parameters.AddWithValue("@p2", txtsoyad.Text);
            komut.Parameters.AddWithValue("@p3", txttelefon.Text);
            komut.Parameters.AddWithValue("@p4", cmbcinsiyet.Text);
            komut.ExecuteNonQuery();
            baglanti.Close();

            cmbUye.Items.Add(txtad.Text + " " + txtsoyad.Text);
            MessageBox.Show("Üye Eklendi");
        }

        // ÜYEYE PAKET VER
        private void button2_Click(object sender, EventArgs e)
        {
            if (cmbUye.SelectedIndex == -1 || cmbPaket.SelectedIndex == -1)
            {
                MessageBox.Show("Üye ve paket seçiniz..");
                return;
            }

            baglanti.Open();
            SqlCommand komut = new SqlCommand("insert into TBLUYELIK (UYEID, PAKETID) values ((select UYEID from TBLUYELER where AD + ' ' + SOYAD = @p1), (select PAKETID from TBLPAKET where PAKETAD = @p2))", baglanti);
            komut.Parameters.AddWithValue("@p1", cmbUye.Text);
            komut.Parameters.AddWithValue("@p2", cmbPaket.Text);
            komut.ExecuteNonQuery();
            baglanti.Close();
            MessageBox.Show("Paket Verildi");

            // listeyi yenile
            SqlDataAdapter da = new SqlDataAdapter("execute Uyelik", baglanti);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }
    }
}
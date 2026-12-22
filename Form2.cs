using System.Data.SqlClient;

namespace veriTabani;

public partial class Form2 : Form
{
    SqlConnection baglanti = new SqlConnection(BaglantiAyarlari.Dize);

    public Form2()
    {
        InitializeComponent();
    }

    private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
    {
        Form1 frm = new Form1();
        frm.Show();
    }

    private void button1_Click(object sender, EventArgs e)
    {
        baglanti.Open();
        SqlCommand komut = new SqlCommand("select * from kayitTbl where adSoyad=@p1 and sifre=@p2", baglanti);
        komut.Parameters.AddWithValue("@p1", textBox1.Text);
        komut.Parameters.AddWithValue("@p2", textBox2.Text);
        SqlDataReader dr = komut.ExecuteReader();
        if (dr.Read())
        {
            decimal bakiye = Convert.ToDecimal(dr["bakiye"]);
            string adSoyad = dr["adSoyad"].ToString();
            string kullaniciTip = dr["kullaniciTipi"].ToString();
            int kullaniciId = Convert.ToInt32(dr["id"]);
            Form3 frm = new Form3();
            frm.Bakiye = bakiye;
            frm.AdSoyad = adSoyad;
            frm.Tip = kullaniciTip;
            frm.KullaniciId = kullaniciId;
            frm.Show();
            this.Hide();
        }
        else
        {
            MessageBox.Show("Hatalı Giriş Tekrar Deneyiniz");
        }
        baglanti.Close();
    }
}

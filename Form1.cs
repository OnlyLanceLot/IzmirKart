using System.Data.SqlClient;

namespace veriTabani;

public partial class Form1 : Form
{
    SqlConnection baglanti = new SqlConnection(BaglantiAyarlari.Dize);

    public Form1()
    {
        InitializeComponent();
    }

    private void Form1_Load(object sender, EventArgs e)
    {
        tipCmb.Items.Add("Öğrenci");
        tipCmb.Items.Add("Tam");

        tipCmb.SelectedIndex = -1;
    }

    private void button1_Click(object sender, EventArgs e)
    {
        baglanti.Open();
        SqlCommand komut = new SqlCommand("insert into kayitTbl (adSoyad,sifre,kullaniciTipi,bakiye) values(@p1,@p2,@p3,@p4)", baglanti);
        komut.Parameters.AddWithValue("@p1", adTxt.Text);
        komut.Parameters.AddWithValue("@p2", sifreTxt.Text);
        komut.Parameters.AddWithValue("@p3", tipCmb.SelectedItem);
        komut.Parameters.AddWithValue("@p4", bakiyeTxt.Text);
        komut.ExecuteNonQuery();
        baglanti.Close();
        MessageBox.Show("Kayıt Başarılı");
    }
}

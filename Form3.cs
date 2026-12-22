using System.Data.SqlClient;

namespace veriTabani;

public partial class Form3 : Form
{
    SqlConnection baglanti = new SqlConnection(BaglantiAyarlari.Dize);

    public decimal Bakiye { get; set; }
    public string AdSoyad { get; set; } = "";
    public string Tip { get; set; } = "";
    public int KullaniciId { get; set; }

    public Form3()
    {
        InitializeComponent();
    }

    // Form2 girişten sonra gizlendiği için ana ekran kapanınca uygulamayı kapatır.
    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        base.OnFormClosed(e);
        if (e.CloseReason == CloseReason.UserClosing)
            Application.Exit();
    }

    private void Form3_Load(object sender, EventArgs e)
    {
        lblBakiye.Text = Bakiye.ToString("N2") + " TL";
        label1.Text = AdSoyad.ToString();
        label2.Text = Tip.ToString();
        label9.Text = DateTime.Today.ToString("dd.MM.yyyy");
    }

    private void button1_Click(object sender, EventArgs e)
    {
        textBox1.Text = 50.ToString();
    }

    private void button2_Click(object sender, EventArgs e)
    {
        textBox1.Text = 100.ToString();
    }

    private void button3_Click(object sender, EventArgs e)
    {
        textBox1.Text = 150.ToString();
    }

    private void button4_Click(object sender, EventArgs e)
    {
        baglanti.Open();
        SqlCommand komut = new SqlCommand("UPDATE kayitTbl SET bakiye = bakiye + @tutar WHERE id = @id", baglanti);
        komut.Parameters.AddWithValue("@tutar", textBox1.Text);
        komut.Parameters.AddWithValue("@id", KullaniciId);

        int sonuc = komut.ExecuteNonQuery();

        int yuklenecekTutar = Convert.ToInt16(textBox1.Text);

        if (sonuc > 0)
        {
            Bakiye += yuklenecekTutar;
            lblBakiye.Text = Bakiye.ToString("N2") + " TL";
            MessageBox.Show("Para Yükleme Başarılı");
        }
        else
        {
            MessageBox.Show("Kullanıcı Bulunamadı");
        }
        baglanti.Close();
    }

    private void button5_Click(object sender, EventArgs e)
    {
        decimal binisUcreti = 0;
        if (Tip == "Öğrenci")
        {
            binisUcreti = 30;
        }
        else if (Tip == "Tam")
        {
            binisUcreti = 40;
        }
        else
        {
            MessageBox.Show("Kullanıcı tipi hatalı!");
            return;
        }
        if (Bakiye < binisUcreti)
        {
            MessageBox.Show("Yetersiz bakiye!");
            return;
        }
        try
        {
            baglanti.Open();

            SqlCommand komut = new SqlCommand(
                "UPDATE kayitTbl SET bakiye = bakiye - @ucret WHERE id = @id",
                baglanti);

            komut.Parameters.AddWithValue("@ucret", binisUcreti);
            komut.Parameters.AddWithValue("@id", KullaniciId);

            int sonuc = komut.ExecuteNonQuery();

            if (sonuc > 0)
            {
                Bakiye -= binisUcreti;

                lblBakiye.Text = Bakiye.ToString("N2") + " TL";

                MessageBox.Show(
                    "Metro biniş işlemi başarılı!\nKesilen ücret: "
                    + binisUcreti + " TL");
            }
            else
            {
                MessageBox.Show("İşlem gerçekleştirilemedi!");
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Hata: " + ex.Message);
        }
        finally
        {
            baglanti.Close();
        }
    }
}

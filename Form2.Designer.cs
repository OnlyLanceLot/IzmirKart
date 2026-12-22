using System.Drawing;
using System.Windows.Forms;

namespace veriTabani;

partial class Form2
{
    private Panel header;
    private Label mark;
    private Label adEtiket;
    private TextBox textBox1;
    private Label sifreEtiket;
    private TextBox textBox2;
    private Button button1;
    private LinkLabel linkLabel1;

    private void InitializeComponent()
    {
        SuspendLayout();
        Text = "Giriş Sayfası";
        ClientSize = new Size(470, 340);
        StartPosition = FormStartPosition.CenterScreen;
        AutoScaleMode = AutoScaleMode.Font;
        Font = new Font("Segoe UI", 10);
        BackColor = Color.WhiteSmoke;
        MaximizeBox = false;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        AcceptButton = button1;

        header = new Panel();
        header.Name = "header";
        header.Location = new Point(0, 0);
        header.Size = new Size(640, 88);
        header.BackColor = Color.FromArgb(24, 41, 70);
        this.Controls.Add(header);

        mark = new Label();
        mark.Name = "mark";
        mark.Location = new Point(22, 24);
        mark.Size = new Size(190, 36);
        mark.Text = "İzmir Kart";
        mark.ForeColor = Color.White;
        mark.Font = new Font("Segoe UI", 20, FontStyle.Bold);
        header.Controls.Add(mark);

        adEtiket = new Label();
        adEtiket.Name = "adEtiket";
        adEtiket.Location = new Point(65, 128);
        adEtiket.Size = new Size(113, 28);
        adEtiket.Text = "Ad Soyad:";
        this.Controls.Add(adEtiket);

        textBox1 = new TextBox();
        textBox1.Name = "textBox1";
        textBox1.Location = new Point(185, 125);
        textBox1.Size = new Size(215, 30);
        textBox1.MaxLength = 20;
        this.Controls.Add(textBox1);

        sifreEtiket = new Label();
        sifreEtiket.Name = "sifreEtiket";
        sifreEtiket.Location = new Point(65, 174);
        sifreEtiket.Size = new Size(113, 28);
        sifreEtiket.Text = "Şifre:";
        this.Controls.Add(sifreEtiket);

        textBox2 = new TextBox();
        textBox2.Name = "textBox2";
        textBox2.Location = new Point(185, 170);
        textBox2.Size = new Size(215, 30);
        textBox2.UseSystemPasswordChar = true;
        textBox2.MaxLength = 20;
        this.Controls.Add(textBox2);

        button1 = new Button();
        button1.Name = "button1";
        button1.Location = new Point(185, 216);
        button1.Size = new Size(215, 50);
        button1.Text = "Giriş";
        button1.BackColor = Color.FromArgb(0, 166, 64);
        button1.ForeColor = Color.White;
        button1.FlatStyle = FlatStyle.Flat;
        button1.Click += button1_Click;
        this.Controls.Add(button1);

        linkLabel1 = new LinkLabel();
        linkLabel1.Name = "linkLabel1";
        linkLabel1.Location = new Point(331, 285);
        linkLabel1.Size = new Size(69, 28);
        linkLabel1.Text = "Kayıt Ol";
        linkLabel1.LinkClicked += linkLabel1_LinkClicked;
        this.Controls.Add(linkLabel1);

        ResumeLayout(false);
    }
}

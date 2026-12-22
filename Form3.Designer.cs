using System.Drawing;
using System.Windows.Forms;

namespace veriTabani;

partial class Form3
{
    private Panel header;
    private Label mark;
    private Label hosgeldin;
    private Label label1;
    private Label label2;
    private Label label9;
    private Panel bakiyePanel;
    private Panel yuklemePanel;
    private Panel binisPanel;
    private Label mevcut;
    private Label lblBakiye;
    private Label yukle;
    private Label tutar;
    private TextBox textBox1;
    private Button button1;
    private Button button2;
    private Button button3;
    private Button button4;
    private Label ulasim;
    private Button button5;

    private void InitializeComponent()
    {
        SuspendLayout();
        Text = "Anasayfa";
        ClientSize = new Size(640, 360);
        StartPosition = FormStartPosition.CenterScreen;
        AutoScaleMode = AutoScaleMode.Font;
        Font = new Font("Segoe UI", 10);
        BackColor = Color.WhiteSmoke;
        MaximizeBox = false;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        Load += Form3_Load;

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

        hosgeldin = new Label();
        hosgeldin.Name = "hosgeldin";
        hosgeldin.Location = new Point(227, 15);
        hosgeldin.Size = new Size(205, 26);
        hosgeldin.Text = "Merhaba, hoş geldin";
        hosgeldin.ForeColor = Color.White;
        header.Controls.Add(hosgeldin);

        label1 = new Label();
        label1.Name = "label1";
        label1.Location = new Point(227, 41);
        label1.Size = new Size(210, 23);
        label1.ForeColor = Color.White;
        label1.Font = new Font("Segoe UI", 11, FontStyle.Bold);
        header.Controls.Add(label1);

        label2 = new Label();
        label2.Name = "label2";
        label2.Location = new Point(227, 64);
        label2.Size = new Size(180, 24);
        label2.ForeColor = Color.White;
        header.Controls.Add(label2);

        label9 = new Label();
        label9.Name = "label9";
        label9.Location = new Point(500, 21);
        label9.Size = new Size(125, 28);
        label9.ForeColor = Color.White;
        header.Controls.Add(label9);

        bakiyePanel = new Panel();
        bakiyePanel.Name = "bakiyePanel";
        bakiyePanel.Location = new Point(12, 110);
        bakiyePanel.Size = new Size(172, 230);
        bakiyePanel.BackColor = Color.White;
        bakiyePanel.BorderStyle = BorderStyle.FixedSingle;
        this.Controls.Add(bakiyePanel);

        yuklemePanel = new Panel();
        yuklemePanel.Name = "yuklemePanel";
        yuklemePanel.Location = new Point(198, 110);
        yuklemePanel.Size = new Size(244, 230);
        yuklemePanel.BackColor = Color.White;
        yuklemePanel.BorderStyle = BorderStyle.FixedSingle;
        this.Controls.Add(yuklemePanel);

        binisPanel = new Panel();
        binisPanel.Name = "binisPanel";
        binisPanel.Location = new Point(456, 110);
        binisPanel.Size = new Size(172, 230);
        binisPanel.BackColor = Color.White;
        binisPanel.BorderStyle = BorderStyle.FixedSingle;
        this.Controls.Add(binisPanel);

        mevcut = new Label();
        mevcut.Name = "mevcut";
        mevcut.Location = new Point(13, 29);
        mevcut.Size = new Size(152, 30);
        mevcut.Text = "MEVCUT BAKİYE";
        mevcut.Font = new Font("Segoe UI", 11, FontStyle.Bold);
        bakiyePanel.Controls.Add(mevcut);

        lblBakiye = new Label();
        lblBakiye.Name = "lblBakiye";
        lblBakiye.Location = new Point(13, 76);
        lblBakiye.Size = new Size(150, 40);
        lblBakiye.Font = new Font("Segoe UI", 18, FontStyle.Bold);
        bakiyePanel.Controls.Add(lblBakiye);

        yukle = new Label();
        yukle.Name = "yukle";
        yukle.Location = new Point(14, 29);
        yukle.Size = new Size(210, 28);
        yukle.Text = "BAKİYE YÜKLE";
        yukle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
        yuklemePanel.Controls.Add(yukle);

        tutar = new Label();
        tutar.Name = "tutar";
        tutar.Location = new Point(14, 68);
        tutar.Size = new Size(210, 25);
        tutar.Text = "Yüklenecek Tutar (TL)";
        yuklemePanel.Controls.Add(tutar);

        textBox1 = new TextBox();
        textBox1.Name = "textBox1";
        textBox1.Location = new Point(14, 99);
        textBox1.Size = new Size(214, 30);
        yuklemePanel.Controls.Add(textBox1);

        button1 = new Button();
        button1.Name = "button1";
        button1.Location = new Point(14, 136);
        button1.Size = new Size(64, 29);
        button1.Text = "50 TL";
        button1.Click += button1_Click;
        yuklemePanel.Controls.Add(button1);

        button2 = new Button();
        button2.Name = "button2";
        button2.Location = new Point(87, 136);
        button2.Size = new Size(64, 29);
        button2.Text = "100 TL";
        button2.Click += button2_Click;
        yuklemePanel.Controls.Add(button2);

        button3 = new Button();
        button3.Name = "button3";
        button3.Location = new Point(160, 136);
        button3.Size = new Size(68, 29);
        button3.Text = "150 TL";
        button3.Click += button3_Click;
        yuklemePanel.Controls.Add(button3);

        button4 = new Button();
        button4.Name = "button4";
        button4.Location = new Point(14, 181);
        button4.Size = new Size(214, 36);
        button4.Text = "BAKİYE YÜKLE";
        button4.BackColor = Color.FromArgb(105, 230, 229);
        button4.FlatStyle = FlatStyle.Flat;
        button4.Click += button4_Click;
        yuklemePanel.Controls.Add(button4);

        ulasim = new Label();
        ulasim.Name = "ulasim";
        ulasim.Location = new Point(11, 29);
        ulasim.Size = new Size(155, 30);
        ulasim.Text = "ULAŞIM ÜCRETİ";
        ulasim.Font = new Font("Segoe UI", 11, FontStyle.Bold);
        binisPanel.Controls.Add(ulasim);

        button5 = new Button();
        button5.Name = "button5";
        button5.Location = new Point(11, 114);
        button5.Size = new Size(148, 40);
        button5.Text = "Metroya Bin";
        button5.BackColor = Color.FromArgb(0, 134, 139);
        button5.ForeColor = Color.White;
        button5.FlatStyle = FlatStyle.Flat;
        button5.Click += button5_Click;
        binisPanel.Controls.Add(button5);

        ResumeLayout(false);
    }
}

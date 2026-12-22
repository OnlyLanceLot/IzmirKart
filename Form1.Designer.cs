using System.Drawing;
using System.Windows.Forms;

namespace veriTabani;

partial class Form1
{
    private Panel header;
    private Label mark;
    private Label adEtiket;
    private TextBox adTxt;
    private Label sifreEtiket;
    private TextBox sifreTxt;
    private Label tipEtiket;
    private ComboBox tipCmb;
    private Label bakiyeEtiket;
    private TextBox bakiyeTxt;
    private Button button1;

    private void InitializeComponent()
    {
        header = new Panel();
        mark = new Label();
        adEtiket = new Label();
        adTxt = new TextBox();
        sifreEtiket = new Label();
        sifreTxt = new TextBox();
        tipEtiket = new Label();
        tipCmb = new ComboBox();
        bakiyeEtiket = new Label();
        bakiyeTxt = new TextBox();
        button1 = new Button();
        header.SuspendLayout();
        SuspendLayout();
        // 
        // header
        // 
        header.BackColor = Color.FromArgb(24, 41, 70);
        header.Controls.Add(mark);
        header.Location = new Point(0, 0);
        header.Name = "header";
        header.Size = new Size(732, 88);
        header.TabIndex = 0;
        // 
        // mark
        // 
        mark.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        mark.ForeColor = Color.White;
        mark.Location = new Point(22, 24);
        mark.Name = "mark";
        mark.Size = new Size(190, 36);
        mark.TabIndex = 0;
        mark.Text = "İzmir Kart";
        // 
        // adEtiket
        // 
        adEtiket.Location = new Point(65, 128);
        adEtiket.Name = "adEtiket";
        adEtiket.Size = new Size(113, 28);
        adEtiket.TabIndex = 1;
        adEtiket.Text = "Ad Soyad:";
        // 
        // adTxt
        // 
        adTxt.Location = new Point(185, 125);
        adTxt.MaxLength = 20;
        adTxt.Name = "adTxt";
        adTxt.Size = new Size(215, 30);
        adTxt.TabIndex = 2;
        // 
        // sifreEtiket
        // 
        sifreEtiket.Location = new Point(65, 174);
        sifreEtiket.Name = "sifreEtiket";
        sifreEtiket.Size = new Size(113, 28);
        sifreEtiket.TabIndex = 3;
        sifreEtiket.Text = "Şifre:";
        // 
        // sifreTxt
        // 
        sifreTxt.Location = new Point(185, 170);
        sifreTxt.MaxLength = 20;
        sifreTxt.Name = "sifreTxt";
        sifreTxt.Size = new Size(215, 30);
        sifreTxt.TabIndex = 4;
        sifreTxt.UseSystemPasswordChar = true;
        // 
        // tipEtiket
        // 
        tipEtiket.Location = new Point(65, 218);
        tipEtiket.Name = "tipEtiket";
        tipEtiket.Size = new Size(113, 28);
        tipEtiket.TabIndex = 5;
        tipEtiket.Text = "Kart Tipi:";
        // 
        // tipCmb
        // 
        tipCmb.DropDownStyle = ComboBoxStyle.DropDownList;
        tipCmb.Location = new Point(185, 214);
        tipCmb.Name = "tipCmb";
        tipCmb.Size = new Size(215, 31);
        tipCmb.TabIndex = 6;
        // 
        // bakiyeEtiket
        // 
        bakiyeEtiket.Location = new Point(65, 262);
        bakiyeEtiket.Name = "bakiyeEtiket";
        bakiyeEtiket.Size = new Size(113, 28);
        bakiyeEtiket.TabIndex = 7;
        bakiyeEtiket.Text = "Kart Bakiye:";
        // 
        // bakiyeTxt
        // 
        bakiyeTxt.Location = new Point(185, 258);
        bakiyeTxt.Name = "bakiyeTxt";
        bakiyeTxt.ReadOnly = true;
        bakiyeTxt.Size = new Size(215, 30);
        bakiyeTxt.TabIndex = 8;
        bakiyeTxt.Text = "100";
        // 
        // button1
        // 
        button1.BackColor = Color.FromArgb(0, 166, 64);
        button1.FlatStyle = FlatStyle.Flat;
        button1.ForeColor = Color.White;
        button1.Location = new Point(185, 311);
        button1.Name = "button1";
        button1.Size = new Size(215, 47);
        button1.TabIndex = 9;
        button1.Text = "Kayıt Ol";
        button1.UseVisualStyleBackColor = false;
        button1.Click += button1_Click;
        // 
        // Form1
        // 
        AcceptButton = button1;
        AutoScaleDimensions = new SizeF(9F, 23F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.WhiteSmoke;
        ClientSize = new Size(470, 408);
        Controls.Add(header);
        Controls.Add(adEtiket);
        Controls.Add(adTxt);
        Controls.Add(sifreEtiket);
        Controls.Add(sifreTxt);
        Controls.Add(tipEtiket);
        Controls.Add(tipCmb);
        Controls.Add(bakiyeEtiket);
        Controls.Add(bakiyeTxt);
        Controls.Add(button1);
        Font = new Font("Segoe UI", 10F);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Kayıt Formu";
        Load += Form1_Load;
        header.ResumeLayout(false);
        ResumeLayout(false);
        PerformLayout();
    }
}

namespace YMH219_FlappyBird;

public partial class Form1 : Form
{
    Kus kus;
    Engel[] engeller = new Engel[2];
    Oyun oyun = new Oyun();
    Random rastgele = new Random();
    string skorDosyasi = Application.StartupPath + "\\enyuksekskor.txt";

    public Form1()
    {
        InitializeComponent();
        kus = new Kus(picKus);
        engeller[0] = new Engel(picUst1, picAlt1);
        engeller[1] = new Engel(picUst2, picAlt2);

        string klasor = Application.StartupPath + "\\Resimler";
        try
        {
            kus.ResimleriYukle(klasor);
            BackgroundImage = Image.FromFile(klasor + "\\arkaplan.png");
            picZemin.Image = Image.FromFile(klasor + "\\zemin.png");

            Image ustBoru = Image.FromFile(klasor + "\\boru_ust.png");
            Image altBoru = Image.FromFile(klasor + "\\boru_alt.png");
            for (int i = 0; i < engeller.Length; i++)
            {
                engeller[i].ResimVer(ustBoru, altBoru);
            }
        }
        catch
        {
            picKus.BackColor = Color.Gold;
            MessageBox.Show("Resim dosyaları bulunamadı, oyun renkli kutularla açılacak.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        try
        {
            oyun.EnYuksekSkoruOku(skorDosyasi);
        }
        catch
        {
            MessageBox.Show("En yüksek skor dosyası okunamadı.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        YeniOyun();
    }

    void YeniOyun()
    {
        timer1.Stop();
        oyun.Sifirla();
        kus.BaslangicaAl(80, 200);
        engeller[0].Konumlandir(ClientSize.Width, picZemin.Top, rastgele);
        engeller[1].Konumlandir(ClientSize.Width + 260, picZemin.Top, rastgele);

        SkorYaz();
        lblDurum.Text = "Başlamak için\nBOŞLUK tuşuna bas";
        lblDurum.Visible = true;
    }

    void SkorYaz()
    {
        lblSkor.Text = "Skor: " + oyun.Skor + "   Hız: " + oyun.Hiz + "   Rekor: " + oyun.EnYuksekSkor;
    }

    private void timer1_Tick(object sender, EventArgs e)
    {
        kus.Hareket();
        kus.Animasyon();

        picZemin.Left = picZemin.Left - oyun.Hiz;
        if (picZemin.Left <= -128)
        {
            picZemin.Left = picZemin.Left + 128;
        }

        for (int i = 0; i < engeller.Length; i++)
        {
            engeller[i].Hareket(oyun.Hiz);

            if (engeller[i].EkrandanCiktiMi())
            {
                engeller[i].Konumlandir(ClientSize.Width, picZemin.Top, rastgele);
            }

            if (engeller[i].Gecildi == false && engeller[i].Ust.Right < picKus.Left)
            {
                engeller[i].Gecildi = true;
                oyun.SkorArtir();
                SkorYaz();
            }

            if (engeller[i].CarpiyorMu(picKus))
            {
                OyunBitti();
                return;
            }
        }

        if (picKus.Bottom >= picZemin.Top)
        {
            OyunBitti();
        }
    }

    void OyunBitti()
    {
        timer1.Stop();
        oyun.Durum = OyunDurumu.Bitti;

        string mesaj = "GAME OVER\nSkor: " + oyun.Skor;
        if (oyun.RekorMu())
        {
            try
            {
                oyun.EnYuksekSkoruKaydet(skorDosyasi);
                mesaj = mesaj + " (Yeni rekor!)";
                SkorYaz();
            }
            catch
            {
                MessageBox.Show("En yüksek skor kaydedilemedi.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        lblDurum.Text = mesaj + "\nTekrar için Yeni Oyun";
        lblDurum.Visible = true;
    }

    private void Form1_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Space)
        {
            if (oyun.Durum == OyunDurumu.Bekliyor)
            {
                oyun.Durum = OyunDurumu.Oynaniyor;
                lblDurum.Visible = false;
                timer1.Start();
            }

            if (oyun.Durum == OyunDurumu.Oynaniyor)
            {
                kus.Zipla();
            }

            e.SuppressKeyPress = true;
        }
    }

    private void btnYeniOyun_Click(object sender, EventArgs e)
    {
        YeniOyun();
    }
}

namespace YMH219_FlappyBird;

public class Kus
{
    public PictureBox Resim { get; set; }
    public int DusmeHizi { get; set; }
    public int YerCekimi { get; set; }

    Image[] kareler = new Image[4];
    Region[] bolgeler = new Region[4];
    int kareNo = 0;
    int sayac = 0;

    public Kus(PictureBox resim)
    {
        this.Resim = resim;
        this.DusmeHizi = 0;
        this.YerCekimi = 1;
    }

    public void ResimleriYukle(string klasor)
    {
        for (int i = 0; i < kareler.Length; i++)
        {
            kareler[i] = Image.FromFile(klasor + "\\kus" + (i + 1) + ".png");
            bolgeler[i] = BolgeOlustur((Bitmap)kareler[i]);
        }
        Resim.Image = kareler[0];
        Resim.Region = bolgeler[0].Clone();
    }

    Region BolgeOlustur(Bitmap resim)
    {
        Region bolge = new Region(Rectangle.Empty);
        for (int y = 0; y < resim.Height; y++)
        {
            for (int x = 0; x < resim.Width; x++)
            {
                if (resim.GetPixel(x, y).A > 100)
                {
                    bolge.Union(new Rectangle(x, y, 1, 1));
                }
            }
        }
        return bolge;
    }

    public void Animasyon()
    {
        if (kareler[0] == null)
        {
            return;
        }

        sayac++;
        if (sayac % 4 == 0)
        {
            kareNo++;
            if (kareNo == kareler.Length)
            {
                kareNo = 0;
            }
            Resim.Image = kareler[kareNo];
            Resim.Region = bolgeler[kareNo].Clone();
        }
    }

    public void Zipla()
    {
        DusmeHizi = -10;
    }

    public void Hareket()
    {
        DusmeHizi = DusmeHizi + YerCekimi;
        if (DusmeHizi > 12)
        {
            DusmeHizi = 12;
        }

        Resim.Top = Resim.Top + DusmeHizi;

        if (Resim.Top < 0)
        {
            Resim.Top = 0;
            DusmeHizi = 0;
        }
    }

    public void BaslangicaAl(int x, int y)
    {
        Resim.Left = x;
        Resim.Top = y;
        DusmeHizi = 0;
    }
}

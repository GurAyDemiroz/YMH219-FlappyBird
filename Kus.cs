namespace YMH219_FlappyBird;

public class Kus
{
    public PictureBox Resim { get; set; }
    public int DusmeHizi { get; set; }
    public int YerCekimi { get; set; }

    public Kus(PictureBox resim)
    {
        this.Resim = resim;
        this.DusmeHizi = 0;
        this.YerCekimi = 1;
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

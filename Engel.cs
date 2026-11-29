namespace YMH219_FlappyBird;

public class Engel
{
    public PictureBox Ust { get; set; }
    public PictureBox Alt { get; set; }
    public int Bosluk { get; set; }
    public bool Gecildi { get; set; }

    public Engel(PictureBox ust, PictureBox alt)
    {
        this.Ust = ust;
        this.Alt = alt;
        this.Bosluk = 150;
        this.Gecildi = false;
    }

    public void Hareket(int hiz)
    {
        Ust.Left = Ust.Left - hiz;
        Alt.Left = Alt.Left - hiz;
    }

    public bool EkrandanCiktiMi()
    {
        if (Ust.Right < 0)
        {
            return true;
        }
        return false;
    }

    public void Konumlandir(int x, int zeminY, Random rastgele)
    {
        int ustBoy = rastgele.Next(50, zeminY - Bosluk - 50);

        Ust.Left = x;
        Ust.Top = ustBoy - Ust.Height;

        Alt.Left = x;
        Alt.Top = ustBoy + Bosluk;

        Gecildi = false;
    }

    public void ResimVer(Image ustResim, Image altResim)
    {
        Ust.Image = ustResim;
        Alt.Image = altResim;
        Ust.BackColor = Color.Transparent;
        Alt.BackColor = Color.Transparent;
    }

    public bool CarpiyorMu(PictureBox kus)
    {
        Rectangle kutu = kus.Bounds;
        kutu.Inflate(-8, -6);

        if (kutu.IntersectsWith(Ust.Bounds) || kutu.IntersectsWith(Alt.Bounds))
        {
            return true;
        }
        return false;
    }
}

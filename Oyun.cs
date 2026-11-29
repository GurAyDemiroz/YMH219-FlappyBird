namespace YMH219_FlappyBird;

public enum OyunDurumu
{
    Bekliyor,
    Oynaniyor,
    Bitti
}

public class Oyun
{
    public int Skor { get; private set; }
    public int Hiz { get; private set; }
    public OyunDurumu Durum { get; set; }

    public Oyun()
    {
        this.Skor = 0;
        this.Hiz = 5;
        this.Durum = OyunDurumu.Bekliyor;
    }

    public void Sifirla()
    {
        Skor = 0;
        Hiz = 5;
        Durum = OyunDurumu.Bekliyor;
    }

    public void SkorArtir()
    {
        Skor++;

        if (Skor % 5 == 0)
        {
            Hiz++;
        }
    }
}

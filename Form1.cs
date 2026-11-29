namespace YMH219_FlappyBird;

public partial class Form1 : Form
{
    Kus kus;
    Engel[] engeller = new Engel[2];
    Random rastgele = new Random();
    int hiz = 5;

    public Form1()
    {
        InitializeComponent();
        kus = new Kus(picKus);
        engeller[0] = new Engel(picUst1, picAlt1);
        engeller[1] = new Engel(picUst2, picAlt2);

        try
        {
            picKus.Image = Image.FromFile(Application.StartupPath + "\\Resimler\\kus.png");
        }
        catch
        {
            picKus.BackColor = Color.Gold;
        }

        engeller[0].Konumlandir(ClientSize.Width, picZemin.Top, rastgele);
        engeller[1].Konumlandir(ClientSize.Width + 260, picZemin.Top, rastgele);
        timer1.Start();
    }

    private void timer1_Tick(object sender, EventArgs e)
    {
        kus.Hareket();

        for (int i = 0; i < engeller.Length; i++)
        {
            engeller[i].Hareket(hiz);
            if (engeller[i].EkrandanCiktiMi())
            {
                engeller[i].Konumlandir(ClientSize.Width, picZemin.Top, rastgele);
            }
        }

        if (picKus.Bottom >= picZemin.Top)
        {
            timer1.Stop();
        }
    }

    private void Form1_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Space)
        {
            kus.Zipla();
            e.SuppressKeyPress = true;
        }
    }
}

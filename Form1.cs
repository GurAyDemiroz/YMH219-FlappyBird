namespace YMH219_FlappyBird;

public partial class Form1 : Form
{
    Kus kus;

    public Form1()
    {
        InitializeComponent();
        kus = new Kus(picKus);

        try
        {
            picKus.Image = Image.FromFile(Application.StartupPath + "\\Resimler\\kus.png");
        }
        catch
        {
            picKus.BackColor = Color.Gold;
        }

        timer1.Start();
    }

    private void timer1_Tick(object sender, EventArgs e)
    {
        kus.Hareket();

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

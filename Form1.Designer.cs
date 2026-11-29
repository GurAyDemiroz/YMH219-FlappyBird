namespace YMH219_FlappyBird;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        picKus = new PictureBox();
        picZemin = new PictureBox();
        timer1 = new System.Windows.Forms.Timer(components);
        ((System.ComponentModel.ISupportInitialize)picKus).BeginInit();
        ((System.ComponentModel.ISupportInitialize)picZemin).BeginInit();
        SuspendLayout();
        //
        // picKus
        //
        picKus.BackColor = Color.Transparent;
        picKus.Location = new Point(80, 200);
        picKus.Name = "picKus";
        picKus.Size = new Size(40, 30);
        picKus.SizeMode = PictureBoxSizeMode.StretchImage;
        picKus.TabIndex = 0;
        picKus.TabStop = false;
        //
        // picZemin
        //
        picZemin.BackColor = Color.Peru;
        picZemin.Location = new Point(0, 540);
        picZemin.Name = "picZemin";
        picZemin.Size = new Size(450, 60);
        picZemin.TabIndex = 1;
        picZemin.TabStop = false;
        //
        // timer1
        //
        timer1.Interval = 20;
        timer1.Tick += timer1_Tick;
        //
        // Form1
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.SkyBlue;
        ClientSize = new Size(450, 600);
        Controls.Add(picKus);
        Controls.Add(picZemin);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        KeyPreview = true;
        MaximizeBox = false;
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Flappy Bird";
        KeyDown += Form1_KeyDown;
        ((System.ComponentModel.ISupportInitialize)picKus).EndInit();
        ((System.ComponentModel.ISupportInitialize)picZemin).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private PictureBox picKus;
    private PictureBox picZemin;
    private System.Windows.Forms.Timer timer1;
}

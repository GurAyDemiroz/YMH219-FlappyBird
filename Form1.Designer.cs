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
        lblSkor = new Label();
        lblDurum = new Label();
        btnYeniOyun = new Button();
        picKus = new PictureBox();
        picZemin = new PictureBox();
        picUst1 = new PictureBox();
        picAlt1 = new PictureBox();
        picUst2 = new PictureBox();
        picAlt2 = new PictureBox();
        timer1 = new System.Windows.Forms.Timer(components);
        ((System.ComponentModel.ISupportInitialize)picKus).BeginInit();
        ((System.ComponentModel.ISupportInitialize)picZemin).BeginInit();
        ((System.ComponentModel.ISupportInitialize)picUst1).BeginInit();
        ((System.ComponentModel.ISupportInitialize)picAlt1).BeginInit();
        ((System.ComponentModel.ISupportInitialize)picUst2).BeginInit();
        ((System.ComponentModel.ISupportInitialize)picAlt2).BeginInit();
        SuspendLayout();
        //
        // lblSkor
        //
        lblSkor.AutoSize = true;
        lblSkor.BackColor = Color.Transparent;
        lblSkor.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
        lblSkor.Location = new Point(10, 10);
        lblSkor.Name = "lblSkor";
        lblSkor.Size = new Size(84, 25);
        lblSkor.TabIndex = 6;
        lblSkor.Text = "Skor: 0";
        //
        // lblDurum
        //
        lblDurum.BackColor = Color.White;
        lblDurum.BorderStyle = BorderStyle.FixedSingle;
        lblDurum.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
        lblDurum.Location = new Point(45, 220);
        lblDurum.Name = "lblDurum";
        lblDurum.Size = new Size(360, 110);
        lblDurum.TabIndex = 7;
        lblDurum.Text = "GAME OVER";
        lblDurum.TextAlign = ContentAlignment.MiddleCenter;
        lblDurum.Visible = false;
        //
        // btnYeniOyun
        //
        btnYeniOyun.Location = new Point(335, 8);
        btnYeniOyun.Name = "btnYeniOyun";
        btnYeniOyun.Size = new Size(105, 32);
        btnYeniOyun.TabIndex = 8;
        btnYeniOyun.TabStop = false;
        btnYeniOyun.Text = "Yeni Oyun";
        btnYeniOyun.UseVisualStyleBackColor = true;
        btnYeniOyun.Click += btnYeniOyun_Click;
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
        // picUst1
        //
        picUst1.BackColor = Color.ForestGreen;
        picUst1.BorderStyle = BorderStyle.FixedSingle;
        picUst1.Location = new Point(220, 0);
        picUst1.Name = "picUst1";
        picUst1.Size = new Size(60, 180);
        picUst1.TabIndex = 2;
        picUst1.TabStop = false;
        //
        // picAlt1
        //
        picAlt1.BackColor = Color.ForestGreen;
        picAlt1.BorderStyle = BorderStyle.FixedSingle;
        picAlt1.Location = new Point(220, 330);
        picAlt1.Name = "picAlt1";
        picAlt1.Size = new Size(60, 210);
        picAlt1.TabIndex = 3;
        picAlt1.TabStop = false;
        //
        // picUst2
        //
        picUst2.BackColor = Color.ForestGreen;
        picUst2.BorderStyle = BorderStyle.FixedSingle;
        picUst2.Location = new Point(360, 0);
        picUst2.Name = "picUst2";
        picUst2.Size = new Size(60, 240);
        picUst2.TabIndex = 4;
        picUst2.TabStop = false;
        //
        // picAlt2
        //
        picAlt2.BackColor = Color.ForestGreen;
        picAlt2.BorderStyle = BorderStyle.FixedSingle;
        picAlt2.Location = new Point(360, 390);
        picAlt2.Name = "picAlt2";
        picAlt2.Size = new Size(60, 150);
        picAlt2.TabIndex = 5;
        picAlt2.TabStop = false;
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
        Controls.Add(btnYeniOyun);
        Controls.Add(lblDurum);
        Controls.Add(lblSkor);
        Controls.Add(picKus);
        Controls.Add(picUst1);
        Controls.Add(picAlt1);
        Controls.Add(picUst2);
        Controls.Add(picAlt2);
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
        ((System.ComponentModel.ISupportInitialize)picUst1).EndInit();
        ((System.ComponentModel.ISupportInitialize)picAlt1).EndInit();
        ((System.ComponentModel.ISupportInitialize)picUst2).EndInit();
        ((System.ComponentModel.ISupportInitialize)picAlt2).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private PictureBox picKus;
    private PictureBox picZemin;
    private PictureBox picUst1;
    private PictureBox picAlt1;
    private PictureBox picUst2;
    private PictureBox picAlt2;
    private System.Windows.Forms.Timer timer1;
    private Label lblSkor;
    private Label lblDurum;
    private Button btnYeniOyun;
}

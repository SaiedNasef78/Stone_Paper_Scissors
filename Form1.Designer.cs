namespace WindowsFormsApp13
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.guna2HtmlLabel2 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.guna2NumericUpDown1 = new Guna.UI2.WinForms.Guna2NumericUpDown();
            this.guna2HtmlLabel3 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.gbtn_StartGame = new Guna.UI2.WinForms.Guna2Button();
            this.gbtn_ResetGame = new Guna.UI2.WinForms.Guna2Button();
            this.gLblPlayerBackColor1 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.gLblBackColor2 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.gLbl_Player1 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.gLbl_Player2 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.guna2HtmlLabel6 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.Lbl_Winner = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.gpb_Player2 = new Guna.UI2.WinForms.Guna2CirclePictureBox();
            this.gpb_Player1 = new Guna.UI2.WinForms.Guna2CirclePictureBox();
            this.btn_Scissors = new Guna.UI2.WinForms.Guna2CircleButton();
            this.btn_Rock = new Guna.UI2.WinForms.Guna2CircleButton();
            this.btn_Paper = new Guna.UI2.WinForms.Guna2CircleButton();
            ((System.ComponentModel.ISupportInitialize)(this.guna2NumericUpDown1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gpb_Player2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gpb_Player1)).BeginInit();
            this.SuspendLayout();
            // 
            // guna2HtmlLabel2
            // 
            this.guna2HtmlLabel2.AutoSize = false;
            this.guna2HtmlLabel2.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel2.Font = new System.Drawing.Font("Ravie", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel2.ForeColor = System.Drawing.Color.Yellow;
            this.guna2HtmlLabel2.Location = new System.Drawing.Point(12, 33);
            this.guna2HtmlLabel2.Name = "guna2HtmlLabel2";
            this.guna2HtmlLabel2.Size = new System.Drawing.Size(396, 46);
            this.guna2HtmlLabel2.TabIndex = 1;
            this.guna2HtmlLabel2.Text = "How many round you want to play? \r\n\r\n";
            // 
            // guna2NumericUpDown1
            // 
            this.guna2NumericUpDown1.BackColor = System.Drawing.Color.Transparent;
            this.guna2NumericUpDown1.BorderRadius = 5;
            this.guna2NumericUpDown1.BorderThickness = 2;
            this.guna2NumericUpDown1.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.guna2NumericUpDown1.FillColor = System.Drawing.Color.Yellow;
            this.guna2NumericUpDown1.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2NumericUpDown1.Location = new System.Drawing.Point(95, 85);
            this.guna2NumericUpDown1.Name = "guna2NumericUpDown1";
            this.guna2NumericUpDown1.Size = new System.Drawing.Size(142, 46);
            this.guna2NumericUpDown1.TabIndex = 2;
            this.guna2NumericUpDown1.UpDownButtonFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.guna2NumericUpDown1.ValueChanged += new System.EventHandler(this.guna2NumericUpDown1_ValueChanged);
            // 
            // guna2HtmlLabel3
            // 
            this.guna2HtmlLabel3.AutoSize = false;
            this.guna2HtmlLabel3.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel3.Font = new System.Drawing.Font("Ravie", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel3.ForeColor = System.Drawing.Color.Yellow;
            this.guna2HtmlLabel3.Location = new System.Drawing.Point(95, 197);
            this.guna2HtmlLabel3.Name = "guna2HtmlLabel3";
            this.guna2HtmlLabel3.Size = new System.Drawing.Size(151, 38);
            this.guna2HtmlLabel3.TabIndex = 3;
            this.guna2HtmlLabel3.Text = "Winner\r\n\r\n\r\n";
            this.guna2HtmlLabel3.Click += new System.EventHandler(this.guna2HtmlLabel3_Click);
            // 
            // gbtn_StartGame
            // 
            this.gbtn_StartGame.AutoRoundedCorners = true;
            this.gbtn_StartGame.BorderRadius = 21;
            this.gbtn_StartGame.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.gbtn_StartGame.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.gbtn_StartGame.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.gbtn_StartGame.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.gbtn_StartGame.FillColor = System.Drawing.Color.Red;
            this.gbtn_StartGame.Font = new System.Drawing.Font("Bahnschrift SemiBold SemiConden", 14.25F, System.Drawing.FontStyle.Bold);
            this.gbtn_StartGame.ForeColor = System.Drawing.Color.White;
            this.gbtn_StartGame.Location = new System.Drawing.Point(66, 346);
            this.gbtn_StartGame.Name = "gbtn_StartGame";
            this.gbtn_StartGame.Size = new System.Drawing.Size(180, 45);
            this.gbtn_StartGame.TabIndex = 5;
            this.gbtn_StartGame.Text = "Start Game";
            this.gbtn_StartGame.Click += new System.EventHandler(this.gbtn_StartGame_Click);
            // 
            // gbtn_ResetGame
            // 
            this.gbtn_ResetGame.BorderRadius = 21;
            this.gbtn_ResetGame.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.gbtn_ResetGame.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.gbtn_ResetGame.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.gbtn_ResetGame.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.gbtn_ResetGame.FillColor = System.Drawing.Color.Red;
            this.gbtn_ResetGame.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.gbtn_ResetGame.ForeColor = System.Drawing.Color.White;
            this.gbtn_ResetGame.Location = new System.Drawing.Point(66, 459);
            this.gbtn_ResetGame.Name = "gbtn_ResetGame";
            this.gbtn_ResetGame.Size = new System.Drawing.Size(180, 45);
            this.gbtn_ResetGame.TabIndex = 6;
            this.gbtn_ResetGame.Text = "Reset Game";
            this.gbtn_ResetGame.Click += new System.EventHandler(this.gbtn_ResetGame_Click);
            // 
            // gLblPlayerBackColor1
            // 
            this.gLblPlayerBackColor1.AutoSize = false;
            this.gLblPlayerBackColor1.BackColor = System.Drawing.Color.Transparent;
            this.gLblPlayerBackColor1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gLblPlayerBackColor1.ForeColor = System.Drawing.Color.Yellow;
            this.gLblPlayerBackColor1.Location = new System.Drawing.Point(496, 85);
            this.gLblPlayerBackColor1.Name = "gLblPlayerBackColor1";
            this.gLblPlayerBackColor1.Size = new System.Drawing.Size(93, 33);
            this.gLblPlayerBackColor1.TabIndex = 9;
            this.gLblPlayerBackColor1.Text = "Player 1: ";
            this.gLblPlayerBackColor1.Click += new System.EventHandler(this.guna2HtmlLabel4_Click);
            // 
            // gLblBackColor2
            // 
            this.gLblBackColor2.AutoSize = false;
            this.gLblBackColor2.BackColor = System.Drawing.Color.Transparent;
            this.gLblBackColor2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gLblBackColor2.ForeColor = System.Drawing.Color.Yellow;
            this.gLblBackColor2.Location = new System.Drawing.Point(932, 85);
            this.gLblBackColor2.Name = "gLblBackColor2";
            this.gLblBackColor2.Size = new System.Drawing.Size(84, 33);
            this.gLblBackColor2.TabIndex = 10;
            this.gLblBackColor2.Text = "Player 2: ";
            // 
            // gLbl_Player1
            // 
            this.gLbl_Player1.AutoSize = false;
            this.gLbl_Player1.BackColor = System.Drawing.Color.Transparent;
            this.gLbl_Player1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gLbl_Player1.ForeColor = System.Drawing.Color.White;
            this.gLbl_Player1.Location = new System.Drawing.Point(595, 85);
            this.gLbl_Player1.Name = "gLbl_Player1";
            this.gLbl_Player1.Size = new System.Drawing.Size(42, 33);
            this.gLbl_Player1.TabIndex = 11;
            this.gLbl_Player1.Text = "0";
            // 
            // gLbl_Player2
            // 
            this.gLbl_Player2.AutoSize = false;
            this.gLbl_Player2.BackColor = System.Drawing.Color.Transparent;
            this.gLbl_Player2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gLbl_Player2.ForeColor = System.Drawing.Color.White;
            this.gLbl_Player2.Location = new System.Drawing.Point(1033, 85);
            this.gLbl_Player2.Name = "gLbl_Player2";
            this.gLbl_Player2.Size = new System.Drawing.Size(42, 33);
            this.gLbl_Player2.TabIndex = 12;
            this.gLbl_Player2.Text = "0";
            // 
            // guna2HtmlLabel6
            // 
            this.guna2HtmlLabel6.AutoSize = false;
            this.guna2HtmlLabel6.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel6.Font = new System.Drawing.Font("Ravie", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel6.ForeColor = System.Drawing.Color.Yellow;
            this.guna2HtmlLabel6.Location = new System.Drawing.Point(581, 458);
            this.guna2HtmlLabel6.Name = "guna2HtmlLabel6";
            this.guna2HtmlLabel6.Size = new System.Drawing.Size(389, 46);
            this.guna2HtmlLabel6.TabIndex = 13;
            this.guna2HtmlLabel6.Text = "Choose an Option\r\n\r\n\r\n";
            // 
            // Lbl_Winner
            // 
            this.Lbl_Winner.AutoSize = false;
            this.Lbl_Winner.BackColor = System.Drawing.Color.Transparent;
            this.Lbl_Winner.Font = new System.Drawing.Font("Ravie", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lbl_Winner.ForeColor = System.Drawing.Color.White;
            this.Lbl_Winner.Location = new System.Drawing.Point(79, 251);
            this.Lbl_Winner.Name = "Lbl_Winner";
            this.Lbl_Winner.Size = new System.Drawing.Size(198, 38);
            this.Lbl_Winner.TabIndex = 19;
            this.Lbl_Winner.Text = "In Progress";
            // 
            // gpb_Player2
            // 
            this.gpb_Player2.FillColor = System.Drawing.Color.Transparent;
            this.gpb_Player2.Image = global::WindowsFormsApp13.Properties.Resources.Question;
            this.gpb_Player2.ImageRotate = 0F;
            this.gpb_Player2.Location = new System.Drawing.Point(881, 143);
            this.gpb_Player2.Name = "gpb_Player2";
            this.gpb_Player2.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            this.gpb_Player2.Size = new System.Drawing.Size(282, 225);
            this.gpb_Player2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.gpb_Player2.TabIndex = 18;
            this.gpb_Player2.TabStop = false;
            // 
            // gpb_Player1
            // 
            this.gpb_Player1.FillColor = System.Drawing.Color.Transparent;
            this.gpb_Player1.Image = global::WindowsFormsApp13.Properties.Resources.Question;
            this.gpb_Player1.ImageRotate = 0F;
            this.gpb_Player1.Location = new System.Drawing.Point(446, 134);
            this.gpb_Player1.Name = "gpb_Player1";
            this.gpb_Player1.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            this.gpb_Player1.Size = new System.Drawing.Size(282, 225);
            this.gpb_Player1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.gpb_Player1.TabIndex = 17;
            this.gpb_Player1.TabStop = false;
            // 
            // btn_Scissors
            // 
            this.btn_Scissors.BackgroundImage = global::WindowsFormsApp13.Properties.Resources.Scissors;
            this.btn_Scissors.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btn_Scissors.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_Scissors.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_Scissors.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_Scissors.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_Scissors.FillColor = System.Drawing.Color.Transparent;
            this.btn_Scissors.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btn_Scissors.ForeColor = System.Drawing.Color.White;
            this.btn_Scissors.Location = new System.Drawing.Point(918, 546);
            this.btn_Scissors.Name = "btn_Scissors";
            this.btn_Scissors.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            this.btn_Scissors.Size = new System.Drawing.Size(93, 89);
            this.btn_Scissors.TabIndex = 16;
            this.btn_Scissors.Tag = "Scissors";
            this.btn_Scissors.Click += new System.EventHandler(this.guna2CircleButton3_Click);
            // 
            // btn_Rock
            // 
            this.btn_Rock.BackgroundImage = global::WindowsFormsApp13.Properties.Resources.Rock;
            this.btn_Rock.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btn_Rock.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_Rock.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_Rock.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_Rock.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_Rock.FillColor = System.Drawing.Color.Transparent;
            this.btn_Rock.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btn_Rock.ForeColor = System.Drawing.Color.White;
            this.btn_Rock.Location = new System.Drawing.Point(524, 546);
            this.btn_Rock.Name = "btn_Rock";
            this.btn_Rock.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            this.btn_Rock.Size = new System.Drawing.Size(93, 89);
            this.btn_Rock.TabIndex = 15;
            this.btn_Rock.Tag = "Rock";
            this.btn_Rock.Click += new System.EventHandler(this.guna2CircleButton2_Click);
            // 
            // btn_Paper
            // 
            this.btn_Paper.BackgroundImage = global::WindowsFormsApp13.Properties.Resources.Peper;
            this.btn_Paper.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btn_Paper.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_Paper.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_Paper.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_Paper.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_Paper.FillColor = System.Drawing.Color.Transparent;
            this.btn_Paper.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btn_Paper.ForeColor = System.Drawing.Color.White;
            this.btn_Paper.Location = new System.Drawing.Point(721, 546);
            this.btn_Paper.Name = "btn_Paper";
            this.btn_Paper.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            this.btn_Paper.Size = new System.Drawing.Size(93, 89);
            this.btn_Paper.TabIndex = 14;
            this.btn_Paper.Tag = "Paper";
            this.btn_Paper.Click += new System.EventHandler(this.guna2CircleButton1_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Black;
            this.ClientSize = new System.Drawing.Size(1367, 739);
            this.Controls.Add(this.Lbl_Winner);
            this.Controls.Add(this.gpb_Player2);
            this.Controls.Add(this.gpb_Player1);
            this.Controls.Add(this.btn_Scissors);
            this.Controls.Add(this.btn_Rock);
            this.Controls.Add(this.btn_Paper);
            this.Controls.Add(this.guna2HtmlLabel6);
            this.Controls.Add(this.gLbl_Player2);
            this.Controls.Add(this.gLbl_Player1);
            this.Controls.Add(this.gLblBackColor2);
            this.Controls.Add(this.gLblPlayerBackColor1);
            this.Controls.Add(this.gbtn_ResetGame);
            this.Controls.Add(this.gbtn_StartGame);
            this.Controls.Add(this.guna2HtmlLabel3);
            this.Controls.Add(this.guna2NumericUpDown1);
            this.Controls.Add(this.guna2HtmlLabel2);
            this.Name = "Form1";
            this.Text = "Stone Paper Scissors";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.Form1_Paint);
            ((System.ComponentModel.ISupportInitialize)(this.guna2NumericUpDown1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gpb_Player2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gpb_Player1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel2;
        private Guna.UI2.WinForms.Guna2NumericUpDown guna2NumericUpDown1;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel3;
        private Guna.UI2.WinForms.Guna2Button gbtn_StartGame;
        private Guna.UI2.WinForms.Guna2Button gbtn_ResetGame;
        private Guna.UI2.WinForms.Guna2HtmlLabel gLblPlayerBackColor1;
        private Guna.UI2.WinForms.Guna2HtmlLabel gLblBackColor2;
        private Guna.UI2.WinForms.Guna2HtmlLabel gLbl_Player1;
        private Guna.UI2.WinForms.Guna2HtmlLabel gLbl_Player2;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel6;
        private Guna.UI2.WinForms.Guna2CircleButton btn_Paper;
        private Guna.UI2.WinForms.Guna2CircleButton btn_Rock;
        private Guna.UI2.WinForms.Guna2CircleButton btn_Scissors;
        private Guna.UI2.WinForms.Guna2CirclePictureBox gpb_Player1;
        private Guna.UI2.WinForms.Guna2CirclePictureBox gpb_Player2;
        private Guna.UI2.WinForms.Guna2HtmlLabel Lbl_Winner;
    }
}


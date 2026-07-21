using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp13.Properties;

namespace WindowsFormsApp13
{

    
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }


        bool isGameRuuning = false;
        bool isPlayer1 = false;
        int player1Score=0;
        int player2Score=0;
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void guna2GroupBox1_Click(object sender, EventArgs e)
        {

        }

        private void guna2CheckBox1_CheckedChanged(object sender, EventArgs e)
        {
            
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Color White = Color.FromArgb(255, 255, 255);
            Pen pen = new Pen(White);
            pen.Width = 10;
            pen.StartCap= System.Drawing.Drawing2D.LineCap.Round;
            pen.EndCap= System.Drawing.Drawing2D.LineCap.Round;

            e.Graphics.DrawLine(pen, 400, 10, 400, 715);

        }

        private void guna2HtmlLabel3_Click(object sender, EventArgs e)
        {

        }

        private void guna2CirclePictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void guna2HtmlLabel4_Click(object sender, EventArgs e)
        {

        }

        private void guna2PictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void guna2PictureBox2_Click(object sender, EventArgs e)
        {

        }
       
        private void IncreasResultforPlayer2()
        {
            player2Score++;
           
           
            gLbl_Player2.Text = player2Score.ToString();



        }
        private void IncreasResultforPlayer1()
        {

            player1Score++;
            
           
            gLbl_Player1.Text = player1Score.ToString();



        }
        private void ShowGameOverMessage(string Message)
        {

            if (MessageBox.Show(Message, "Game Over", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
            {
                ResetGame();
                return;
            }

            else
            {
                this.Close();
            }



        }
      private void UpdateScore(string PLayer)
        {
             if (PLayer == "Player1")
                    IncreasResultforPlayer1();

            else if (PLayer == "Player2")
                     IncreasResultforPlayer2();

            else
                return;
        }

        string DetermineWinner()

        {

            string Player1Choice = gpb_Player1.Tag.ToString();
            string Player2Choice = gpb_Player2.Tag.ToString();

            if (Player1Choice == "Rock" && Player2Choice.ToString() == "Paper")

            {
                return "Player2";

            }

            else if (Player1Choice == "Paper" && Player2Choice == "Scissors")
            {
                return "Player2";

            }

            else if (Player1Choice == "Scissors" && Player2Choice == "Rock")

            {

                return "Player2";
            }

            else if ((Player1Choice == Player2Choice))
            {

                return"";

            }
            else
            {
                return "Player1";

            }

        }

        private void CheckGameOver()
        {

            string Message = "";

            if (guna2NumericUpDown1.Value == player1Score)
            {

                Message = "The Winner is Player1!" +

                     "\n\nFinal Score:" +
                     " \nPlayer1: " + gLbl_Player1.Text +
                     "\nPlayer2: " + gLbl_Player2.Text +

                     "\n\nDo you want to playe again? ";
                Lbl_Winner.Text = "Player1";


               

            }


            else if (guna2NumericUpDown1.Value == player2Score)

            {

                Message = "The Winner is Player2 !" +

                    "\n\nFinal Score: " +
                    "\nPlayer2: " + gLbl_Player2.Text +
                    "\nPlayer1:" + gLbl_Player1.Text +

                    "\n\nDo you want to play again? ";
                Lbl_Winner.Text = "Player2";



              

            }
            else
            {
                return;
            }

            ShowGameOverMessage(Message);
        }
        void CheckwWinner()
        {

            if (gpb_Player1.Tag==null|| gpb_Player2.Tag == null)
            {
                return;
            }


            string Player1Choice = gpb_Player1.Tag.ToString();
            string Player2Choice = gpb_Player2.Tag.ToString();

            // Check Final Winner
            string Winner = DetermineWinner();

            UpdateScore(Winner);


          

            CheckGameOver();


           


            

        }

    
       

        private void ChoosePlayer1(object sender)
        {

            Guna2CircleButton btn = (Guna2CircleButton)sender;
            isPlayer1 = false;
            gpb_Player1.Tag = btn.Tag;

            gLblBackColor2.BorderStyle = BorderStyle.Fixed3D;
            gLblPlayerBackColor1.BorderStyle = BorderStyle.None;



        }

        private void ChoosePlayer2(object sender)
        {


            Guna2CircleButton btn = (Guna2CircleButton)sender;
            isPlayer1 = true;
            gpb_Player2.Tag = btn.Tag;

            gLblPlayerBackColor1.BorderStyle = BorderStyle.Fixed3D;
            gLblBackColor2.BorderStyle = BorderStyle.None;




        }
       private void ChooseMove(object sender,Image image)
        {

           
            if (isPlayer1)
            {
                ChoosePlayer1(sender);
                gpb_Player1.Image = image;

            }
            else
            {
                ChoosePlayer2(sender);
                gpb_Player2.Image = image;
            }
            CheckwWinner();
        }

       
        private void ChoosePlayers(object sender)
        {
            
    
           Guna2CircleButton btn = (Guna2CircleButton)sender;

            string choice = btn.Tag.ToString();
                switch (choice)

                {
                    case "Rock":
                    
                    ChooseMove(btn,Resources.Rock);


                        break;

                    case "Paper":



                    ChooseMove(btn, Resources.Peper);

                    break;

                    case "Scissors":



                    ChooseMove(btn, Resources.Scissors);

                    break;



                }


        }
        private void guna2CircleButton2_Click(object sender, EventArgs e)
        {
            if (isGameRuuning)
            {
                ChoosePlayers(sender);

            }
        }

        private void guna2CircleButton1_Click(object sender, EventArgs e)
        {

            if (isGameRuuning)
            {
                ChoosePlayers(sender);

            }
        }

        private void guna2CircleButton3_Click(object sender, EventArgs e)
        {
            if (isGameRuuning)
            {

                ChoosePlayers(sender);
            }
        }

        private void gbtn_StartGame_Click(object sender, EventArgs e)
        {

           if (isGameRuuning)
            {
                gLblPlayerBackColor1.BorderStyle = BorderStyle.Fixed3D;
                isPlayer1 = true;

            }
           
        }

        private void guna2NumericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            if (guna2NumericUpDown1.Value > 0)
            {
                isGameRuuning = true;
               
            }

          
        }

        private void ResetScore()
        {
            player1Score = 0;
            player2Score = 0;
            gLbl_Player1.Text = "0";
            gLbl_Player2.Text = "0";
        }

        private void ResetChoice()
        {
            isPlayer1 = false;
            isGameRuuning = false;

        }

        private void ResetImage()
        {
            gpb_Player1.Image = Resources.Question;
            gpb_Player2.Image = Resources.Question;


        }

        private void ResetLabels()
        {


            gLblBackColor2.BackColor = Color.Transparent;

            gLblPlayerBackColor1.BackColor = Color.Transparent;

        }
        private void ResetTageImage()
        {
            gpb_Player1.Tag = null;

            gpb_Player2.Tag = null;

        }
        private void ResetGame()
        {
            
            guna2NumericUpDown1.Value = 0;

            ResetScore();
            ResetChoice();
            ResetImage();
            ResetLabels();
            ResetTageImage();
           
              
           
          

            Lbl_Winner.Text = "In Progress";

        }
        private void gbtn_ResetGame_Click(object sender, EventArgs e)
        {
            ResetGame();
        }
    }
}

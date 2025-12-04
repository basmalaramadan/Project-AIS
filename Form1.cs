using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tic_Tac_Toe_Game.Properties;

namespace Tic_Tac_Toe_Game
{
    public partial class frmForm1 : Form
    {
        enum enWinner { Player1 , Player2 , Draw , GameInProgress};
        enum enPlayer { Player1 , Player2};
        enPlayer playerturn = enPlayer.Player1;
        struct stGameStatues
        {
            public enWinner Winner;
            public bool GameOver;
            public short PlayCount;
        }
        stGameStatues GameStatues;
        void EndGame()
        {
            lbPlayer.Text = "Game Over";
            switch(GameStatues.Winner)
            {
                case enWinner.Player1:
                    lbWinner.Text = "Player1";
                    break;
                case enWinner.Player2:
                    lbWinner.Text = "Player2";
                    break;
               default:
                    lbWinner.Text = "Draw";
                    break;
            }
            MessageBox.Show("Game Over", "Game Over", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        public bool CheckValues(PictureBox pic1, PictureBox pic2 ,PictureBox pic3 )
        {
            if (pic1.Tag.ToString() != "?" && pic1.Tag.ToString() == pic2.Tag.ToString() 
                &&pic1.Tag.ToString()== pic3.Tag.ToString())
            {
                pic1.BackColor = Color.GreenYellow;
                pic2.BackColor = Color.GreenYellow;
                pic3.BackColor = Color.GreenYellow;

                if(pic1.Tag.ToString() == "X")
                {
                    GameStatues.Winner = enWinner.Player1;
                    GameStatues.GameOver = true;
                    EndGame();
                    return true;
                }
                else
                {
                    GameStatues.Winner = enWinner.Player2;
                    GameStatues.GameOver = true;
                    EndGame();
                    return true;
                }

            }
            else
            {
                GameStatues.GameOver = false;
                return false;
            }
        }
        public void CheckWinner()
        {
            if (CheckValues(pictureBox1, pictureBox2, pictureBox3))
                return;
            if (CheckValues(pictureBox4, pictureBox5, pictureBox6))
                return;
            if (CheckValues(pictureBox7, pictureBox8, pictureBox9))
                return;
            if (CheckValues(pictureBox1, pictureBox4, pictureBox7))
                return;
            if (CheckValues(pictureBox2, pictureBox5, pictureBox8))
                return;
            if (CheckValues(pictureBox3, pictureBox6, pictureBox9))
                return;
            if (CheckValues(pictureBox1, pictureBox5, pictureBox9))
                return;
            if (CheckValues(pictureBox3, pictureBox5, pictureBox7))
                return;




        }
        public void ChangeImage(PictureBox pic)
        {
            if(pic.Tag.ToString() == "?")
            {
                switch(playerturn)
                {
                    case enPlayer.Player1:
                        pic.Image = Resources.x3;
                        playerturn = enPlayer.Player2;
                        lbPlayer.Text = "Player 2";
                        GameStatues.PlayCount++;
                        pic.Tag = "X";
                        CheckWinner();
                        break;
                    case enPlayer.Player2:
                        pic.Image = Resources.o3;
                        playerturn = enPlayer.Player1;
                        lbPlayer.Text = "Player 1";
                        GameStatues.PlayCount++;
                        pic.Tag = "O";
                        CheckWinner();
                        break;



                }
            }
            else
            {
                MessageBox.Show("Wrong Choice", "Wrong", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            if(GameStatues.PlayCount == 9)
            {
                GameStatues.GameOver = true;
                GameStatues.Winner = enWinner.Draw;
                EndGame();
            }
        }
        
        
            
        public frmForm1()
        {
            InitializeComponent();
        }

      
       

        private void btnRestart_Paint(object sender, PaintEventArgs e)
        {
            Color white = Color.White;
            Pen pen = new Pen(white);
            pen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
            pen.EndCap = System.Drawing.Drawing2D.LineCap.Round;

            pen.Width = 10;
            //(Start point(horizental , vertacall) - End point(horiz , verical)
            e.Graphics.DrawLine(pen, 350, 90, 350, 330);
            e.Graphics.DrawLine(pen, 490, 90, 490, 330);
            e.Graphics.DrawLine(pen, 250, 160, 650, 160);
            e.Graphics.DrawLine(pen, 250, 250, 650, 250);
        }

        private void pictureBox_Click(object sender, EventArgs e)
        {

            ChangeImage((PictureBox)sender);
        }

      
        private void RestPic(PictureBox pic)
        {
            pic.Image = Resources.q9;
            pic.Tag = "?";
            pic.BackColor = Color.Transparent;

        }
        private void RestartGame()
        {

            RestPic(pictureBox1);
            RestPic(pictureBox2);
            RestPic(pictureBox3);
            RestPic(pictureBox4);
            RestPic(pictureBox5);
            RestPic(pictureBox6);
            RestPic(pictureBox7);
            RestPic(pictureBox8);
            RestPic(pictureBox9);


            playerturn = enPlayer.Player1;
            lbPlayer.Text = "Player 1";
           GameStatues.PlayCount = 0;
            GameStatues.GameOver = false;
            GameStatues.Winner = enWinner.GameInProgress;
            lbWinner.Text = "In Progress";



        }
        private void button1_Click(object sender, EventArgs e)
        {
            RestartGame();
          

        }
    }
}

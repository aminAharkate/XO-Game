//using System;
//using System.Collections.Generic;
//using System.ComponentModel;
//using System.Data;
//using System.Drawing;
//using System.IO;
//using System.Linq;
//using System.Resources;
//using System.Runtime.InteropServices.WindowsRuntime;
//using System.Text;
//using System.Threading.Tasks;
//using System.Windows.Forms;
//using System.Xml.Linq;
//using XO_Game_Final.Properties;


////using XO_Game_Final.Properties;

//namespace XO_Game_Final
//{
//    public partial class XoGame : Form
//    {

//        stGameStatus GameStatus;
//        enPlayer PlayerTurn = enPlayer.Player1;
//        enum enPlayer
//        {
//            Player1,
//            Player2
//        }

//        enum enWinner
//        {
//            Player1,
//            Player2,
//            Draw,
//            GameInProgress
//        }

//        struct stGameStatus
//        {
//            public enWinner Winner;
//            public bool GameOver;
//            public short PlayCount;

//        }






//        public bool CheckValues(Button btn1, Button btn2, Button btn3)
//        {


//            if (btn1.Tag.ToString() != "?" && btn1.Tag.ToString() == btn2.Tag.ToString() && btn1.Tag.ToString() == btn3.Tag.ToString())
//            {

//                btn1.BackColor = Color.GreenYellow;
//                btn2.BackColor = Color.GreenYellow;
//                btn3.BackColor = Color.GreenYellow;

//                if (btn1.Tag.ToString() == "X")
//                {
//                    GameStatus.Winner = enWinner.Player1;
//                    GameStatus.GameOver = true;
//                    EndGame();
//                    return true;
//                }
//                else
//                {
//                    GameStatus.Winner = enWinner.Player2;
//                    GameStatus.GameOver = true;
//                    EndGame();
//                    return true;
//                }

//            }

//            GameStatus.GameOver = false;
//            return false;


//        }

//        void EndGame()
//        {

//            lblTurn.Text = "Game Over";
//            switch (GameStatus.Winner)
//            {

//                case enWinner.Player1:

//                       lblWinner.Text = "Player1";
//                        break;

//                case enWinner.Player2:

//                        lblWinner.Text = "Player2";
//                        break;

//                default:

//                        lblWinner.Text = "Draw";
//                        break;

//            }

//            MessageBox.Show("GameOver", "GameOver", MessageBoxButtons.OK, MessageBoxIcon.Information);

//        }

//        public void  CheckWinner()
//        {


//            //checked rows
//            //check Row1
//            if (CheckValues(button1, button2, button3))
//             return;

//            //check Row2
//            if (CheckValues(button4, button5, button6))
//                return;

//            //check Row3
//            if (CheckValues(button7, button8, button9))
//                return;

//            //checked cols
//            //check col1
//            if (CheckValues(button1, button4, button7))
//                return;

//            //check col2
//            if (CheckValues(button2, button5, button8))
//                return;

//            //check col3
//            if (CheckValues(button3, button6, button9))
//                return;

//            //check Diagonal

//            //check Diagonal1
//            if (CheckValues(button1, button5, button9))
//                return;

//            //check Diagonal2
//            if (CheckValues(button3, button5, button7))
//                return;


//        }


//        public void ChangeImage(Button btn)
//        {

//            if (btn.Tag.ToString()=="?")
//            {
//                switch (PlayerTurn)
//                {
//                    case enPlayer.Player1:
//                        btn.Image = Resources.X;
//                        PlayerTurn= enPlayer.Player2;
//                        lblTurn.Text = "Player 2";
//                        GameStatus.PlayCount++;
//                        btn.Tag = "X";
//                        CheckWinner();
//                        break;
//                    case enPlayer.Player2:
//                        btn.Image = Resources.O;
//                        PlayerTurn = enPlayer.Player1;
//                        lblTurn.Text = "Player 1";
//                        GameStatus.PlayCount++;
//                        btn.Tag = "O";
//                        CheckWinner();
//                        break;
//                }
//            }

//            else

//            {
//                MessageBox.Show("Wrong Choice","Worng",MessageBoxButtons.OK,MessageBoxIcon.Error);
//            }

//            if(GameStatus.PlayCount ==9)
//            {
//                GameStatus.GameOver = true;
//                GameStatus.Winner = enWinner.Draw;
//                EndGame();
//            }


//        }

//        public XoGame()
//        {
//            InitializeComponent();
//        }


//        private void button_Click(object sender, EventArgs e)
//        {
//            ChangeImage( (Button) sender);
//        }


//        private void Form1_Load(object sender, EventArgs e)
//        {

//        }

//        private void RestButton(Button btn)
//        {
//            //btn.Image = Image.FromFile(@"Resources\question_mark_96.png");
//            btn.Image = Resources.question_mark_96;
//            btn.Tag = "?";
//            btn.BackColor = Color.Transparent;

//        }
//        private void RestartGame()
//        {

//            RestButton(button1);
//            RestButton(button2);
//            RestButton(button3);
//            RestButton(button4);
//            RestButton(button5);
//            RestButton(button6);
//            RestButton(button7);
//            RestButton(button8);
//            RestButton(button9);

//            PlayerTurn = enPlayer.Player1;
//            lblTurn.Text = "Player 1";
//            GameStatus.PlayCount =0;
//            GameStatus.GameOver = false;
//            GameStatus.Winner = enWinner.GameInProgress;
//            lblWinner.Text = "In Progress";



//        }
//        private void btnRestart_Click(object sender, EventArgs e)
//        {
//            RestartGame();

//        }


//        private void Form1_Paint(object sender, PaintEventArgs e)
//        {

//            Color white = Color.FromArgb(143, 62, 202);
//            Pen whitePen = new Pen(white);
//            whitePen.Width = 15;
//            //whitePen.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;
//            whitePen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
//            whitePen.EndCap = System.Drawing.Drawing2D.LineCap.Round;

//            //draw Horizental lines
//            e.Graphics.DrawLine(whitePen, 550, 250, 1100, 250);
//            e.Graphics.DrawLine(whitePen, 550, 400, 1100, 400);

//            //draw Vertical lines
//            e.Graphics.DrawLine(whitePen, 710, 140, 710, 500);
//            e.Graphics.DrawLine(whitePen, 940, 140, 940, 500);



//        }
//    }
//}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Resources;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using XO_Game_Final.Properties; // REMOVED DUPLICATE

namespace XO_Game_Final
{
    public partial class XoGame : Form
    {
        stGameStatus GameStatus;
        enPlayer PlayerTurn = enPlayer.Player1;

        enum enPlayer
        {
            Player1,
            Player2
        }

        enum enWinner
        {
            Player1,
            Player2,
            Draw,
            GameInProgress
        }

        struct stGameStatus
        {
            public enWinner Winner;
            public bool GameOver;
            public short PlayCount;
        }

        public bool CheckValues(Button btn1, Button btn2, Button btn3)
        {
            if (btn1.Tag.ToString() != "?" && btn1.Tag.ToString() == btn2.Tag.ToString() && btn1.Tag.ToString() == btn3.Tag.ToString())
            {
                //btn1.BackColor = Color.GreenYellow;
                //btn2.BackColor = Color.GreenYellow;
                //btn3.BackColor = Color.GreenYellow;

                if (btn1.Tag.ToString() == "X")
                {
                    GameStatus.Winner = enWinner.Player1;
                    GameStatus.GameOver = true;
                    EndGame();
                    return true;
                }
                else
                {
                    GameStatus.Winner = enWinner.Player2;
                    GameStatus.GameOver = true;
                    EndGame();
                    return true;
                }
            }

            GameStatus.GameOver = false;
            return false;
        }

        void EndGame()
        {
            lblTurn.Text = "Game Over";
            switch (GameStatus.Winner)
            {
                case enWinner.Player1:
                    lblWinner.Text = "Player1";
                    break;
                case enWinner.Player2:
                    lblWinner.Text = "Player2";
                    break;
                default:
                    lblWinner.Text = "Draw";
                    break;
            }

            MessageBox.Show("Game Over", "Game Over", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public void CheckWinner()
        {
            // Check rows
            if (CheckValues(button1, button2, button3)) return;
            if (CheckValues(button4, button5, button6)) return;
            if (CheckValues(button7, button8, button9)) return;

            // Check columns
            if (CheckValues(button1, button4, button7)) return;
            if (CheckValues(button2, button5, button8)) return;
            if (CheckValues(button3, button6, button9)) return;

            // Check diagonals
            if (CheckValues(button1, button5, button9)) return;
            if (CheckValues(button3, button5, button7)) return;
        }

        public void ChangeImage(Button btn)
        {
            if (btn.Tag.ToString() == "?")
            {
                switch (PlayerTurn)
                {
                    case enPlayer.Player1:
                        btn.Image = Resources.X;
                        PlayerTurn = enPlayer.Player2;
                        lblTurn.Text = "Player 2";
                        GameStatus.PlayCount++;
                        btn.Tag = "X";
                        CheckWinner();
                        break;
                    case enPlayer.Player2:
                        btn.Image = Resources.O;
                        PlayerTurn = enPlayer.Player1;
                        lblTurn.Text = "Player 1";
                        GameStatus.PlayCount++;
                        btn.Tag = "O";
                        CheckWinner();
                        break;
                }
            }
            else
            {
                MessageBox.Show("Invalid move - cell already taken", "Invalid Move",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            if (GameStatus.PlayCount == 9 && !GameStatus.GameOver)
            {
                GameStatus.GameOver = true;
                GameStatus.Winner = enWinner.Draw;
                EndGame();
            }
        }

        public XoGame()
        {
            InitializeComponent();
        }

        private void button_Click(object sender, EventArgs e)
        {
            if (!GameStatus.GameOver)
            {
                ChangeImage((Button)sender);
            }
            else
            {
                MessageBox.Show("Game is over. Please restart to play again.", "Game Over",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Initialize game state
            RestartGame();
        }

        private void RestButton(Button btn)
        {
            // Use the commented alternative if Resources still don't work
            try
            {
                btn.Image = Resources.question_mark_96;
            }
            catch
            {
                // Fallback: Create a simple question mark image
                Bitmap bmp = new Bitmap(64, 64);
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.Clear(Color.Transparent);
                    g.DrawString("?", new Font("Arial", 24, FontStyle.Bold),
                        Brushes.White, 22, 15);
                }
                btn.Image = bmp;
            }

            btn.Tag = "?";
            btn.BackColor = Color.Transparent;
        }

        private void RestartGame()
        {
            // Reset all buttons
            RestButton(button1);
            RestButton(button2);
            RestButton(button3);
            RestButton(button4);
            RestButton(button5);
            RestButton(button6);
            RestButton(button7);
            RestButton(button8);
            RestButton(button9);

            // Reset game state
            PlayerTurn = enPlayer.Player1;
            lblTurn.Text = "Player 1";
            GameStatus.PlayCount = 0;
            GameStatus.GameOver = false;
            GameStatus.Winner = enWinner.GameInProgress;
            lblWinner.Text = "In Progress";
        }

        private void btnRestart_Click(object sender, EventArgs e)
        {
            RestartGame();
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Color gridColor = Color.FromArgb(143, 62, 202); // Purple color
            Pen gridPen = new Pen(gridColor);
            gridPen.Width = 15;
            gridPen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
            gridPen.EndCap = System.Drawing.Drawing2D.LineCap.Round;

            // Draw horizontal lines
            e.Graphics.DrawLine(gridPen, 550, 250, 1100, 250);
            e.Graphics.DrawLine(gridPen, 550, 400, 1100, 400);

            // Draw vertical lines
            e.Graphics.DrawLine(gridPen, 710, 140, 710, 500);
            e.Graphics.DrawLine(gridPen, 940, 140, 940, 500);
        }
    }
}
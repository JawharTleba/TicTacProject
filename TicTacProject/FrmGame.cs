using System;
using System.Windows.Forms;

namespace TicTacToeWindowsForms
{
    public partial class FrmGame : Form
    {
        private string player1Name;
        private string player2Name;
        private char player1Symbol;
        private char player2Symbol;
        private bool player1Turn;
        private Button[] buttons;

        public FrmGame(string p1Name, string p2Name, char p1Symbol, char p2Symbol, bool p1First)
        {
            InitializeComponent();

            player1Name = p1Name;
            player2Name = p2Name;
            player1Symbol = p1Symbol;
            player2Symbol = p2Symbol;
            player1Turn = p1First;

            buttons = new Button[] { btn1, btn2, btn3, btn4, btn5, btn6, btn7, btn8, btn9 };
        }

        private void Button_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender!;

            // حدد رمز اللاعب وضعه علي الزر
            btn.Text = player1Turn ? player1Symbol.ToString() : player2Symbol.ToString();
            //عطل الزر بعد الضغط عليه
            btn.Enabled = false;

            if (CheckWinner())
            {
                MessageBox.Show($"{(player1Turn ? player1Name : player2Name)} فاز!");
                DisableAll();
            }
            else if (IsDraw())
            {
                MessageBox.Show("تعادل!");
                DisableAll();
            }
            else
            {//تبدل دور اللاعب
                player1Turn = !player1Turn;
            }
        }

        private bool CheckWinner()
        {
            //تحدد الفائز
            int[,] winLines = new int[,] {
                {0,1,2},{3,4,5},{6,7,8},{0,3,6},{1,4,7},{2,5,8},{0,4,8},{2,4,6}
            };
            for (int i = 0; i < winLines.GetLength(0); i++)
            {
                // تحقق اذا كانت الازرار غير فارغة نصوصها متساوية تعني نفس اللاعب ضغط
                int a = winLines[i, 0];
                int b = winLines[i, 1];
                int c = winLines[i, 2];
                if (buttons[a].Text != "" && buttons[a].Text == buttons[b].Text && buttons[b].Text == buttons[c].Text)
                {
                    return true;
                }

            }
            return false;
        }

        private bool IsDraw()
        {
            //تعادل
            foreach (Button btn in buttons) if (btn.Enabled) return false;
            return true;
        }

        private void DisableAll()
        {
            //لم يفز أحد
            foreach (Button btn in buttons) btn.Enabled = false;
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            //اعادة تشغيل اللعبة ويتم تفعيل كل الازرار
            foreach (Button btn in buttons) { btn.Text = ""; btn.Enabled = true; }
            player1Turn = true;
        }

        private void FrmGame_Load(object sender, EventArgs e)
        {

        }
    }
}
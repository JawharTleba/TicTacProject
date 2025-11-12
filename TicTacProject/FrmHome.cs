using System;
using System.Windows.Forms;

namespace TicTacToeWindowsForms
{
    public partial class FrmSettingBlay : Form
    {//œ«·… «·»‰«¡ ·«ŸÂ«— ﬂ· «·⁄‰«’—
        public FrmSettingBlay()
        {
            InitializeComponent();
        }
        
        private void btnStartGame_Click(object sender, EventArgs e)
        {// Œ“Ì‰ «”„«¡ «··«⁄»Ì‰ Ê«·—„Ê“
            string player1Name = txtPlayer1.Text;
            string player2Name = txtPlayer2.Text;
            char player1Symbol = comboPlayer1.SelectedItem?.ToString()?[0] ?? ' ';
            char player2Symbol = comboPlayer2.SelectedItem?.ToString()?[0] ?? ' ';
            bool player1First = radioPlayer1First.Checked;
            //Ã“∆Ì… «· Õﬁﬁ
            if (string.IsNullOrWhiteSpace(player1Name) || string.IsNullOrWhiteSpace(player2Name) ||
                player1Symbol == ' ' || player2Symbol == ' ' || player1Symbol == player2Symbol)
            {
                MessageBox.Show("«·—Ã«¡ „·¡ «·ÕﬁÊ· Ê«· √ﬂœ „‰ √‰ «·—„“Ì‰ „Œ ·›Ì‰!");
                return;
            }
            //··–Â«» ·‰«›–… «··⁄»
            FrmGame gameForm = new FrmGame(player1Name, player2Name, player1Symbol, player2Symbol, player1First);
            gameForm.Show();
            this.Hide();
           
        }

        private void comboPlayer1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboPlayer2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtPlayer1_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtPlayer2_TextChanged(object sender, EventArgs e)
        {

        }

        private void Frmsetting_Load(object sender, EventArgs e)
        {

        }

        private void radioPlayer1First_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
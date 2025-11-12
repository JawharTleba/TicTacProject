namespace TicTacToeWindowsForms
{
    partial class FrmSettingBlay
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            txtPlayer1 = new TextBox();
            txtPlayer2 = new TextBox();
            comboPlayer1 = new ComboBox();
            comboPlayer2 = new ComboBox();
            radioPlayer1First = new RadioButton();
            radioPlayer2First = new RadioButton();
            btnStartGame = new Button();
            PlayerFirstGame = new Label();
            SuspendLayout();
            // 
            // txtPlayer1
            // 
            txtPlayer1.Location = new Point(12, 12);
            txtPlayer1.Name = "txtPlayer1";
            txtPlayer1.PlaceholderText = "اسم اللاعب الأول";
            txtPlayer1.Size = new Size(225, 27);
            txtPlayer1.TabIndex = 6;
            txtPlayer1.TextChanged += txtPlayer1_TextChanged;
            // 
            // txtPlayer2
            // 
            txtPlayer2.Location = new Point(12, 47);
            txtPlayer2.Name = "txtPlayer2";
            txtPlayer2.PlaceholderText = "اسم اللاعب الثاني";
            txtPlayer2.Size = new Size(225, 27);
            txtPlayer2.TabIndex = 5;
            txtPlayer2.TextChanged += txtPlayer2_TextChanged;
            // 
            // comboPlayer1
            // 
            comboPlayer1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboPlayer1.Items.AddRange(new object[] { "X", "O" });
            comboPlayer1.Location = new Point(243, 12);
            comboPlayer1.Name = "comboPlayer1";
            comboPlayer1.Size = new Size(50, 28);
            comboPlayer1.TabIndex = 4;
            comboPlayer1.SelectedIndexChanged += comboPlayer1_SelectedIndexChanged;
            // 
            // comboPlayer2
            // 
            comboPlayer2.DropDownStyle = ComboBoxStyle.DropDownList;
            comboPlayer2.Items.AddRange(new object[] { "X", "O" });
            comboPlayer2.Location = new Point(243, 47);
            comboPlayer2.Name = "comboPlayer2";
            comboPlayer2.Size = new Size(50, 28);
            comboPlayer2.TabIndex = 3;
            comboPlayer2.SelectedIndexChanged += comboPlayer2_SelectedIndexChanged;
            // 
            // radioPlayer1First
            // 
            radioPlayer1First.AutoSize = true;
            radioPlayer1First.Checked = true;
            radioPlayer1First.Location = new Point(24, 122);
            radioPlayer1First.Name = "radioPlayer1First";
            radioPlayer1First.Size = new Size(132, 24);
            radioPlayer1First.TabIndex = 2;
            radioPlayer1First.TabStop = true;
            radioPlayer1First.Text = "اللاعب الأول يبدأ";
            radioPlayer1First.CheckedChanged += radioPlayer1First_CheckedChanged;
            // 
            // radioPlayer2First
            // 
            radioPlayer2First.AutoSize = true;
            radioPlayer2First.Location = new Point(177, 122);
            radioPlayer2First.Name = "radioPlayer2First";
            radioPlayer2First.Size = new Size(137, 24);
            radioPlayer2First.TabIndex = 1;
            radioPlayer2First.Text = "اللاعب الثاني يبدأ";
            // 
            // btnStartGame
            // 
            btnStartGame.BackColor = SystemColors.ButtonShadow;
            btnStartGame.Location = new Point(61, 167);
            btnStartGame.Name = "btnStartGame";
            btnStartGame.Size = new Size(206, 30);
            btnStartGame.TabIndex = 0;
            btnStartGame.Text = "ابدأ اللعبة";
            btnStartGame.UseVisualStyleBackColor = false;
            btnStartGame.Click += btnStartGame_Click;
            // 
            // PlayerFirstGame
            // 
            PlayerFirstGame.AutoSize = true;
            PlayerFirstGame.Location = new Point(98, 90);
            PlayerFirstGame.Name = "PlayerFirstGame";
            PlayerFirstGame.Size = new Size(139, 20);
            PlayerFirstGame.TabIndex = 7;
            PlayerFirstGame.Text = "حدد من سيلعب أولا :";
            // 
            // FrmSettingBlay
            // 
            ClientSize = new Size(326, 231);
            Controls.Add(PlayerFirstGame);
            Controls.Add(btnStartGame);
            Controls.Add(radioPlayer2First);
            Controls.Add(radioPlayer1First);
            Controls.Add(comboPlayer2);
            Controls.Add(comboPlayer1);
            Controls.Add(txtPlayer2);
            Controls.Add(txtPlayer1);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmSettingBlay";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "إعداد اللعبة";
            Load += Frmsetting_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.TextBox txtPlayer1;
        private System.Windows.Forms.TextBox txtPlayer2;
        private System.Windows.Forms.ComboBox comboPlayer1;
        private System.Windows.Forms.ComboBox comboPlayer2;
        private System.Windows.Forms.RadioButton radioPlayer1First;
        private System.Windows.Forms.RadioButton radioPlayer2First;
        private System.Windows.Forms.Button btnStartGame;
        private Label PlayerFirstGame;
    }
}
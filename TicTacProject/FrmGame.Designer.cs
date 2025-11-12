namespace TicTacToeWindowsForms
{
    partial class FrmGame
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }

        private void InitializeComponent()
        {
            btn1 = new Button();
            btn2 = new Button();
            btn3 = new Button();
            btn4 = new Button();
            btn5 = new Button();
            btn6 = new Button();
            btn7 = new Button();
            btn8 = new Button();
            btn9 = new Button();
            btnReset = new Button();
            SuspendLayout();
            // 
            // btn1
            // 
            btn1.Font = new Font("Segoe UI", 20F);
            btn1.Location = new Point(10, 10);
            btn1.Name = "btn1";
            btn1.Size = new Size(80, 80);
            btn1.TabIndex = 0;
            btn1.Click += Button_Click;
            // 
            // btn2
            // 
            btn2.Font = new Font("Segoe UI", 20F);
            btn2.Location = new Point(100, 10);
            btn2.Name = "btn2";
            btn2.Size = new Size(80, 80);
            btn2.TabIndex = 1;
            btn2.Click += Button_Click;
            // 
            // btn3
            // 
            btn3.Font = new Font("Segoe UI", 20F);
            btn3.Location = new Point(190, 10);
            btn3.Name = "btn3";
            btn3.Size = new Size(80, 80);
            btn3.TabIndex = 2;
            btn3.Click += Button_Click;
            // 
            // btn4
            // 
            btn4.Font = new Font("Segoe UI", 20F);
            btn4.Location = new Point(10, 100);
            btn4.Name = "btn4";
            btn4.Size = new Size(80, 80);
            btn4.TabIndex = 3;
            btn4.Click += Button_Click;
            // 
            // btn5
            // 
            btn5.Font = new Font("Segoe UI", 20F);
            btn5.Location = new Point(100, 100);
            btn5.Name = "btn5";
            btn5.Size = new Size(80, 80);
            btn5.TabIndex = 4;
            btn5.Click += Button_Click;
            // 
            // btn6
            // 
            btn6.Font = new Font("Segoe UI", 20F);
            btn6.Location = new Point(190, 100);
            btn6.Name = "btn6";
            btn6.Size = new Size(80, 80);
            btn6.TabIndex = 5;
            btn6.Click += Button_Click;
            // 
            // btn7
            // 
            btn7.Font = new Font("Segoe UI", 20F);
            btn7.Location = new Point(10, 190);
            btn7.Name = "btn7";
            btn7.Size = new Size(80, 80);
            btn7.TabIndex = 6;
            btn7.Click += Button_Click;
            // 
            // btn8
            // 
            btn8.Font = new Font("Segoe UI", 20F);
            btn8.Location = new Point(100, 190);
            btn8.Name = "btn8";
            btn8.Size = new Size(80, 80);
            btn8.TabIndex = 7;
            btn8.Click += Button_Click;
            // 
            // btn9
            // 
            btn9.Font = new Font("Segoe UI", 20F);
            btn9.Location = new Point(190, 190);
            btn9.Name = "btn9";
            btn9.Size = new Size(80, 80);
            btn9.TabIndex = 8;
            btn9.Click += Button_Click;
            // 
            // btnReset
            // 
            btnReset.BackColor = SystemColors.ControlDarkDark;
            btnReset.Location = new Point(10, 290);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(260, 40);
            btnReset.TabIndex = 9;
            btnReset.Text = "إعادة تشغيل";
            btnReset.UseVisualStyleBackColor = false;
            btnReset.Click += btnReset_Click;
            // 
            // FrmGame
            // 
            ClientSize = new Size(284, 341);
            Controls.Add(btn1);
            Controls.Add(btn2);
            Controls.Add(btn3);
            Controls.Add(btn4);
            Controls.Add(btn5);
            Controls.Add(btn6);
            Controls.Add(btn7);
            Controls.Add(btn8);
            Controls.Add(btn9);
            Controls.Add(btnReset);
            MaximizeBox = false;
            Name = "FrmGame";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "اللعبة";
            Load += FrmGame_Load;
            ResumeLayout(false);
        }

        private System.Windows.Forms.Button btn1;
        private System.Windows.Forms.Button btn2;
        private System.Windows.Forms.Button btn3;
        private System.Windows.Forms.Button btn4;
        private System.Windows.Forms.Button btn5;
        private System.Windows.Forms.Button btn6;
        private System.Windows.Forms.Button btn7;
        private System.Windows.Forms.Button btn8;
        private System.Windows.Forms.Button btn9;
        private System.Windows.Forms.Button btnReset;
    }
}
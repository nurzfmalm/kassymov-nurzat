namespace kassymov_nurzat
{
    partial class GameForm
    {
        private System.ComponentModel.IContainer components = null;
        private PictureBox picDino;
        private PictureBox picObstacle;
        private Button btnJump;
        private Button btnStart;
        private Button btnStop;
        private Label lblScore;
        private ComboBox comboDifficulty;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            picDino = new PictureBox();
            picObstacle = new PictureBox();
            btnJump = new Button();
            btnStart = new Button();
            btnStop = new Button();
            lblScore = new Label();
            comboDifficulty = new ComboBox();

            SuspendLayout();
            // 
            // picDino
            // 
            picDino.Size = new Size(60, 60);
            picDino.Location = new Point(50, 0);
            picDino.BackColor = Color.Transparent;
            picDino.Image = SystemIcons.Application.ToBitmap();
            picDino.SizeMode = PictureBoxSizeMode.Normal;
            // 
            // picObstacle
            // 
            picObstacle.Size = new Size(40, 60);
            picObstacle.Location = new Point(600, 0);
            picObstacle.BackColor = Color.Transparent;
            picObstacle.Image = SystemIcons.Warning.ToBitmap();
            picObstacle.SizeMode = PictureBoxSizeMode.Normal;
            // 
            // btnJump
            // 
            btnJump.Text = "Jump";
            btnJump.Location = new Point(20, 10);
            btnJump.Click += btnJump_Click;
            // 
            // btnStart
            // 
            btnStart.Text = "Start";
            btnStart.Location = new Point(100, 10);
            btnStart.Click += btnStart_Click;
            // 
            // btnStop
            // 
            btnStop.Text = "Stop";
            btnStop.Location = new Point(180, 10);
            btnStop.Click += btnStop_Click;
            // 
            // lblScore
            // 
            lblScore.Text = "Score: 0";
            lblScore.Location = new Point(300, 15);
            lblScore.AutoSize = true;
            // 
            // comboDifficulty
            // 
            comboDifficulty.Location = new Point(420, 10);
            comboDifficulty.DropDownStyle = ComboBoxStyle.DropDownList;

            // 
            // GameForm
            // 
            ClientSize = new Size(800, 400);
            Controls.Add(picDino);
            Controls.Add(picObstacle);
            Controls.Add(btnJump);
            Controls.Add(btnStart);
            Controls.Add(btnStop);
            Controls.Add(lblScore);
            Controls.Add(comboDifficulty);
            Text = "Dino Game";
            Load += GameForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }
    }
}

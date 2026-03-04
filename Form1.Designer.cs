namespace kassymov_nurzat
{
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
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(400, 220);

            var btnStart = new Button();
            var btnSettings = new Button();
            var btnScores = new Button();
            var btnExit = new Button();
            var lblTitle = new Label();

            lblTitle.Text = "Dino Menu";
            lblTitle.Font = new Font(FontFamily.GenericSansSerif, 14, FontStyle.Bold);
            lblTitle.Location = new Point(20, 10);
            lblTitle.AutoSize = true;

            btnStart.Text = "Start Game";
            btnStart.Location = new Point(20, 50);
            btnStart.Click += btnStart_Click;

            btnSettings.Text = "Settings";
            btnSettings.Location = new Point(20, 90);
            btnSettings.Click += btnSettings_Click;

            btnScores.Text = "Scores";
            btnScores.Location = new Point(150, 50);
            btnScores.Click += btnScores_Click;

            btnExit.Text = "Exit";
            btnExit.Location = new Point(150, 90);
            btnExit.Click += btnExit_Click;

            Controls.Add(lblTitle);
            Controls.Add(btnStart);
            Controls.Add(btnSettings);
            Controls.Add(btnScores);
            Controls.Add(btnExit);
            Text = "Dino Menu";
        }

        #endregion
    }
}

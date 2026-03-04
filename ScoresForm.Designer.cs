namespace kassymov_nurzat
{
    partial class ScoresForm
    {
        private System.ComponentModel.IContainer components = null;
        private ListBox listScores;
        private Button btnClear;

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
            listScores = new ListBox();
            btnClear = new Button();

            SuspendLayout();
            listScores.Location = new Point(20, 20);
            listScores.Size = new Size(240, 200);

            btnClear.Location = new Point(20, 230);
            btnClear.Text = "Clear";
            btnClear.Click += btnClear_Click;

            ClientSize = new Size(300, 300);
            Controls.Add(listScores);
            Controls.Add(btnClear);
            Text = "Scores";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}

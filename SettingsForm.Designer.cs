namespace kassymov_nurzat
{
    partial class SettingsForm
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox txtName;
        private CheckBox chkSound;
        private NumericUpDown numSpeed;
        private Button btnSave;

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
            txtName = new TextBox();
            chkSound = new CheckBox();
            numSpeed = new NumericUpDown();
            btnSave = new Button();

            SuspendLayout();
            // txtName
            txtName.Location = new Point(20, 20);
            txtName.Width = 200;
            // chkSound
            chkSound.Location = new Point(20, 60);
            chkSound.Text = "Enable Sound";
            // numSpeed
            numSpeed.Location = new Point(20, 100);
            numSpeed.Minimum = 1;
            numSpeed.Maximum = 20;
            // btnSave
            btnSave.Location = new Point(20, 140);
            btnSave.Text = "Save";
            btnSave.Click += btnSave_Click;

            ClientSize = new Size(260, 200);
            Controls.Add(txtName);
            Controls.Add(chkSound);
            Controls.Add(numSpeed);
            Controls.Add(btnSave);
            Text = "Settings";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}

namespace kassymov_nurzat
{
    public partial class SettingsForm : Form
    {
        public SettingsForm()
        {
            InitializeComponent();
            txtName.Text = AppState.PlayerName;
            chkSound.Checked = AppState.SoundEnabled;
            numSpeed.Value = AppState.Speed;
        }

        private void btnSave_Click(object? sender, EventArgs e)
        {
            AppState.PlayerName = txtName.Text;
            AppState.SoundEnabled = chkSound.Checked;
            AppState.Speed = (int)numSpeed.Value;
            MessageBox.Show("Settings saved", "Settings");
            Close();
        }
    }
}

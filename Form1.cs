namespace kassymov_nurzat
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            AppState.PlayerName = "Player";
            AppState.Speed = 6;
            AppState.SoundEnabled = true;
        }

        private void btnStart_Click(object? sender, EventArgs e)
        {
            var game = new GameForm();
            game.ShowDialog();
        }

        private void btnSettings_Click(object? sender, EventArgs e)
        {
            var s = new SettingsForm();
            s.ShowDialog();
        }

        private void btnScores_Click(object? sender, EventArgs e)
        {
            var sc = new ScoresForm();
            sc.ShowDialog();
        }

        private void btnExit_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}

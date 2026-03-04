namespace kassymov_nurzat
{
    public partial class ScoresForm : Form
    {
        public ScoresForm()
        {
            InitializeComponent();
            RefreshScores();
        }

        private void RefreshScores()
        {
            listScores.Items.Clear();
            // use a for loop to display scores
            for (int i = AppState.Scores.Count - 1; i >= 0; i--)
            {
                listScores.Items.Add($"{AppState.Scores.Count - i}. {AppState.Scores[i]}");
            }
        }

        private void btnClear_Click(object? sender, EventArgs e)
        {
            AppState.Scores.Clear();
            RefreshScores();
        }
    }
}

using System.Media;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace kassymov_nurzat
{
    public partial class GameForm : Form
    {
        private int dinoY = 0;
        private int velocity = 0;
        private int gravity = 1;
        private int score = 0;
        private System.Windows.Forms.Timer gameTimer = new System.Windows.Forms.Timer();
        private Random rnd = new();
        private int groundY = 300;
        private int MaxDinoY => groundY - picDino.Height;

        public GameForm()
        {
            InitializeComponent();

            
            for (int i = 1; i <= 5; i++)
            {
                comboDifficulty.Items.Add($"Level {i}");
            }
            comboDifficulty.SelectedIndex = 1;

            
            dinoY = groundY - picDino.Height;
            picDino.Top = dinoY;
            picObstacle.Top = groundY - picObstacle.Height;

            picDino.Image = CreateDinoBitmap(picDino.Width, picDino.Height);
            picObstacle.Image = CreateSpikesBitmap(picObstacle.Width, picObstacle.Height);

            gameTimer.Interval = 30;
            gameTimer.Tick += GameTimer_Tick;
        }

        private void GameForm_Load(object? sender, EventArgs e)
        {
            dinoY = groundY - picDino.Height;
            picDino.Top = dinoY;
            picObstacle.Top = groundY - picObstacle.Height;

            picDino.Image = CreateDinoBitmap(picDino.Width, picDino.Height);
            picObstacle.Image = CreateSpikesBitmap(picObstacle.Width, picObstacle.Height);
        }

        private void GameTimer_Tick(object? sender, EventArgs e)
        {
            velocity += gravity;
            dinoY += velocity;
            if (dinoY > MaxDinoY)
            {
                dinoY = MaxDinoY;
                velocity = 0;
            }

            picObstacle.Left -= AppState.Speed;
            if (picObstacle.Right < 0)
            {
                picObstacle.Left = Width + rnd.Next(50, 300);
                picObstacle.Top = groundY - picObstacle.Height;
                score += 10;
            }

            var dinoBox = picDino.Bounds;
            var obstacleHitBox = Rectangle.Inflate(picObstacle.Bounds, -picObstacle.Width / 5, -picObstacle.Height / 4);

            if (dinoBox.IntersectsWith(obstacleHitBox))
            {
                gameTimer.Stop();
                SystemSounds.Exclamation.Play();
                MessageBox.Show($"Game over! Score: {score}", "Game");
                AppState.Scores.Add(score);
            }

            picDino.Top = dinoY;
            lblScore.Text = "Score: " + score;
        }

        private void btnJump_Click(object? sender, EventArgs e)
        {

            if (dinoY >= MaxDinoY)
            {
                velocity = -20 - comboDifficulty.SelectedIndex * 3;
                if (AppState.SoundEnabled)
                {
                    SystemSounds.Beep.Play();
                }
            }
        }

        private void btnStart_Click(object? sender, EventArgs e)
        {
            dinoY = groundY - picDino.Height;
            velocity = 0;
            score = 0;
            picObstacle.Left = Width - 50;
            picObstacle.Top = groundY - picObstacle.Height;
            gameTimer.Start();
        }

        private void btnStop_Click(object? sender, EventArgs e)
        {
            gameTimer.Stop();
        }

        private Bitmap CreateDinoBitmap(int width, int height)
        {
            var bmp = new Bitmap(width, height, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
            using var g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.Transparent);

            var bodyRect = new Rectangle(width/8, height/3, width*6/8, height*3/8);
            using var bodyBrush = new SolidBrush(Color.FromArgb(34, 139, 34));
            g.FillEllipse(bodyBrush, bodyRect);

            var headRect = new Rectangle(width*5/8, height/8, width*3/8, height*3/8);
            g.FillEllipse(bodyBrush, headRect);

            int legY = height * 5 / 8;
            int legHeight = height - legY; 
            var legRect = new Rectangle(width/4, legY, width/5, legHeight);
            g.FillRectangle(bodyBrush, legRect);

            
            g.FillEllipse(Brushes.White, width*6/8, height/6, width/12, height/12);
            g.FillEllipse(Brushes.Black, width*6/8 + 3, height/6 + 2, width/24, height/24);

            return bmp;
        }

        private Bitmap CreateSpikesBitmap(int width, int height)
        {
            var bmp = new Bitmap(width, height, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
            using var g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.HighQuality;
            g.Clear(Color.Transparent);

            using var spikeBrush = new SolidBrush(Color.FromArgb(128, 128, 128));

            
            int spikeCount = Math.Max(3, width / 10);
            for (int i = 0; i < spikeCount; i++)
            {
                int x1 = i * width / spikeCount;
                int x2 = (i + 1) * width / spikeCount;
                var points = new Point[] {
                    new Point(x1, height),
                    new Point((x1 + x2)/2, height - (height*3/4)),
                    new Point(x2, height)
                };
                g.FillPolygon(spikeBrush, points);
                g.DrawPolygon(Pens.Black, points);
            }

            return bmp;
        }
    }
}

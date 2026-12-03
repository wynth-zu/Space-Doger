using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace SpaceDodger
{
    public partial class FormGame : Form
    {
        private string playerName;
        private int score = 0;
        private int lives = 3;
        private int fallSpeed = 3;
        private Rectangle playerShip = new Rectangle(200, 400, 40, 40);
        private List<Rectangle> asteroids = new List<Rectangle>();
        private Random rnd = new Random();

        public FormGame(string name, int difficulty)
        {
            InitializeComponent();
            playerName = name;
            this.Text = $"Space Dodger - Пилот: {playerName}";
            this.DoubleBuffered = true;

            if (difficulty == 0) fallSpeed = 2;
            else if (difficulty == 1) fallSpeed = 4;
            else fallSpeed = 7;

            timer1.Start();
        }

        private void FormGame_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left && playerShip.X > 0) playerShip.X -= 20;
            if (e.KeyCode == Keys.Right && playerShip.X < this.ClientSize.Width - playerShip.Width) playerShip.X += 20;
            Invalidate();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (rnd.Next(0, 100) < 20)
            {
                asteroids.Add(new Rectangle(rnd.Next(0, this.ClientSize.Width - 30), -30, 30, 30));
            }

            for (int i = asteroids.Count - 1; i >= 0; i--)
            {
                Rectangle ast = asteroids[i];
                ast.Y += fallSpeed;
                asteroids[i] = ast;

                if (ast.IntersectsWith(playerShip))
                {
                    asteroids.RemoveAt(i);
                    lives--;
                    if (lives <= 0) EndGame();
                }
                else if (ast.Y > this.ClientSize.Height)
                {
                    asteroids.RemoveAt(i);
                    score++;
                }
            }
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;

            Point[] shipPoints = {
                new Point(playerShip.X, playerShip.Y + playerShip.Height),
                new Point(playerShip.X + playerShip.Width / 2, playerShip.Y),
                new Point(playerShip.X + playerShip.Width, playerShip.Y + playerShip.Height)
            };
            g.FillPolygon(Brushes.Cyan, shipPoints);

            foreach (Rectangle ast in asteroids)
            {
                g.FillEllipse(Brushes.Gray, ast);
            }

            g.DrawString($"Очки: {score} | Жизни: {lives}", new Font("Segoe UI", 14, FontStyle.Bold), Brushes.White, 10, 10);
        }

        private void EndGame()
        {
            timer1.Stop();
            FormResult result = new FormResult(playerName, score);
            this.Hide();
            result.ShowDialog();
            this.Close();
        }

        private void FormGame_FormClosing(object sender, FormClosingEventArgs e)
        {
            timer1.Stop();
        }

        private void timer1_Tick_1(object sender, EventArgs e)
        {

        }
    }
}
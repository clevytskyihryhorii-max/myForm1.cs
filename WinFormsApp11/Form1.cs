using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Text.Json;
using System.Windows.Forms;

namespace WinFormsApp1
{
    // ==========================================
    // ЛОГІЧНІ КЛАСИ ГРИ (РОЗДІЛЕННЯ ЗА ТЗ)
    // ==========================================

    public class Dot
    {
        public int X { get; set; }
        public int Y { get; set; }
        public Color Color { get; set; }

        public Dot(int x, int y, Color color)
        {
            X = x;
            Y = y;
            Color = color;
        }
    }

    public class ConnectionLine
    {
        public List<Point> Points { get; set; } = new List<Point>();
        public Color Color { get; set; }

        public ConnectionLine(Color color)
        {
            Color = color;
        }
    }

    public class GameField
    {
        public int GridSize { get; private set; } = 10;
        public List<Dot> Dots { get; private set; } = new List<Dot>();
        public List<ConnectionLine> Lines { get; private set; } = new List<ConnectionLine>();

        public GameField()
        {
            // Точки 18 рівня
            Dots.Add(new Dot(1, 4, Color.Red));
            Dots.Add(new Dot(5, 6, Color.Red));
            Dots.Add(new Dot(1, 2, Color.Turquoise));
            Dots.Add(new Dot(4, 4, Color.Turquoise));
            Dots.Add(new Dot(2, 4, Color.DeepPink));
            Dots.Add(new Dot(2, 7, Color.DeepPink));
            Dots.Add(new Dot(2, 6, Color.Orange));
            Dots.Add(new Dot(1, 7, Color.Orange));
            Dots.Add(new Dot(4, 5, Color.Yellow));
            Dots.Add(new Dot(8, 4, Color.Yellow));
        }

        public Dot FindDot(int x, int y)
        {
            return Dots.Find(d => d.X == x && d.Y == y);
        }
    }

    public class MathPuzzle
    {
        public string Question { get; private set; } = "";
        private int _correctAnswer;

        public void Generate(int difficulty)
        {
            Random rand = new Random();
            int a = rand.Next(1, 10 * difficulty);
            int b = rand.Next(1, 10 * difficulty);
            int operation = rand.Next(0, 3); // 0: +, 1: -, 2: *

            if (operation == 0) { Question = $"{a} + {b} = ?"; _correctAnswer = a + b; }
            else if (operation == 1) { Question = $"{a} - {b} = ?"; _correctAnswer = a - b; }
            else { Question = $"{a} * {b} = ?"; _correctAnswer = a * b; }
        }

        public bool CheckAnswer(int answer) => answer == _correctAnswer;
    }

    public class UserProgress
    {
        public string PlayerName { get; set; } = "Гравець 1";
        public int CurrentLevel { get; set; } = 18;
        public int HighScore { get; set; } = 0;
    }

    // ==========================================
    // ГОЛОВНЕ ВІКНО ГРИ (АВТОНОМНИЙ КЛАС)
    // ==========================================

    public class Form1 : Form
    {
        private GameField field = new GameField();
        private MathPuzzle mathPuzzle = new MathPuzzle();
        private UserProgress progress = new UserProgress();

        private int cellSize = 45;
        private int gridOffsetTop = 100;
        private int gridOffsetLeft = 30;
        private int remainingMoves = 20;

        private bool isDrawing = false;
        private ConnectionLine currentLine = null;
        private Point lastGridPoint = new Point(-1, -1);

        public Form1()
        {
            this.Text = "Connect the Lines + Math Game";
            this.Size = new Size(520, 680);
            this.BackColor = Color.FromArgb(20, 20, 20);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.DoubleBuffered = true;

            LoadGameProgress();

            // Кнопка математичного бонусу
            Button mathButton = new Button();
            mathButton.Text = "➕ МАТЕМАТИЧНИЙ БОНУС (+5 ходів)";
            mathButton.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            mathButton.ForeColor = Color.White;
            mathButton.BackColor = Color.FromArgb(50, 50, 50);
            mathButton.Size = new Size(350, 45);
            mathButton.Location = new Point(80, 570);
            mathButton.FlatStyle = FlatStyle.Flat;
            mathButton.FlatAppearance.BorderSize = 0;
            mathButton.Click += MathButton_Click;
            this.Controls.Add(mathButton);

            // Явно прив'язуємо події миші без посередників
            this.MouseDown += new MouseEventHandler(Form1_MouseDown);
            this.MouseMove += new MouseEventHandler(Form1_MouseMove);
            this.MouseUp += new MouseEventHandler(Form1_MouseUp);

            this.FormClosing += (s, e) => SaveGameProgress();
        }

        private Point MouseToGrid(Point mousePos)
        {
            int x = (mousePos.X - gridOffsetLeft) / cellSize;
            int y = (mousePos.Y - gridOffsetTop) / cellSize;
            if (x >= 0 && x < field.GridSize && y >= 0 && y < field.GridSize)
                return new Point(x, y);
            return new Point(-1, -1);
        }

        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            if (remainingMoves <= 0) return;

            Point gridPt = MouseToGrid(e.Location);
            if (gridPt.X != -1)
            {
                Dot startDot = field.FindDot(gridPt.X, gridPt.Y);
                if (startDot != null)
                {
                    isDrawing = true;
                    currentLine = new ConnectionLine(startDot.Color);
                    currentLine.Points.Add(gridPt);
                    lastGridPoint = gridPt;
                }
            }
        }

        private void Form1_MouseMove(object sender, MouseEventArgs e)
        {
            if (!isDrawing || currentLine == null) return;

            Point gridPt = MouseToGrid(e.Location);
            if (gridPt.X != -1 && gridPt != lastGridPoint)
            {
                int dx = Math.Abs(gridPt.X - lastGridPoint.X);
                int dy = Math.Abs(gridPt.Y - lastGridPoint.Y);
                if ((dx == 1 && dy == 0) || (dx == 0 && dy == 1))
                {
                    currentLine.Points.Add(gridPt);
                    lastGridPoint = gridPt;
                    this.Invalidate();
                }
            }
        }

        private void Form1_MouseUp(object sender, MouseEventArgs e)
        {
            if (!isDrawing || currentLine == null) return;
            isDrawing = false;

            Point gridPt = MouseToGrid(e.Location);
            Dot endDot = field.FindDot(gridPt.X, gridPt.Y);

            if (endDot != null && endDot.Color == currentLine.Color && currentLine.Points.Count > 1)
            {
                field.Lines.RemoveAll(l => l.Color == currentLine.Color);
                field.Lines.Add(currentLine);
                remainingMoves--;
                progress.HighScore += 50;
            }
            else
            {
                if (remainingMoves > 0) remainingMoves--;
            }

            currentLine = null;
            this.Invalidate();
            CheckWinCondition();
        }

        private void CheckWinCondition()
        {
            if (field.Lines.Count == 5)
            {
                MessageBox.Show("Вітаємо! Рівень успішно пройдено!", "Перемога!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                progress.CurrentLevel++;
                SaveGameProgress();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Інформаційна панель
            g.DrawString($"Moves: {remainingMoves}", new Font("Segoe UI", 12, FontStyle.Bold), Brushes.LightGray, 30, 25);
            g.DrawString($"Level {progress.CurrentLevel} ({field.GridSize}x{field.GridSize})", new Font("Segoe UI", 16, FontStyle.Bold), Brushes.White, 160, 20);
            g.DrawString($"Score: {progress.HighScore}", new Font("Segoe UI", 12, FontStyle.Bold), Brushes.LightGray, 390, 25);

            // Сітка
            Pen gridPen = new Pen(Color.FromArgb(50, 50, 50), 1);
            for (int i = 0; i <= field.GridSize; i++)
            {
                g.DrawLine(gridPen, gridOffsetLeft + i * cellSize, gridOffsetTop, gridOffsetLeft + i * cellSize, gridOffsetTop + field.GridSize * cellSize);
                g.DrawLine(gridPen, gridOffsetLeft, gridOffsetTop + i * cellSize, gridOffsetLeft + field.GridSize * cellSize, gridOffsetTop + i * cellSize);
            }

            // Малюємо лінії користувача
            foreach (var line in field.Lines)
            {
                DrawGameLine(g, line);
            }

            // Малюємо лінію в процесі утримання миші
            if (currentLine != null)
            {
                DrawGameLine(g, currentLine);
            }

            // Малюємо точки поверх ліній
            foreach (var dot in field.Dots)
            {
                Brush dotBrush = new SolidBrush(dot.Color);
                int posX = gridOffsetLeft + dot.X * cellSize + 7;
                int posY = gridOffsetTop + dot.Y * cellSize + 7;
                g.FillEllipse(dotBrush, posX, posY, 30, 30);
            }
        }

        private void DrawGameLine(Graphics g, ConnectionLine line)
        {
            if (line.Points.Count < 2) return;

            Pen trackPen = new Pen(line.Color, 8);
            trackPen.StartCap = LineCap.Round;
            trackPen.EndCap = LineCap.Round;
            trackPen.LineJoin = LineJoin.Round;

            List<Point> pixelPoints = new List<Point>();
            foreach (var pt in line.Points)
            {
                int px = gridOffsetLeft + pt.X * cellSize + (cellSize / 2);
                int py = gridOffsetTop + pt.Y * cellSize + (cellSize / 2);
                pixelPoints.Add(new Point(px, py));
            }

            g.DrawLines(trackPen, pixelPoints.ToArray());
        }

        private void MathButton_Click(object sender, EventArgs e)
        {
            mathPuzzle.Generate(1);

            string userInput = Microsoft.VisualBasic.Interaction.InputBox(
                $"Розв'яжи математичний приклад, щоб отримати ходи:\n\n{mathPuzzle.Question}",
                "Математичний бонус", "");

            if (int.TryParse(userInput, out int answer))
            {
                if (mathPuzzle.CheckAnswer(answer))
                {
                    remainingMoves += 5;
                    progress.HighScore += 100;
                    MessageBox.Show("Правильно! Нараховано +5 ходов.", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    SaveGameProgress();
                }
                else
                {
                    MessageBox.Show("Неправильна відповідь!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            this.Invalidate();
        }

        private void SaveGameProgress()
        {
            try
            {
                string json = JsonSerializer.Serialize(progress, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText("user_progress.json", json);
            }
            catch { }
        }

        private void LoadGameProgress()
        {
            if (File.Exists("user_progress.json"))
            {
                try
                {
                    string json = File.ReadAllText("user_progress.json");
                    progress = JsonSerializer.Deserialize<UserProgress>(json);
                }
                catch { }
            }
        }
    }
}
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace PR_10
{
    public partial class Form1 : Form
    {
        // Вихідні дані
        double[] F;
        int[] I;
        int n = 14;

        Graphics Graph;
        Bitmap Rastr;
        int LeftShift, RightShift, BottomShift, TopShift;
        int LengthVertAxis, LengthHorizontAxis, YHorizAxis, XVertAxis, Xmax, XBegEpure;
        double HorizStep, VertStep;

        private void button1_Click_1(object sender, EventArgs e)
        {
            // 1. Розрахунок даних з ПР8
            CalculateData();

            // 2. Налаштування відступів та координат
            LeftShift = 50; RightShift = 30;
            BottomShift = 50; TopShift = 30;

            Rastr = new Bitmap(pictureBox1.Width, pictureBox1.Height, pictureBox1.CreateGraphics());
            pictureBox1.BorderStyle = BorderStyle.FixedSingle;

            YHorizAxis = pictureBox1.Height - BottomShift;
            XVertAxis = LeftShift;
            Xmax = pictureBox1.Width - RightShift;
            LengthHorizontAxis = Xmax - LeftShift;
            LengthVertAxis = YHorizAxis - TopShift;

            HorizStep = (double)LengthHorizontAxis / n;
            VertStep = (double)LengthVertAxis / 10; // 10 поділок по Y

            XBegEpure = LeftShift;

            // 3. Малювання
            Graph = Graphics.FromImage(Rastr);
            Graph.SmoothingMode = SmoothingMode.AntiAlias; // Згладжування

            DrawAxis();
            DrawHorizLines();
            DrawVertLines();
            DrawEpure();

            pictureBox1.Image = Rastr;
            Graph.Dispose();
        }

        double MinY, MaxY, YRange;

        public Form1()
        {
            InitializeComponent();
        }

        private void CalculateData()
        {
            F = new double[n];
            I = new int[n];

            double x = 2.8, y = 1.7;
            double dx = 2.1, dy = 0.3;

            MaxY = double.MinValue;
            MinY = double.MaxValue;

            for (int i = 1; i <= n; i++)
            {
                // Формула з ПР8
                double z = Math.Sin(x * x) - Math.Pow(Math.Cos(y * y), 3) + i / Math.Cos(x);

                F[i - 1] = z;
                I[i - 1] = i;

                // Шукаємо мінімум та максимум для масштабування осі Y
                if (z > MaxY) MaxY = z;
                if (z < MinY) MinY = z;

                x += dx;
                y += dy;
            }

            // Округлюємо межі до красивих чисел (кратних 10)
            MaxY = Math.Ceiling(MaxY / 10) * 10;
            MinY = Math.Floor(MinY / 10) * 10;

            if (MinY > 0) MinY = 0;
            if (MaxY < 0) MaxY = 0;

            YRange = MaxY - MinY;
        }

        private void DrawAxis()
        {
            Pen pen = new Pen(Color.Black, 2);
            // Вертикальна вісь
            Graph.DrawLine(pen, LeftShift, YHorizAxis, LeftShift, TopShift);
            // Горизонтальна вісь
            Graph.DrawLine(pen, LeftShift, YHorizAxis, Xmax, YHorizAxis);

            Font font = new Font("Arial", 8);

            // Підписуємо значення по вісі Y
            for (int i = 0; i <= 10; i++)
            {
                double val = MinY + i * (YRange / 10);
                int Y = YHorizAxis - (int)(i * VertStep);

                Graph.DrawLine(pen, LeftShift - 5, Y, LeftShift, Y);
                Graph.DrawString(val.ToString("F0"), font, Brushes.Black, 5, Y - 6);
            }

            // Підписуємо значення по вісі X
            for (int i = 0; i < n; i++)
            {
                int X = XBegEpure + (int)(HorizStep * i + HorizStep / 2); // По центру стовпчика
                Graph.DrawLine(pen, X, YHorizAxis, X, YHorizAxis + 5);
                Graph.DrawString(I[i].ToString(), font, Brushes.Black, X - 5, YHorizAxis + 5);
            }
        }

        private void DrawVertLines()
        {
            Pen thinPen = new Pen(Color.Bisque, 1);
            for (int i = 0; i <= n; i++)
            {
                int X = XBegEpure + (int)(HorizStep * i);
                Graph.DrawLine(thinPen, X, TopShift, X, YHorizAxis);
            }
            thinPen.Dispose();
        }

        private void DrawHorizLines()
        {
            Pen thinPen = new Pen(Color.LightGray, 1);
            for (int i = 0; i <= 10; i++)
            {
                int Y = YHorizAxis - (int)(VertStep * i);
                Graph.DrawLine(thinPen, LeftShift, Y, Xmax, Y);
            }
            thinPen.Dispose();
        }

        private void DrawEpure()
        {
            int[] Y_screen = new int[n];
            int[] X_screen = new int[n];

            // Обчислюємо екранні координати точок
            for (int i = 0; i < n; i++)
            {
                X_screen[i] = XBegEpure + (int)(HorizStep * i + HorizStep / 2);
                // Віднімаємо MinY, щоб графік коректно малювався навіть при негативних значеннях
                Y_screen[i] = YHorizAxis - (int)((F[i] - MinY) / YRange * LengthVertAxis);
            }

            Pen pen = new Pen(Color.Blue, 2);
            Brush brush = Brushes.Red;

            // Малюємо лінії між точками
            for (int i = 0; i < n - 1; i++)
            {
                Graph.DrawLine(pen, X_screen[i], Y_screen[i], X_screen[i + 1], Y_screen[i + 1]);
            }

            // Малюємо самі точки
            for (int i = 0; i < n; i++)
            {
                Graph.FillEllipse(brush, X_screen[i] - 3, Y_screen[i] - 3, 6, 6);
            }
        }
    }
}
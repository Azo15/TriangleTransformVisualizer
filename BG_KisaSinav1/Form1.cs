using System;
using System.Drawing;
using System.Windows.Forms;

namespace TriangleTransformVisualizer
{
    public partial class Form1 : Form
    {
        // Orijinal üçgen noktaları
        PointF[] original = {
            new PointF(-3, 3),  // A
            new PointF(-5, 3),  // B
            new PointF(-3, 1)   // C
        };

        PointF[] rotated; // Son durumda dönen üçgen

        public Form1()
        {
            InitializeComponent();
            this.Text = "BG Kısa Sınav - 1 (Azo İsmail - 5230505081)";
            this.Size = new Size(900, 900);
            this.BackColor = Color.White;
            this.Paint += new PaintEventHandler(Form1_Paint);

            // 1. Döndürme: Saat yönünde 44° P1(7,1) etrafında
            PointF[] step1 = RotateMatrix(original, 44, new PointF(7, 1), clockwise: true);

            // 2. Döndürme: Saat yönünün tersi 20° P2(1,8) etrafında
            rotated = RotateMatrix(step1, 20, new PointF(1, 8), clockwise: false);
        }

        // 🔹 Matris çarpımıyla döndürme işlemi
        private PointF[] RotateMatrix(PointF[] shape, double angleDeg, PointF center, bool clockwise)
        {
            double angleRad = angleDeg * Math.PI / 180;
            if (clockwise) angleRad = -angleRad;

            double[,] R = {
                { Math.Cos(angleRad), -Math.Sin(angleRad) },
                { Math.Sin(angleRad),  Math.Cos(angleRad) }
            };

            PointF[] result = new PointF[shape.Length];

            for (int i = 0; i < shape.Length; i++)
            {
                double x = shape[i].X - center.X;
                double y = shape[i].Y - center.Y;

                double xNew = R[0, 0] * x + R[0, 1] * y;
                double yNew = R[1, 0] * x + R[1, 1] * y;

                result[i] = new PointF((float)(xNew + center.X), (float)(yNew + center.Y));
            }

            return result;
        }

        // 🔹 Çizim işlemi
        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            // Koordinat sistemini ortala
            g.TranslateTransform(450, 450);
            g.ScaleTransform(40, -40);

            DrawAxes(g);
            DrawPoint(g, new PointF(7, 1), Brushes.Blue, "P₁");
            DrawPoint(g, new PointF(1, 8), Brushes.Red, "P₂");

            // Üçgenleri çiz
            string[] originalCorners = { "A", "B", "C" };
            string[] rotatedCorners = { "A'", "B'", "C'" };

            DrawTriangle(g, original, Pens.Blue, Brushes.LightBlue, originalCorners);
            DrawTriangle(g, rotated, Pens.OrangeRed, Brushes.Orange, rotatedCorners);
        }

        // 🔹 Koordinat eksenlerini çiz
        private void DrawAxes(Graphics g)
        {
            Pen axisPen = new Pen(Color.Brown, 0.05f);
            g.DrawLine(axisPen, -10, 0, 10, 0);  // X ekseni
            g.DrawLine(axisPen, 0, -10, 0, 10);  // Y ekseni

            // Ok başları
            g.DrawLine(axisPen, 10, 0, 9.7f, 0.3f);
            g.DrawLine(axisPen, 10, 0, 9.7f, -0.3f);
            g.DrawLine(axisPen, 0, 10, 0.3f, 9.7f);
            g.DrawLine(axisPen, 0, 10, -0.3f, 9.7f);
        }

        // 🔹 Nokta çiz (P1, P2)
        private void DrawPoint(Graphics g, PointF p, Brush brush, string name)
        {
            g.FillEllipse(brush, p.X - 0.15f, p.Y - 0.15f, 0.3f, 0.3f);
            g.DrawString(name, new Font("Arial", 0.4f), brush, p.X + 0.2f, p.Y + 0.2f);
        }

        // 🔹 Üçgen çizim
        private void DrawTriangle(Graphics g, PointF[] pts, Pen pen, Brush fill, string[] cornerNames)
        {
            g.FillPolygon(fill, pts);
            g.DrawPolygon(pen, pts);

            for (int i = 0; i < pts.Length; i++)
            {
                g.FillEllipse(Brushes.Black, pts[i].X - 0.1f, pts[i].Y - 0.1f, 0.2f, 0.2f);
                g.DrawString(cornerNames[i], new Font("Arial", 0.5f), Brushes.Black, pts[i].X + 0.1f, pts[i].Y + 0.1f);
            }
        }
    }
}

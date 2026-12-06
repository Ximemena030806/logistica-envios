using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace Logistica.UI
{
    // Grafica de lineas dibujada con GDI+ (sin librerias externas). Soporta escala logaritmica.
    public class GraficaLineas : Control
    {
        public string Titulo = "";
        public string EjeX = "n";
        public string EjeY = "ms";
        public bool EscalaLog;

        private double[] _xs;
        private double[][] _ys;
        private string[] _nombres;
        private bool[] _punteada;
        private static readonly Color[] Colores =
            { Color.DodgerBlue, Color.Orange, Color.ForestGreen, Color.Crimson, Color.MediumPurple };

        public GraficaLineas()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = Color.White;
        }

        public void Datos(double[] xs, double[][] ys, string[] nombres, bool[] punteada)
        {
            _xs = xs; _ys = ys; _nombres = nombres; _punteada = punteada;
            Invalidate();
        }

        public void GuardarPng(string ruta)
        {
            using (Bitmap bmp = new Bitmap(Width, Height))
            {
                DrawToBitmap(bmp, new Rectangle(0, 0, Width, Height));
                bmp.Save(ruta, ImageFormat.Png);
            }
        }

        private bool Valido(double v)
        {
            return !double.IsNaN(v) && !double.IsInfinity(v) && (!EscalaLog || v > 0);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(BackColor);
            using (Font fT = new Font("Segoe UI", 11f, FontStyle.Bold))
            using (Font fN = new Font("Segoe UI", 8.5f))
            {
                g.DrawString(Titulo, fT, Brushes.Black, 10, 6);
                if (_xs == null || _ys == null || _xs.Length == 0) return;

                float izq = 80, der = 20, sup = 62, inf = 48;
                float w = Width - izq - der, h = Height - sup - inf;
                if (w < 50 || h < 50) return;

                double minX = _xs[0], maxX = _xs[0];
                for (int i = 0; i < _xs.Length; i++) { if (_xs[i] < minX) minX = _xs[i]; if (_xs[i] > maxX) maxX = _xs[i]; }
                if (maxX == minX) maxX = minX + 1;

                double yMin = double.MaxValue, yMax = double.MinValue;
                for (int s = 0; s < _ys.Length; s++)
                    for (int i = 0; i < _ys[s].Length; i++)
                        if (Valido(_ys[s][i])) { if (_ys[s][i] < yMin) yMin = _ys[s][i]; if (_ys[s][i] > yMax) yMax = _ys[s][i]; }
                if (yMin > yMax) return;

                double lo, hi;
                if (EscalaLog)
                {
                    lo = Math.Floor(Math.Log10(yMin)); hi = Math.Ceiling(Math.Log10(yMax));
                    if (hi <= lo) hi = lo + 1;
                }
                else { lo = 0; hi = yMax * 1.1; if (hi <= 0) hi = 1; }

                Func<double, float> Y = v =>
                {
                    double t = EscalaLog ? (Math.Log10(v) - lo) / (hi - lo) : (v - lo) / (hi - lo);
                    return sup + h - (float)(t * h);
                };
                Func<double, float> X = v => izq + (float)((v - minX) / (maxX - minX) * w);

                using (Pen rejilla = new Pen(Color.Gainsboro, 1f))
                {
                    // Rejilla horizontal y etiquetas del eje Y
                    if (EscalaLog)
                    {
                        for (double p = lo; p <= hi; p += 1)
                        {
                            float y = Y(Math.Pow(10, p));
                            g.DrawLine(rejilla, izq, y, izq + w, y);
                            g.DrawString(Math.Pow(10, p).ToString("G"), fN, Brushes.Black, 8, y - 8);
                        }
                    }
                    else
                    {
                        for (int i = 0; i <= 5; i++)
                        {
                            double v = lo + (hi - lo) * i / 5;
                            float y = Y(v);
                            g.DrawLine(rejilla, izq, y, izq + w, y);
                            g.DrawString(v.ToString("F1"), fN, Brushes.Black, 8, y - 8);
                        }
                    }
                    // Marcas del eje X
                    for (int i = 0; i < _xs.Length; i++)
                    {
                        float x = X(_xs[i]);
                        g.DrawLine(rejilla, x, sup, x, sup + h);
                        string t = ((long)_xs[i]).ToString("N0");
                        SizeF sz = g.MeasureString(t, fN);
                        g.DrawString(t, fN, Brushes.Black, x - sz.Width / 2, sup + h + 4);
                    }
                }
                g.DrawRectangle(Pens.Black, izq, sup, w, h);
                g.DrawString(EjeX, fN, Brushes.Black, izq + w / 2 - 10, sup + h + 24);
                g.DrawString(EjeY, fN, Brushes.Black, 8, sup - 20);

                // Series
                float lx = izq;
                for (int s = 0; s < _ys.Length; s++)
                {
                    Color c = Colores[s % Colores.Length];
                    using (Pen p = new Pen(c, 2.5f))
                    using (SolidBrush br = new SolidBrush(c))
                    {
                        if (_punteada != null && s < _punteada.Length && _punteada[s]) p.DashStyle = DashStyle.Dash;
                        bool hayPrev = false; PointF prev = new PointF();
                        for (int i = 0; i < _ys[s].Length && i < _xs.Length; i++)
                        {
                            if (!Valido(_ys[s][i])) { hayPrev = false; continue; }
                            PointF pt = new PointF(X(_xs[i]), Y(_ys[s][i]));
                            if (hayPrev) g.DrawLine(p, prev, pt);
                            g.FillEllipse(br, pt.X - 4, pt.Y - 4, 8, 8);
                            prev = pt; hayPrev = true;
                        }
                        // Leyenda
                        string nombre = _nombres != null && s < _nombres.Length ? _nombres[s] : "Serie " + (s + 1);
                        g.DrawLine(p, lx, 42, lx + 22, 42);
                        g.DrawString(nombre, fN, Brushes.Black, lx + 26, 34);
                        lx += 26 + g.MeasureString(nombre, fN).Width + 16;
                    }
                }
            }
        }
    }
}

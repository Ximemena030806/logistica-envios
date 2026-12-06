using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Logistica.UI
{
    // Dibuja el grafo ponderado en disposicion circular y resalta la ruta minima.
    public class LienzoGrafo : Panel
    {
        private int[] _camino;
        public Grafo Grafo { get; set; }

        public int[] Camino
        {
            get { return _camino; }
            set { _camino = value; Invalidate(); }
        }

        public LienzoGrafo()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = Color.White;
        }

        private bool AristaEnCamino(int u, int v)
        {
            if (_camino == null) return false;
            for (int i = 0; i + 1 < _camino.Length; i++)
                if ((_camino[i] == u && _camino[i + 1] == v) || (_camino[i] == v && _camino[i + 1] == u)) return true;
            return false;
        }

        private bool NodoEnCamino(int u)
        {
            if (_camino == null) return false;
            for (int i = 0; i < _camino.Length; i++) if (_camino[i] == u) return true;
            return false;
        }

        private static Color ColorTipo(TipoNodo t)
        {
            switch (t)
            {
                case TipoNodo.AlmacenCentral: return Color.SteelBlue;
                case TipoNodo.CentroAcopio: return Color.Orange;
                default: return Color.SeaGreen;
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            if (Grafo == null || Grafo.NumNodos == 0) return;

            int n = Grafo.NumNodos;
            PointF[] pos = new PointF[n];
            float cx = Width / 2f, cy = Height / 2f;
            float rad = Math.Min(Width, Height) / 2f - 55;
            if (rad < 20) rad = 20;
            for (int i = 0; i < n; i++)
            {
                double ang = 2 * Math.PI * i / n - Math.PI / 2;
                pos[i] = new PointF(cx + rad * (float)Math.Cos(ang), cy + rad * (float)Math.Sin(ang));
            }

            using (Pen gris = new Pen(Color.Gray, 2f))
            using (Pen roja = new Pen(Color.Crimson, 4f))
            using (Font fPeso = new Font("Segoe UI", 8f, FontStyle.Bold))
            using (Font fNombre = new Font("Segoe UI", 8f))
            {
                // Aristas (cada conexion bidireccional se dibuja una sola vez)
                for (int u = 0; u < n; u++)
                {
                    for (Arista a = Grafo.Adyacentes(u); a != null; a = a.Sig)
                    {
                        if (a.Destino < u) continue;
                        bool enRuta = AristaEnCamino(u, a.Destino);
                        g.DrawLine(enRuta ? roja : gris, pos[u], pos[a.Destino]);
                        float mx = (pos[u].X + pos[a.Destino].X) / 2f, my = (pos[u].Y + pos[a.Destino].Y) / 2f;
                        string txt = a.PesoKm.ToString("0.#");
                        SizeF sz = g.MeasureString(txt, fPeso);
                        g.FillRectangle(Brushes.White, mx - sz.Width / 2, my - sz.Height / 2, sz.Width, sz.Height);
                        g.DrawString(txt, fPeso, enRuta ? Brushes.Crimson : Brushes.DimGray, mx - sz.Width / 2, my - sz.Height / 2);
                    }
                }

                // Nodos
                StringFormat centro = new StringFormat { Alignment = StringAlignment.Center };
                for (int i = 0; i < n; i++)
                {
                    float r = 16;
                    bool enRuta = NodoEnCamino(i);
                    using (SolidBrush rel = new SolidBrush(ColorTipo(Grafo.Nodo(i).Tipo)))
                    using (Pen borde = new Pen(enRuta ? Color.Crimson : Color.Black, enRuta ? 4f : 1.5f))
                    {
                        g.FillEllipse(rel, pos[i].X - r, pos[i].Y - r, 2 * r, 2 * r);
                        g.DrawEllipse(borde, pos[i].X - r, pos[i].Y - r, 2 * r, 2 * r);
                    }
                    g.DrawString(i.ToString(), fPeso, Brushes.White, new PointF(pos[i].X, pos[i].Y - 7), centro);
                    g.DrawString(Grafo.Nodo(i).Nombre, fNombre, Brushes.Black, new PointF(pos[i].X, pos[i].Y + r + 2), centro);
                }
                centro.Dispose();
            }

            // Leyenda
            using (Font f = new Font("Segoe UI", 8f))
            {
                g.FillEllipse(Brushes.SteelBlue, 8, 8, 12, 12); g.DrawString("Almacen central", f, Brushes.Black, 24, 6);
                g.FillEllipse(Brushes.Orange, 8, 26, 12, 12);   g.DrawString("Centro de acopio", f, Brushes.Black, 24, 24);
                g.FillEllipse(Brushes.SeaGreen, 8, 44, 12, 12); g.DrawString("Domicilio", f, Brushes.Black, 24, 42);
            }
        }
    }
}

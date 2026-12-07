using System;
using System.Drawing;
using System.Windows.Forms;

namespace Logistica.UI
{
    // Pestana 1 (Fases 2 y 5): topologia de distribucion, Dijkstra con traza y ruta resaltada.
    public class RuteoControl : UserControl
    {
        private Grafo _g;
        private readonly LienzoGrafo _lienzo;
        private readonly TextBox _txtNombre, _txtTraza;
        private readonly ComboBox _cmbTipo, _cmbA, _cmbB, _cmbOrigen, _cmbDestino;
        private readonly NumericUpDown _numKm;
        private readonly CheckBox _chkTraza;
        private readonly Label _lblRes;

        public RuteoControl()
        {
            Dock = DockStyle.Fill;
            _g = RedEjemplo.Crear();

            TableLayoutPanel raiz = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
            raiz.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 315));
            raiz.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            Panel izq = new Panel { Dock = DockStyle.Fill, AutoScroll = true };

            GroupBox g1 = UIHelper.Grupo(izq, "1. Agregar nodo", 5, 5, 295, 112);
            UIHelper.Etiqueta(g1, "Nombre:", 10, 22);
            _txtNombre = UIHelper.Texto(g1, 100, 22, 180);
            UIHelper.Etiqueta(g1, "Tipo:", 10, 52);
            _cmbTipo = UIHelper.Combo(g1, 100, 52, 180);
            _cmbTipo.Items.Add("Almacen central"); _cmbTipo.Items.Add("Centro de acopio"); _cmbTipo.Items.Add("Domicilio");
            _cmbTipo.SelectedIndex = 2;
            Button btnNodo = UIHelper.Boton(g1, "Agregar nodo", 100, 78, 180, 26);

            GroupBox g2 = UIHelper.Grupo(izq, "2. Conectar nodos (via bidireccional)", 5, 122, 295, 140);
            UIHelper.Etiqueta(g2, "Nodo A:", 10, 22);
            _cmbA = UIHelper.Combo(g2, 100, 22, 180);
            UIHelper.Etiqueta(g2, "Nodo B:", 10, 50);
            _cmbB = UIHelper.Combo(g2, 100, 50, 180);
            UIHelper.Etiqueta(g2, "Distancia (km):", 10, 78);
            _numKm = UIHelper.Numero(g2, 100, 78, 80, 0, 10000, 10, 1);
            Button btnArista = UIHelper.Boton(g2, "Conectar", 100, 104, 180, 26);

            GroupBox g3 = UIHelper.Grupo(izq, "3. Calcular ruta optima (Dijkstra)", 5, 267, 295, 200);
            UIHelper.Etiqueta(g3, "Origen:", 10, 22);
            _cmbOrigen = UIHelper.Combo(g3, 100, 22, 180);
            UIHelper.Etiqueta(g3, "Destino:", 10, 50);
            _cmbDestino = UIHelper.Combo(g3, 100, 50, 180);
            _chkTraza = new CheckBox { Text = "Mostrar traza paso a paso", Location = new Point(100, 78), Width = 185, Checked = true };
            g3.Controls.Add(_chkTraza);
            Button btnCalc = UIHelper.Boton(g3, "Calcular ruta", 100, 104, 180, 30);
            _lblRes = new Label { Location = new Point(10, 142), Size = new Size(275, 50), Font = new Font("Segoe UI", 9f, FontStyle.Bold) };
            g3.Controls.Add(_lblRes);

            Button btnRestablecer = UIHelper.Boton(izq, "Restablecer red de ejemplo", 5, 475, 295, 28);

            TableLayoutPanel der = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
            der.RowStyles.Add(new RowStyle(SizeType.Percent, 62));
            der.RowStyles.Add(new RowStyle(SizeType.Percent, 38));
            _lienzo = new LienzoGrafo { Dock = DockStyle.Fill, Grafo = _g };
            _txtTraza = UIHelper.Consola();
            der.Controls.Add(_lienzo, 0, 0);
            der.Controls.Add(_txtTraza, 0, 1);

            raiz.Controls.Add(izq, 0, 0);
            raiz.Controls.Add(der, 1, 0);
            Controls.Add(raiz);

            RefrescarCombos();

            btnNodo.Click += (s, e) =>
            {
                string nombre = _txtNombre.Text.Trim();
                if (nombre.Length == 0) { MessageBox.Show("Escribe un nombre para el nodo."); return; }
                _g.AgregarNodo(nombre, (TipoNodo)_cmbTipo.SelectedIndex);
                _txtNombre.Clear();
                RefrescarCombos();
                _lienzo.Camino = null; _lienzo.Invalidate();
            };

            btnArista.Click += (s, e) =>
            {
                int a = _cmbA.SelectedIndex, b = _cmbB.SelectedIndex;
                if (a < 0 || b < 0) { MessageBox.Show("Selecciona los dos nodos."); return; }
                if (a == b) { MessageBox.Show("Elige dos nodos distintos."); return; }
                if (!_g.AgregarArista(a, b, (double)_numKm.Value)) { MessageBox.Show("No se pudo crear la conexion."); return; }
                _lienzo.Camino = null; _lienzo.Invalidate();
            };

            btnCalc.Click += (s, e) => Calcular();

            btnRestablecer.Click += (s, e) =>
            {
                _g = RedEjemplo.Crear();
                _lienzo.Grafo = _g;
                _lienzo.Camino = null;
                _cmbA.SelectedIndex = _cmbB.SelectedIndex = _cmbOrigen.SelectedIndex = _cmbDestino.SelectedIndex = -1;
                RefrescarCombos();
                _lblRes.Text = "";
                _txtTraza.Clear();
                _lienzo.Invalidate();
            };
        }

        private void RefrescarCombos()
        {
            ComboBox[] cs = { _cmbA, _cmbB, _cmbOrigen, _cmbDestino };
            for (int c = 0; c < cs.Length; c++)
            {
                int sel = cs[c].SelectedIndex;
                cs[c].Items.Clear();
                for (int i = 0; i < _g.NumNodos; i++) cs[c].Items.Add(i + " - " + _g.Nodo(i).Nombre);
                if (sel >= 0 && sel < _g.NumNodos) cs[c].SelectedIndex = sel;
            }
        }

        private void Calcular()
        {
            int o = _cmbOrigen.SelectedIndex, d = _cmbDestino.SelectedIndex;
            if (o < 0 || d < 0) { MessageBox.Show("Selecciona origen y destino."); return; }

            ResultadoRuta r = new ResultadoRuta(_g.NumNodos, o);
            bool traza = _chkTraza.Checked;
            string salida = UIHelper.Capturar(() => Dijkstra.Calcular(_g, r, traza));

            int[] buf = new int[_g.NumNodos];
            int len = r.ObtenerCamino(d, buf);
            if (len == 0)
            {
                _lienzo.Camino = null;
                _lblRes.ForeColor = Color.Crimson;
                _lblRes.Text = "Sin ruta: el destino no es alcanzable (grafo no conexo).";
                _txtTraza.Text = salida + "\r\nNo existe camino de '" + _g.Nodo(o).Nombre + "' a '" + _g.Nodo(d).Nombre + "'.\r\n";
                return;
            }
            int[] camino = new int[len];
            for (int i = 0; i < len; i++) camino[i] = buf[i];
            _lienzo.Camino = camino;

            string ruta = "";
            for (int i = 0; i < len; i++) ruta += _g.Nodo(camino[i]).Nombre + (i + 1 < len ? " -> " : "");
            _lblRes.ForeColor = Color.SeaGreen;
            _lblRes.Text = "Distancia minima: " + r.Dist[d].ToString("F1") + " km";
            _txtTraza.Text = salida + "\r\nRuta optima: " + ruta + "\r\nDistancia total: " + r.Dist[d].ToString("F1") + " km\r\n\r\n" + HojaRuta.Construir(_g, r, d);
        }
    }
}

using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Logistica.UI
{
    // Pestana 4 (Fase 6): banco de pruebas de QuickSort con comparativa teorica vs empirica.
    public class OrdenamientoControl : UserControl
    {
        private readonly Button _btn, _btnPng, _btnCsv;
        private readonly CheckBox _chkIns;
        private readonly Label _lblEstado;
        private readonly ListView _lv;
        private readonly GraficaLineas _graf;
        private ResultadoOrdenamiento _res;

        public OrdenamientoControl()
        {
            Dock = DockStyle.Fill;

            Panel arriba = new Panel { Dock = DockStyle.Top, Height = 78 };
            _btn = UIHelper.Boton(arriba, "Ejecutar banco de pruebas", 10, 8, 210);
            _btnPng = UIHelper.Boton(arriba, "Guardar grafica (PNG)", 230, 8, 170);
            _btnCsv = UIHelper.Boton(arriba, "Guardar datos (CSV)", 410, 8, 160);
            _btnPng.Enabled = _btnCsv.Enabled = false;
            _chkIns = new CheckBox { Text = "Incluir insercion O(n^2) como linea base (con n = 100,000 puede tardar decenas de segundos)", Location = new Point(10, 44), Width = 760, Checked = true };
            arriba.Controls.Add(_chkIns);
            _lblEstado = new Label { Location = new Point(590, 14), Size = new Size(420, 22) };
            arriba.Controls.Add(_lblEstado);

            _lv = UIHelper.Lista(new[] { "n (paquetes)", "QuickSort (ms)", "Insercion (ms)", "Teorico n log n (ms)", "Teorico n^2 (ms)" }, new[] { 110, 120, 120, 150, 130 });
            _lv.Dock = DockStyle.Top; _lv.Height = 110;
            _graf = new GraficaLineas { Dock = DockStyle.Fill, Titulo = "Ordenamiento: tiempo de CPU teorico vs empirico", EjeX = "n (paquetes)", EjeY = "milisegundos" };

            Controls.Add(_graf);
            Controls.Add(_lv);
            Controls.Add(arriba);

            _btn.Click += async (s, e) =>
            {
                _btn.Enabled = false;
                Progress<string> prog = new Progress<string>(m => _lblEstado.Text = m);
                bool incluir = _chkIns.Checked;
                try
                {
                    _res = await Task.Run(() => BenchmarkOrdenamiento.Medir(incluir, prog));
                    Mostrar();
                }
                catch (Exception ex) { MessageBox.Show(ex.Message, "Error en el benchmark"); }
                finally { _btn.Enabled = true; }
            };

            _btnPng.Click += (s, e) =>
            {
                using (SaveFileDialog d = new SaveFileDialog { Filter = "PNG|*.png", FileName = "grafica_ordenamiento.png" })
                    if (d.ShowDialog() == DialogResult.OK) _graf.GuardarPng(d.FileName);
            };
            _btnCsv.Click += (s, e) =>
            {
                using (SaveFileDialog d = new SaveFileDialog { Filter = "CSV|*.csv", FileName = "resultados_ordenamiento.csv" })
                    if (d.ShowDialog() == DialogResult.OK) _res.GuardarCsv(d.FileName);
            };
        }

        private static string T(double v) { return double.IsNaN(v) ? "-" : v.ToString("F2"); }

        private void Mostrar()
        {
            _lv.Items.Clear();
            int k = _res.N.Length;
            double[] xs = new double[k];
            for (int i = 0; i < k; i++)
            {
                xs[i] = _res.N[i];
                _lv.Items.Add(new ListViewItem(new[] { _res.N[i].ToString("N0"), T(_res.QuickMs[i]), T(_res.InsercionMs[i]), T(_res.TeoNLogN[i]), T(_res.TeoN2[i]) }));
            }
            _graf.Datos(xs,
                new[] { _res.QuickMs, _res.TeoNLogN, _res.InsercionMs, _res.TeoN2 },
                new[] { "QuickSort (empirico)", "O(n log n) teorico", "Insercion (empirico)", "O(n^2) teorico" },
                new[] { false, true, false, true });
            _btnPng.Enabled = _btnCsv.Enabled = true;
        }
    }
}

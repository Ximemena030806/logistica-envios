using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Logistica.UI
{
    // Pestana 3 (Fase 4): recuperacion por indice hash/ABB vs busqueda secuencial.
    public class BusquedaControl : UserControl
    {
        private readonly Button _btn, _btnPng, _btnCsv;
        private readonly Label _lblEstado;
        private readonly ListView _lv;
        private readonly GraficaLineas _graf;
        private ResultadoBusqueda _res;

        public BusquedaControl()
        {
            Dock = DockStyle.Fill;

            Panel arriba = new Panel { Dock = DockStyle.Top, Height = 48 };
            _btn = UIHelper.Boton(arriba, "Ejecutar benchmark de busqueda", 10, 8, 230);
            _btnPng = UIHelper.Boton(arriba, "Guardar grafica (PNG)", 250, 8, 170);
            _btnCsv = UIHelper.Boton(arriba, "Guardar datos (CSV)", 430, 8, 160);
            _btnPng.Enabled = _btnCsv.Enabled = false;
            _lblEstado = new Label { Location = new Point(600, 14), Size = new Size(400, 22) };
            arriba.Controls.Add(_lblEstado);

            _lv = UIHelper.Lista(new[] { "n (paquetes)", "Secuencial O(n) us/busq", "Indice ABB O(log n) us/busq", "Aceleracion" }, new[] { 110, 170, 160, 110 });
            _lv.Dock = DockStyle.Top; _lv.Height = 110;
            _graf = new GraficaLineas { Dock = DockStyle.Fill, Titulo = "Tiempo por busqueda: secuencial vs indice (escala logaritmica)", EjeX = "n (paquetes)", EjeY = "microsegundos por busqueda", EscalaLog = true };

            Controls.Add(_graf);
            Controls.Add(_lv);
            Controls.Add(arriba);

            _btn.Click += async (s, e) =>
            {
                _btn.Enabled = false;
                Progress<string> prog = new Progress<string>(m => _lblEstado.Text = m);
                try
                {
                    _res = await Task.Run(() => BenchmarkBusqueda.Medir(prog));
                    Mostrar();
                }
                catch (Exception ex) { MessageBox.Show(ex.Message, "Error en el benchmark"); }
                finally { _btn.Enabled = true; }
            };

            _btnPng.Click += (s, e) =>
            {
                using (SaveFileDialog d = new SaveFileDialog { Filter = "PNG|*.png", FileName = "grafica_busqueda.png" })
                    if (d.ShowDialog() == DialogResult.OK) _graf.GuardarPng(d.FileName);
            };
            _btnCsv.Click += (s, e) =>
            {
                using (SaveFileDialog d = new SaveFileDialog { Filter = "CSV|*.csv", FileName = "resultados_busqueda.csv" })
                    if (d.ShowDialog() == DialogResult.OK) _res.GuardarCsv(d.FileName);
            };
        }

        private void Mostrar()
        {
            _lv.Items.Clear();
            int k = _res.N.Length;
            double[] xs = new double[k];
            for (int i = 0; i < k; i++)
            {
                xs[i] = _res.N[i];
                double acel = _res.IndiceUs[i] > 0 ? _res.SecuencialUs[i] / _res.IndiceUs[i] : 0;
                _lv.Items.Add(new ListViewItem(new[] { _res.N[i].ToString("N0"), _res.SecuencialUs[i].ToString("F3"), _res.IndiceUs[i].ToString("F4"), acel.ToString("N0") + "x" }));
            }
            _graf.Datos(xs, new[] { _res.SecuencialUs, _res.IndiceUs }, new[] { "Secuencial O(n)", "Indice ABB O(log n)" }, new[] { false, false });
            _btnPng.Enabled = _btnCsv.Enabled = true;
        }
    }
}

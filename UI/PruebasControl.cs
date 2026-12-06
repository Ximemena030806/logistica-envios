using System;
using System.Drawing;
using System.Windows.Forms;

namespace Logistica.UI
{
    // Pestana 5 (Fase 7): pruebas de casos de borde y evidencia de que no hay fugas de memoria.
    public class PruebasControl : UserControl
    {
        private readonly TextBox _salida;
        private readonly Label _lblEstado;

        public PruebasControl()
        {
            Dock = DockStyle.Fill;

            Panel arriba = new Panel { Dock = DockStyle.Top, Height = 48 };
            Button btnPruebas = UIHelper.Boton(arriba, "Ejecutar pruebas de casos de borde", 10, 8, 250);
            Button btnMem = UIHelper.Boton(arriba, "Verificar memoria (GC)", 270, 8, 190);
            Button btnB = UIHelper.Boton(arriba, "Pruebas del modulo B", 470, 8, 190);
            _lblEstado = new Label { Location = new Point(680, 14), Size = new Size(400, 22), Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) };
            arriba.Controls.Add(_lblEstado);
            _salida = UIHelper.Consola();

            Controls.Add(_salida);
            Controls.Add(arriba);

            btnPruebas.Click += (s, e) =>
            {
                int rc = 0;
                string texto = UIHelper.Capturar(() => { rc = PruebasA.Ejecutar(); });
                _salida.Text = texto;
                _lblEstado.Text = rc == 0 ? "Todas las pruebas pasaron" : "Hay pruebas con fallos";
                _lblEstado.ForeColor = rc == 0 ? Color.SeaGreen : Color.Crimson;
            };

            btnB.Click += (s, e) =>
            {
                int rc = 0;
                string texto = UIHelper.Capturar(() => { rc = PruebasB.Ejecutar(); });
                _salida.Text = texto;
                _lblEstado.Text = rc == 0 ? "Pruebas de B: todas pasaron" : "Pruebas de B: hay fallos";
                _lblEstado.ForeColor = rc == 0 ? Color.SeaGreen : Color.Crimson;
            };

            btnMem.Click += (s, e) =>
            {
                Cursor = Cursors.WaitCursor;
                try { _salida.Text = PruebaMemoria.Ejecutar(); _lblEstado.Text = "Verificacion de memoria terminada"; _lblEstado.ForeColor = Color.Black; }
                finally { Cursor = Cursors.Default; }
            };
        }
    }
}

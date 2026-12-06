using System;
using System.Drawing;
using System.Windows.Forms;

namespace Logistica.UI
{
    // Pestana de B (Fase 3): historial de auditoria (pila) y reversion de operaciones.
    public class AuditoriaControl : UserControl
    {
        private readonly ServicioPedidos _s;
        private readonly ListView _lv;
        private readonly Label _lblInfo, _lblMsg;

        public AuditoriaControl(ServicioPedidos servicio)
        {
            _s = servicio;
            Dock = DockStyle.Fill;

            Panel arriba = new Panel { Dock = DockStyle.Top, Height = 78 };
            Button btnRev = UIHelper.Boton(arriba, "Revertir ultima operacion", 10, 8, 220);
            _lblInfo = new Label { Location = new Point(245, 14), Size = new Size(700, 22), Font = new Font("Segoe UI", 9f, FontStyle.Bold) };
            _lblMsg = new Label { Location = new Point(10, 48), Size = new Size(1000, 22) };
            arriba.Controls.Add(_lblInfo); arriba.Controls.Add(_lblMsg);

            _lv = UIHelper.Lista(new[] { "Pos.", "Hora", "Guia", "Estado anterior", "Estado nuevo", "Detalle" }, new[] { 50, 90, 80, 130, 130, 260 });

            Controls.Add(_lv);
            Controls.Add(arriba);

            btnRev.Click += (s, e) =>
            {
                string msg;
                bool ok = _s.Revertir(out msg);
                _lblMsg.ForeColor = ok ? Color.SeaGreen : Color.Crimson;
                _lblMsg.Text = msg;
            };

            _s.Cambio += (s, e) => Refrescar();
            Refrescar();
        }

        private void Refrescar()
        {
            _lblInfo.Text = "Operaciones en la pila: " + _s.Historial.Tamano + "  (la primera fila es la cima: la proxima en revertirse)";
            RegistroAuditoria[] datos = _s.Historial.ComoArreglo();
            _lv.BeginUpdate();
            _lv.Items.Clear();
            for (int i = 0; i < datos.Length; i++)
            {
                RegistroAuditoria r = datos[i];
                _lv.Items.Add(new ListViewItem(new[] { (i == 0 ? "CIMA" : (i + 1).ToString()), r.Fecha.ToString("HH:mm:ss"), r.Guia.ToString(), r.Anterior.ToString(), r.Nuevo.ToString(), r.Detalle }));
            }
            _lv.EndUpdate();
        }
    }
}

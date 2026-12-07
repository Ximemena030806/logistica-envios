using System;
using System.Drawing;
using System.Windows.Forms;

namespace Logistica.UI
{
    // Pestana de B (Fases 2 y 3): registro de pedidos, buffer de recepcion y despacho por prioridad.
    public class PedidosControl : UserControl
    {
        private readonly ServicioPedidos _s;
        private readonly TextBox _txtCliente;
        private readonly NumericUpDown _numPeso, _numNodo;
        private readonly ComboBox _cmbPrio;
        private readonly Label _lblEstado, _lblMsg;
        private readonly ListView _lv;

        public PedidosControl(ServicioPedidos servicio)
        {
            _s = servicio;
            Dock = DockStyle.Fill;

            Panel arriba = new Panel { Dock = DockStyle.Top, Height = 128 };
            UIHelper.Etiqueta(arriba, "Cliente:", 10, 10, 55);
            _txtCliente = UIHelper.Texto(arriba, 68, 10, 150);
            UIHelper.Etiqueta(arriba, "Peso (kg):", 230, 10, 65);
            _numPeso = UIHelper.Numero(arriba, 300, 10, 70, 0.1m, 1000, 5, 1);
            UIHelper.Etiqueta(arriba, "Prioridad:", 385, 10, 65);
            _cmbPrio = UIHelper.Combo(arriba, 455, 10, 95);
            _cmbPrio.Items.Add("Express"); _cmbPrio.Items.Add("Estandar"); _cmbPrio.SelectedIndex = 1;
            UIHelper.Etiqueta(arriba, "Nodo destino:", 565, 10, 85);
            _numNodo = UIHelper.Numero(arriba, 655, 10, 55, 0, 99, 3);
            Button btnReg = UIHelper.Boton(arriba, "1. Registrar pedido", 725, 7, 160);

            Button btnProc = UIHelper.Boton(arriba, "2. Procesar recepcion", 10, 46, 170);
            Button btnDesp = UIHelper.Boton(arriba, "3. Despachar siguiente", 190, 46, 175);
            Button btnEnt = UIHelper.Boton(arriba, "Marcar entregado", 375, 46, 150);
            Button btnCan = UIHelper.Boton(arriba, "Cancelar pedido", 535, 46, 150);
            Button btnEj = UIHelper.Boton(arriba, "Generar 20 de ejemplo", 695, 46, 190);

            _lblEstado = new Label { Location = new Point(10, 86), Size = new Size(1000, 20), Font = new Font("Segoe UI", 9f, FontStyle.Bold) };
            _lblMsg = new Label { Location = new Point(10, 106), Size = new Size(1000, 20) };
            arriba.Controls.Add(_lblEstado); arriba.Controls.Add(_lblMsg);

            _lv = UIHelper.Lista(new[] { "Guia", "Cliente", "Peso (kg)", "Prioridad", "Nodo destino", "Estado" }, new[] { 90, 170, 90, 100, 110, 120 });

            Controls.Add(_lv);
            Controls.Add(arriba);

            btnReg.Click += (s, e) =>
            {
                string err;
                Pedido p = _s.Registrar(_txtCliente.Text, (double)_numPeso.Value, (Prioridad)_cmbPrio.SelectedIndex, (int)_numNodo.Value, out err);
                if (p == null) Mensaje(err, true);
                else { Mensaje("Pedido con guia " + p.Paquete.Guia + " guardado en el buffer de recepcion.", false); _txtCliente.Clear(); }
            };
            btnProc.Click += (s, e) => Mensaje(_s.ProcesarRecepcion() + " pedido(s) pasaron del buffer a la cola de prioridad.", false);
            btnDesp.Click += (s, e) =>
            {
                Pedido p = _s.Despachar();
                if (p == null) Mensaje("La cola de prioridad esta vacia.", true);
                else Mensaje("Despachado: guia " + p.Paquete.Guia + " (" + p.Paquete.Prioridad + ") para " + p.Cliente.Nombre + ".", false);
            };
            btnEnt.Click += (s, e) =>
            {
                long g; string err;
                if (!GuiaSeleccionada(out g)) return;
                if (_s.Entregar(g, out err)) Mensaje("Pedido " + g + " entregado.", false); else Mensaje(err, true);
            };
            btnCan.Click += (s, e) =>
            {
                long g; string err;
                if (!GuiaSeleccionada(out g)) return;
                if (_s.Cancelar(g, out err)) Mensaje("Pedido " + g + " cancelado.", false); else Mensaje(err, true);
            };
            btnEj.Click += (s, e) => { _s.GenerarEjemplos(20); Mensaje("Se generaron 20 pedidos de ejemplo.", false); };

            _s.Cambio += (s, e) => Refrescar();
            Refrescar();
        }

        private void Mensaje(string texto, bool error)
        {
            _lblMsg.ForeColor = error ? Color.Crimson : Color.SeaGreen;
            _lblMsg.Text = texto;
        }

        private bool GuiaSeleccionada(out long guia)
        {
            guia = 0;
            if (_lv.SelectedItems.Count == 0) { Mensaje("Selecciona un pedido de la lista.", true); return false; }
            return long.TryParse(_lv.SelectedItems[0].Text, out guia);
        }

        private void Refrescar()
        {
            BufferRecepcion b = _s.Buffer;
            _lblEstado.Text = "Buffer " + (b.EsDinamico ? "dinamico" : "estatico") + ": " + b.Cantidad + "/" + b.Capacidad
                + " (reserva " + b.ReservaBytes + " bytes de referencias)   |   Cola de prioridad: " + _s.Cola.Tamano
                + "   |   Pedidos: " + _s.NumPedidos + "   |   Indice ABB: " + _s.Indice.Cantidad;

            _lv.BeginUpdate();
            _lv.Items.Clear();
            for (int i = 0; i < _s.NumPedidos; i++)
            {
                Pedido p = _s.PedidoEn(i);
                _lv.Items.Add(new ListViewItem(new[] { p.Paquete.Guia.ToString(), p.Cliente.Nombre, p.Paquete.PesoKg.ToString("F1"), p.Paquete.Prioridad.ToString(), p.Paquete.NodoDestino.ToString(), p.Estado.ToString() }));
            }
            _lv.EndUpdate();
        }
    }
}

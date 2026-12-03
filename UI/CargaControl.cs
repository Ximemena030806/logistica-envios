using System;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Logistica.UI
{
    // Pestana 2 (Fase 3): consumo de la cola de prioridad y asignacion de carga a la flota.
    public class CargaControl : UserControl
    {
        private readonly NumericUpDown _numPaq, _numVeh, _numCap, _numSemilla;
        private readonly Label _lblRes;
        private readonly ListView _lv;
        private readonly TextBox _detalle;

        public CargaControl()
        {
            Dock = DockStyle.Fill;

            Panel arriba = new Panel { Dock = DockStyle.Top, Height = 92 };
            UIHelper.Etiqueta(arriba, "Paquetes:", 10, 10, 65);
            _numPaq = UIHelper.Numero(arriba, 80, 10, 80, 1, 5000, 40);
            UIHelper.Etiqueta(arriba, "Vehiculos:", 180, 10, 70);
            _numVeh = UIHelper.Numero(arriba, 255, 10, 60, 1, 10, 3);
            UIHelper.Etiqueta(arriba, "Capacidad (kg):", 335, 10, 100);
            _numCap = UIHelper.Numero(arriba, 440, 10, 80, 10, 5000, 300);
            UIHelper.Etiqueta(arriba, "Semilla:", 540, 10, 55);
            _numSemilla = UIHelper.Numero(arriba, 600, 10, 80, 0, 1000000, 7);
            Button btn = UIHelper.Boton(arriba, "Generar paquetes y asignar carga", 700, 7, 230, 30);
            _lblRes = new Label { Location = new Point(10, 48), Size = new Size(900, 40), Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) };
            arriba.Controls.Add(_lblRes);

            _lv = UIHelper.Lista(new[] { "Vehiculo", "Paquetes", "Carga (kg)", "Capacidad (kg)", "Uso (%)" }, new[] { 120, 90, 110, 120, 90 });
            _detalle = UIHelper.Consola();

            TableLayoutPanel centro = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
            centro.RowStyles.Add(new RowStyle(SizeType.Percent, 35));
            centro.RowStyles.Add(new RowStyle(SizeType.Percent, 65));
            centro.Controls.Add(_lv, 0, 0);
            centro.Controls.Add(_detalle, 0, 1);

            Controls.Add(centro);
            Controls.Add(arriba);

            btn.Click += (s, e) => Asignar();
        }

        private void Asignar()
        {
            int nPaq = (int)_numPaq.Value, nVeh = (int)_numVeh.Value;
            double cap = (double)_numCap.Value;
            Aleatorio rnd = new Aleatorio((ulong)_numSemilla.Value * 2654435761UL + 88172645463325252UL);

            ColaPrioridad cola = new ColaPrioridad();
            int express = 0;
            for (int i = 0; i < nPaq; i++)
            {
                Paquete p = rnd.NuevoPaquete(1001 + i);
                if (p.Prioridad == Prioridad.Express) express++;
                cola.Insertar(p);
            }

            Flota flota = new Flota(nVeh);
            for (int i = 0; i < nVeh; i++) flota[i].Inicializar(i, "COA-" + (101 + i), cap);

            AsignadorCarga.Resumen res = AsignadorCarga.Asignar(cola, flota);

            _lblRes.Text = nPaq + " paquetes (" + express + " express, " + (nPaq - express) + " estandar)  |  Asignados: "
                         + res.Asignados + "  |  Pendientes en cola: " + res.Pendientes;
            _lblRes.ForeColor = res.Pendientes == 0 ? Color.SeaGreen : Color.DarkOrange;

            _lv.Items.Clear();
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < nVeh; i++)
            {
                Vehiculo v = flota[i];
                double uso = v.CapacidadKg > 0 ? 100.0 * v.CargaKg / v.CapacidadKg : 0;
                _lv.Items.Add(new ListViewItem(new[] { v.Placa, v.NumPaquetes.ToString(), v.CargaKg.ToString("F1"), v.CapacidadKg.ToString("F1"), uso.ToString("F1") }));
                sb.Append(v.Placa + " -> guias: ");
                for (int j = 0; j < v.NumPaquetes; j++) sb.Append(v.Guia(j) + (j + 1 < v.NumPaquetes ? ", " : ""));
                sb.Append("\r\n");
            }

            sb.Append("\r\nPendientes (siguen en la cola de prioridad, en orden de despacho):\r\n");
            Paquete pend;
            if (cola.Vacia) sb.Append("  (ninguno)\r\n");
            while (cola.Extraer(out pend))
                sb.Append("  guia " + pend.Guia + "  " + pend.PesoKg.ToString("F1") + " kg  " + pend.Prioridad + "\r\n");
            _detalle.Text = sb.ToString();
        }
    }
}

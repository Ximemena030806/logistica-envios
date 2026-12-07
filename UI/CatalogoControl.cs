using System;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Logistica.UI
{
    // Pestana de B (Fase 4): catalogo de paquetes indexado por numero de guia en un ABB.
    public class CatalogoControl : UserControl
    {
        private readonly ServicioPedidos _s;
        private readonly TextBox _txtGuia, _salida;
        private readonly Label _lblInfo;

        public CatalogoControl(ServicioPedidos servicio)
        {
            _s = servicio;
            Dock = DockStyle.Fill;

            Panel arriba = new Panel { Dock = DockStyle.Top, Height = 78 };
            UIHelper.Etiqueta(arriba, "Numero de guia:", 10, 12, 110);
            _txtGuia = UIHelper.Texto(arriba, 125, 12, 130);
            Button btnBus = UIHelper.Boton(arriba, "Buscar", 270, 8, 110);
            Button btnEli = UIHelper.Boton(arriba, "Eliminar del catalogo", 390, 8, 190);
            _lblInfo = new Label { Location = new Point(10, 50), Size = new Size(1000, 22), Font = new Font("Segoe UI", 9f, FontStyle.Bold) };
            arriba.Controls.Add(_lblInfo);

            _salida = UIHelper.Consola();
            Controls.Add(_salida);
            Controls.Add(arriba);

            btnBus.Click += (s, e) =>
            {
                long g;
                if (!long.TryParse(_txtGuia.Text.Trim(), out g)) { _salida.Text = "Escribe un numero de guia valido."; return; }
                Pedido p;
                if (!_s.BuscarPedido(g, out p)) { _salida.Text = "La guia " + g + " no esta en el catalogo."; return; }
                StringBuilder sb = new StringBuilder();
                sb.Append("Guia:        " + p.Paquete.Guia + "\r\n");
                sb.Append("Cliente:     " + p.Cliente.Nombre + "\r\n");
                sb.Append("Peso:        " + p.Paquete.PesoKg.ToString("F1") + " kg\r\n");
                sb.Append("Prioridad:   " + p.Paquete.Prioridad + "\r\n");
                sb.Append("Nodo destino:" + p.Paquete.NodoDestino + "\r\n");
                sb.Append("Estado:      " + p.Estado + "\r\n");
                sb.Append("Registrado:  " + p.FechaRegistro.ToString("dd/MM/yyyy HH:mm:ss") + "\r\n");
                _salida.Text = sb.ToString();
            };

            btnEli.Click += (s, e) =>
            {
                long g; string err;
                if (!long.TryParse(_txtGuia.Text.Trim(), out g)) { _salida.Text = "Escribe un numero de guia valido."; return; }
                _salida.Text = _s.EliminarDelCatalogo(g, out err) ? "Guia " + g + " eliminada del indice ABB." : err;
            };

            _s.Cambio += (s, e) => Refrescar();
            Refrescar();
        }

        private void Refrescar()
        {
            _lblInfo.Text = "Guias indexadas en el ABB: " + _s.Indice.Cantidad
                + "   (busqueda O(log n) en promedio; con guias consecutivas el arbol se degenera y se acerca a O(n))";
        }
    }
}

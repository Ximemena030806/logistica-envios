using System;
using System.Drawing;
using System.Windows.Forms;

namespace Logistica.UI
{
    // Ventana principal: una pestana por cada modulo del Integrante A.
    public class MainForm : Form
    {
        public MainForm()
        {
            Text = "Sistema de Gestion Logistica y Ruteo Dinamico - Integrante A (AED-1026)";
            Size = new Size(1180, 760);
            MinimumSize = new Size(1000, 640);
            StartPosition = FormStartPosition.CenterScreen;

            TabControl tabs = new TabControl { Dock = DockStyle.Fill };
            AgregarPestana(tabs, "Red y ruteo (Dijkstra)", new RuteoControl());
            AgregarPestana(tabs, "Flota y carga", new CargaControl());
            AgregarPestana(tabs, "Busqueda: indice vs secuencial", new BusquedaControl());
            AgregarPestana(tabs, "Ordenamiento (QuickSort)", new OrdenamientoControl());
            ServicioPedidos servicio = new ServicioPedidos(8, false);
            AgregarPestana(tabs, "Pedidos y despacho", new PedidosControl(servicio));
            AgregarPestana(tabs, "Auditoria (Pila)", new AuditoriaControl(servicio));
            AgregarPestana(tabs, "Catalogo (ABB)", new CatalogoControl(servicio));
            AgregarPestana(tabs, "Pruebas y memoria", new PruebasControl());
            Controls.Add(tabs);
        }

        private static void AgregarPestana(TabControl tabs, string titulo, Control contenido)
        {
            TabPage p = new TabPage(titulo);
            contenido.Dock = DockStyle.Fill;
            p.Controls.Add(contenido);
            tabs.TabPages.Add(p);
        }
    }
}

using System.Text;

namespace Logistica
{
    // Hoja de ruta del transportista (Integrante B, Fase 5).
    // Reconstruye de forma RECURSIVA el camino minimo a partir del arreglo de predecesores
    // que deja el Dijkstra del Integrante A.
    public static class HojaRuta
    {
        public static string Construir(Grafo g, ResultadoRuta r, int destino)
        {
            if (!r.Alcanzable(destino))
                return "HOJA DE RUTA\r\nSin ruta: '" + g.Nodo(destino).Nombre + "' no es alcanzable desde '" + g.Nodo(r.Origen).Nombre + "' (grafo no conexo).\r\n";

            StringBuilder sb = new StringBuilder();
            sb.Append("HOJA DE RUTA\r\n");
            int paso = 0;
            Reconstruir(g, r, destino, sb, ref paso);
            sb.Append("TOTAL: " + r.Dist[destino].ToString("F1") + " km en " + paso + " paradas\r\n");
            return sb.ToString();
        }

        // Caso recursivo: primero se reconstruye el camino hasta el predecesor, luego se agrega v.
        // Caso base: el origen (su predecesor es -1).
        private static void Reconstruir(Grafo g, ResultadoRuta r, int v, StringBuilder sb, ref int paso)
        {
            if (r.Prev[v] != -1) Reconstruir(g, r, r.Prev[v], sb, ref paso);
            paso++;
            if (r.Prev[v] == -1)
                sb.Append(paso + ". SALIDA: " + g.Nodo(v).Nombre + " (0.0 km)\r\n");
            else
            {
                double tramo = r.Dist[v] - r.Dist[r.Prev[v]];
                sb.Append(paso + ". " + g.Nodo(v).Nombre + "  (+" + tramo.ToString("F1") + " km, acumulado " + r.Dist[v].ToString("F1") + " km)\r\n");
            }
        }
    }
}

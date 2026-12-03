using System;

namespace Logistica
{
    // Resultado: distancias y predecesores (B usa 'Prev' para la reconstruccion recursiva).
    public class ResultadoRuta
    {
        public const double Inf = 1e18;
        public readonly double[] Dist;
        public readonly int[] Prev;
        public readonly int N;
        public readonly int Origen;

        public ResultadoRuta(int n, int origen)
        {
            N = n; Origen = origen;
            Dist = new double[n]; Prev = new int[n];
            for (int i = 0; i < n; i++) { Dist[i] = Inf; Prev[i] = -1; }
        }

        public bool Alcanzable(int d) { return d >= 0 && d < N && Dist[d] < Inf; }

        // Escribe el camino origen->destino en 'buf'. Devuelve su longitud, o 0 si no hay ruta / no cabe.
        public int ObtenerCamino(int destino, int[] buf)
        {
            if (!Alcanzable(destino)) return 0;
            int len = 0;
            for (int v = destino; v != -1; v = Prev[v]) len++;
            if (len > buf.Length) return 0;
            int k = len;
            for (int v = destino; v != -1; v = Prev[v]) buf[--k] = v;
            return len;
        }
    }

    public static class Dijkstra
    {
        // Complejidad: O((V + E) log V) con monticulo binario.
        public static void Calcular(Grafo g, ResultadoRuta r, bool traza = false)
        {
            int n = g.NumNodos;
            bool[] fijo = new bool[n];
            MonticuloMin pq = new MonticuloMin();
            r.Dist[r.Origen] = 0;
            pq.Insertar(0, r.Origen);
            int paso = 0;
            if (traza) Console.WriteLine("\n--- Traza de Dijkstra (origen: " + g.Nodo(r.Origen).Nombre + ") ---");

            EntradaHeap e;
            while (pq.ExtraerMin(out e))
            {
                int u = e.Id;
                if (fijo[u]) continue;               // entrada obsoleta (lazy deletion)
                fijo[u] = true;
                if (traza) Console.WriteLine("Paso " + (++paso) + ": se fija '" + g.Nodo(u).Nombre + "' con dist = " + r.Dist[u].ToString("F1") + " km");
                for (Arista a = g.Adyacentes(u); a != null; a = a.Sig)
                {
                    double nd = r.Dist[u] + a.PesoKm;
                    if (!fijo[a.Destino] && nd < r.Dist[a.Destino])
                    {
                        if (traza)
                        {
                            string antes = r.Dist[a.Destino] >= ResultadoRuta.Inf ? "inf" : r.Dist[a.Destino].ToString("F1");
                            Console.WriteLine("   relaja " + g.Nodo(a.Destino).Nombre + ": " + antes + " -> " + nd.ToString("F1") + " (via " + g.Nodo(u).Nombre + ")");
                        }
                        r.Dist[a.Destino] = nd;
                        r.Prev[a.Destino] = u;
                        pq.Insertar(nd, a.Destino);
                    }
                }
            }
        }
    }
}

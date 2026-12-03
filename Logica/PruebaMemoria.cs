using System;

namespace Logistica
{
    // Evidencia de "sin fugas": se ejecuta mucho trabajo y se compara la memoria gestionada
    // antes y despues de forzar el recolector de basura. Si crece de forma sostenida, hay referencias retenidas.
    public static class PruebaMemoria
    {
        private static long Medir()
        {
            GC.Collect(); GC.WaitForPendingFinalizers(); GC.Collect();
            return GC.GetTotalMemory(true);
        }

        public static string Ejecutar()
        {
            long antes = Medir();
            for (int rep = 0; rep < 20; rep++)
            {
                Grafo g = new Grafo();
                for (int i = 0; i < 300; i++) g.AgregarNodo("n", TipoNodo.Domicilio);
                for (int i = 0; i < 299; i++) g.AgregarArista(i, i + 1, 1);
                ResultadoRuta r = new ResultadoRuta(g.NumNodos, 0);
                Dijkstra.Calcular(g, r);

                Aleatorio rnd = new Aleatorio(100UL + (ulong)rep);
                Paquete[] x = new Paquete[50000];
                for (int i = 0; i < x.Length; i++) x[i] = rnd.NuevoPaquete(i);
                Ordenamiento.QuickSort(x, x.Length, Comparadores.PorPeso);

                ColaPrioridad c = new ColaPrioridad();
                for (int i = 0; i < 2000; i++) c.Insertar(x[i]);
            }
            long despues = Medir();
            long dif = despues - antes;
            string veredicto = dif < 1024 * 1024 ? "OK: sin retencion de memoria apreciable." : "ATENCION: la memoria crecio; revisar referencias retenidas.";
            return "Memoria antes:   " + (antes / 1024) + " KB\r\n"
                 + "Memoria despues: " + (despues / 1024) + " KB\r\n"
                 + "Diferencia:      " + (dif / 1024) + " KB\r\n" + veredicto + "\r\n";
        }
    }
}

using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;

namespace Logistica
{
    public class ResultadoBusqueda
    {
        public int[] N;
        public double[] SecuencialUs, IndiceUs;

        public void GuardarCsv(string ruta)
        {
            CultureInfo inv = CultureInfo.InvariantCulture;
            using (StreamWriter f = new StreamWriter(ruta))
            {
                f.WriteLine("n,secuencial_us,indice_us");
                for (int k = 0; k < N.Length; k++)
                    f.WriteLine(N[k] + "," + SecuencialUs[k].ToString("F4", inv) + "," + IndiceUs[k].ToString("F5", inv));
            }
        }
    }

    // Fase 4 (Integrante A): busqueda por indice (hash/ABB de B) vs busqueda secuencial.
    public static class BenchmarkBusqueda
    {
        private static int _sumidero;   // evita que el compilador elimine las busquedas

        public static ResultadoBusqueda Medir(IProgress<string> progreso)
        {
            int[] tam = { 10000, 50000, 100000 };
            const int Q = 2000, REP_HASH = 100;
            ResultadoBusqueda res = new ResultadoBusqueda { N = tam, SecuencialUs = new double[3], IndiceUs = new double[3] };

            for (int k = 0; k < 3; k++)
            {
                int n = tam[k];
                if (progreso != null) progreso.Report("Midiendo busquedas con n = " + n + " ...");
                Aleatorio rnd = new Aleatorio((ulong)(999 + k));
                long[] guias = new long[n];
                IndiceGuias idx = new IndiceGuias(n * 2);
                for (int i = 0; i < n; i++)
                {
                    guias[i] = 100000000L + (long)(rnd.Siguiente() % 900000000UL);
                    idx.Insertar(guias[i], i);
                }
                long[] consultas = new long[Q];
                for (int q = 0; q < Q; q++) consultas[q] = guias[rnd.Entre(0, n - 1)];

                long t0 = Stopwatch.GetTimestamp();
                for (int q = 0; q < Q; q++)
                    for (int i = 0; i < n; i++)
                        if (guias[i] == consultas[q]) { _sumidero = i; break; }
                res.SecuencialUs[k] = (Stopwatch.GetTimestamp() - t0) * 1e6 / Stopwatch.Frequency / Q;

                t0 = Stopwatch.GetTimestamp();
                for (int r = 0; r < REP_HASH; r++)
                    for (int q = 0; q < Q; q++) { int v; if (idx.Buscar(consultas[q], out v)) _sumidero = v; }
                res.IndiceUs[k] = (Stopwatch.GetTimestamp() - t0) * 1e6 / Stopwatch.Frequency / ((double)Q * REP_HASH);
            }
            if (progreso != null) progreso.Report("Listo.");
            return res;
        }
    }
}

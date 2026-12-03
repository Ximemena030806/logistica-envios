using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;

namespace Logistica
{
    public class ResultadoOrdenamiento
    {
        public int[] N;
        public double[] QuickMs, InsercionMs, TeoNLogN, TeoN2;   // NaN = no medido

        private static string F(double v)
        {
            return double.IsNaN(v) ? "" : v.ToString("F3", CultureInfo.InvariantCulture);
        }

        public void GuardarCsv(string ruta)
        {
            using (StreamWriter f = new StreamWriter(ruta))
            {
                f.WriteLine("n,quicksort_ms,insercion_ms,teorico_nlogn_ms,teorico_n2_ms");
                for (int k = 0; k < N.Length; k++)
                    f.WriteLine(N[k] + "," + F(QuickMs[k]) + "," + F(InsercionMs[k]) + "," + F(TeoNLogN[k]) + "," + F(TeoN2[k]));
            }
        }
    }

    // Fase 6 (Integrante A): banco de pruebas empirico de ordenamiento.
    public static class BenchmarkOrdenamiento
    {
        private static bool Ordenado(Paquete[] a, int n)
        {
            for (int i = 1; i < n; i++) if (a[i].PesoKg < a[i - 1].PesoKg) return false;
            return true;
        }

        private static double Ms(long ini, long fin) { return (fin - ini) * 1000.0 / Stopwatch.Frequency; }

        public static ResultadoOrdenamiento Medir(bool incluirInsercion, IProgress<string> progreso)
        {
            int[] tam = { 10000, 50000, 100000 };
            const int REP = 5;
            ResultadoOrdenamiento res = new ResultadoOrdenamiento
            {
                N = tam, QuickMs = new double[3], InsercionMs = new double[3], TeoNLogN = new double[3], TeoN2 = new double[3]
            };

            // Calentamiento del JIT: evita medir la compilacion en lugar del algoritmo.
            Aleatorio cal = new Aleatorio(1);
            Paquete[] calArr = new Paquete[5000];
            for (int i = 0; i < calArr.Length; i++) calArr[i] = cal.NuevoPaquete(i);
            Ordenamiento.QuickSort(calArr, calArr.Length, Comparadores.PorPeso);

            for (int k = 0; k < 3; k++)
            {
                int n = tam[k];
                Aleatorio rnd = new Aleatorio((ulong)(12345 + k));
                Paquete[] bas = new Paquete[n], w = new Paquete[n];
                for (int i = 0; i < n; i++) bas[i] = rnd.NuevoPaquete(i + 1);

                if (progreso != null) progreso.Report("QuickSort con n = " + n + " ...");
                double acum = 0;
                for (int r = 0; r < REP; r++)
                {
                    for (int i = 0; i < n; i++) w[i] = bas[i];
                    long t0 = Stopwatch.GetTimestamp();
                    Ordenamiento.QuickSort(w, n, Comparadores.PorPeso);
                    long t1 = Stopwatch.GetTimestamp();
                    if (!Ordenado(w, n)) throw new InvalidOperationException("QuickSort no ordeno correctamente n=" + n);
                    acum += Ms(t0, t1);
                }
                res.QuickMs[k] = acum / REP;

                if (incluirInsercion)
                {
                    if (progreso != null) progreso.Report("Insercion O(n^2) con n = " + n + " (puede tardar) ...");
                    for (int i = 0; i < n; i++) w[i] = bas[i];
                    long a0 = Stopwatch.GetTimestamp();
                    Ordenamiento.Insercion(w, 0, n - 1, Comparadores.PorPeso);
                    long a1 = Stopwatch.GetTimestamp();
                    if (!Ordenado(w, n)) throw new InvalidOperationException("Insercion no ordeno correctamente n=" + n);
                    res.InsercionMs[k] = Ms(a0, a1);
                }
                else res.InsercionMs[k] = double.NaN;
            }

            // Curvas teoricas escaladas con la constante del primer punto (n = 10,000)
            double cq = res.QuickMs[0] / (tam[0] * Math.Log2(tam[0]));
            double ci = incluirInsercion ? res.InsercionMs[0] / ((double)tam[0] * tam[0]) : double.NaN;
            for (int k = 0; k < 3; k++)
            {
                res.TeoNLogN[k] = cq * tam[k] * Math.Log2(tam[k]);
                res.TeoN2[k] = double.IsNaN(ci) ? double.NaN : ci * (double)tam[k] * tam[k];
            }
            if (progreso != null) progreso.Report("Listo.");
            return res;
        }
    }
}

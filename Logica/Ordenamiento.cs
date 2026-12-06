using System;

namespace Logistica
{
    // Ordenamiento interno desde cero (sin Array.Sort / List.Sort / LINQ).
    public static class Ordenamiento
    {
        private static void Intercambiar<T>(ref T a, ref T b) { T t = a; a = b; b = t; }

        // Insercion: O(n^2). Caso base para particiones pequenas y linea base del benchmark.
        public static void Insercion<T>(T[] a, int lo, int hi, Func<T, T, bool> menor)
        {
            for (int i = lo + 1; i <= hi; i++)
            {
                T x = a[i]; int j = i - 1;
                while (j >= lo && menor(x, a[j])) { a[j + 1] = a[j]; j--; }
                a[j + 1] = x;
            }
        }

        // QuickSort: mediana de tres + insercion en particiones < 16 + recursion solo sobre la
        // particion menor (pila O(log n)). Tiempo: O(n log n) promedio, O(n^2) peor caso.
        public static void QuickSort<T>(T[] a, int lo, int hi, Func<T, T, bool> menor)
        {
            while (hi - lo >= 16)
            {
                int mid = lo + (hi - lo) / 2;
                if (menor(a[mid], a[lo])) Intercambiar(ref a[mid], ref a[lo]);
                if (menor(a[hi], a[lo])) Intercambiar(ref a[hi], ref a[lo]);
                if (menor(a[hi], a[mid])) Intercambiar(ref a[hi], ref a[mid]);
                T pivote = a[mid];
                int i = lo, j = hi;
                while (i <= j)
                {
                    while (menor(a[i], pivote)) i++;
                    while (menor(pivote, a[j])) j--;
                    if (i <= j) { Intercambiar(ref a[i], ref a[j]); i++; j--; }
                }
                if (j - lo < hi - i) { QuickSort(a, lo, j, menor); lo = i; }
                else { QuickSort(a, i, hi, menor); hi = j; }
            }
            Insercion(a, lo, hi, menor);
        }

        public static void QuickSort<T>(T[] a, int n, Func<T, T, bool> menor)
        {
            if (n > 1) QuickSort(a, 0, n - 1, menor);
        }
    }

    // Comparadores para lotes de paquetes (Fase 6: peso, codigo postal o urgencia)
    public static class Comparadores
    {
        public static bool PorPeso(Paquete a, Paquete b) { return a.PesoKg < b.PesoKg; }
        public static bool PorCodigoPostal(Paquete a, Paquete b) { return a.CodigoPostal < b.CodigoPostal; }
        public static bool PorUrgencia(Paquete a, Paquete b) { return (int)a.Prioridad < (int)b.Prioridad; }
    }
}

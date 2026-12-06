using System;

namespace Logistica
{
    // Fase 3 (Integrante A): consume la cola de prioridad y reparte la carga en la flota.
    // Se extrae por prioridad (Express primero) y se usa "best-fit": el vehiculo con menor
    // espacio sobrante que aun alcance. Lo que no cabe regresa a la cola.
    public static class AsignadorCarga
    {
        public struct Resumen { public int Asignados; public int Pendientes; }

        public static Resumen Asignar(ColaPrioridad cola, Flota flota)
        {
            Paquete[] pendientes = new Paquete[cola.Tamano > 0 ? cola.Tamano : 1];
            int nPend = 0, nAsig = 0;

            Paquete p;
            while (cola.Extraer(out p))
            {
                int mejor = -1; double sobra = double.MaxValue;
                for (int i = 0; i < flota.Tamano; i++)
                {
                    if (!flota[i].PuedeCargar(p)) continue;
                    double s = flota[i].DisponibleKg - p.PesoKg;
                    if (s < sobra) { sobra = s; mejor = i; }
                }
                if (mejor >= 0) { flota[mejor].Cargar(p); nAsig++; }
                else pendientes[nPend++] = p;
            }
            for (int i = 0; i < nPend; i++) cola.Insertar(pendientes[i]);   // no se pierden
            return new Resumen { Asignados = nAsig, Pendientes = nPend };
        }

        public static void Imprimir(Flota flota)
        {
            for (int i = 0; i < flota.Tamano; i++)
                Console.WriteLine("  Vehiculo " + flota[i].Placa + ": " + flota[i].NumPaquetes + " paquetes, "
                    + flota[i].CargaKg.ToString("F1") + " / " + flota[i].CapacidadKg.ToString("F1") + " kg");
        }
    }
}

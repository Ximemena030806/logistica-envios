using System;

namespace Logistica
{
    // Pruebas unitarias minimas del modulo de A (casos de borde), sin framework externo.
    public static class PruebasA
    {
        private static int _fallos = 0;

        private static void Check(bool cond, string nombre)
        {
            if (cond) Console.WriteLine("ok: " + nombre);
            else { Console.WriteLine("FALLO: " + nombre); _fallos++; }
        }

        private static bool Ordenado(Paquete[] x)
        {
            for (int i = 1; i < x.Length; i++) if (x[i - 1].PesoKg > x[i].PesoKg) return false;
            return true;
        }

        public static int Ejecutar()
        {
            {   // grafo no conexo y aristas invalidas
                Grafo g = new Grafo();
                int a = g.AgregarNodo("A", TipoNodo.AlmacenCentral), b = g.AgregarNodo("B", TipoNodo.Domicilio);
                Check(!g.AgregarArista(a, b, -1), "rechaza peso negativo");
                Check(!g.AgregarArista(a, 9, 1), "rechaza nodo inexistente");
                ResultadoRuta r = new ResultadoRuta(2, a); Dijkstra.Calcular(g, r);
                Check(!r.Alcanzable(b), "nodo desconectado no alcanzable");
            }
            {   // crecimiento dinamico y camino
                Grafo g = new Grafo(2);
                for (int i = 0; i < 20; i++) g.AgregarNodo("n", TipoNodo.Domicilio);
                for (int i = 0; i < 19; i++) g.AgregarArista(i, i + 1, 2);
                ResultadoRuta r = new ResultadoRuta(20, 0); Dijkstra.Calcular(g, r);
                Check(r.Dist[19] == 38.0, "distancia en cadena de 20 nodos");
                Check(r.ObtenerCamino(19, new int[20]) == 20, "camino de 20 nodos");
                Check(r.ObtenerCamino(19, new int[5]) == 0, "buffer pequeno devuelve 0");
            }
            {   // peso 0 y bucle
                Grafo g = new Grafo(); int a = g.AgregarNodo("A", TipoNodo.AlmacenCentral);
                g.AgregarArista(a, a, 0);
                ResultadoRuta r = new ResultadoRuta(1, a); Dijkstra.Calcular(g, r);
                Check(r.Dist[0] == 0, "bucle de peso 0");
            }
            {   // cola vacia / paquete que no cabe
                ColaPrioridad c = new ColaPrioridad(); Flota f = new Flota(1); f[0].Inicializar(0, "X", 10);
                AsignadorCarga.Resumen s = AsignadorCarga.Asignar(c, f);
                Check(s.Asignados == 0 && s.Pendientes == 0, "cola vacia");
                c.Insertar(new Paquete(1, 50, 25000, Prioridad.Express, 0));
                s = AsignadorCarga.Asignar(c, f);
                Check(s.Asignados == 0 && s.Pendientes == 1 && c.Tamano == 1, "paquete que no cabe regresa a la cola");
            }
            {   // Express se carga primero
                ColaPrioridad c = new ColaPrioridad(); Flota f = new Flota(1); f[0].Inicializar(0, "X", 100);
                c.Insertar(new Paquete(1, 60, 0, Prioridad.Estandar, 0));
                c.Insertar(new Paquete(2, 60, 0, Prioridad.Express, 0));
                AsignadorCarga.Asignar(c, f);
                Check(f[0].NumPaquetes == 1 && f[0].Guia(0) == 2, "Express tiene prioridad");
            }
            {   // QuickSort: n=1, iguales, ordenado, inverso, aleatorio
                Paquete[] uno = { new Paquete(1, 5, 0, Prioridad.Estandar, 0) };
                Ordenamiento.QuickSort(uno, 1, Comparadores.PorPeso);
                Ordenamiento.QuickSort(new Paquete[0], 0, Comparadores.PorPeso);
                Check(true, "n=0 y n=1 no fallan");

                Paquete[] x = new Paquete[200]; Aleatorio r = new Aleatorio(3);
                for (int i = 0; i < 200; i++) { x[i] = r.NuevoPaquete(i); x[i].PesoKg = 5; }
                Ordenamiento.QuickSort(x, 200, Comparadores.PorPeso); Check(Ordenado(x), "todos iguales");
                for (int i = 0; i < 200; i++) x[i].PesoKg = i;
                Ordenamiento.QuickSort(x, 200, Comparadores.PorPeso); Check(Ordenado(x), "ya ordenado");
                for (int i = 0; i < 200; i++) x[i].PesoKg = 200 - i;
                Ordenamiento.QuickSort(x, 200, Comparadores.PorPeso); Check(Ordenado(x), "orden inverso");
                for (int i = 0; i < 200; i++) x[i] = r.NuevoPaquete(i);
                Ordenamiento.QuickSort(x, 200, Comparadores.PorCodigoPostal);
                bool ok = true; for (int i = 1; i < 200; i++) ok = ok && x[i - 1].CodigoPostal <= x[i].CodigoPostal;
                Check(ok, "orden por codigo postal");
            }
            Console.WriteLine("\n" + (_fallos > 0 ? "HAY FALLOS" : "TODAS LAS PRUEBAS PASARON") + " (" + _fallos + " fallos)");
            return _fallos > 0 ? 1 : 0;
        }
    }
}

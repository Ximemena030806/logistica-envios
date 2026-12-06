using System;

namespace Logistica
{
    // Pruebas unitarias y de integracion del modulo B (Fase 7): casos de borde sin framework externo.
    public static class PruebasB
    {
        private static int _fallos = 0;

        private static void Check(bool cond, string nombre)
        {
            if (cond) Console.WriteLine("ok: " + nombre);
            else { Console.WriteLine("FALLO: " + nombre); _fallos++; }
        }

        private static Paquete P(long guia, Prioridad pr)
        {
            return new Paquete(guia, 1.0, 25000, pr, 0);
        }

        public static int Ejecutar()
        {
            _fallos = 0;

            // ---------- Pila ----------
            {
                Pila<int> pila = new Pila<int>(); int x;
                Check(pila.Vacia && !pila.Desapilar(out x), "pila vacia: Desapilar devuelve false");
                Check(!pila.Cima(out x), "pila vacia: Cima devuelve false");
                pila.Apilar(1); pila.Apilar(2); pila.Apilar(3);
                pila.Desapilar(out x); bool a = x == 3;
                pila.Desapilar(out x); bool b = x == 2;
                Check(a && b && pila.Tamano == 1, "pila respeta el orden LIFO");
                int[] arr = pila.ComoArreglo();
                Check(arr.Length == 1 && arr[0] == 1, "ComoArreglo copia la pila");
            }

            // ---------- Cola de prioridad ----------
            {
                ColaPrioridad c = new ColaPrioridad(2); Paquete p;
                Check(c.Vacia && !c.Extraer(out p) && !c.Examinar(out p), "cola vacia: Extraer/Examinar devuelven false");
                Check(!c.Eliminar(99), "Eliminar en cola vacia devuelve false");
                c.Insertar(P(1, Prioridad.Estandar)); c.Insertar(P(2, Prioridad.Estandar));
                c.Insertar(P(3, Prioridad.Express)); c.Insertar(P(4, Prioridad.Express)); c.Insertar(P(5, Prioridad.Estandar));
                Check(c.Tamano == 5, "la cola crece mas alla de la capacidad inicial");
                string orden = "";
                while (c.Extraer(out p)) orden += p.Guia + " ";
                Check(orden == "3 4 1 2 5 ", "Express primero y FIFO dentro de cada prioridad");

                for (int i = 1; i <= 10; i++) c.Insertar(P(i, i % 2 == 0 ? Prioridad.Express : Prioridad.Estandar));
                Check(c.Eliminar(4) && !c.Eliminar(4), "Eliminar quita la guia una sola vez");
                orden = ""; while (c.Extraer(out p)) orden += p.Guia + " ";
                Check(orden == "2 6 8 10 1 3 5 7 9 ", "el monticulo conserva el orden tras Eliminar");
            }

            // ---------- Buffer de recepcion ----------
            {
                BufferRecepcion est = new BufferRecepcion(2, false); Pedido o;
                Check(est.Vacio && !est.Desencolar(out o), "buffer vacio: Desencolar devuelve false");
                Check(est.Encolar(new Pedido { Id = 1 }) && est.Encolar(new Pedido { Id = 2 }), "buffer estatico acepta hasta su capacidad");
                Check(!est.Encolar(new Pedido { Id = 3 }) && est.Lleno, "buffer estatico lleno: rechaza (desbordamiento controlado)");
                est.Desencolar(out o); est.Encolar(new Pedido { Id = 3 });
                est.Desencolar(out o); bool a = o.Id == 2;
                est.Desencolar(out o);
                Check(a && o.Id == 3, "buffer circular conserva el orden al dar la vuelta");

                BufferRecepcion din = new BufferRecepcion(2, true);
                for (int i = 1; i <= 10; i++) din.Encolar(new Pedido { Id = i });
                din.Desencolar(out o);
                Check(din.Cantidad == 9 && o.Id == 1 && din.Capacidad >= 10, "buffer dinamico crece sin perder datos");
            }

            // ---------- ABB ----------
            {
                IndiceGuias t = new IndiceGuias(); int v;
                Check(!t.Buscar(5, out v) && !t.Eliminar(5), "ABB vacio: Buscar/Eliminar devuelven false");
                long[] llaves = { 50, 30, 70, 20, 40, 60, 80, 35, 45 };
                for (int i = 0; i < llaves.Length; i++) t.Insertar(llaves[i], (int)llaves[i] * 10);
                Check(t.Cantidad == 9 && t.Buscar(45, out v) && v == 450, "ABB inserta y busca");
                t.Insertar(45, 1);
                Check(t.Cantidad == 9 && t.Buscar(45, out v) && v == 1, "insertar llave repetida actualiza sin duplicar");
                Check(t.Eliminar(20) && !t.Buscar(20, out v) && t.Cantidad == 8, "eliminar una hoja");
                Check(t.Eliminar(30) && !t.Buscar(30, out v) && t.Buscar(35, out v) && t.Buscar(40, out v) && t.Buscar(45, out v), "eliminar nodo con un hijo conserva el resto");
                Check(t.Eliminar(50) && !t.Buscar(50, out v) && t.Buscar(60, out v) && t.Buscar(80, out v) && t.Buscar(70, out v) && t.Buscar(40, out v), "eliminar la raiz (dos hijos) usa el sucesor inorden");
                Check(!t.Eliminar(999) && t.Cantidad == 6, "eliminar llave inexistente devuelve false");

                IndiceGuias seq = new IndiceGuias();
                for (int i = 1; i <= 20000; i++) seq.Insertar(i, i);
                Check(seq.Buscar(20000, out v) && v == 20000 && seq.Eliminar(1) && seq.Cantidad == 19999, "llaves ordenadas (arbol degenerado) no desbordan la pila");
            }

            // ---------- Hoja de ruta ----------
            {
                Grafo g = RedEjemplo.Crear();
                ResultadoRuta r = new ResultadoRuta(g.NumNodos, 0); Dijkstra.Calcular(g, r);
                string hoja = HojaRuta.Construir(g, r, 5);
                Check(hoja.Contains("SALIDA: Almacen Central") && hoja.Contains("TOTAL: 23.0 km"), "hoja de ruta recursiva: origen, paradas y total");
                Check(HojaRuta.Construir(g, r, 6).Contains("Sin ruta"), "grafo no conexo: la hoja informa que no hay ruta");
                Check(HojaRuta.Construir(g, r, 0).Contains("TOTAL: 0.0 km"), "destino igual al origen");
            }

            // ---------- Integracion: servicio de pedidos ----------
            {
                ServicioPedidos s = new ServicioPedidos(2, false); string err, msg;
                Check(s.Registrar("", 5, Prioridad.Express, 1, out err) == null, "rechaza cliente vacio");
                Check(s.Registrar("Ana", 0, Prioridad.Express, 1, out err) == null, "rechaza peso cero");
                Check(!s.Revertir(out msg), "revertir con pila vacia no falla");
                s.Registrar("Ana", 5, Prioridad.Estandar, 1, out err);
                s.Registrar("Luis", 7, Prioridad.Express, 2, out err);
                Check(s.Registrar("Marta", 3, Prioridad.Express, 3, out err) == null, "buffer estatico lleno rechaza el pedido");
                Check(s.ProcesarRecepcion() == 2 && s.Cola.Tamano == 2 && s.Indice.Cantidad == 2, "ProcesarRecepcion pasa el buffer a cola e indice");
                Pedido d = s.Despachar();
                Check(d != null && d.Paquete.Prioridad == Prioridad.Express && d.Estado == EstadoPedido.EnRuta, "Despachar saca primero el Express");
                Check(s.Revertir(out msg) && d.Estado == EstadoPedido.EnCola && s.Cola.Tamano == 2, "Revertir despacho regresa el pedido a la cola");
                Pedido d2 = s.Despachar();
                string e2; Check(s.Entregar(d2.Paquete.Guia, out e2) && d2.Estado == EstadoPedido.Entregado, "Entregar pedido en ruta");
                Check(s.Revertir(out msg) && d2.Estado == EstadoPedido.EnRuta, "Revertir entrega");
                Check(!s.Entregar(9999, out e2), "Entregar guia inexistente falla");
                long gc = s.Despachar().Paquete.Guia;
                s.Revertir(out msg);
                Check(s.Cancelar(gc, out e2) && s.Cola.Tamano == 0, "Cancelar quita el pedido de la cola");
                Check(s.Revertir(out msg) && s.Cola.Tamano == 1, "Revertir cancelacion lo regresa a la cola");
            }

            Console.WriteLine("\n" + (_fallos > 0 ? "HAY FALLOS" : "TODAS LAS PRUEBAS DE B PASARON") + " (" + _fallos + " fallos)");
            return _fallos > 0 ? 1 : 0;
        }
    }
}

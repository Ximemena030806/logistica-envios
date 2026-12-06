using System;

namespace Logistica
{
    // Pila generica con nodos enlazados (Integrante B, Fase 3). Apilar / Desapilar / Cima: O(1).
    public class Pila<T>
    {
        private class Nodo { public T Dato; public Nodo Sig; }

        private Nodo _cima;
        private int _n;

        public bool Vacia { get { return _n == 0; } }
        public int Tamano { get { return _n; } }

        public void Apilar(T dato)
        {
            _cima = new Nodo { Dato = dato, Sig = _cima };
            _n++;
        }

        // Devuelve false si la pila esta vacia (no lanza excepcion).
        public bool Desapilar(out T dato)
        {
            if (_cima == null) { dato = default(T); return false; }
            dato = _cima.Dato;
            _cima = _cima.Sig;
            _n--;
            return true;
        }

        public bool Cima(out T dato)
        {
            if (_cima == null) { dato = default(T); return false; }
            dato = _cima.Dato;
            return true;
        }

        // Copia de los elementos, de la cima hacia el fondo (para mostrarlos en pantalla).
        public T[] ComoArreglo()
        {
            T[] a = new T[_n];
            int i = 0;
            for (Nodo x = _cima; x != null; x = x.Sig) a[i++] = x.Dato;
            return a;
        }
    }

    // Registro de la traza transaccional: permite auditar y revertir cambios de estado de un pedido.
    public struct RegistroAuditoria
    {
        public long Guia;
        public EstadoPedido Anterior, Nuevo;
        public string Detalle;
        public DateTime Fecha;

        public RegistroAuditoria(long guia, EstadoPedido anterior, EstadoPedido nuevo, string detalle)
        {
            Guia = guia; Anterior = anterior; Nuevo = nuevo; Detalle = detalle; Fecha = DateTime.Now;
        }
    }
}

namespace Logistica
{
    // Cola de prioridad (Integrante B, Fase 3) con monticulo binario en arreglo dinamico.
    // Orden de despacho: Express antes que Estandar; a igual prioridad, el que llego primero (FIFO).
    // Insertar / Extraer: O(log n). Examinar: O(1). Eliminar por guia: O(n).
    public class ColaPrioridad
    {
        private struct Item { public Paquete P; public long Seq; }

        private Item[] _h;
        private int _n;
        private long _seq;

        public ColaPrioridad(int capacidadInicial = 16)
        {
            _h = new Item[capacidadInicial > 0 ? capacidadInicial : 16];
        }

        public bool Vacia { get { return _n == 0; } }
        public int Tamano { get { return _n; } }

        // true si 'a' debe salir antes que 'b'
        private static bool Antes(Item a, Item b)
        {
            if (a.P.Prioridad != b.P.Prioridad) return (int)a.P.Prioridad < (int)b.P.Prioridad;
            return a.Seq < b.Seq;
        }

        private void Intercambiar(int i, int j) { Item t = _h[i]; _h[i] = _h[j]; _h[j] = t; }

        private void Subir(int i)
        {
            while (i > 0 && Antes(_h[i], _h[(i - 1) / 2])) { Intercambiar(i, (i - 1) / 2); i = (i - 1) / 2; }
        }

        private void Bajar(int i)
        {
            for (;;)
            {
                int l = 2 * i + 1, r = l + 1, m = i;
                if (l < _n && Antes(_h[l], _h[m])) m = l;
                if (r < _n && Antes(_h[r], _h[m])) m = r;
                if (m == i) break;
                Intercambiar(i, m);
                i = m;
            }
        }

        public void Insertar(Paquete p)
        {
            if (_n == _h.Length)
            {
                Item[] nuevo = new Item[_h.Length * 2];
                for (int k = 0; k < _n; k++) nuevo[k] = _h[k];
                _h = nuevo;
            }
            _h[_n] = new Item { P = p, Seq = _seq++ };
            Subir(_n++);
        }

        public bool Extraer(out Paquete salida)
        {
            if (_n == 0) { salida = default(Paquete); return false; }
            salida = _h[0].P;
            _h[0] = _h[--_n];
            if (_n > 0) Bajar(0);
            return true;
        }

        public bool Examinar(out Paquete siguiente)
        {
            if (_n == 0) { siguiente = default(Paquete); return false; }
            siguiente = _h[0].P;
            return true;
        }

        // Quita un paquete concreto (cancelaciones). Busca linealmente y repara el monticulo.
        public bool Eliminar(long guia)
        {
            int i = -1;
            for (int k = 0; k < _n; k++) if (_h[k].P.Guia == guia) { i = k; break; }
            if (i < 0) return false;
            int ultimo = --_n;
            if (i != ultimo)
            {
                _h[i] = _h[ultimo];
                Subir(i);
                Bajar(i);
            }
            return true;
        }
    }
}

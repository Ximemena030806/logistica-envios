namespace Logistica
{
    // ======================================================================
    // PLACEHOLDER de la Cola de Prioridad del Integrante B (Fase 3).
    // B la sustituye conservando: Insertar / Extraer / Vacia / Tamano.
    // Orden: Express antes que Estandar; a igual prioridad, FIFO.
    // ======================================================================
    public class ColaPrioridad
    {
        private struct Item { public Paquete P; public long Seq; }

        private Item[] _h = new Item[16];
        private int _n = 0;
        private long _seq = 0;

        public bool Vacia { get { return _n == 0; } }
        public int Tamano { get { return _n; } }

        private static bool Antes(Item a, Item b)
        {
            if (a.P.Prioridad != b.P.Prioridad) return (int)a.P.Prioridad < (int)b.P.Prioridad;
            return a.Seq < b.Seq;
        }

        public void Insertar(Paquete p)
        {
            if (_n == _h.Length)
            {
                Item[] nh = new Item[_h.Length * 2];
                for (int k = 0; k < _n; k++) nh[k] = _h[k];
                _h = nh;
            }
            int i = _n++;
            _h[i] = new Item { P = p, Seq = _seq++ };
            while (i > 0 && Antes(_h[i], _h[(i - 1) / 2]))
            {
                Item t = _h[i]; _h[i] = _h[(i - 1) / 2]; _h[(i - 1) / 2] = t;
                i = (i - 1) / 2;
            }
        }

        public bool Extraer(out Paquete salida)
        {
            if (_n == 0) { salida = default(Paquete); return false; }
            salida = _h[0].P;
            _h[0] = _h[--_n];
            int i = 0;
            for (;;)
            {
                int l = 2 * i + 1, r = l + 1, m = i;
                if (l < _n && Antes(_h[l], _h[m])) m = l;
                if (r < _n && Antes(_h[r], _h[m])) m = r;
                if (m == i) break;
                Item t = _h[i]; _h[i] = _h[m]; _h[m] = t;
                i = m;
            }
            return true;
        }
    }
}

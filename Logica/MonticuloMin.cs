namespace Logistica
{
    public struct EntradaHeap
    {
        public double Clave;
        public int Id;
        public EntradaHeap(double clave, int id) { Clave = clave; Id = id; }
    }

    // Monticulo binario minimo desde cero (arreglo dinamico). Lo usa Dijkstra.
    public class MonticuloMin
    {
        private EntradaHeap[] _datos;
        private int _tam;

        public MonticuloMin(int capInicial = 16)
        {
            _datos = new EntradaHeap[capInicial > 0 ? capInicial : 16];
            _tam = 0;
        }

        public bool Vacio { get { return _tam == 0; } }
        public int Tamano { get { return _tam; } }

        private void Crecer()
        {
            EntradaHeap[] nuevo = new EntradaHeap[_datos.Length * 2];
            for (int i = 0; i < _tam; i++) nuevo[i] = _datos[i];
            _datos = nuevo;   // el arreglo viejo queda sin referencias: lo recoge el GC
        }

        private void Subir(int i)
        {
            while (i > 0)
            {
                int p = (i - 1) / 2;
                if (_datos[p].Clave <= _datos[i].Clave) break;
                EntradaHeap t = _datos[p]; _datos[p] = _datos[i]; _datos[i] = t;
                i = p;
            }
        }

        private void Bajar(int i)
        {
            for (;;)
            {
                int l = 2 * i + 1, r = l + 1, m = i;
                if (l < _tam && _datos[l].Clave < _datos[m].Clave) m = l;
                if (r < _tam && _datos[r].Clave < _datos[m].Clave) m = r;
                if (m == i) break;
                EntradaHeap t = _datos[m]; _datos[m] = _datos[i]; _datos[i] = t;
                i = m;
            }
        }

        public void Insertar(double clave, int id)   // O(log n)
        {
            if (_tam == _datos.Length) Crecer();
            _datos[_tam] = new EntradaHeap(clave, id);
            Subir(_tam++);
        }

        public bool ExtraerMin(out EntradaHeap salida)   // O(log n)
        {
            if (_tam == 0) { salida = default(EntradaHeap); return false; }
            salida = _datos[0];
            _datos[0] = _datos[--_tam];
            if (_tam > 0) Bajar(0);
            return true;
        }
    }
}

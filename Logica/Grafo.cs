namespace Logistica
{
    public enum TipoNodo { AlmacenCentral, CentroAcopio, Domicilio }

    // TDA: nodo de distribucion
    public class NodoDistribucion
    {
        public int Id;
        public string Nombre;
        public TipoNodo Tipo;
    }

    // TDA: arista de conexion vial. 'Sig' es la referencia al siguiente nodo de la lista enlazada.
    public class Arista
    {
        public int Destino;
        public double PesoKm;
        public Arista Sig;
    }

    // Grafo ponderado con listas de adyacencia propias (sin List<T> ni Dictionary).
    public class Grafo
    {
        private NodoDistribucion[] _nodos;
        private Arista[] _ady;
        private int _n;

        public Grafo(int capInicial = 8)
        {
            int c = capInicial > 0 ? capInicial : 8;
            _nodos = new NodoDistribucion[c];
            _ady = new Arista[c];
            _n = 0;
        }

        public int NumNodos { get { return _n; } }
        public NodoDistribucion Nodo(int i) { return _nodos[i]; }
        public Arista Adyacentes(int i) { return Valido(i) ? _ady[i] : null; }

        private bool Valido(int i) { return i >= 0 && i < _n; }

        private void Crecer()
        {
            int nc = _nodos.Length * 2;
            NodoDistribucion[] nn = new NodoDistribucion[nc];
            Arista[] na = new Arista[nc];
            for (int i = 0; i < _n; i++) { nn[i] = _nodos[i]; na[i] = _ady[i]; }
            _nodos = nn; _ady = na;
        }

        public int AgregarNodo(string nombre, TipoNodo tipo)
        {
            if (_n == _nodos.Length) Crecer();
            _nodos[_n] = new NodoDistribucion { Id = _n, Nombre = nombre, Tipo = tipo };
            _ady[_n] = null;
            return _n++;
        }

        // Dijkstra exige pesos >= 0: se rechazan negativos, NaN e indices invalidos.
        public bool AgregarArista(int origen, int destino, double pesoKm, bool bidireccional = true)
        {
            if (!Valido(origen) || !Valido(destino) || !(pesoKm >= 0)) return false;
            _ady[origen] = new Arista { Destino = destino, PesoKm = pesoKm, Sig = _ady[origen] };
            if (bidireccional && origen != destino)
                _ady[destino] = new Arista { Destino = origen, PesoKm = pesoKm, Sig = _ady[destino] };
            return true;
        }
    }
}

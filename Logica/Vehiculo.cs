namespace Logistica
{
    // TDA: vehiculo de la flota con lista dinamica de guias asignadas.
    public class Vehiculo
    {
        private long[] _guias;
        private int _nGuias;

        public int Id { get; private set; }
        public string Placa { get; private set; }
        public double CapacidadKg { get; private set; }
        public double CargaKg { get; private set; }
        public int NumPaquetes { get { return _nGuias; } }
        public double DisponibleKg { get { return CapacidadKg - CargaKg; } }

        public Vehiculo() { Id = -1; _guias = new long[4]; }

        public void Inicializar(int id, string placa, double capacidadKg)
        {
            Id = id; Placa = placa; CapacidadKg = capacidadKg; CargaKg = 0;
            _guias = new long[4]; _nGuias = 0;
        }

        public bool PuedeCargar(Paquete p) { return p.PesoKg <= DisponibleKg; }

        public bool Cargar(Paquete p)
        {
            if (!PuedeCargar(p)) return false;
            if (_nGuias == _guias.Length)
            {
                long[] nuevo = new long[_guias.Length * 2];
                for (int i = 0; i < _nGuias; i++) nuevo[i] = _guias[i];
                _guias = nuevo;
            }
            _guias[_nGuias++] = p.Guia;
            CargaKg += p.PesoKg;
            return true;
        }

        public long Guia(int i) { return _guias[i]; }
    }

    // Flota: coleccion propia de vehiculos (arreglo).
    public class Flota
    {
        private readonly Vehiculo[] _v;

        public Flota(int n)
        {
            _v = new Vehiculo[n > 0 ? n : 0];
            for (int i = 0; i < _v.Length; i++) _v[i] = new Vehiculo();
        }

        public int Tamano { get { return _v.Length; } }
        public Vehiculo this[int i] { get { return _v[i]; } }
    }
}

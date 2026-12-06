using System;

namespace Logistica
{
    // Buffer de recepcion (Integrante B, Fase 2): cola circular de pedidos recien llegados.
    //  - Estatico: capacidad fija; si se llena, Encolar devuelve false (control de desbordamiento).
    //  - Dinamico: duplica su capacidad cuando se llena.
    // Consumo de memoria principal: el arreglo guarda REFERENCIAS a Pedido, asi que reserva
    // capacidad * tamano_de_referencia bytes (8 bytes en 64 bits), mas los objetos Pedido en el heap.
    // Operaciones Encolar / Desencolar: O(1) (el dinamico es O(1) amortizado).
    public class BufferRecepcion
    {
        private Pedido[] _d;
        private int _ini, _n;
        private readonly bool _dinamico;

        public BufferRecepcion(int capacidad, bool dinamico)
        {
            _d = new Pedido[capacidad > 0 ? capacidad : 1];
            _dinamico = dinamico;
        }

        public int Capacidad { get { return _d.Length; } }
        public int Cantidad { get { return _n; } }
        public bool Vacio { get { return _n == 0; } }
        public bool Lleno { get { return _n == _d.Length; } }
        public bool EsDinamico { get { return _dinamico; } }
        public long ReservaBytes { get { return (long)_d.Length * IntPtr.Size; } }

        public bool Encolar(Pedido p)
        {
            if (_n == _d.Length)
            {
                if (!_dinamico) return false;        // desbordamiento controlado
                Crecer();
            }
            _d[(_ini + _n) % _d.Length] = p;
            _n++;
            return true;
        }

        public bool Desencolar(out Pedido p)
        {
            if (_n == 0) { p = null; return false; }
            p = _d[_ini];
            _d[_ini] = null;                         // suelta la referencia para que el GC la recoja
            _ini = (_ini + 1) % _d.Length;
            _n--;
            return true;
        }

        private void Crecer()
        {
            Pedido[] nuevo = new Pedido[_d.Length * 2];
            for (int i = 0; i < _n; i++) nuevo[i] = _d[(_ini + i) % _d.Length];
            _d = nuevo;
            _ini = 0;
        }
    }
}

namespace Logistica
{
    // Generador xorshift64: reproducible (misma semilla => mismos datos).
    public class Aleatorio
    {
        private ulong _s;
        public Aleatorio(ulong semilla = 88172645463325252UL) { _s = semilla; }

        public ulong Siguiente() { _s ^= _s << 13; _s ^= _s >> 7; _s ^= _s << 17; return _s; }
        public int Entre(int a, int b) { return a + (int)(Siguiente() % (ulong)(b - a + 1)); }
        public double Real(double a, double b) { return a + (b - a) * (double)(Siguiente() % 1000000UL) / 1000000.0; }

        public Paquete NuevoPaquete(long guia)
        {
            return new Paquete(guia, Real(0.1, 50.0), Entre(25000, 26999),
                               Entre(0, 9) == 0 ? Prioridad.Express : Prioridad.Estandar, Entre(0, 99));
        }
    }
}

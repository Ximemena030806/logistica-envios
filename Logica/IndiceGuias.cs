namespace Logistica
{
    // ======================================================================
    // PLACEHOLDER de la Tabla Hash del Integrante B (Fase 4): guia -> posicion.
    // Encadenamiento separado. B lo sustituye conservando Insertar / Buscar.
    // ======================================================================
    public class IndiceGuias
    {
        private class Nodo { public long Guia; public int Valor; public Nodo Sig; }

        private readonly Nodo[] _cubetas;

        public IndiceGuias(int m) { _cubetas = new Nodo[m]; }

        private int Hash(long g)
        {
            return (int)((((ulong)g * 11400714819323198485UL) >> 40) % (ulong)_cubetas.Length);
        }

        public void Insertar(long guia, int valor)
        {
            int h = Hash(guia);
            _cubetas[h] = new Nodo { Guia = guia, Valor = valor, Sig = _cubetas[h] };
        }

        public bool Buscar(long guia, out int valor)   // O(1) promedio
        {
            for (Nodo a = _cubetas[Hash(guia)]; a != null; a = a.Sig)
                if (a.Guia == guia) { valor = a.Valor; return true; }
            valor = -1;
            return false;
        }
    }
}

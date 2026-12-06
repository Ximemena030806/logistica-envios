namespace Logistica
{
    // Indice de numeros de guia con Arbol Binario de Busqueda (Integrante B, Fase 4).
    // Insertar / Buscar / Eliminar: O(log n) en promedio; O(n) si las llaves llegan ya ordenadas
    // (el arbol se degenera en lista). Todas las operaciones son iterativas: no hay riesgo de
    // desbordar la pila de llamadas aunque el arbol quede degenerado.
    public class IndiceGuias
    {
        private class Nodo { public long Guia; public int Valor; public Nodo Izq, Der; }

        private Nodo _raiz;
        private int _n;

        public int Cantidad { get { return _n; } }

        // Si la guia ya existe, actualiza su valor.
        public void Insertar(long guia, int valor)
        {
            if (_raiz == null) { _raiz = new Nodo { Guia = guia, Valor = valor }; _n = 1; return; }
            Nodo act = _raiz;
            for (;;)
            {
                if (guia == act.Guia) { act.Valor = valor; return; }
                if (guia < act.Guia)
                {
                    if (act.Izq == null) { act.Izq = new Nodo { Guia = guia, Valor = valor }; _n++; return; }
                    act = act.Izq;
                }
                else
                {
                    if (act.Der == null) { act.Der = new Nodo { Guia = guia, Valor = valor }; _n++; return; }
                    act = act.Der;
                }
            }
        }

        public bool Buscar(long guia, out int valor)
        {
            Nodo act = _raiz;
            while (act != null)
            {
                if (guia == act.Guia) { valor = act.Valor; return true; }
                act = guia < act.Guia ? act.Izq : act.Der;
            }
            valor = -1;
            return false;
        }

        // Tres casos: hoja, un hijo, dos hijos (se reemplaza por el sucesor inorden).
        public bool Eliminar(long guia)
        {
            Nodo padre = null, act = _raiz;
            while (act != null && act.Guia != guia)
            {
                padre = act;
                act = guia < act.Guia ? act.Izq : act.Der;
            }
            if (act == null) return false;

            if (act.Izq != null && act.Der != null)
            {
                Nodo padreSuc = act, suc = act.Der;
                while (suc.Izq != null) { padreSuc = suc; suc = suc.Izq; }
                act.Guia = suc.Guia;
                act.Valor = suc.Valor;
                padre = padreSuc;
                act = suc;                       // ahora se borra el sucesor, que tiene a lo mas un hijo
            }

            Nodo hijo = act.Izq != null ? act.Izq : act.Der;
            if (padre == null) _raiz = hijo;
            else if (padre.Izq == act) padre.Izq = hijo;
            else padre.Der = hijo;
            _n--;
            return true;
        }
    }
}

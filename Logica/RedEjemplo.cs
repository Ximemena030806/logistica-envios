namespace Logistica
{
    // Red logistica de ejemplo para la pantalla de ruteo (incluye un nodo aislado: grafo no conexo).
    public static class RedEjemplo
    {
        public static Grafo Crear()
        {
            Grafo g = new Grafo();
            int alm = g.AgregarNodo("Almacen Central", TipoNodo.AlmacenCentral);
            int acA = g.AgregarNodo("Acopio Frontera", TipoNodo.CentroAcopio);
            int acB = g.AgregarNodo("Acopio Castanos", TipoNodo.CentroAcopio);
            int d1 = g.AgregarNodo("Col. Centro", TipoNodo.Domicilio);
            int d2 = g.AgregarNodo("Col. Rio", TipoNodo.Domicilio);
            int d3 = g.AgregarNodo("Col. Norte", TipoNodo.Domicilio);
            g.AgregarNodo("Domicilio Aislado", TipoNodo.Domicilio);
            g.AgregarArista(alm, acA, 12); g.AgregarArista(alm, acB, 20);
            g.AgregarArista(acA, acB, 5); g.AgregarArista(acA, d1, 7);
            g.AgregarArista(acB, d2, 6); g.AgregarArista(d1, d3, 4);
            g.AgregarArista(d2, d3, 3); g.AgregarArista(acB, d3, 15);
            return g;
        }
    }
}

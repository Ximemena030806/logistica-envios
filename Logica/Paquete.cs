namespace Logistica
{
    // Contrato compartido con el Integrante B (TDA Paquete).
    // Si B ya tiene su version, reemplazar este archivo conservando los campos usados.
    public enum Prioridad { Express = 0, Estandar = 1 }

    public struct Paquete
    {
        public long Guia;
        public double PesoKg;
        public int CodigoPostal;
        public Prioridad Prioridad;
        public int NodoDestino;

        public Paquete(long guia, double pesoKg, int codigoPostal, Prioridad prioridad, int nodoDestino)
        {
            Guia = guia; PesoKg = pesoKg; CodigoPostal = codigoPostal;
            Prioridad = prioridad; NodoDestino = nodoDestino;
        }
    }
}

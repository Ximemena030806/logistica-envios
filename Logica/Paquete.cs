namespace Logistica
{
    public enum Prioridad { Express = 0, Estandar = 1 }

    // TDA Paquete (Integrante B, Fase 2). Es struct: vive dentro de los arreglos, sin objetos sueltos.
    public struct Paquete
    {
        public long Guia;           // numero de guia: llave del indice (ABB)
        public double PesoKg;
        public int CodigoPostal;
        public Prioridad Prioridad;
        public int NodoDestino;     // id del nodo (domicilio) en el grafo de A
        public int ClienteId;

        public Paquete(long guia, double pesoKg, int codigoPostal, Prioridad prioridad, int nodoDestino, int clienteId = 0)
        {
            Guia = guia; PesoKg = pesoKg; CodigoPostal = codigoPostal;
            Prioridad = prioridad; NodoDestino = nodoDestino; ClienteId = clienteId;
        }
    }
}

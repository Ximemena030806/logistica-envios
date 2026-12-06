using System;

namespace Logistica
{
    public enum EstadoPedido { Recibido, EnCola, EnRuta, Entregado, Cancelado }

    // TDA Pedido (Integrante B, Fase 2): une un cliente con un paquete y su estado.
    public class Pedido
    {
        public int Id;
        public Cliente Cliente;
        public Paquete Paquete;
        public EstadoPedido Estado;
        public DateTime FechaRegistro;
        public int Posicion;          // posicion en el arreglo de pedidos (valor guardado en el indice)
        public bool EnCatalogo;       // true mientras la guia exista en el ABB
    }
}

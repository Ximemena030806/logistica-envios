using System;

namespace Logistica
{
    // Servicio de pedidos (Integrante B): coordina buffer de recepcion, cola de prioridad,
    // indice ABB y pila de auditoria. La interfaz solo llama a estos metodos.
    //
    // Flujo:  Registrar -> [Buffer] -> ProcesarRecepcion -> [Cola + Indice] -> Despachar -> Entregar
    // Cada cambio de estado posterior a la cola se apila en el historial y puede revertirse (LIFO).
    public class ServicioPedidos
    {
        public readonly BufferRecepcion Buffer;
        public readonly ColaPrioridad Cola = new ColaPrioridad();
        public readonly Pila<RegistroAuditoria> Historial = new Pila<RegistroAuditoria>();
        public readonly IndiceGuias Indice = new IndiceGuias();
        public event EventHandler Cambio;

        private Pedido[] _pedidos = new Pedido[16];
        private int _nPed;
        private Cliente[] _clientes = new Cliente[8];
        private int _nCli;
        private long _sigGuia = 1001;

        public ServicioPedidos(int capacidadBuffer = 8, bool bufferDinamico = false)
        {
            Buffer = new BufferRecepcion(capacidadBuffer, bufferDinamico);
        }

        public int NumPedidos { get { return _nPed; } }
        public Pedido PedidoEn(int i) { return _pedidos[i]; }

        private void OnCambio()
        {
            EventHandler h = Cambio;
            if (h != null) h(this, EventArgs.Empty);
        }

        private Cliente BuscarOCrearCliente(string nombre, int nodo)
        {
            for (int i = 0; i < _nCli; i++)
                if (string.Equals(_clientes[i].Nombre, nombre, StringComparison.OrdinalIgnoreCase)) return _clientes[i];
            if (_nCli == _clientes.Length)
            {
                Cliente[] nuevo = new Cliente[_clientes.Length * 2];
                for (int i = 0; i < _nCli; i++) nuevo[i] = _clientes[i];
                _clientes = nuevo;
            }
            Cliente c = new Cliente { Id = _nCli + 1, Nombre = nombre, NodoDomicilio = nodo };
            _clientes[_nCli++] = c;
            return c;
        }

        private void AgregarPedido(Pedido p)
        {
            if (_nPed == _pedidos.Length)
            {
                Pedido[] nuevo = new Pedido[_pedidos.Length * 2];
                for (int i = 0; i < _nPed; i++) nuevo[i] = _pedidos[i];
                _pedidos = nuevo;
            }
            p.Posicion = _nPed;
            _pedidos[_nPed++] = p;
        }

        private void Auditar(Pedido p, EstadoPedido nuevo, string detalle)
        {
            Historial.Apilar(new RegistroAuditoria(p.Paquete.Guia, p.Estado, nuevo, detalle));
            p.Estado = nuevo;
        }

        private Pedido PorGuia(long guia)
        {
            int pos;
            return Indice.Buscar(guia, out pos) ? _pedidos[pos] : null;
        }

        public bool BuscarPedido(long guia, out Pedido pedido)
        {
            pedido = PorGuia(guia);
            return pedido != null;
        }

        // 1) Llega un pedido nuevo: entra al buffer de recepcion.
        public Pedido Registrar(string cliente, double pesoKg, Prioridad prioridad, int nodoDestino, out string error)
        {
            error = null;
            if (string.IsNullOrWhiteSpace(cliente)) { error = "Escribe el nombre del cliente."; return null; }
            if (!(pesoKg > 0)) { error = "El peso debe ser mayor que cero."; return null; }
            if (nodoDestino < 0) { error = "El nodo destino no es valido."; return null; }
            if (Buffer.Lleno && !Buffer.EsDinamico)
            {
                error = "Buffer de recepcion lleno (" + Buffer.Capacidad + "): procesa la recepcion primero.";
                return null;
            }

            Cliente c = BuscarOCrearCliente(cliente.Trim(), nodoDestino);
            Pedido p = new Pedido
            {
                Id = _nPed + 1, Cliente = c, Estado = EstadoPedido.Recibido, FechaRegistro = DateTime.Now,
                Paquete = new Paquete(_sigGuia++, pesoKg, 25000, prioridad, nodoDestino, c.Id)
            };
            Buffer.Encolar(p);
            AgregarPedido(p);
            OnCambio();
            return p;
        }

        // 2) El buffer se vacia hacia la cola de prioridad y el indice.
        public int ProcesarRecepcion()
        {
            int movidos = 0;
            Pedido p;
            while (Buffer.Desencolar(out p))
            {
                p.Estado = EstadoPedido.EnCola;
                p.EnCatalogo = true;
                Cola.Insertar(p.Paquete);
                Indice.Insertar(p.Paquete.Guia, p.Posicion);
                movidos++;
            }
            if (movidos > 0) OnCambio();
            return movidos;
        }

        // 3) Sale el siguiente pedido segun prioridad (Express primero).
        public Pedido Despachar()
        {
            Paquete paq;
            if (!Cola.Extraer(out paq)) return null;
            Pedido p = PorGuia(paq.Guia);
            Auditar(p, EstadoPedido.EnRuta, "Despachado");
            OnCambio();
            return p;
        }

        public bool Entregar(long guia, out string error)
        {
            error = null;
            Pedido p = PorGuia(guia);
            if (p == null) { error = "La guia no existe en el catalogo."; return false; }
            if (p.Estado != EstadoPedido.EnRuta) { error = "Solo se puede entregar un pedido que esta en ruta."; return false; }
            Auditar(p, EstadoPedido.Entregado, "Entregado al cliente");
            OnCambio();
            return true;
        }

        public bool Cancelar(long guia, out string error)
        {
            error = null;
            Pedido p = PorGuia(guia);
            if (p == null) { error = "La guia no existe en el catalogo."; return false; }
            if (p.Estado != EstadoPedido.EnCola) { error = "Solo se puede cancelar un pedido que esta en la cola."; return false; }
            Cola.Eliminar(guia);
            Auditar(p, EstadoPedido.Cancelado, "Cancelado por el usuario");
            OnCambio();
            return true;
        }

        // Quita la guia del indice ABB (solo pedidos terminados).
        public bool EliminarDelCatalogo(long guia, out string error)
        {
            error = null;
            Pedido p = PorGuia(guia);
            if (p == null) { error = "La guia no existe en el catalogo."; return false; }
            if (p.Estado != EstadoPedido.Entregado && p.Estado != EstadoPedido.Cancelado)
            {
                error = "Solo se pueden eliminar pedidos entregados o cancelados.";
                return false;
            }
            Indice.Eliminar(guia);
            p.EnCatalogo = false;
            OnCambio();
            return true;
        }

        // Revierte la ultima operacion: desapila el registro y restaura el estado anterior.
        public bool Revertir(out string mensaje)
        {
            RegistroAuditoria r;
            if (!Historial.Desapilar(out r)) { mensaje = "No hay operaciones que revertir (la pila esta vacia)."; return false; }

            Pedido p = PorGuia(r.Guia);
            if (p == null) { mensaje = "No se pudo revertir: la guia " + r.Guia + " ya no esta en el catalogo."; OnCambio(); return false; }
            if (p.Estado != r.Nuevo) { mensaje = "No se pudo revertir: el estado actual no coincide con la traza."; OnCambio(); return false; }

            if (r.Anterior == EstadoPedido.EnCola && (r.Nuevo == EstadoPedido.EnRuta || r.Nuevo == EstadoPedido.Cancelado))
                Cola.Insertar(p.Paquete);                       // vuelve a la cola de despacho
            else if (!(r.Anterior == EstadoPedido.EnRuta && r.Nuevo == EstadoPedido.Entregado))
            {
                mensaje = "Operacion no reversible.";
                OnCambio();
                return false;
            }
            p.Estado = r.Anterior;
            mensaje = "Revertido: guia " + r.Guia + " " + r.Nuevo + " -> " + r.Anterior;
            OnCambio();
            return true;
        }

        // Datos de ejemplo para demostraciones.
        public void GenerarEjemplos(int cantidad)
        {
            string[] nombres = { "Ana Lopez", "Luis Perez", "Marta Ruiz", "Jorge Diaz", "Sofia Mora", "Raul Soto" };
            Aleatorio rnd = new Aleatorio(2026UL + (ulong)_nPed);
            for (int i = 0; i < cantidad; i++)
            {
                if (Buffer.Lleno && !Buffer.EsDinamico) ProcesarRecepcion();
                string err;
                Registrar(nombres[rnd.Entre(0, nombres.Length - 1)], rnd.Real(1, 40),
                          rnd.Entre(0, 3) == 0 ? Prioridad.Express : Prioridad.Estandar, rnd.Entre(1, 5), out err);
            }
            ProcesarRecepcion();
            OnCambio();
        }
    }
}

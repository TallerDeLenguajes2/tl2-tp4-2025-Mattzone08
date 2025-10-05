using System.Text.Json;

namespace EspacioClases
{

    public class Cliente
    {
        private string nombre;
        private string direccion;
        private string telefono;
        private string datosReferenciaDireccion;

        public string Nombre
        {
            get => nombre;
            set => nombre = value;
        }

        public string Direccion
        {
            get => direccion;
            set => direccion = value;
        }

        public string Telefono
        {
            get => telefono;
            set => telefono = value;
        }

        public string DatosReferenciaDireccion
        {
            get => datosReferenciaDireccion;
            set => datosReferenciaDireccion = value;
        }

    }

    public class Pedido
    {
        private int nro;
        private string obs;
        private EstadoPedido estado;
        private Cliente cliente;  
        private Cadete cadeteAsignado;

        public Cliente Cliente
        {
            get => cliente;
            set => cliente = value;
        }

        // Constructores
        public Pedido(int nro, string obs, Cliente cliente)
        {
            this.nro = nro;
            this.obs = obs;
            this.estado = EstadoPedido.Pendiente;
            this.cliente = cliente;
            this.cadeteAsignado = null;
        }

        public Pedido()
        {
            this.estado = EstadoPedido.Pendiente;
            this.cadeteAsignado = null;
        }

        // Propiedades
        public EstadoPedido Estado
        {
            get => estado;
            set => estado = value;
        }

        public int Nro
        {
            get => nro;
            set => nro = value;
        }

        public Cadete Cadete
        {
            get => cadeteAsignado;
            set => cadeteAsignado = value;
        }

        public string Obs
        {
            get => obs;
            set => obs = value;
        }

        // Métodos
        public string VerDireccionCliente()
        {
            return cliente?.Direccion ?? "Sin dirección";
        }

        public string VerDatosCliente()
        {
            return $"{cliente?.Nombre ?? "Sin nombre"} - {cliente?.Direccion ?? "Sin dirección"} (Pedido #{Nro}, Estado: {Estado}, Cadete: {cadeteAsignado?.Nombre ?? "Sin asignar"})";
        }

        // Conversión a DTO
        public PedidoDTO ToDTO()
        {
            return new PedidoDTO
            {
                Numero = this.Nro,
                Observaciones = this.Obs,
                Estado = this.Estado.ToString(),
                Cliente = this.VerDatosCliente(),
                CadeteId = this.Cadete?.Id
            };
        }
    }

    public class Cadete
    {
        private int id;
        private string nombre;
        private string direccion;
        private string telefono;

        // Propiedades
        public int Id
        {
            get => id;
            set => id = value;
        }

        public string Nombre
        {
            get => nombre;
            set => nombre = value;
        }

        public string Direccion
        {
            get => direccion;
            set => direccion = value;
        }

        public string Telefono
        {
            get => telefono;
            set => telefono = value;
        }

        // Métodos
        public int CantidadPedidosEntregados(List<Pedido> pedidos)
        {
            return pedidos
                .Where(p => p != null && p.Cadete != null)
                .Count(p => p.Estado == EstadoPedido.Entregado && p.Cadete.Id == this.Id);
        }

        public int CalcularJornal(List<Pedido> pedidos)
        {
            int entregados = CantidadPedidosEntregados(pedidos);
            return entregados * 500;
        }

        // DTO para devolver info resumida de cadete
        public InformeCadeteDTO ToDTO(List<Pedido> pedidos)
        {
            return new InformeCadeteDTO
            {
                Nombre = this.Nombre,
                Entregados = this.CantidadPedidosEntregados(pedidos),
                Jornal = this.CalcularJornal(pedidos)
            };
        }
    }

        public class Cadeteria
        {
            private string nombre;
            private string telefono;
            private List<Cadete> cadetes = new List<Cadete>();
            private List<Pedido> pedidos = new List<Pedido>();

            public string Telefono
            {
                get => telefono;
                set => telefono = value;
            }

            public string Nombre
            {
                get => nombre;
                set => nombre = value;
            }

            public List<Pedido> Pedidos
            {
                get => pedidos;
                set => pedidos = value;
            }

            public List<Cadete> Cadetes
            {
                get => cadetes;
                set => cadetes = value;
            }

            // Constructores
            public Cadeteria(string nombre, string telefono, List<Cadete> cadetes)
            {
                this.nombre = nombre;
                this.telefono = telefono;
                this.cadetes = cadetes;
                this.pedidos = new List<Pedido>();
            }

            public Cadeteria()
            {
                cadetes = new List<Cadete>();
                pedidos = new List<Pedido>();
            }
            
            public void AgregarListaCadetes(List<Cadete> cadetes)
            {
                this.Cadetes = cadetes;
            }

            public void AgregarListaPedidos(List<Pedido> pedidos)
            {
                this.Pedidos = pedidos;
            }


            // Métodos principales
        public void AltaPedido(Pedido nuevo)
        {
            pedidos.Add(nuevo);
        }

            public bool AsignarCadeteAPedido(int nroPedido, int idCadete)
            {
                var pedido = pedidos.FirstOrDefault(p => p.Nro == nroPedido);
                var cadete = cadetes.FirstOrDefault(c => c.Id == idCadete);

                if (pedido != null && cadete != null && pedido.Estado == EstadoPedido.Pendiente)
                {
                    pedido.Cadete = cadete;
                    pedido.Estado = EstadoPedido.Asignado;
                    return true;
                }
                return false;
            }

            public bool CambiarEstadoPedido(int nroPedido, EstadoPedido nuevoEstado)
            {
                var pedido = pedidos.FirstOrDefault(p => p.Nro == nroPedido);
                if (pedido != null)
                {
                    pedido.Estado = nuevoEstado;
                    return true;
                }
                return false;
            }

            public bool ReasignarPedido(int nroPedido, int nuevoIdCadete)
            {
                var pedido = pedidos.FirstOrDefault(p => p.Nro == nroPedido);
                var nuevoCadete = cadetes.FirstOrDefault(c => c.Id == nuevoIdCadete);

                if (pedido == null || nuevoCadete == null)
                    return false;

                if (pedido.Cadete != null && pedido.Estado == EstadoPedido.Asignado)
                {
                    pedido.Cadete = nuevoCadete;
                    // sigue en estado "Asignado"
                    return true;
                }

                return false;
            }

            // Pedidos de un cadete (en formato DTO)
            public List<PedidoDTO> PedidosDeCadete(int idCadete)
            {
                return pedidos
                    .Where(p => p.Cadete != null && p.Cadete.Id == idCadete)
                    .Select(p => new PedidoDTO
                    {
                        Numero = p.Nro,
                        Observaciones = p.Obs,
                        Estado = p.Estado.ToString(),
                        Cliente = p.VerDatosCliente(),
                        CadeteId = p.Cadete?.Id
                    })
                    .ToList();
            }

            // Informe de jornada en formato DTO
            public InformeJornadaDTO GenerarInformeJornada()
            {
                var cadetesInfo = cadetes.Select(c => new InformeCadeteDTO
                {
                    Nombre = c.Nombre,
                    Entregados = c.CantidadPedidosEntregados(pedidos),
                    Jornal = c.CalcularJornal(pedidos)
                }).ToList();

                int totalEntregados = pedidos.Count(p => p.Estado == EstadoPedido.Entregado);
                double promedio = cadetes.Count > 0 ? (double)totalEntregados / cadetes.Count : 0;

                return new InformeJornadaDTO
                {
                    Cadetes = cadetesInfo,
                    TotalEntregados = totalEntregados,
                    PromedioPorCadete = promedio
                };
            }
        }

        public class InformeJornadaDTO
        {
            public List<InformeCadeteDTO> Cadetes { get; set; }
            public int TotalEntregados { get; set; }
            public double PromedioPorCadete { get; set; }
        }

        public class InformeCadeteDTO
        {
            public string Nombre { get; set; }
            public int Entregados { get; set; }
            public int Jornal { get; set; }
        }

        public class PedidoDTO
        {
            public int Numero { get; set; }
            public string Observaciones { get; set; }
            public string Estado { get; set; }
            public string Cliente { get; set; }
            public int? CadeteId { get; set; }
        }            

    public enum EstadoPedido { Pendiente, Asignado, Entregado, Cancelado }

    public interface IAccesoADatos
    {
        List<Cadete> CargarCadetes(string path);
        Cadeteria CargarCadeteria(string path, List<Cadete> cadetes);
        void GuardarCadeteria(string path, Cadeteria cadeteria);
    }

    public class AccesoADatosCSV : IAccesoADatos
    {
        public List<Cadete> CargarCadetes(string path)
        {
            var cadetes = new List<Cadete>();

            foreach (var linea in File.ReadAllLines(path).Skip(1))
            {
                var datos = linea.Split(';');
                cadetes.Add(new Cadete
                {
                    Id = int.Parse(datos[0]),
                    Nombre = datos[1],
                    Direccion = datos[2],
                    Telefono = datos[3]
                });
            }

            return cadetes;
        }

        public Cadeteria CargarCadeteria(string path, List<Cadete> cadetes)
        {
            var datos = File.ReadAllText(path).Split(';');
            return new Cadeteria(datos[0], datos[1], cadetes);
        }

        public void GuardarCadeteria(string path, Cadeteria cadeteria)
        {
            // Ejemplo simple: guardar pedidos en CSV
            using (var writer = new StreamWriter(path))
            {
                foreach (var pedido in cadeteria.Pedidos)
                {
                    writer.WriteLine($"{pedido.Nro};{pedido.Estado};{pedido.Cadete?.Id ?? -1}");
                }
            }
        }
    }


    public class AccesoADatosJSON : IAccesoADatos
    {
        public List<Cadete> CargarCadetes(string path)
        {
            var json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<List<Cadete>>(json) ?? new List<Cadete>();
        }

        public Cadeteria CargarCadeteria(string path, List<Cadete> cadetes)
        {
            var json = File.ReadAllText(path);
            var cadeteria = JsonSerializer.Deserialize<Cadeteria>(json);

            if (cadeteria == null)
                cadeteria = new Cadeteria("SinNombre", "0000", cadetes);
            else
                cadeteria.Cadetes = cadetes; 

            return cadeteria;
        }

        public void GuardarCadeteria(string path, Cadeteria cadeteria)
        {
            var opciones = new JsonSerializerOptions { WriteIndented = true };
            var json = JsonSerializer.Serialize(cadeteria, opciones);
            File.WriteAllText(path, json);
        }
    }
}
using Microsoft.AspNetCore.Mvc;
using EspacioClases;

namespace CadeteriaApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CadeteriaController : ControllerBase
    {
        // Cadeteria en memoria (con datos semilla)
        private static Cadeteria cadeteria;

        // Constructor estático para inicializar datos al arrancar
        static CadeteriaController()
        {
            var cadetes = new List<Cadete>
            {
                new Cadete { Id = 1, Nombre = "Juan", Direccion = "Calle 1", Telefono = "381111" },
                new Cadete { Id = 2, Nombre = "María", Direccion = "Calle 2", Telefono = "381222" }
            };

            cadeteria = new Cadeteria("Mi Cadetería", "381-1234567", cadetes);

            // Pedido de prueba
            cadeteria.AltaPedido(new Pedido
            {
                Nro = 1,
                Obs = "Entrega de prueba",
                Cliente = new Cliente
                {
                    Nombre = "Homero",
                    Direccion = "Av Falsa 123",
                    Telefono = "381555",
                    DatosReferenciaDireccion = "Casa con reja verde"
                }
            });
        }

        // GET: api/cadeteria/pedidos
        [HttpGet("pedidos")]
        public ActionResult<IEnumerable<PedidoDTO>> GetPedidos()
        {
            return Ok(cadeteria.Pedidos.Select(p => p.ToDTO()));
        }

        // GET: api/cadeteria/cadetes
        [HttpGet("cadetes")]
        public ActionResult<IEnumerable<Cadete>> GetCadetes()
        {
            return Ok(cadeteria.Cadetes);
        }

        // GET: api/cadeteria/informe
        [HttpGet("informe")]
        public ActionResult<InformeJornadaDTO> GetInforme()
        {
            return Ok(cadeteria.GenerarInformeJornada());
        }

        // POST: api/cadeteria/pedido
        [HttpPost("pedido")]
        public ActionResult AddPedido([FromBody] Pedido nuevoPedido)
        {
            cadeteria.AltaPedido(nuevoPedido);
            return CreatedAtAction(nameof(GetPedidos), new { id = nuevoPedido.Nro }, nuevoPedido.ToDTO());
        }

        // PUT: api/cadeteria/asignar/1/2
        [HttpPut("asignar/{nroPedido:int}/{idCadete:int}")]
        public ActionResult AsignarPedido(int nroPedido, int idCadete)
        {
            if (!cadeteria.AsignarCadeteAPedido(nroPedido, idCadete))
                return NotFound("Pedido o cadete no válido, o el pedido no estaba pendiente");

            return Ok("Pedido asignado correctamente");
        }

        // PUT: api/cadeteria/estado/1/Entregado
        [HttpPut("estado/{nroPedido:int}/{nuevoEstado}")]
        public ActionResult CambiarEstadoPedido(int nroPedido, EstadoPedido nuevoEstado)
        {
            if (!cadeteria.CambiarEstadoPedido(nroPedido, nuevoEstado))
                return NotFound("Pedido no encontrado");

            return Ok("Estado cambiado correctamente");
        }

        // PUT: api/cadeteria/cambiarCadete/1/3
        [HttpPut("cambiarCadete/{nroPedido:int}/{nuevoIdCadete:int}")]
        public ActionResult CambiarCadetePedido(int nroPedido, int nuevoIdCadete)
        {
            if (!cadeteria.ReasignarPedido(nroPedido, nuevoIdCadete))
                return NotFound("Pedido o cadete no encontrado, o pedido no estaba asignado");

            return Ok("Cadete reasignado correctamente");
        }
    }
}
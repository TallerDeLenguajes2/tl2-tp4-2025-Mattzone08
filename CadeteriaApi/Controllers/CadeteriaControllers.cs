using Microsoft.AspNetCore.Mvc;
using EspacioClases;

namespace CadeteriaApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CadeteriaController : ControllerBase
    {
        private Cadeteria cadeteria;
        private AccesoADatosCadeteria ADCadeteria;
        private AccesoADatosCadetes ADCadetes;
        private AccesoADatosPedidos ADPedidos;

        public CadeteriaController()
        {
            // Inicializamos las clases de acceso a datos
            ADCadeteria = new AccesoADatosCadeteria();
            ADCadetes = new AccesoADatosCadetes();
            ADPedidos = new AccesoADatosPedidos();

            // Obtenemos la cadetería desde Cadeteria.json
            cadeteria = ADCadeteria.Obtener();

            // Le agregamos los cadetes desde Cadetes.json
            cadeteria.AgregarListaCadetes(ADCadetes.Obtener());

            // Le agregamos los pedidos desde Pedidos.json
            cadeteria.AgregarListaPedidos(ADPedidos.Obtener());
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
            ADPedidos.Guardar(cadeteria.Pedidos); // Guardamos en JSON
            return CreatedAtAction(nameof(GetPedidos), new { id = nuevoPedido.Nro }, nuevoPedido.ToDTO());
        }

        // PUT: api/cadeteria/asignar/1/2
        [HttpPut("asignar/{nroPedido:int}/{idCadete:int}")]
        public ActionResult AsignarPedido(int nroPedido, int idCadete)
        {
            if (!cadeteria.AsignarCadeteAPedido(nroPedido, idCadete))
                return NotFound("Pedido o cadete no válido, o el pedido no estaba pendiente");

            ADPedidos.Guardar(cadeteria.Pedidos); // Guardamos cambios
            return Ok("Pedido asignado correctamente");
        }

        // PUT: api/cadeteria/estado/1/Entregado
        [HttpPut("estado/{nroPedido:int}/{nuevoEstado}")]
        public ActionResult CambiarEstadoPedido(int nroPedido, EstadoPedido nuevoEstado)
        {
            if (!cadeteria.CambiarEstadoPedido(nroPedido, nuevoEstado))
                return NotFound("Pedido no encontrado");

            ADPedidos.Guardar(cadeteria.Pedidos); // Guardamos cambios
            return Ok("Estado cambiado correctamente");
        }

        // PUT: api/cadeteria/cambiarCadete/1/3
        [HttpPut("cambiarCadete/{nroPedido:int}/{nuevoIdCadete:int}")]
        public ActionResult CambiarCadetePedido(int nroPedido, int nuevoIdCadete)
        {
            if (!cadeteria.ReasignarPedido(nroPedido, nuevoIdCadete))
                return NotFound("Pedido o cadete no encontrado, o pedido no estaba asignado");

            ADPedidos.Guardar(cadeteria.Pedidos); // Guardamos cambios
            return Ok("Cadete reasignado correctamente");
        }
    }
}
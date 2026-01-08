using Microsoft.AspNetCore.Mvc;
using SistemaCadeteria.Models;
using System.ComponentModel;

namespace SistemaCadeteria.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CadeteriaController : ControllerBase
    {
        private Cadeteria _cadeteria;

        public CadeteriaController()
        {
            _cadeteria = Cadeteria.GetInstancia();
        }

        [HttpGet("GetPedidos")]
        public IActionResult GetPedidos()
        {
            return Ok(_cadeteria.ListadoPedidos);
        }

        [HttpGet("GetCadetes")]
        public IActionResult GetCadetes()
        {
            return Ok(_cadeteria.ListadoCadetes);
        }

        [HttpGet("GetInforme")]
        public IActionResult GetInforme()
        {
            var informe = new List<object>();
            double totalGeneral = 0;

            foreach (var cadete in _cadeteria.ListadoCadetes)
            {
                double jornal = _cadeteria.JornalACobrar(cadete.Id);

                int envios = _cadeteria.ListadoPedidos.Count(p =>
                    p.CadeteAsignado != null &&
                    p.CadeteAsignado.Id == cadete.Id &&
                    p.Estado == EstadoPedido.Entregado);

                totalGeneral += jornal;

                informe.Add(new
                {
                    Cadete = cadete.Nombre,
                    EnviosEntregados = envios,
                    MontoGanado = jornal
                });
            }
            return Ok(new { InformeDetallado = informe, TotalRecaudado = totalGeneral });
        }

        [HttpPost("AgregarPedido")]
        public IActionResult AgregarPedido([FromBody] PedidoRequest datos)
        {
            var nroPedido = _cadeteria.AltaPedido(
                datos.Obs, 
                datos.Cliente.Nombre, 
                datos.Cliente.Direccion, 
                datos.Cliente.Telefono, 
                datos.Cliente.Referencia
            );

            return Ok($"Pedido creado exitosamente con número: {nroPedido}");
        }

        [HttpPut("AsignarPedido")]
        public IActionResult AsignarPedido(int idPedido, int idCadete)
        {
            bool resultado = _cadeteria.AsignarPedido(idPedido, idCadete);

            if (resultado)
                return Ok($"Pedido {idPedido} asignado al cadete {idCadete}");
            else
                return BadRequest("No se pudo asignar. Verificá los ID.");
        }

        [HttpPut("CambiarEstadoPedido")]
        public IActionResult CambiarEstadoPedido(int idPedido, EstadoPedido nuevoEstado)
        {
            bool resultado = _cadeteria.CambiarEstadoPedido(idPedido, (int)nuevoEstado);

            if (resultado)
                return Ok($"Estado del pedido {idPedido} actualizado a {nuevoEstado}");
            else
                return BadRequest("No se encontró el pedido.");
        }
    }

    public class PedidoRequest
    {
        public string Obs { get; set; }
        public ClienteRequest Cliente { get; set; }
    }

    public class ClienteRequest
    {
        public string Nombre { get; set; }
        public string Direccion { get; set; }
        public string Telefono { get; set; }
        public string Referencia { get; set; }
    }
}
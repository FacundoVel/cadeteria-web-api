using Microsoft.AspNetCore.Mvc;
using SistemaCadeteria.Models;
using System.ComponentModel;

namespace SistemaCadeteria.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CadeteriaController : ControllerBase
    {
        private Cadeteria _cadeteria;
        
        //Instancias de clases de acceso a datos
        private AccesoADatosCadeteria ADCadeteria;
        private AccesoADatosCadetes ADCadetes;
        private AccesoADatosPedidos ADPedidos;

        //CONSTRUCTOR: Se ejecuta cada vez que alguien llama a la API
        public CadeteriaController()
        {
            ADCadeteria = new AccesoADatosCadeteria();
            ADCadetes = new AccesoADatosCadetes();
            ADPedidos = new AccesoADatosPedidos();

            //Cargamos la cadeteria base
            _cadeteria = ADCadeteria.Obtener();

            //Cargamos la lista de cadetes e insertamos en la cadeteria
            _cadeteria.ListadoCadetes = ADCadetes.Obtener();

            //cargamos la lista de pedidos y se la insertamos a la cadeteria
            _cadeteria.ListadoPedidos = ADPedidos.Obtener();
        }
        //GET: Cadeteria
        [HttpGet]
        public ActionResult<Cadeteria> GetCadeteria()
        {
            if (_cadeteria == null)
            {
                return NotFound("No se pudo cargar Cadeteria.");
            }
            return Ok(_cadeteria);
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

            ADPedidos.Guardar(_cadeteria.ListadoPedidos);

            return Ok($"Pedido creado exitosamente con número: {nroPedido}");
        }

        [HttpPut("AsignarPedido")]
        public IActionResult AsignarPedido(int idPedido, int idCadete)
        {
            bool resultado = _cadeteria.AsignarPedido(idPedido, idCadete);

            if (resultado)
            {
                ADPedidos.Guardar(_cadeteria.ListadoPedidos);
                return Ok($"Pedido {idPedido} asignado al cadete {idCadete}");
            }    
            else
                return BadRequest("No se pudo asignar. Verificá los ID.");
        }

        [HttpPut("CambiarEstadoPedido")]
        public IActionResult CambiarEstadoPedido(int idPedido, EstadoPedido nuevoEstado)
        {
            bool resultado = _cadeteria.CambiarEstadoPedido(idPedido, (int)nuevoEstado);

            if (resultado)
            {
                ADPedidos.Guardar(_cadeteria.ListadoPedidos);
                return Ok($"Estado del pedido {idPedido} actualizado a {nuevoEstado}");
            }
            else
            {
                return BadRequest("No se encontró el pedido.");
            }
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
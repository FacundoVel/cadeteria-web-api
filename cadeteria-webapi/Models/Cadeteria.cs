using System.Collections.Generic;
using System.Linq;

namespace SistemaCadeteria.Models
{
    public class Cadeteria
    {
        //patron SINGLETON
        private static Cadeteria _instancia;
        public static Cadeteria GetInstancia()
        {
            if(_instancia == null)
            {
                _instancia = new Cadeteria("Cadeteria web API", "123123123");
            }
            return _instancia;
        }

        public string Nombre { get; private set; }
        public string Telefono { get; private set; }
        public List<Cadete> ListadoCadetes { get; private set; }
        public List<Pedido> ListadoPedidos { get; private set; }
        
        public Cadeteria()
        {
            ListadoCadetes = new List<Cadete>();
            ListadoPedidos = new List<Pedido>();
        }
        private int _ultimoNumeroPedido;

        public Cadeteria(string nombre, string telefono)
        {
            Nombre = nombre;
            Telefono = telefono;
            ListadoCadetes = new List<Cadete>();
            ListadoPedidos = new List<Pedido>();
            _ultimoNumeroPedido = 0;

            //Carga inicial de datos (hardcodeo para test academico)
            ListadoCadetes.Add(new Cadete(1, "Pepe", "Domicilio1", "381-111111"));
            ListadoCadetes.Add(new Cadete(2, "Roque", "DomicilioRoque", "381-222222"));
            ListadoCadetes.Add(new Cadete(3, "Mesias", "CasaRoque", "381-333333"));
            
            AltaPedido("Pedido de prueba", "Cliente Test", "Calle Falsa 123", "000-000", "Sin ref");
        }

    
        public int AltaPedido(string obs, string nombre, string direccion, string telefono, string referencia)
        {
            _ultimoNumeroPedido++;
            Pedido nuevoPedido = new Pedido(_ultimoNumeroPedido, obs, nombre, direccion, telefono, referencia);
            ListadoPedidos.Add(nuevoPedido);
            return _ultimoNumeroPedido;
        }

        public bool AsignarPedido(int nroPedido, int idCadete)
        {
            var pedido = ListadoPedidos.FirstOrDefault(p => p.Nro == nroPedido);
            var cadete = ListadoCadetes.FirstOrDefault(c => c.Id == idCadete);

            if (pedido != null && cadete != null)
            {
                pedido.AsignarCadete(cadete);
                return true;
            }
            return false;
        }

        public bool CambiarEstadoPedido(int nroPedido, int nuevoEstado)
        {
            var pedido = ListadoPedidos.FirstOrDefault(p => p.Nro == nroPedido);
            if (pedido != null)
            {
                pedido.CambiarEstado((EstadoPedido)nuevoEstado);
                return true;
            }
            return false;
        }

        public Cadete BuscarCadete(int id) 
        {
            return ListadoCadetes.FirstOrDefault(c => c.Id == id);
        }

        public Pedido BuscarPedido(int nro)
        {
            return ListadoPedidos.FirstOrDefault(p => p.Nro == nro);
        }

        public double JornalACobrar(int idCadete)
        {
            int envios = ListadoPedidos.Count(p => 
                p.CadeteAsignado != null && 
                p.CadeteAsignado.Id == idCadete && 
                p.Estado == EstadoPedido.Entregado);

            return envios * 500;
        }
    }
}
using System.Collections.Generic;
using System.Linq;

namespace Cadeteria.Models
{
    public class Cadeteria
    {
        public string Nombre { get; private set; }
        public string Telefono { get; private set; }
        public List<Cadete> ListadoCadetes { get; private set; }
        public List<Pedido> ListadoPedidos { get; private set; }
        
        private int _ultimoNumeroPedido;

        public Cadeteria(string nombre, string telefono)
        {
            Nombre = nombre;
            Telefono = telefono;
            ListadoCadetes = new List<Cadete>();
            ListadoPedidos = new List<Pedido>();
            _ultimoNumeroPedido = 0;
        }

        // --- METODO REFACTORIZADO SEGÚN TP3 ---
        // Ya no recibe un objeto "Pedido". Recibe datos primitivos (strings).
        // Devuelve un int (el número de pedido generado) para confirmar que se creó.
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
using System;

namespace SistemaCadeteria.Models
{
    public enum EstadoPedido
    {
        Pendiente,
        Entregado
    }

    public class Pedido
    {
        public int Nro { get; private set; }
        public string Obs { get; private set; }
        public Cliente Cliente { get; private set; }
        public EstadoPedido Estado { get; private set; }
        public Cadete? CadeteAsignado { get; private set; }

        public Pedido()
        {
            Cliente = new Cliente();
            Estado = EstadoPedido.Pendiente;
        }

        public Pedido(int nro, string obs, string nombreCliente, string dirCliente, string telCliente, string refCliente)
        {
            Nro = nro;
            Obs = obs;
            Estado = EstadoPedido.Pendiente;
            Cliente = new Cliente(nombreCliente, dirCliente, telCliente, refCliente);
            CadeteAsignado = null;
        }

        public string VerDatosCliente()
        {
            return $"{Cliente.Nombre} ({Cliente.Telefono})";
        }

        public string VerDireccionCliente()
        {
            return $"{Cliente.Direccion} ({Cliente.DatosReferenciaDireccion})";
        }

        public void AsignarCadete(Cadete cadete)
        {
            CadeteAsignado = cadete;
        }

        public void CambiarEstado(EstadoPedido estado)
        {
            Estado = estado;
        }
    }
}
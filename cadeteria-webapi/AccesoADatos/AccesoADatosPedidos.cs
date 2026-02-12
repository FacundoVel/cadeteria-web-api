using System.Text.Json;
using System.IO;
using SistemaCadeteria.Models;

public class AccesoADatosPedidos
{
    private string rutaArchivo = "pedidos.json";

    public List<Pedido> Obtener()
    {
        if(!File.Exists(rutaArchivo)) return new List<Pedido>();

        string jsonString = File.ReadAllText(rutaArchivo);
        return JsonSerializer.Deserialize<List<Pedido>>(jsonString);
    }

    public void Guardar(List<Pedido> pedidos)
    {
        //indented es para que json se guarde legible
        var opciones = new JsonSerializerOptions { WriteIndented = true};
        string jsonString = JsonSerializer.Serialize(pedidos, opciones);
        File.WriteAllText(rutaArchivo, jsonString);
    }
}
using System.Text.Json;
using System.IO;
using SistemaCadeteria.Models;

public class AccesoADatosCadetes
{
    private string rutaArchivo = "cadetes.json";

    public List<Cadete> Obtener()
    {
        if(!File.Exists(rutaArchivo)) return new List<Cadete>();

        string jsonString = File.ReadAllText(rutaArchivo);
        return JsonSerializer.Deserialize<List<Cadete>>(jsonString);
    }
}
using System.Text.Json;
using System.IO;
using SistemaCadeteria.Models;

public class AccesoADatosCadeteria
{
    private string rutaArchivo = "cadeteria.json";

    public Cadeteria Obtener()
    {
        if(!File.Exists(rutaArchivo))
        {
        return new Cadeteria();
        } 
            
        
        string jsonString = File.ReadAllText(rutaArchivo);
        return JsonSerializer.Deserialize<Cadeteria>(jsonString);
    }
}
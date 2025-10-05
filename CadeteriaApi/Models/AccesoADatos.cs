using System.Text.Json;

namespace EspacioClases
{
    public class AccesoADatosCadeteria
    {
        private string archivo = "Cadeteria.json";

        public Cadeteria Obtener()
        {
            if (!File.Exists(archivo))
            {
                // Si no existe, creo una cadetería vacía
                var cadeteria = new Cadeteria("Mi Cadetería", "381-1234567", new List<Cadete>());
                Guardar(cadeteria);
                return cadeteria;
            }

            string json = File.ReadAllText(archivo);
            return JsonSerializer.Deserialize<Cadeteria>(json) ?? new Cadeteria("Mi Cadetería", "381-1234567", new List<Cadete>());
        }

        public void Guardar(Cadeteria cadeteria)
        {
            string json = JsonSerializer.Serialize(cadeteria, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(archivo, json);
        }
    }

    public class AccesoADatosCadetes
    {
        private string archivo = "Cadetes.json";

        public List<Cadete> Obtener()
        {
            if (!File.Exists(archivo))
            {
                var cadetes = new List<Cadete>();
                Guardar(cadetes);
                return cadetes;
            }

            string json = File.ReadAllText(archivo);
            return JsonSerializer.Deserialize<List<Cadete>>(json) ?? new List<Cadete>();
        }

        public void Guardar(List<Cadete> cadetes)
        {
            string json = JsonSerializer.Serialize(cadetes, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(archivo, json);
        }
    }

    public class AccesoADatosPedidos
    {
        private string archivo = "Pedidos.json";

        public List<Pedido> Obtener()
        {
            if (!File.Exists(archivo))
            {
                var pedidos = new List<Pedido>();
                Guardar(pedidos);
                return pedidos;
            }

            string json = File.ReadAllText(archivo);
            return JsonSerializer.Deserialize<List<Pedido>>(json) ?? new List<Pedido>();
        }

        public void Guardar(List<Pedido> pedidos)
        {
            string json = JsonSerializer.Serialize(pedidos, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(archivo, json);
        }
    }
}
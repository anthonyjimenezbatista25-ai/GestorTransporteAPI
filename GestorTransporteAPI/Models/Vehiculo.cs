namespace GestorTransporteAPI.Models
{
    public class Vehiculo
    {
        public int Id { get; set; }
        public string Marca { get; set; } = string.Empty;
        public string Placa { get; set; } = string.Empty;

        public int ChoferId { get; set; }
        public Chofer? Chofer { get; set; }
    }
}
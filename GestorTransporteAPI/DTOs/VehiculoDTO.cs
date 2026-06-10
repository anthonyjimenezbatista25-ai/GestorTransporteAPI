namespace GestorTransporteAPI.DTOs
{
    public class VehiculoDTO
    {
        public string Marca { get; set; } = string.Empty;
        public string Placa { get; set; } = string.Empty;
        public int ChoferId { get; set; }
    }
}
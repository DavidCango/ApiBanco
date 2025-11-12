namespace ApiBanco.DTOs
{
    public class MovimientoDto
    {
        public DateTime Fecha { get; set; }
        public string Tipo_Movimiento { get; set; }
        public decimal Valor { get; set; }
        public decimal Saldo { get; set; }
        public int Id_Cuenta { get; set; }
    }
}
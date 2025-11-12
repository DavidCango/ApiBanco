namespace ApiBanco.DTOs
{
    public class CuentaDto
    {
        public string Numero_Cuenta { get; set; }
        public string Tipo_Cuenta { get; set; }
        public string Estado { get; set; }
        public decimal Saldo_Inicial { get; set; }
        public int Id_Cliente { get; set; }
    }
}
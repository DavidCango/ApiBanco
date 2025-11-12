using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApiBanco.Dominio.Entities
{
    public class Movimiento
    {
        [Key]
        public int Id_Movimiento { get; set; }
        public DateTime Fecha { get; set; }
        public string Tipo_Movimiento { get; set; }
        public decimal Valor { get; set; }
        public decimal Saldo { get; set; }

        public int Id_Cuenta { get; set; }
        [ForeignKey(nameof(Id_Cuenta))]
        public Cuenta Cuenta { get; set; }
    }
}


using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace ApiBanco.Dominio.Entities
{
    public class Cuenta
    {
        [Key]
        public int Id_Cuenta { get; set; }
        public string Numero_Cuenta { get; set; }
        public string Tipo_Cuenta { get; set; }
        public string Estado { get; set; }
        public decimal Saldo_Inicial { get; set; }

        public int Id_Cliente { get; set; }
        [ForeignKey(nameof(Id_Cliente))]
        public Cliente Cliente { get; set; }

        // Relación 1 a muchos con Movimientos
        public ICollection<Movimiento> Movimientos { get; set; }
    }
}


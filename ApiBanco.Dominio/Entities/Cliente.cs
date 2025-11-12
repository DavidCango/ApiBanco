using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApiBanco.Dominio.Entities
{
    public class Cliente
    {
        [Key]
        public int Id_Cliente { get; set; }
        public string Contrasena { get; set; }
        public string Estado { get; set; }

        public int Id_Persona { get; set; }
        [ForeignKey(nameof(Id_Persona))]
        public Persona Persona { get; set; }

        // Relación 1 a muchos con Cuenta
        public ICollection<Cuenta> Cuentas { get; set; }
    }
}


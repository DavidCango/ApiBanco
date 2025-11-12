using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ApiBanco.Dominio.Entities
{
    public class Persona
    {
        [Key]
        public int Id_Persona { get; set; }
        public string Nombre { get; set; }
        public string Genero { get; set; }
        public int Edad { get; set; }
        public string Identificacion { get; set; }
        public string Direccion { get; set; }
        public string Telefono { get; set; }

        // Relación 1 a 1
        public Cliente Cliente { get; set; }
    }
}


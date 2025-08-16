using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PlantasPeru.Models
{
    [Table("Plantas")] 
    public class Planta
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [Column("planta")] // nombre común
        public string NombreComun { get; set; } = null!;

        [Required]
        [Column("nombre")] // nombre científico
        public string NombreCientifico { get; set; } = null!;

        [Required]
        [Column("origen")]
        public string Origen { get; set; } = null!;

        [Column("especie")]
        public string? Especie { get; set; }

        [Column("altura_maxima_cm")]
        public int? AlturaMaximaCm { get; set; }

        [Column("notas")]
        public string? Notas { get; set; }

        [Column("imagen")]
        public string? Imagen { get; set; }
    }
}

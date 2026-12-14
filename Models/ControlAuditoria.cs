
using System.ComponentModel.DataAnnotations;

namespace BibliaAuditoria.Models
{
    public class ControlAuditoria
    {
        [Key]
        public int IdControl { get; set; }

        [Required]
        [StringLength(20)]
        public string Codigo { get; set; } = string.Empty;

        [Required]
        [StringLength(180)]
        public string Titulo { get; set; } = string.Empty;

        [Required]
        [StringLength(500)]
        public string Objetivo { get; set; } = string.Empty;

        [Required]
        [StringLength(1500)]
        public string Evidencia { get; set; } = string.Empty;

        [Required]
        [StringLength(1000)]
        public string Prueba { get; set; } = string.Empty;

        [Required]
        [StringLength(500)]
        public string Riesgo { get; set; } = string.Empty;

        public int NormaId { get; set; }
        public Norma? Norma { get; set; }

        public int CategoriaControlId { get; set; }
        public CategoriaControl? CategoriaControl { get; set; }

        public ICollection<PalabraClave> PalabrasClave { get; set; }
            = new List<PalabraClave>();
    }
}

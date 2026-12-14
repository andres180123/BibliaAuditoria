
using System.ComponentModel.DataAnnotations;

namespace BibliaAuditoria.Models
{
    public class Norma
    {
        [Key]
        public int IdNorma { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string Edicion { get; set; } = string.Empty;

        [StringLength(500)]
        public string Descripcion { get; set; } = string.Empty;

        public ICollection<ControlAuditoria> Controles { get; set; }
            = new List<ControlAuditoria>();
    }
}

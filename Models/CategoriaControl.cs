
using System.ComponentModel.DataAnnotations;

namespace BibliaAuditoria.Models
{
    public class CategoriaControl
    {
        [Key]
        public int IdCategoria { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(300)]
        public string Descripcion { get; set; } = string.Empty;

        public ICollection<ControlAuditoria> Controles { get; set; }
            = new List<ControlAuditoria>();
    }
}

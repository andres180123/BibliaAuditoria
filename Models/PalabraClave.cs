
using System.ComponentModel.DataAnnotations;

namespace BibliaAuditoria.Models
{
    public class PalabraClave
    {
        public int IdPalabraClave { get; set; }

        [Required]
        [StringLength(80)]
        public string Termino { get; set; } = string.Empty;

        public ICollection<ControlAuditoria> Controles { get; set; }
            = new List<ControlAuditoria>();
    }
}


using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BibliaAuditoria.Data;

namespace BibliaAuditoria.Controllers
{
    public class AuditoriaController : Controller
    {
        private readonly AppDbContext _context;

        public AuditoriaController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(
            string? buscar,
            int? normaId,
            int? categoriaId)
        {
            var consulta = _context.ControlesAuditoria
                .AsNoTracking()
                .Include(c => c.Norma)
                .Include(c => c.CategoriaControl)
                .Include(c => c.PalabrasClave)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(buscar))
            {
                string termino = buscar.Trim();

                consulta = consulta.Where(c =>
                    c.Codigo.Contains(termino) ||
                    c.Titulo.Contains(termino) ||
                    c.Objetivo.Contains(termino) ||
                    c.Evidencia.Contains(termino) ||
                    c.Prueba.Contains(termino) ||
                    c.Riesgo.Contains(termino) ||
                    (c.Norma != null && c.Norma.Nombre.Contains(termino)) ||
                    (c.CategoriaControl != null &&
                     c.CategoriaControl.Nombre.Contains(termino)) ||
                    c.PalabrasClave.Any(p =>
                        p.Termino.Contains(termino))
                );
            }

            if (normaId.HasValue)
                consulta = consulta.Where(c => c.NormaId == normaId.Value);

            if (categoriaId.HasValue)
                consulta = consulta.Where(c =>
                    c.CategoriaControlId == categoriaId.Value);

            ViewBag.Buscar = buscar;
            ViewBag.NormaId = normaId;
            ViewBag.CategoriaId = categoriaId;

            ViewBag.Normas = await _context.Normas
                .AsNoTracking()
                .OrderBy(n => n.Nombre)
                .ToListAsync();

            ViewBag.Categorias = await _context.CategoriasControl
                .AsNoTracking()
                .OrderBy(c => c.Nombre)
                .ToListAsync();

            ViewBag.PalabrasClave = await _context.PalabrasClave
                .AsNoTracking()
                .OrderBy(p => p.Termino)
                .ToListAsync();

            var controles = await consulta
                .OrderBy(c => c.NormaId)
                .ThenBy(c => c.Codigo.Length)
                .ThenBy(c => c.Codigo)
                .ToListAsync();

            return View(controles);
        }
    }
}

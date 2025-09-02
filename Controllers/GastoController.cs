using Microsoft.AspNetCore.Mvc;
using GestaoGastos.Models;
using System.Linq;
using GestaoGastos.Data;

namespace GestaoGastos.Controllers
{
    public class GastoController : Controller
    {
        private readonly AppDbContext _context;

        public GastoController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var gastos = _context.Gastos.ToList();
            return View(gastos);
        }

        [HttpPost]
        public IActionResult Adicionar(Gasto gasto) // Corrigido para singular
        {
            if (ModelState.IsValid)
            {
                _context.Gastos.Add(gasto);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Remover(int id)
        {
            var gasto = _context.Gastos.Find(id);
            if (gasto != null)
            {
                _context.Gastos.Remove(gasto);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}
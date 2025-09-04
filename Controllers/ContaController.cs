using GestaoGastos.Data;
using GestaoGastos.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore; // precisa para usar AnyAsync
using System.Threading.Tasks;
using System.Linq;

namespace GestaoGastos.Controllers
{
    public class ContaController : Controller
    {
        private readonly AppDbContext _context;

        public ContaController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Cadastro
        public IActionResult Cadastro()
        {
            return View();
        }

        // POST: Cadastro
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cadastro(Usuario usuario)
        {
            if (ModelState.IsValid)
            {
                // Verifica se já existe um usuário com o mesmo CPF
                bool cpfExiste = await _context.Usuarios.AnyAsync(u => u.CPF == usuario.CPF);

                if (cpfExiste)
                {
                    ModelState.AddModelError("CPF", "Já existe um usuário com este CPF.");
                    return View(usuario);
                }

                _context.Add(usuario);
                await _context.SaveChangesAsync();
                return RedirectToAction("Login"); // redireciona pro login
            }
            return View(usuario);
        }

        // GET: Login
        public IActionResult Login()
        {
            return View();
        }

        // POST: Login
        [HttpPost]
        public IActionResult Login(string email, string senha)
        {
            var usuario = _context.Usuarios
                .FirstOrDefault(u => u.Email == email && u.Senha == senha);

            if (usuario != null)
            {
                TempData["Mensagem"] = $"Bem-vindo, {usuario.Nome}!";
                return RedirectToAction("Index", "Home");
            }

            ViewBag.Erro = "E-mail ou senha inválidos!";
            return View();
        }
    }
}

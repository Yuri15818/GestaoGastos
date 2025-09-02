using GestaoGastos.Data;
using GestaoGastos.Models;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace GestaoGastos.Controllers
{
    public class ContaController : Controller   // 1 - herda Controller (helpers de MVC)
    {
        private readonly AppDbContext _context;  // 2 - campo para acessar o banco

        public ContaController(AppDbContext context) // 3 - DI: o contexto é injetado pelo framework
        {
            _context = context;
        }

        // GET: Cadastro
        public IActionResult Cadastro()          // 4 - ação GET que mostra a view de cadastro
        {
            return View();                       // retorna a view Views/Conta/Cadastro.cshtml
        }

        [HttpPost]                              // 5 - ação POST para receber o formulário de cadastro
        public IActionResult Cadastro(Usuario usuario) // model binding: o formulário preenche Usuario
        {
            if (ModelState.IsValid)             // 6 - validações dos DataAnnotations do model
            {
                _context.Usuarios.Add(usuario); // 7 - adiciona a entidade no contexto
                _context.SaveChanges();         // 8 - persiste no banco (sincrono aqui)
                return RedirectToAction("Login"); // 9 - redireciona para o login após cadastro
            }
            return View(usuario);               // 10 - se inválido, retorna a view com o model para mostrar erros
        }

        // GET: Login
        public IActionResult Login()            // 11 - mostra a view de login
        {
            return View();
        }

        [HttpPost]                              // 12 - recebe o post de login
        public IActionResult Login(string email, string senha)
        {
            var usuario = _context.Usuarios.FirstOrDefault(u => u.Email == email && u.Senha == senha); // 13 - busca usuário (INSEGURO: compara senha em texto)
            if (usuario != null)
            {
                TempData["Mensagem"] = $"Bem-vindo, {usuario.Nome}!"; // 14 - mensagem temporária
                return RedirectToAction("Index", "Home");            // 15 - sucesso -> Home
            }
            ViewBag.Erro = "E-mail ou senha inválidos!";             // 16 - mensagem de erro
            return View();
        }
    }
}

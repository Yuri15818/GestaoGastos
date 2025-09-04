using GestaoGastos.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic; // Para usar List
using System.Linq; // Para usar Sum
using System.Security.Claims; // Para identificar o usuário

public class DashboardController : Controller
{
    // Ação para exibir o formulário na página principal
    public IActionResult Index()
    {
        return View();
    }

    [HttpPost]
    public IActionResult SalvarDados(DadosFinanceirosViewModel model)
    {
        if (ModelState.IsValid)
        {
            // Lógica para salvar no banco de dados
            // ... (substitua esta linha pela sua implementação)

            return RedirectToAction("Resultados");
        }
        
        return View("Resultados", model);
    }

    public IActionResult Resultados()
    {
        // Agora, a função ObterDadosFinanceirosDoUsuarioLogado() existe!
        var dadosDoUsuario = ObterDadosFinanceirosDoUsuarioLogado();

        decimal totalDespesas = dadosDoUsuario.AluguelOuPrestacao + 
                                dadosDoUsuario.ContasEssenciais + 
                                dadosDoUsuario.Alimentacao + 
                                dadosDoUsuario.Transporte + 
                                dadosDoUsuario.Saude + 
                                dadosDoUsuario.Lazer + 
                                dadosDoUsuario.OutrasDespesas +
                                dadosDoUsuario.ParcelasDividas;

        decimal quantoSobra = dadosDoUsuario.RendaMensal - totalDespesas;

        var despesasParaGrafico = new List<dynamic>
        {
            new { Categoria = "Moradia", Valor = dadosDoUsuario.AluguelOuPrestacao + dadosDoUsuario.ContasEssenciais },
            new { Categoria = "Alimentação", Valor = dadosDoUsuario.Alimentacao },
            new { Categoria = "Transporte", Valor = dadosDoUsuario.Transporte },
            new { Categoria = "Saúde", Valor = dadosDoUsuario.Saude },
            new { Categoria = "Lazer", Valor = dadosDoUsuario.Lazer },
            new { Categoria = "Outras", Valor = dadosDoUsuario.OutrasDespesas + dadosDoUsuario.ParcelasDividas }
        };

        ViewBag.QuantoSobra = quantoSobra;
        ViewBag.DespesasParaGrafico = despesasParaGrafico;
        
        return View();
    }

    // Método para simular a obtenção de dados do usuário
    // IMPORTANTE: Esta é uma versão de teste. Você substituirá essa lógica
    // por uma consulta real ao seu banco de dados.
    private DadosFinanceirosViewModel ObterDadosFinanceirosDoUsuarioLogado()
    {
        // Aqui, você usaria o ID do usuário logado para buscar no banco.
        // string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        // Versão de teste, retornando dados fixos para que você possa ver os gráficos.
        return new DadosFinanceirosViewModel
        {
            RendaMensal = 5000,
            AluguelOuPrestacao = 1500,
            ContasEssenciais = 350,
            Alimentacao = 800,
            Transporte = 400,
            Saude = 250,
            Lazer = 300,
            OutrasDespesas = 100,
            ParcelasDividas = 0
        };
        
    }
}
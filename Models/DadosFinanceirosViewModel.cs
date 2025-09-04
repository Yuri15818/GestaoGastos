namespace GestaoGastos.Models
{
    public class DadosFinanceirosViewModel
    {
        public decimal RendaMensal { get; set; }

        // Despesas de moradia
        public decimal AluguelOuPrestacao { get; set; }
        public decimal ContasEssenciais { get; set; } // Água, luz, gás, etc.

        // Despesas variáveis
        public decimal Alimentacao { get; set; }
        public decimal Transporte { get; set; }
        public decimal Saude { get; set; }
        public decimal Lazer { get; set; }
        public decimal OutrasDespesas { get; set; }

        // Dívidas
        public decimal ParcelasDividas { get; set; }
    
    }
}
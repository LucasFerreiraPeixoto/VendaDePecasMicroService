using System;
using System.Data;

namespace ServicoVendas
{
    public class Venda
    {
        public int Id { get; set; }              //id da venda
        public string Nome { get; set; } = "";   //nome do cliente
        public string Tipo { get; set; } = "";   //tipo da peça vendida
        public int Quantidade { get; set; }      //quantidade vendida
        public decimal Preco { get; set; }  //preço total da venda
        public DateTime Data { get; set; }      //data da venda
    }
}

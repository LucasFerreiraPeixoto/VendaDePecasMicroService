using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace ServicoVendas
{
    //Essa classe faz o registro e a listagem das vendas
    public class VendaService
    {
        //Caminho do arquivo de registroVendas o mesmo usado no programa monolítico
        private readonly string arquivo = @"C:\Users\USER\OneDrive\Desktop\faculdade C#\Projeto Venda de Peças\CodigoProgramaDeVendas\registroVendas.txt";
        //Private porque ela só pode ser usada dentro da classe de venda e readonly porque o caminho do arquivo não vai mudar

        //Lê as infrmações da lista de vendas e retorna elas como um objeto
        public List<Venda> Listar()
        {
            if (!File.Exists(arquivo))
                return new List<Venda>();

            var linhas = File.ReadAllLines(arquivo);
            var lista = new List<Venda>();

            foreach (var linha in linhas)
            {
                var dados = linha.Split(';');
                if (dados.Length == 6)
                {
                    lista.Add(new Venda
                    {
                        Nome = dados[0],
                        Quantidade = int.Parse(dados[1]),
                        Tipo = dados[2],
                        Preco = decimal.Parse(dados[3]),
                        Id = int.Parse(dados[4]),
                        Data = DateTime.Parse(dados[5])
                    });
                }
            }
            return lista;
        }

        //Faz o registro de uma nova venda dentro do arquivo
        public void RegistrarVenda(Venda novaVenda)
        {
            var lista = Listar(); //le todas as vendas já registradas
            lista.Add(novaVenda); //ADiciona uma nova venda a lista

            //Faz a conversão para texto para salvar no arquivo
            var linhas = lista.Select(venda =>
                $"{venda.Nome};{venda.Quantidade};{venda.Tipo};{venda.Preco};{venda.Id};{venda.Data:yyyy-MM-dd HH:mm:ss}");

            File.WriteAllLines(arquivo, linhas);
        }
    }
}

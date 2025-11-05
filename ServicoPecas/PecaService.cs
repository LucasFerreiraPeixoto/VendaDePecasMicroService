using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace ServicoPecas
{
    //Essa aba é responsável por manipulas as peças dentro do sistema sendo elas cadastrar, listar, buscar e atualizar.
    public class PecaService
    {
        // este é o mesmo arquivo usado no programa de estrutura monolítica
        private readonly string arquivo = @"C:\Users\USER\OneDrive\Desktop\faculdade C#\Projeto Venda de Peças\CodigoProgramaDeVendas\registroPecas.txt";
        //Private porque ela só pode ser usada dentro da classe de peça e readonly porque o caminho do arquivo não vai mudar

        public List<Peca> Listar() //Lê o arquivo registroPecas e cria uma lista de peças como objetos
        {
            if (!File.Exists(arquivo)) //caso o arquivo não exista, retorna uma lista sem peças
                return new List<Peca>();

            return File.ReadAllLines(arquivo) //Lê aslinhas do arquivo e converte para os objetos
                .Select(linha => linha.Split(';')) //faz a separação em linhas e colunas
                .Where(d => d.Length == 5) //garante que ele temha todos os dadose/campos esperados
                .Select(d => new Peca
                {
                    //Todas as informações que serão inseridas ma lista
                    Nome = d[0],
                    Quantidade = int.Parse(d[1]),
                    Tipo = d[2],
                    Preco = decimal.Parse(d[3]),
                    Id = int.Parse(d[4])
                })
                .ToList();
        }

        // Salva todas as peças dentri do arquivo
        private void Salvar(List<Peca> pecas)
        {
            //Converte os objetos que foram criados em texto para salvar dentro do arquivo
            File.WriteAllLines(arquivo, pecas.Select(p => $"{p.Nome};{p.Quantidade};{p.Tipo};{p.Preco};{p.Id}"));
        }

        // Cadastra uma nova peça para a lista
        public void Cadastrar(Peca nova)
        {
            var lista = Listar(); //ela carrega a lista atual
            lista.Add(nova); //add = adiciona ou seja adiciona uma nova peça a lista
            Salvar(lista); //salva a lista atualizada no arquivo
        }

        // Busca peça pelo nome ()ignorando maiúsculas e minúsculas exatamente como no monolítico) 
        public Peca BuscarPorNome(string nome)
        {
            return Listar().FirstOrDefault(p => p.Nome.Equals(nome, StringComparison.OrdinalIgnoreCase));
        }

        // Atualiza quantidade em estoque de uma peça já exitente 
        public void AtualizarEstoque(int id, int novaQtd)
        {
            var lista = Listar();
            var peca = lista.FirstOrDefault(p => p.Id == id);
            if (peca != null)
            {
                peca.Quantidade = novaQtd;
                Salvar(lista); //salva a lista atualizada no arquivo
            }
        }
    }
}

namespace ServicoPecas
{
    public class Peca //essa cçlasse representa uma peça dentro do sistema
    {
        public int Id { get; set; }               //id de cada peça
        public string Nome { get; set; } = "";    //nome da peça
        public string Tipo { get; set; } = "";    //tipo da peça
        public int Quantidade { get; set; }       //quantidade em estoque
        public decimal Preco { get; set; }        //preço unitário da peça

    }
}
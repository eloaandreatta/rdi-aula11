using System.Collections.Generic;

public class Pessoa
{
    public int ID { get; set; }
    public string Nome { get; set; }
    public List<Livro> LivrosEmprestados { get; set; }

    public Pessoa(int id, string nome)
    {
        ID = id;
        Nome = nome;
        LivrosEmprestados = new List<Livro>();
    }

    public void PegarLivro(Livro livro)
    {
        LivrosEmprestados.Add(livro);
    }
}

using System.Collections.Generic;

public class Biblioteca
{
    public List<Livro> Livros { get; set; }
    public List<Pessoa> Pessoas { get; set; }

    public Biblioteca()
    {
        Livros = new List<Livro>();
        Pessoas = new List<Pessoa>();
    }

    public void CadastrarLivro(Livro livro)
    {
        Livros.Add(livro);
    }

    public void CadastrarUsuario(Pessoa pessoa)
    {
        Pessoas.Add(pessoa);
    }

    public void ListarLivros()
    {
        foreach (Livro livro in Livros)
        {
            Console.WriteLine(
                $"ID: {livro.ID} | Nome: {livro.Titulo} | Status: {livro.Status}"
            );
        }
    }

    public void EmprestarLivro(Livro livro, Pessoa pessoa)
    {
        if (livro.Status == "Disponível")
        {
            livro.Emprestar(pessoa.Nome);
            pessoa.PegarLivro(livro);
        }
    }
}

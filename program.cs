using System;

class Program
{
    static void Main(string[] args)
    {
        Biblioteca biblioteca = new Biblioteca();

        // 5º Passo – Cadastrar livros
        biblioteca.CadastrarLivro(new Livro(1, "A hora Da Estrela"));
        biblioteca.CadastrarLivro(new Livro(2, "Noites Brancas"));
        biblioteca.CadastrarLivro(new Livro(3, "A Metamorfose"));

        int opcao;

        do
        {
            Console.WriteLine("\n===== MENU =====");
            Console.WriteLine("1 - Listar todos os livros");
            Console.WriteLine("2 - Emprestar livro");
            Console.WriteLine("3 - Sair");
            Console.Write("Escolha uma opção: ");
            opcao = int.Parse(Console.ReadLine());

            switch (opcao)
            {
                // 6º Passo – Listar livros
                case 1:
                    biblioteca.ListarLivros();
                    break;

                // 7º Passo – Emprestar livro
                case 2:
                    Console.Write("Digite o nome do locatário: ");
                    string nome = Console.ReadLine();

                    Pessoa pessoa = new Pessoa(
                        biblioteca.Pessoas.Count + 1,
                        nome
                    );

                    biblioteca.CadastrarUsuario(pessoa);

                    // Listar TODOS os livros
                    Console.WriteLine("\nLivros disponíveis:");
                    biblioteca.ListarLivros();

                    // Escolher pelo ID
                    Console.Write("Digite o ID do livro desejado: ");
                    int idLivro = int.Parse(Console.ReadLine());

                    // Pegar livro pelo ID
                    Livro livroEscolhido = null;

                    foreach (Livro livro in biblioteca.Livros)
                    {
                        if (livro.ID == idLivro)
                        {
                            livroEscolhido = livro;
                            break;
                        }
                    }

                    if (livroEscolhido != null)
                    {
                        biblioteca.EmprestarLivro(livroEscolhido, pessoa);
                    }
                    else
                    {
                        Console.WriteLine("Livro não encontrado.");
                    }
                    break;

                // 8º Passo – Sair
                case 3:
                    Console.WriteLine("Saindo do sistema...");
                    break;

                default:
                    Console.WriteLine("Opção inválida!");
                    break;
            }

        } while (opcao != 3);
    }
}

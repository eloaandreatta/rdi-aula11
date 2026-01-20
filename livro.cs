public class Livro
{
    public int ID { get; set; }
    public string Titulo { get; set; }
    public string Status { get; set; }
    public string Locatario { get; set; }

    public Livro(int id, string titulo)
    {
        ID = id;
        Titulo = titulo;
        Status = "Disponível";
        Locatario = "";
    }

    public void Emprestar(string nomeLocatario)
    {
        if (Status == "Disponível")
        {
            Status = "Emprestado";
            Locatario = nomeLocatario;
            Console.WriteLine("Livro emprestado com sucesso!");
        }
    }

    public void Devolver()
    {
        Status = "Disponível";
        Locatario = "";
    }
}

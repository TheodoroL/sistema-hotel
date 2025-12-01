namespace SistemaHotel.Models;

public class Pessoa
{
    public string Nome { get; set; } = string.Empty;
    public string SobreNome { get; set; } = string.Empty;
    public Pessoa(string nome)
    {
        Nome = nome;
    }

    public Pessoa(string nome, string sobrenome)
    {
        Nome = nome;
        SobreNome = sobrenome;
    }
}
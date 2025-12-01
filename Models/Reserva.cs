namespace SistemaHotel.Models;

public class Reserva
{
    public List<Pessoa> Hospedes { get; set; }
    public Suite? Suite { get; set; }
    public int DiasReservados { get; set; }

    public Reserva(int diasReservados)
    {
        DiasReservados = diasReservados;
        Hospedes = [];
    }

    public void CadastrarHospedes(List<Pessoa> hospedes)
    {

        if (Suite == null)
        {
            throw new Exception("Suíte não cadastrada.");
        }

        if (Suite.Capacidade >= hospedes.Count)
        {
            Hospedes = hospedes;
        }
        else
        {
            throw new Exception("A capacidade da suíte é menor que o número de hóspedes.");
        }
    }

    public void CadastrarSuite(Suite suite)
    {
        Suite = suite;
    }

    public int ObterQuantidadeHospedes()
    {

        return Hospedes.Count;
    }

    public decimal CalcularValorDiaria()
    {

        decimal valor = 0;

        if (Suite == null)
        {
            throw new Exception("Suíte não cadastrada.");
        }

        if (DiasReservados >= 10)
        {
            valor = (DiasReservados * Suite.ValorDiaria) * 0.9M;
        }
        else
        {
            valor = DiasReservados * Suite.ValorDiaria;
        }

        return valor;
    }
}
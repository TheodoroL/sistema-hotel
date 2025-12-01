using SistemaHotel.Models;

var hospedes = new List<Pessoa>();

var p1 = new Pessoa(nome: "Hóspede 1");
var p2 = new Pessoa(nome: "Hóspede 2");

hospedes.Add(p1);
hospedes.Add(p2);

var suite = new Suite(tipoSuite: "Premium", capacidade: 2, valorDiaria: 30);

var reserva = new Reserva(diasReservados: 10);

reserva.CadastrarSuite(suite);
reserva.CadastrarHospedes(hospedes);

Console.WriteLine($"Hóspedes: {reserva.ObterQuantidadeHospedes()}");
Console.WriteLine($"Valor diária: {reserva.CalcularValorDiaria()}");
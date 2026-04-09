using System;
using VendaIngressosCinema.Models;



public class HelloWorld
{

    public static void Main(string[] args)
    {
        People pessoa = new People("Carlinhos", "carlinhocavalo@teste.com", "012345678901-12", "1234", "12/03/1977");
        Console.WriteLine(pessoa.getId());
        Console.WriteLine(pessoa.getName());
        Console.WriteLine(pessoa.getEmail());
        Console.WriteLine(pessoa.getDocument());
        Console.WriteLine(pessoa.getPassword());
        Console.WriteLine(pessoa.getBirthday());

        Console.WriteLine();

        Ticket ticket = new Ticket("Ingresso Foda", "R$999,99", "Ingresso normal", "12:00", "Xique-Xique Bahia", "+18");
        Console.WriteLine(ticket.getId());
        Console.WriteLine(ticket.getName());
        Console.WriteLine(ticket.getPrice());
        Console.WriteLine(ticket.getDescription());
        Console.WriteLine(ticket.getDatetime());
        Console.WriteLine(ticket.getLocation());
        Console.WriteLine(ticket.getIndication());
    }
}
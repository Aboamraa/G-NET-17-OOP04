using Movie_Ticket_Booking_System.Classes.ChildClasses;
using Movie_Ticket_Booking_System.Classes.ParentClasses;

namespace Movie_Ticket_Booking_System
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Cinema cinema = new Cinema() { CinemaName = "Cineplex" };

            cinema.AddTicket(new StandardTicket("A1", "Inception", 150));
            cinema.AddTicket(new VIPTicket("Avengers", 200, true));
            cinema.AddTicket(new IMAXTicket("Dune", 180, false));

            cinema.OpenCinema();

            Console.WriteLine("========== SetPrice Test ==========");
            cinema[0].SetPrice(160);
            Console.Write($"Setting price directly: {cinema[0].Price}");

            decimal basePrice = 100;
            decimal multiplier = 1.5m;
            cinema[0].SetPrice(basePrice, multiplier);
            Console.Write($"Setting price with multiplier: {basePrice} X {multiplier} = {cinema[0].Price}");


            Console.WriteLine("All Tickets:");
            cinema.PrintAllTickets();


            Cinema.ProcessTicket(cinema[1]);

            cinema.CloseCinema();
        }
    }
}

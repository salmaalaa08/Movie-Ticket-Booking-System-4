namespace MovieTicketBookingSystem4
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine();
            Cinema cinema = new Cinema("Galaxy Cinema");
            Console.WriteLine("========== Cinema Opened ==========");
            cinema.OpenCinema();
            Console.WriteLine();
            Ticket t1 = new StandardTicket("Inception", 120, "A-5");
            Ticket t2 = new VIPTicket("Avengers", 200, true);
            Ticket t3 = new IMAXTicket("Dune", 180, false);
            Console.WriteLine("========== SetPrice Test ==========");
            t1.SetPrice(150);
            Console.WriteLine($"Setting price directly: {t1.Price}");
            t1.SetPrice(100, 1.5m);
            Console.WriteLine($"Setting price with multiplier: 100 x 1.5 = {t1.Price:F0}");
            Console.WriteLine();
            cinema.AddTicket(t1);
            cinema.AddTicket(t2);
            cinema.AddTicket(t3);
            Console.WriteLine("========== All Tickets ==========");
            cinema.PrintAllTickets();
            Console.WriteLine();
            Console.WriteLine("========== Process Single Ticket ==========");
            Cinema.ProcessTicket(t2);
            Console.WriteLine();
            Console.WriteLine("========== Cinema Closed ==========");
            cinema.CloseCinema();
            Console.WriteLine();
        }
    }
}
namespace MovieTicketBookingSystem4
{
    internal class Cinema
    {
        public string CinemaName { get; set; }

        private Projector projector = new Projector();

        private Ticket[] tickets = new Ticket[20];

        public Cinema(string cinemaName)
        {
            CinemaName = cinemaName;
        }

        public void AddTicket(Ticket t)
        {
            for (int i = 0; i < tickets.Length; i++)
            {
                if(tickets[i] == null)
                {
                    tickets[i] = t;
                    return;
                }
            }
        }

        public void PrintAllTickets()
        {
            foreach (var item in tickets)
            {
                if(item != null)
                {
                    item .PrintTicket();
                }
            }
        }

        public void OpenCinema() => projector.Start();

        public void CloseCinema() => projector.Stop();

        public static void ProcessTicket(Ticket t)
        {
            t.PrintTicket();
        }
    }
}
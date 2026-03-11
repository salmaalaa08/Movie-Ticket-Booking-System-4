namespace MovieTicketBookingSystem4
{
    internal class Ticket
    {
        public string MovieName { get; set; }

        private decimal price;
        public decimal Price
        {
            get { return price; }
            set 
            {
                if(value > 0)
                    price = value;
            }
        }

        public int TicketId { get; }

        private static int ticketCounter = 0;

        public Ticket(string movieName, decimal price)
        {
            MovieName = movieName;
            Price = price;
            ticketCounter++;
            TicketId = ticketCounter;
        }
        
        public decimal PriceAfterTax
        {
            get {return Price * 1.14m;}
        }

        public virtual void PrintTicket()
        {
            Console.WriteLine($"Ticket #{TicketId} | {MovieName} | Price: {Price:F0} EGP | After Tax: {PriceAfterTax:F2} EGP");
        }

        public static int GetTotalTickets()
        {
            return ticketCounter;
        }

        public void SetPrice(decimal price)
        {
            Price = price;
        }

        public void SetPrice(decimal price, decimal multiplier)
        {
            Price = price * multiplier;
        }
    }
}
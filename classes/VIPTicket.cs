namespace MovieTicketBookingSystem4
{
    internal class VIPTicket : Ticket 
    {
        public bool LoungeAccess { get; set; }
        public decimal ServiceFee { get; } = 50;

        public VIPTicket(string movieName, decimal price, bool loungeAccess): base(movieName, price)
        {
            LoungeAccess = loungeAccess;
        }

        public override void PrintTicket()
        {
            base.PrintTicket();
             if(LoungeAccess)
                Console.WriteLine($"Lounge: Yes | Service Fee: {ServiceFee:F0} EGP");
            else
                 Console.WriteLine($"Lounge: No");
        }

    }
}
namespace MovieTicketBookingSystem4
{
    internal class IMAXTicket : Ticket
    {
        public bool Is3D { get; set; }

        public IMAXTicket(string movieName, decimal price, bool is3D) : base(movieName, price)
        {
            Is3D =is3D;

            if(Is3D)
                price += 30;
        }

        public override void PrintTicket()
        {
            base.PrintTicket();
            string is3D = Is3D? "Yes" : "No";
            Console.WriteLine($"IMAX 3D: {is3D}");
        }

    }
}
using Movie_Ticket_Booking_System.Classes.ParentClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Movie_Ticket_Booking_System.Classes.ChildClasses
{
    internal class StandardTicket : Ticket
    {
        public string SeatNumber { get; set; }
        public StandardTicket(string seatNumber, string movieName, decimal price) : base(movieName, price)
        {
            SeatNumber = seatNumber;
        }
        public override void PrintTicket()
        {
            base.PrintTicket();
            //Console.WriteLine($"Seat Number\t: {SeatNumber}");
            Console.WriteLine($" | Seat: {SeatNumber}");
        }
        public override string ToString() =>
                 $"{base.ToString()} | Seat: {SeatNumber}";

    }
}

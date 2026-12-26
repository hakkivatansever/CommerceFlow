using System;
using System.Collections.Generic;
using System.Text;

namespace CommerceFlow.ConsoleUI.HotelExample
{
    public class Receptionist : HotelEmployee
    {
        public void ShowRoom()
        {
            Console.WriteLine("Personel:" + FullName);
            Console.WriteLine("Oda Numarasi:" + StaffRoom );
        }
    }
}

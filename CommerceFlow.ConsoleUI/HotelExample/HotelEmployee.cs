using System;
using System.Collections.Generic;
using System.Text;

namespace CommerceFlow.ConsoleUI.HotelExample
{
    public class HotelEmployee
    {
        public string FullName { get; set; } = "";
        private decimal Salary = 4500;
        protected string StaffRoom = "P-205";

        public void ShowSalary()
        {
            Console.WriteLine("Maas:" + Salary + "TL");
        }
    }
}

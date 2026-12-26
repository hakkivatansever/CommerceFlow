using System;
using System.Collections.Generic;
using System.Text;

namespace CommerceFlow.ConsoleUI.HotelExample
{
    public class HotelEmployee
    {
        //public string FullName { get; set; } = "";
        //private decimal Salary = 4500;
        //protected string StaffRoom = "P-205";

        //public void ShowSalary()
        //{
        //    Console.WriteLine("Maas:" + Salary + "TL");
        //}

        public int EmployeeId { get; set; }
        public string? FullName{ get; set; }
        public string?  Department { get; set; }
        public string? Position { get; set; }
        public DateTime HireDate { get; set; }
        public bool IsActive { get; set; } = true;

        private decimal Salary = 45000;
        private decimal Bonus = 0;

        protected string StaffRoom = "P-205";
        protected string StaffCoridoor = "B-Blok - Personel Kati";
        protected string Shift = "08:00 - 16:00";
        protected int WeeklyWorkingHours = 45;
        protected int AnnualLeavingDays = 14;

        public void ShowEmployeeInformation()
        {
            Console.WriteLine($"Personel No: {EmployeeId}");
            Console.WriteLine($"Ad Soyad: {FullName}");
            Console.WriteLine($"Departman: {Department}");
            Console.WriteLine($"Pozisyon: {Position}");
            Console.WriteLine($"Ise Giris Tarihi: {HireDate.ToShortDateString()}");
            Console.WriteLine($"Durum: {IsActive}");
        }

        public void ShowSalaryInformation()
        {
            Console.WriteLine($"Maas : {Salary} TL");
            Console.WriteLine($"Prim : {Bonus} TL");
            Console.WriteLine($"Toplam : {Salary + Bonus} TL");
        }

        public void IncreaseSalary(decimal amount)
        {
            if(amount > 0)
            {
                Salary += amount;
                Console.WriteLine("Maas artisi gerceklestirildi");
            }
        }

        public void AddBonus(decimal amount)
        {
            if (amount > 0)
            {
                Bonus += amount;
                Console.WriteLine("Personel primi eklendi.");            }
        }

        protected void ShowAccommodationInformation()
        {
            Console.WriteLine($"Personel Odasi {StaffRoom}");
            Console.WriteLine($"Personel Koridoru: {StaffCoridoor}");
        }

        protected void ShowWorkingInformation()
        {
            Console.WriteLine($"Vardiya: {Shift}");
            Console.WriteLine($"Haftalik Calisma: {WeeklyWorkingHours}");
            Console.WriteLine($"Yillik Izin: {AnnualLeavingDays}");
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace CommerceFlow.ConsoleUI.Data
{
    public class CustomerData
    {
        public void GetExampleCustomers()
        {
            Console.WriteLine("1-Ali Yildirim --> Bakiye: 25000");
            Console.WriteLine("2-Zeynep Cinar --> Bakiye 36500");
            Console.WriteLine("3-Murat Yucedag --> Bakiye 24500");
        }

        public void GetExampleCategories()
        {
            Console.WriteLine("1-Bilgisayar");
            Console.WriteLine("2-Telefon");
            Console.WriteLine("3-Oyuncak");
            Console.WriteLine("4-Mutfak");
            Console.WriteLine("5-Hobi");
            Console.WriteLine("6-Gida");
        }

        public void GetExampleProducts()
        {
            Console.WriteLine("Urun1: Elma");
            Console.WriteLine("Urun2: Portakal");
            Console.WriteLine("Urun3: Kiraz");
            Console.WriteLine("Urun4: Karpuz");
            Console.WriteLine("Urun5: Mango");
            Console.WriteLine("Urun6: Havuc");
            
        }
    }
}

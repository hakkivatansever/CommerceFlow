//using CommerceFlow.ConsoleUI.Entities;

//Console.WriteLine("=========================================");
//Console.WriteLine("         COMMERCEFLOW E-COMMERCE         ");
//Console.WriteLine("=========================================");
//Console.WriteLine();
//Console.WriteLine("1-Urunleri Listele");
//Console.WriteLine("2-Kategorileri Listele");
//Console.WriteLine("3-Urun Ara");
//Console.WriteLine("4-Urun Detaylarini Goruntule");
//Console.WriteLine("5-Sepete Urun Ekle");
//Console.WriteLine("6-Sepetim");
//Console.WriteLine("7-Sepetten Urun Cikar");
//Console.WriteLine("8-Indirimler ve Kampanyalar");
//Console.WriteLine("9-Favorilerim");
//Console.WriteLine("10-Siparis Olustur");
//Console.WriteLine("11-Siparislerim");
//Console.WriteLine("12-Siparis Detaylarini Goruntule");
//Console.WriteLine("13-Siparis Iptal Et");
//Console.WriteLine("14-Odeme Yontemleri");
//Console.WriteLine("15-Adreslerim");
//Console.WriteLine("16-Profil Bilgilerim");
//Console.WriteLine("17-Cikis");
//Console.WriteLine();
//Console.WriteLine("----------------------------------------");
//Console.Write("Lutfen yapmak istediginiz islemi seciniz: ");

//string? secim = Console.ReadLine();

//if (secim == "1")
//{
//    Product p = new Product();
//    p.CategoryId = 1;
//    p.ProductId = 1204;
//    p.ProductName = "Bilgisayar";
//    p.StockQuantity = 100;
//    p.Price = 45000;
//    p.Description = "Yeni nesil guclu islemci";
//    p.IsActive = true;
//    p.ProductCode = "BLG001";

//    Console.WriteLine("Urun Adi: " + p.ProductName);
//    Console.WriteLine("Fiyati: " + p.Price);
//    Console.WriteLine("Stok: " + p.StockQuantity + " - " + "Urun Kodu: " + p.ProductCode);
//}
//----------------------------------------------------------------------------------------------------------------------------
//using CommerceFlow.ConsoleUI.Data;
//using CommerceFlow.ConsoleUI.Helpers;


//CustomerData customerData = new CustomerData();
//ConsoleDesign consoleDesign = new ConsoleDesign();

//consoleDesign.ShowBanner();
//customerData.GetExampleCustomers();
//consoleDesign.ShowBanner();
//customerData.GetExampleCategories();
//consoleDesign.ShowBanner();
//Console.WriteLine();

//consoleDesign.ShowSectionHeader("Meyve Listesi ");
//customerData.GetExampleProducts();

//Console.ReadLine();

//----------------------------------------------------------------------------------------------------------------------------------

//using CommerceFlow.ConsoleUI.Helpers;

//ArithmeticOperations arithmeticOperations = new ArithmeticOperations();
//arithmeticOperations.AddNumbers(5,8);
//Console.ReadKey();

//----------------------------------------------------------------------------------------------------------------------------------

using CommerceFlow.ConsoleUI.HotelExample;

Receptionist receptionist = new Receptionist();
receptionist.FullName = "Ayse Demir";

receptionist.ShowRoom();
receptionist.ShowSalary();

Console.ReadLine();
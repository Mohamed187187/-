namespace مذاكرة_للكورس
{
    internal class Program
    {
        static void Main(string[] args)
        {
              //شغلي  وده  محمد اسمي انا

            Console.WriteLine("Hello my neam is islam");
            Console.WriteLine("IT’S MY COMBANY with clear carpets");
            Console.WriteLine("pric of the large carpets = 35" +
                "pric of the small carpets = 25" +
                "tax amount=.06");
            Console.Write("Numper of large carpets: ");
            int numberOfLaegeCarpets= Convert.ToInt32(Console.ReadLine());
            Console.Write("Numper of small carpets: ");
            int numberOfsmallCarpets = Convert.ToInt32(Console.ReadLine());
            double cost = (numberOfLaegeCarpets *35) + (numberOfsmallCarpets *25);
            double tax = cost * 0.06;
            double totalCost = cost + tax;

            Console.WriteLine(totalCost);

            //ده شغل Aiال

            //// تعريف الثوابت للأسعار ونسبة الضريبة ومدة الصلاحية
            //const double pricePerLarge = 35.0;
            //const double salesTaxRate = 0.06;
            //const int estimateExpiryDays = 30;

            //Console.WriteLine("Estimate for carpet cleaning service");

            //// طلب عدد السجاد الصغير من المستخدم
            //Console.Write("Number of small carpets: ");
            //int numberOfSmallCarpets = Convert.ToInt32(Console.ReadLine());

            //// طلب عدد السجاد الكبير من المستخدم
            //Console.Write("Number of large carpets: ");
            //int numberOfLargeCarpets = Convert.ToInt32(Console.ReadLine());

            //// عرض الأسعار
            //Console.WriteLine($"Price per small carpet : ${pricePerSmall}");
            //Console.WriteLine($"Price per large carpet : ${pricePerLarge}");

            //// حساب التكلفة والضريبة والإجمالي
            //double cost = (numberOfSmallCarpets * pricePerSmall) + (numberOfLargeCarpets * pricePerLarge);
            //double tax = cost * salesTaxRate;
            //double totalEstimate = cost + tax;

            //// طباعة الفاتورة النهائية بنفس التنسيق المطلوب
            //Console.WriteLine($"Cost : ${cost}");
            //Console.WriteLine($"Tax: ${tax}");
            //Console.WriteLine("===============================");
            //Console.WriteLine($"Total estimate: ${totalEstimate}");
            //Console.WriteLine($"This estimate is valid for {estimateExpiryDays} days");
        }
    }
    }




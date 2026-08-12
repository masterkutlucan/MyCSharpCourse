using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Strings
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //string city = "Ankara";

            // Console.WriteLine(city[0]); // stringler ayrı ayrı karakterlerden oluşur. Bu yüzden stringin 0. indexindeki karakteri yazdırabiliriz.

            //foreach (var item in city)
            //{
            //    Console.WriteLine(item);
            //}

            //string city2 = "İstanbul";
            //string ressult = city + city2; // stringleri birleştirmek için + operatörünü kullanabiliriz.
            ////                               //  Console.WriteLine(ressult);

            //Console.WriteLine(string.Format("{0}{1}", city, city2)); // stringleri birleştirmek için string.Format() metodunu kullanabiliriz,daha az bellek kullanır.

            string sentece = "My name is Fatih Kutlucan";

            var result = sentece.Length; // stringin uzunluğunu sayı olarak verir
            var result2 = sentece.Clone(); // stringin bir kopyasını oluşturur, referans tiptir, bellekte aynı yeri işaret eder.

            bool result3 = sentece.EndsWith("t"); // son karakteri t ile bitiyorsa true döner, bitmiyorsa false döner yani son karakteri bulur.
            bool result4 = sentece.StartsWith("My"); // baş karakteri My ile başlıyorsa true döner, başlamıyorsa false döner yani ilk(baş) karakteri bulur.

            var result5 = sentece.IndexOf("name"); // name kelimesinin başladığı indexi verir, bulamazsa -1 döner.
            var result6 = sentece.IndexOf(" ");// boşluk karakterinin başladığı indexi verir, bulamazsa -1 döner.Unutma herzaman sıfır ile saymyaa başlanır.
            var result7 = sentece.LastIndexOf(" "); // sondan başa doğru boşluk karakterinin başladığı indexi verir, bulamazsa -1 döner.
            var result8 = sentece.Insert(0, "Hello");// 0. indexe Hello kelimesini ekler.
            var result9 = sentece.Substring(3); // 3. indexden başlar ve sonuna kadar alır, yani 3. index dahil sonuna kadar alır.
            var result10 = sentece.Substring(3, 4); // 3. indexden başlar ve 4 karakter alır, yani 3. index dahil 4 karakter alır.
            var result11 = sentece.ToLower(); // stringi küçük harfe çevirir.
            var result12 = sentece.ToUpper(); // stringi büyük harfe çevirir.
            var result13 = sentece.Replace(" ", "-"); // boşluk karakterlerini - ile değiştirir.
            var result14 = sentece.Remove(2); // 2. indexden sonrasını siler, yani 2. index dahil sonrasını siler.
            var result15 = sentece.Remove(2, 1); // 2. indexden başlar ve 5 karakter siler, yani 2. index dahil 1 karakter siler.
            var result16 = sentece.Replace(" ",""); // boşluk karakterlerini siler.

            Console.WriteLine(result13);
            Console.WriteLine(result14);
            Console.WriteLine(result15);
            Console.WriteLine(result16);
























            Console.ReadLine();
        }
    }
}

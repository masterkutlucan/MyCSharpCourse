using System;
using System.Linq;

namespace Methods
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // metotlar, bir işlemi birden fazla kez kullanmak için kullanılan yapılardır. Metotlar, kodun tekrarını önler ve kodun okunabilirliğini artırır. Metotlar, bir işlemi birden fazla kez kullanmak için kullanılan yapılardır. Metotlar, kodun tekrarını önler ve kodun okunabilirliğini artırır.

            //Add();
            //Add2(3, 6);

            //int number1 = 20;
            //int number2 = 20;
            //Add3(ref number1,2, 6); // ref keyword'ü ile bir değişkenin referansını metota gönderebiliriz. Bu sayede metot içinde değişkenin değerini değiştirebiliriz.ref ile out arasındaki fark, ref ile bir değişkenin değerini değiştirebiliriz, out ile ise bir değişkenin değerini değiştiremeyiz. out ile bir değişkenin değerini değiştirmek için metot içinde bir değer ataması yapmamız gerekir. ref ile bir değişkenin değerini değiştirmek için metot içinde bir değer ataması yapmamız gerekmez.

            //var result = Add2(3, 6);  // metot bir işlem yaptı ve sonucu result değişkenine atamadım ,eğer sonucu kullanmak istiyorsam bunu bir değişkene atamalıyım.
            //var result2 = Add3(ref  number1, 4, 6);
            //Console.WriteLine(result);
            //Console.WriteLine(result2);


            //Multiply(3, 4);
            //Multiply(5, 6, 2);

            //Console.WriteLine(Multiply(3, 4));
            //Console.WriteLine(Multiply(5, 6, 2)); // metot overloading ile aynı isimde farklı parametreler ile metotlar oluşturabiliriz. Bu sayede aynı işlemi farklı parametreler ile yapabiliriz.


            Console.WriteLine(Add4(10, 2, 3, 5)); // params keyword'ü ile bir metot içinde değişken sayıda parametre alabiliriz. Bu sayede metot içinde değişken sayıda işlem yapabiliriz.




            Console.ReadLine();
        }


        static void Add()
        {
            Console.WriteLine("Added");
        }

        static int Add2(int number1, int number2)
        {
            var result = number1 + number2;
            return result;
        }

        static int Add3(ref int number1, int number2, int number3)
        {
            number1 = 98;
            return number1 + number2 + number3;
        }


        static int Multiply(int number1, int number2)
        {
            return number1 * number2;
        }
        static int Multiply(int number1, int number2, int number3)
        {
            return number1 * number2 * number3;
        }


        static int Add4(int number1, params int[] numbers)
        {
            return numbers.Sum();
        }





    }
}

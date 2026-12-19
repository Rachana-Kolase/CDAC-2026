using System.Net.NetworkInformation;
using System.Text;

namespace Assignment_1
{
    internal class Program
    {
        /*Q.Q1. Implicit Numeric Conversion Write a C# program to:
           -Declare an int variable
           -Assign it to a long variable using implicit conversion
           -Display both values */

        static void Main1(string[] args)
        {
            int a = 5;
            long b = a;    //Implicit Conversion

            Console.WriteLine(a);
            Console.WriteLine(b);
        }
        

        /*Q2. Explicit Numeric Casting
        Write a program that:
     Converts a double value to int using explicit casting
     Displays both original and converted values*/
        static void Main2(string[] args)
        {
            double x = 25.75;
            int y = (int)x;         //Explicit conversion
            //As Narrowing:Converting large Bit memory in small bit memory
            Console.WriteLine(x);
            Console.WriteLine(y);
        }

        /*Q3. Widening Conversion
         Write a program to convert:-byte → int → long → double
	    Display values at each stage  */
        static void Main3(String[] args) {
            byte a = 5;
            int b = a;
            long c = b;
            double d = c;

            Console.WriteLine("Byte:"+a);
            Console.WriteLine("Int"+b);
            Console.WriteLine("Long:"+c);
            Console.WriteLine("Double:"+d);
 
        }
        /*Q4. Narrowing Conversion 
         Write a program to convert:
         -double → int → short
         -Use explicit casting and display results */
        static void Main4(string[] args)
        {
            double a = 25.67;
            int b = (int)a;
            short c = (short)b;

            Console.WriteLine("Double:"+a);
            Console.Write("Int:" + b);
            Console.Write("Short:" + c);
        }

        /*
         Q5. Decimal to Integer Conversion 
           Write a program that:
           -Converts a decimal value to int
           -Shows the effect of data loss during conversion 
        */
       static void Main5(string[] args)
        {
            decimal a = 25.50m;
            int b = (int)a;
            Console.WriteLine("Decimal:"+a);
            Console.WriteLine("Int:"+b);
            //Display Data loss
            Console.WriteLine("Data Loss:"+(a-b));
        }
        /*
         OutPut:
         Decimal:25.50
         Int:25
         Data Loss:0.50
         */



        /*
         Q6. Char to Integer Conversion 
        Write a program that:
             -Converts a char value to int
             -Displays the ASCII/Unicode value
         */
        static void Main6(string[] args) {
            char a = 'A';
            int b = (int)a;
            Console.WriteLine("Char:"+a);
            Console.WriteLine("Int:"+b);
            Console.WriteLine("Ascii:"+(int)a);
            /*OutPut:
             Char:A
             Int:65
             Ascii:65*/
        }

        /*
         Q7. Integer to Char Conversion 
        Write a program that:
                       -Converts an int value to char
                       -Displays the corresponding character
         */
        static void Main7(string[] args) {
            int a = 65;

            char b = (char)a;

            Console.WriteLine("Int: " +a);
            Console.WriteLine("Corresponding Char: " +b);
            /*
              Output:
              Int: 65
              Corresponding Char: A*/
        }

        /*
         Q8. String to Value Type using Parse 
             Write a program that:
             Accepts a numeric string
             Converts it to int using int.Parse() 
         */

        static void Main8(string[] args)
        {
            string str = "100";
            int num = int.Parse(str);

            Console.WriteLine("Numeric String:" + str);
            Console.WriteLine("Integer:" + num);
        }
        /*
         * Output:
         Numeric String:100
         Integer:100
        */



        /*
         Q9. String to Value Type using TryParse
         Write a program that:
                      -Accepts user input
                      -Converts it to double using double.TryParse()
                      -Displays success or failure message
         */

        static void Main9(string[] args) {
            Console.WriteLine("Enter a number");
            string str = Console.ReadLine();
            double num;

            if (double.TryParse(str,out num))
            {
                Console.WriteLine("Conversion Successful!");
                Console.WriteLine("Double Value: " + num);
            }
            else
            {
                Console.WriteLine("Conversion Failed! Please enter a valid number.");
            }
        }

        /*
         
         Enter a number
         65.50
         Conversion Successful!
         Double Value: 65.5*/


        /*
         Q10. Boolean Conversion
          Write a program that:
                      -Converts a string value "true" or "false" to bool
                      -Displays the converted result
         */

        static void Main(string[] args)
        {
            string str = "true";

            bool result = bool.Parse(str);

            Console.WriteLine("String Value: " + str);
            Console.WriteLine("Boolean Value: " + result);
        }
        /*Output:
         String Value: true
         Boolean Value: True
        */
    }
}



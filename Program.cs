namespace BroCodeStringInterpolation
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // String Interpolation = allows us to insert variables into a string literal
            // precede a string with a $ to enable interpolation
            // {} are placeholders

            string firstName = "Code";
            string lastName = "MikeMike";
            int age = 41;

            /*Console.WriteLine("Hello " + firstName + " " + lastName + ".");
            Console.WriteLine("You are " + age + "years old");*/

            Console.WriteLine($"Hello {firstName,-10} {lastName}.");
            Console.WriteLine($"You are {age,10} old."); 
            // The 10 here above is a format specifier that pads with spaces to a width of 10 characters


            Console.ReadKey();
        }
    }
}

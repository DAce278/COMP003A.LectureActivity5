namespace COMP003A.LectureActivity5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DisplayWelcome("Welcome to Module 5!");

            DisplayUserInfo("Alex", 20);

            int sum = CalculateSum(3, 4);
            Console.WriteLine("The result is: " + sum);

        }

        static void DisplayWelcome(string welcome)
        {
            Console.WriteLine(welcome);
        }

        static void DisplayUserInfo(string name, int age)
        {
            Console.WriteLine($"Name: {name}, Age: {age}");
        }

        static int CalculateSum(int a, int b)
        {
            return a + b;
        }


        
        /* 1. Method variables aren't accessible in Main because each method has their own local scope to make sure that the methods have
         * explicit purpose and stop variables from being mixed up.
         * 
         * 2. Block variables do not exist outside the {} because the blocks have their own scope as well and allows condition variables to
         * be re-used like "i" for a counter in for loops.
         * 3. Scope improves program safety because it reduces the chances of accidentally using an already existing variable and gives each block/method
         * their own explicit purpose.
         */
    }
}

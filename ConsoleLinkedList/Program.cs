

namespace ConsoleLinkedList
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //ConsoleTegner.TegnKasseMedForbindelse('1', 1, 1, 10, 5);
            //ConsoleTegner.TegnKasseMedForbindelse('2', 10, 5, 20, 3);
            //ConsoleTegner.TegnKasseMedForbindelse('3', 20, 3, 0, 0);





            //ConsoleTegner.TegnKasse(30, 1, 1);
            //ConsoleTegner.TegnStreg(25, 4, 30, 3);
            //ConsoleTegner.TegnStreg(35, 3, 40, 4);

            //ConsoleTegner.TegnKasse(20, 4, 2);
            //ConsoleTegner.TegnStreg(15, 7, 20, 6);
            //ConsoleTegner.TegnStreg(25, 6, 30, 7);

            //ConsoleTegner.TegnKasse(40, 4, 3);
            //ConsoleTegner.TegnStreg(35, 7, 40, 6);
            //ConsoleTegner.TegnStreg(45, 6, 50, 7);

            //ConsoleTegner.TegnKasse(15, 7, 4);
            //ConsoleTegner.TegnKasse(25, 7, 5);
            //ConsoleTegner.TegnKasse(35, 7, 6);
            //ConsoleTegner.TegnKasse(45, 7, 7);
            Test t = new Test();
            Tree tree = t.givMigTree();
            tree.KasseTræ();

            Console.SetCursorPosition(10, 20);


        }
    }

}

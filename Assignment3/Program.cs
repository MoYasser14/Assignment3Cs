namespace Assignment3
{
    internal class Program
    {
        static void Main()
        {
            //Q:1
            double[] prices = { 25.5, 40.0, 33.75 };
            Console.WriteLine(prices[1]);

            //Q:2
            int[,] shelfCopies = {
                {3 , 5 },
                {1 , 4 },
            };
            Console.WriteLine(shelfCopies[1 , 0]);

            // call of Q3
            PrintWelcomeMessage();

            // call of Q4
            string title1 = PrintBookTitle("Book title ");
            string title2 = "Clean Code";
            Console.WriteLine( title1 + title2);

            // call of Q5
            int pages = 400;
            Console.WriteLine(pages);
            AddBonusPages(pages);
            Console.WriteLine(pages);
            // Due to here use passing by value 

            // call of Q6
            double[] prices2 = { 25.5, 40.0 };
            Console.WriteLine(prices2[0]);
            ApplyDiscount(prices2);
            Console.WriteLine(prices2[0]);
            // Due to here use passing by ref

            // call of Q7
            int pages2 = 400;
            Console.WriteLine(pages2);
            AddBonusPagesByRef(ref pages2);
            Console.WriteLine(pages2);

            // call of Q8
            double[] prices3 = { 5.0, 7.5 };

            ReplaceArray(ref prices3);

            Console.WriteLine(prices3.Length);

            // call of Q9
            string title = "Clean Code";

            if (TryGetPrice(title, out double price))
            {
                Console.WriteLine(price);
            }
            else
            {
                Console.WriteLine("Book not found");
            }

            // call of Q10
            PrintBookInfo("Clean Code");
            PrintBookInfo("Refactoring", 464);

            // call of Q11
            PrintBookInfo(pages: 464, title: "Refactoring");

            // call of Q12
            PrintAllTitles("Clean Code", "The Pragmatic Programmer", "Refactoring");
        }

        #region functions
        //Q:3
        static void PrintWelcomeMessage()
        {
            Console.WriteLine("Welcome to the Library!");
        }

        //Q:4
        static string PrintBookTitle(string title)
        {
            return title;
        }

        //Q:5
        static void AddBonusPages(int pages1)
        {
            pages1 += 50;
        }

        //Q:6
        static void ApplyDiscount(double[] prices)
        {
            prices[0] -= 5;
        }

        //Q:7
        static void AddBonusPagesByRef(ref int pages1)
        {
            pages1 += 50;
        }

        //Q:8
        static void ReplaceArray(ref double[] prices)
        {
            prices = new double[] { 10.0, 12.5, 15.0 };
        }

        //Q:9
        static bool TryGetPrice(string title, out double price)
        {
            if (title == "Clean Code")
            {
                price = 25.5;
                return true;
            }

            price = 0;
            return false;
        }

        //Q:10 & Q:11
        static void PrintBookInfo(string title, int pages = 300)
        {
            Console.WriteLine("Title: " + title);
            Console.WriteLine("Pages: " + pages);
        }

        //Q:12
        static void PrintAllTitles(params string[] titles)
        {
            foreach (string title in titles)
            {
                Console.WriteLine(title);
            }
        }
        #endregion
    }
}



menu:
Console.Clear();
Console.WriteLine("=====MENU=======");
Console.WriteLine("1.Number Guess Game");
Console.WriteLine("2.Shape area");
Console.WriteLine("3.Password security");
Console.WriteLine("4.Exit");

Console.Write("Enter your choice: ");
int choice = Convert.ToInt32(Console.ReadLine());


while (true)
{
    if (choice == 1)
    {

        Console.WriteLine("====Kompiyuter o'ylagan sonni toping=====");
        Random random = new Random();
        int numberToGuess = random.Next(1, 101);
        //Console.WriteLine("Kompiyuter o'ylagan son:" + numberToGuess);

    b:

        Console.WriteLine("Enter your guess (1-100):");
        int userGuess = Convert.ToInt32(Console.ReadLine());


        if (userGuess > numberToGuess)
        {
            Console.WriteLine("Kichik son kiriting: ");
            goto b;
        }
        else if (userGuess < numberToGuess)
        {
            Console.WriteLine("Katta son kiriting: ");
            goto b;
        }
        else
        {
            Console.WriteLine("Tabriklaymiz! Siz to'g'ri topdingiz!");
            Console.ReadKey();
        }

        Console.Write("O'yinni davom etirasizmi (yes/no): ");
        string playAgain = Console.ReadLine();

        if (playAgain.ToLower() == "yes")
        {
            goto b;
        }
        else
        {
            goto menu;
        }
    }


    else if (choice == 2)
    {
    c:
        Console.Clear();
        Console.WriteLine("=====MENU=======");
        Console.WriteLine("1.Rectangle area");
        Console.WriteLine("2.Trangle area");
        Console.WriteLine("3.Circle area");
        Console.WriteLine("4.Exit");


        Console.Write("Enter your choice: ");
        int shapeChoice = Convert.ToInt32(Console.ReadLine());

        while (true)
        {
            if (shapeChoice == 1)
            {
                Console.Write("Enter the length of the rectangle: ");
                double length = Convert.ToDouble(Console.ReadLine());
                Console.Write("Enter the width of the rectangle: ");
                double width = Convert.ToDouble(Console.ReadLine());

                double area = length * width;
                Console.WriteLine("The area of the rectangle is: " + area);
            }
            else if (shapeChoice == 2)
            {
                Console.Write("Enter the base of the triangle: ");
                double baseLength = Convert.ToDouble(Console.ReadLine());
                Console.Write("Enter the height of the triangle: ");
                double height = Convert.ToDouble(Console.ReadLine());

                double area = 0.5 * baseLength * height;

                Console.WriteLine("The area of the triangle is: " + area);
            }
            else if (shapeChoice == 3)
            {
                Console.Write("Enter the radius of the circle: ");
                double radius = Convert.ToDouble(Console.ReadLine());
                double area = Math.PI * Math.Pow(radius, 2);
                Console.WriteLine("The area of the circle is: " + area);
            }


            Console.Write("O'yinni davom etirasizmi (yes/no): ");
            string playAgain = Console.ReadLine();

            if (playAgain.ToLower() == "yes")
            {
                goto c;
            }
            else if (playAgain.ToLower() == "no" || shapeChoice == 4)
            {
                goto menu;
            }
        }
    }


    else if (choice == 3)
    {
        d:
        Console.Clear();
        Console.WriteLine("====Parol xavfsizligini tekshirish=====");
        Console.Write("Parolni kiriting: ");
        string password = Console.ReadLine();

        //no method
        if (password.Length < 8)
        {
            Console.WriteLine("Parol kamida 8 ta belgidan iborat bo'lishi kerak.");
        }
        else if (!password.Any(char.IsUpper))
        {
            Console.WriteLine("Parol kamida 1 ta katta harif bulishi kerak.");
        }
        else if (!password.Any(char.IsLower))
        {
            Console.WriteLine("Parol kamida 1 ta kichik harif bulishi kerak.");
        }
        else if (!password.Any(char.IsDigit))
        {
            Console.WriteLine("Parol kamida 1 ta raqam bulishi kerak");
        }
        else
        {
            Console.WriteLine("Parol xavfsiz!");
            Console.ReadKey();
        }

        Console.Write("O'yinni davom etirasizmi (yes/no): ");
        string playAgain = Console.ReadLine();

        if (playAgain.ToLower() == "yes")
        {
            goto d;
        }
        else
        {
            goto menu;
        }
    }
}









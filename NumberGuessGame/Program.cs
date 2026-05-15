
//Number Guess Game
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
else if(userGuess < numberToGuess)
{
    Console.WriteLine("Katta son kiriting: ");
    goto b;
}
else
{
    Console.WriteLine("Tabriklaymiz! Siz to'g'ri topdingiz!");
}









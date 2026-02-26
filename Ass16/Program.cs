int guess = 0;
int secretNumber = 50;
while (secretNumber != guess)
{
    Console.WriteLine("Enter your guess:");
    guess = int.Parse(Console.ReadLine()!);
    
    if(guess > secretNumber)
    {
        Console.WriteLine("Too High");
    }
        else if (guess < secretNumber)
    {
         Console.WriteLine("Too Low");
    }
    else
    {
         Console.WriteLine($"You guessed it correctly the answer is {guess}");

    }
}
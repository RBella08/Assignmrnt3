 Console.Write("Enter a number: ");
        int number = int.Parse(Console.ReadLine()!);

        int originalNumber = number;
        int reversedNumber = 0;

        while (number > 0)
        {
            int digit = number % 10;               
            reversedNumber = reversedNumber * 10 + digit;
            number /= 10;                           
        }

        if (originalNumber == reversedNumber)
        {
            Console.WriteLine("It is a palindrome number.");
        }
        else
        {
            Console.WriteLine("It is not a palindrome number.");
        }
 Console.Write("Enter first number: ");
        int num1 = int.Parse(Console.ReadLine()!);

        Console.Write("Enter second number: ");
        int num2 = int.Parse(Console.ReadLine()!);

        if (num1 > num2)
        {
            int temp = num1;
            num1 = num2;
            num2 = temp;
        }

        Console.WriteLine("Odd numbers between them:");

        for (int i = num1; i <= num2; i++)
        {
            if (i % 2 != 0)
            {
                Console.WriteLine(i);
            }
        }
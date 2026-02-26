Console.WriteLine("Enter number,");
int num = int.Parse(Console.ReadLine()!);
int sum = 0;
while (num != 0)
{
    sum+= num;
    Console.WriteLine("Enter number");

    num = int.Parse(Console.ReadLine()!);


}

Console.WriteLine("The sum is " + sum);
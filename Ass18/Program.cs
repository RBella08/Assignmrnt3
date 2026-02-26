 Console.Write("Enter a word: ");
        string word = Console.ReadLine()!;

        int vowelCount = 0;

        for (int i = 0; i < word.Length; i++)
        {
            char ch = Char.ToLower(word[i]);

            if (ch == 'a' || ch == 'e' || ch == 'i' || ch == 'o' || ch == 'u')
            {
                vowelCount++;
            }
        }

        Console.WriteLine("Number of vowels: " + vowelCount);
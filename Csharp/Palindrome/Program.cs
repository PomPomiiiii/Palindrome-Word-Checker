string[] words = {"racecar" ,"talented", "deified", "tent", "tenet"};


Console.WriteLine("Is it a palindrome?");

foreach (string word in words) 
{
    Console.WriteLine($"{word}: {IsPalindrome(word)}");

}

static bool IsPalindrome(string word)
{
    string reversedWord = new string(word.Reverse().ToArray());

    if (word.Equals(reversedWord, StringComparison.OrdinalIgnoreCase))
    {
        return true;
    }
    else
    {
        return false;
    }
}


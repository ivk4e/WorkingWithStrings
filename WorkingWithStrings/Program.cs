using static System.Net.Mime.MediaTypeNames;

namespace WorkingWithStrings
{
	public class Program
	{
		private static void Main()
		{
			//6. Write a method that extracts the domain from an email address.
			Console.WriteLine("6. Write a method that extracts the domain from an email address.");
			ExtractDomainFromEmail();

			//7. Create a method that compares two strings for equality, ignoring case sensitivity.
			Console.WriteLine("7. Create a method that compares two strings for equality, ignoring case sensitivity.");
			CompareTwoStrings();

			//8. Create a method that checks if a provided string is palindrome or not.
			Console.WriteLine("8. Create a method that checks if a provided string is palindrome or not.");
			string a = "abba";
			string b = "abva";

			IsStringPalindrome(a);

			//9. Create a method that returns the count of occurrence of each letter present in a sentence (case insensitive, A == a).
			Console.WriteLine("9. Create a method that returns the count of occurrence of each letter present in a sentence (case insensitive, A == a).");
			string inputSentence = Console.ReadLine();

			while (string.IsNullOrWhiteSpace(inputSentence))
			{
				Console.WriteLine("Try again!");
				inputSentence = Console.ReadLine();
			}

			CountLetterOccurences(inputSentence);

			//10. Write a C# Sharp program to find the central character(s) in a given string.
			//Return the middle character if the string length is odd and return two middle characters if the string length is even.
			Console.WriteLine("10. Write a C# Sharp program to find the central character(s) in a given string.");
			string input = Console.ReadLine();

			while (string.IsNullOrWhiteSpace(input))
			{
				Console.WriteLine("Try again!");
				input = Console.ReadLine();
			}

			GetMiddleChars(input);
		}

		private static void GetMiddleChars(string input)
		{
			int length = input.Length;
			int mid = length / 2;

			if (length % 2 == 0)
			{
				Console.WriteLine(input.Substring(mid - 1, 2));
			}
			else
			{
				Console.WriteLine(input.Substring(mid, 1));
			}
		}

		private static void CountLetterOccurences(string inputSentence)
		{
			inputSentence = inputSentence.ToLower();

			Dictionary<char, int> counts = new Dictionary<char, int>();

			foreach (char c in inputSentence)
			{
				if (char.IsLetter(c))
				{
					if (!counts.ContainsKey(c))
					{
						counts[c] = 0;
					}
					counts[c]++;
				}
			}

			foreach (var pair in counts)
			{
				string times = pair.Value == 1 ? "time" : "times";
				Console.WriteLine($"'{pair.Key}' has occurred {pair.Value} {times}");
			}
		}

		private static void IsStringPalindrome(string text)
		{
			string reversed = new string(text.Reverse().ToArray());

			if (string.Equals(text, reversed, StringComparison.Ordinal))
			{
				Console.WriteLine($"'{text}' is palindrome");
			}
			else
			{
				Console.WriteLine($"'{text}' is not a palindrome");
			}
		}

		private static void CompareTwoStrings()
		{
			string a = Console.ReadLine();
			string b = Console.ReadLine();

			bool isEqual = string.Equals(a, b, StringComparison.OrdinalIgnoreCase);

			if (isEqual)
			{
				Console.WriteLine($"{a} = {b}");
			}
			else
			{
				Console.WriteLine($"{a} != {b}");
			}
		}

		private static void ExtractDomainFromEmail()
		{
			string email = Console.ReadLine();

			while (true)
			{
				if (!int.TryParse(email, out int n) && !string.IsNullOrWhiteSpace(email))
				{
					break;
				}

				Console.WriteLine("Try again!");
				email = Console.ReadLine();
			}

			int index = email.IndexOf('@');

			while (index == -1 || index == email.Length - 1)
			{
				Console.WriteLine("Try again!");
				email = Console.ReadLine();
			}

			string result = email.Substring(index + 1);

			Console.WriteLine(result);
		}
	}
}
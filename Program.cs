Console.Write("\n==========");

string pangram = "The quick brown fox jumps over the lazy dog";
string[] pangramWords = pangram.Split(' ');
string reversedPangram = String.Empty;

foreach (string word in pangramWords)
{
  char[] wordChar = word.ToCharArray();
  Array.Reverse(wordChar);
  string reversedWord = new string(wordChar);

  // Console.WriteLine($"{word} - {reversedWord}");
  reversedPangram += reversedWord + " ";
}
Console.WriteLine($"\nReversed Pangram: {reversedPangram.Trim()}");

Console.WriteLine("==========\n");

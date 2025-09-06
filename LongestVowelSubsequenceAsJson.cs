using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

public class LongestVowelSubsequence
{
    public class LongestVowels
    {
        public string Word {  get; set; }

        public string Sequence { get; set; }

        public int Length { get; set; }
    }
    
    public static string LongestVowelSubsequenceAsJson(List<string> words)
    {
        char[] vowels = { 'a', 'e', 'i', 'o', 'u', 'A', 'E', 'I', 'O', 'U' };
        List<string> listOfVowels = new List<string>();
        List<LongestVowels> LongestVowelSubsequence = new List<LongestVowels>();
        string vowel = " ";

        foreach (string word in words)
        {

            for (int i=0; i<word.Length; i++)
            {
                if (vowels.Contains(word[i]))
                {
                    vowel += word[i];
                }
                else
                {
                    listOfVowels.Add(vowel.TrimStart());
                    vowel = " ";
                }
                listOfVowels.Add(vowel.TrimStart());
            }
            vowel = listOfVowels.OrderByDescending(x => x.Length).First();

            listOfVowels.Clear();

            LongestVowelSubsequence.Add(new LongestVowels { Word = word, Sequence = vowel, Length = vowel.Length });

            vowel = " ";
        }
        return JsonSerializer.Serialize(LongestVowelSubsequence);
    }
    
}

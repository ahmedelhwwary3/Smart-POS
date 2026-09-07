using RepositoryLayer.Repositories.Users.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartPOS_UILayer.Global.Helpers
{
    public static class StringHelper
    {   
        public static string GetSeperatedString(string input)
        {
             
            if(string.IsNullOrEmpty(input))
                return input;

            var words = new List<string>();
            string word = string.Empty;

            for (int i=0;i< input.Length;i++)
            {
                if (i == 0) // Exception for the first character
                {
                    word += input[i];
                    continue;
                }
                    
                // New word detected
                if (char.IsUpper(input[i]))
                {
                    words.Add(word);
                    word = string.Empty; 
                }

                word+= input[i];
            }
            words.Add(word); // Add the last word

            return string.Join(' ',words); // Add the last word
        }

        public static decimal GetChangePercentage(string input)
        {
            string percentage = string.Empty;
            foreach (var c in input)
            {
                if (char.IsDigit(c)) 
                {
                    percentage += c;
                }
            }
            return decimal.Parse(percentage.Reverse().ToArray()) /100m;
        }
    }
}

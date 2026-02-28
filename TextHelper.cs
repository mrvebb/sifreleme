using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace ClassicalCipherMailApp
{
    public static class TextHelper
    {
        // Türkçe alfabe (J dahil, Q/W/X yok)
        public const string Alphabet = "ABCÇDEFGĞHIİJKLMNOÖPRSŞTUÜVYZ"; // 29 harf

        public static string Normalize(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return string.Empty;

            var culture = new CultureInfo("tr-TR");
            string upper = input.ToUpper(culture);
            var result = new List<char>();

            foreach (char c in upper)
            {
                if (Alphabet.Contains(c))
                    result.Add(c);
                // Harf olmayanlar (boşluk, noktalama, rakam vb.) tamamen atılır
            }

            return new string(result.ToArray());
        }

        public static int Mod(int a, int m)
        {
            int res = a % m;
            if (res < 0) res += m;
            return res;
        }

        public static int CharToIndex(char c)
        {
            return Alphabet.IndexOf(c);
        }

        public static char IndexToChar(int index)
        {
            return Alphabet[index];
        }
    }

    public interface ICipher
    {
        string Encrypt(string plainText);
        string Decrypt(string cipherText);
    }
}


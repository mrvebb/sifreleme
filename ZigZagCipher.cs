using System;
using System.Collections.Generic;
using System.Linq;

namespace ClassicalCipherMailApp
{
    public class ZigZagCipher : ICipher
    {
        private readonly int _rails;

        public ZigZagCipher(int rails)
        {
            if (rails < 2) throw new ArgumentException("Ray sayısı en az 2 olmalıdır.");
            _rails = rails;
        }

        public string Encrypt(string plainText)
        {
            string text = TextHelper.Normalize(plainText);
            if (text.Length == 0) return string.Empty;

            var rails = new List<char>[_rails];
            for (int i = 0; i < _rails; i++)
                rails[i] = new List<char>();

            int row = 0;
            int dir = 1; // aşağı: +1, yukarı: -1

            foreach (char ch in text)
            {
                rails[row].Add(ch);
                row += dir;
                if (row == 0 || row == _rails - 1)
                    dir *= -1;
            }

            return string.Concat(rails.SelectMany(r => r));
        }

        public string Decrypt(string cipherText)
        {
            string text = TextHelper.Normalize(cipherText);
            int n = text.Length;
            if (n == 0) return string.Empty;

            // Zigzag desenini çıkar
            bool[,] pattern = new bool[_rails, n];
            int row = 0;
            int dir = 1;

            for (int col = 0; col < n; col++)
            {
                pattern[row, col] = true;
                row += dir;
                if (row == 0 || row == _rails - 1)
                    dir *= -1;
            }

            // Desene göre harfleri yerleştir
            char[,] railChars = new char[_rails, n];
            int index = 0;

            for (int r = 0; r < _rails; r++)
            {
                for (int c = 0; c < n; c++)
                {
                    if (pattern[r, c] && index < n)
                        railChars[r, c] = text[index++];
                }
            }

            // Şifreyi tekrar zigzag takip ederek oku
            var result = new List<char>();
            row = 0;
            dir = 1;

            for (int col = 0; col < n; col++)
            {
                result.Add(railChars[row, col]);
                row += dir;
                if (row == 0 || row == _rails - 1)
                    dir *= -1;
            }

            return new string(result.ToArray());
        }
    }
}


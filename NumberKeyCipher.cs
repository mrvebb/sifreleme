using System;
using System.Collections.Generic;

namespace ClassicalCipherMailApp
{
    public class NumberKeyCipher : ICipher
    {
        private readonly int[] _shifts;

        public NumberKeyCipher(string numberKey)
        {
            if (string.IsNullOrWhiteSpace(numberKey))
                throw new ArgumentException("Sayı anahtarı boş olamaz.");

            var list = new List<int>();
            foreach (char c in numberKey)
            {
                if (!char.IsDigit(c))
                    continue;

                int d = c - '0';
                if (d == 0) d = 10; // 0'ı 10 olarak kabul et
                list.Add(d);
            }

            if (list.Count == 0)
                throw new ArgumentException("Anahtar en az bir rakam içermelidir.");

            _shifts = list.ToArray();
        }

        public string Encrypt(string plainText)
        {
            string text = TextHelper.Normalize(plainText);
            int m = TextHelper.Alphabet.Length;
            char[] result = new char[text.Length];

            for (int i = 0; i < text.Length; i++)
            {
                int idx = TextHelper.CharToIndex(text[i]);
                int shift = _shifts[i % _shifts.Length];
                int newIdx = TextHelper.Mod(idx + shift, m);
                result[i] = TextHelper.IndexToChar(newIdx);
            }

            return new string(result);
        }

        public string Decrypt(string cipherText)
        {
            string text = TextHelper.Normalize(cipherText);
            int m = TextHelper.Alphabet.Length;
            char[] result = new char[text.Length];

            for (int i = 0; i < text.Length; i++)
            {
                int idx = TextHelper.CharToIndex(text[i]);
                int shift = _shifts[i % _shifts.Length];
                int newIdx = TextHelper.Mod(idx - shift, m);
                result[i] = TextHelper.IndexToChar(newIdx);
            }

            return new string(result);
        }
    }
}


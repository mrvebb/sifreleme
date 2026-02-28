using System;

namespace ClassicalCipherMailApp
{
    public class ShiftCipher : ICipher
    {
        private readonly int _shift;

        public ShiftCipher(int shift)
        {
            _shift = shift;
        }

        public string Encrypt(string plainText)
        {
            string text = TextHelper.Normalize(plainText);
            int m = TextHelper.Alphabet.Length;
            char[] result = new char[text.Length];

            for (int i = 0; i < text.Length; i++)
            {
                int idx = TextHelper.CharToIndex(text[i]);
                int newIdx = TextHelper.Mod(idx + _shift, m);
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
                int newIdx = TextHelper.Mod(idx - _shift, m);
                result[i] = TextHelper.IndexToChar(newIdx);
            }

            return new string(result);
        }
    }
}


using System;
using System.Collections.Generic;
using System.Linq;

namespace ClassicalCipherMailApp
{
    public class SubstitutionCipher : ICipher
    {
        private readonly Dictionary<char, char> _encMap;
        private readonly Dictionary<char, char> _decMap;

        public SubstitutionCipher(string keyAlphabet)
        {
            string normKey = TextHelper.Normalize(keyAlphabet);

            if (normKey.Length != TextHelper.Alphabet.Length ||
                normKey.Distinct().Count() != TextHelper.Alphabet.Length)
                throw new ArgumentException("Anahtar alfabe, Türkçe alfabenin permütasyonu olmalıdır.");

            _encMap = new Dictionary<char, char>();
            _decMap = new Dictionary<char, char>();

            for (int i = 0; i < TextHelper.Alphabet.Length; i++)
            {
                char plain = TextHelper.Alphabet[i];
                char subst = normKey[i];

                _encMap[plain] = subst;
                _decMap[subst] = plain;
            }
        }

        public string Encrypt(string plainText)
        {
            string text = TextHelper.Normalize(plainText);
            char[] result = new char[text.Length];

            for (int i = 0; i < text.Length; i++)
                result[i] = _encMap[text[i]];

            return new string(result);
        }

        public string Decrypt(string cipherText)
        {
            string text = TextHelper.Normalize(cipherText);
            char[] result = new char[text.Length];

            for (int i = 0; i < text.Length; i++)
                result[i] = _decMap[text[i]];

            return new string(result);
        }
    }
}


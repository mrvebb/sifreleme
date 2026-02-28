using System;

namespace ClassicalCipherMailApp
{
    public class AffineCipher : ICipher
    {
        private readonly int _a;
        private readonly int _b;
        private readonly int _m;
        private readonly int _aInv; // a'nın mod m tersi

        public AffineCipher(int a, int b)
        {
            _m = TextHelper.Alphabet.Length;
            if (Gcd(a, _m) != 1)
                throw new ArgumentException("a ve alfabe boyutu aralarında asal olmalıdır.");

            _a = TextHelper.Mod(a, _m);
            _b = TextHelper.Mod(b, _m);
            _aInv = ModInverse(_a, _m);
        }

        public string Encrypt(string plainText)
        {
            string text = TextHelper.Normalize(plainText);
            char[] result = new char[text.Length];

            for (int i = 0; i < text.Length; i++)
            {
                int x = TextHelper.CharToIndex(text[i]);
                int y = TextHelper.Mod(_a * x + _b, _m);
                result[i] = TextHelper.IndexToChar(y);
            }

            return new string(result);
        }

        public string Decrypt(string cipherText)
        {
            string text = TextHelper.Normalize(cipherText);
            char[] result = new char[text.Length];

            for (int i = 0; i < text.Length; i++)
            {
                int y = TextHelper.CharToIndex(text[i]);
                int x = TextHelper.Mod(_aInv * (y - _b), _m);
                result[i] = TextHelper.IndexToChar(x);
            }

            return new string(result);
        }

        private static int Gcd(int a, int b)
        {
            while (b != 0)
            {
                int t = b;
                b = a % b;
                a = t;
            }
            return a;
        }

        private static int ModInverse(int a, int m)
        {
            // Genişletilmiş Öklid
            int m0 = m, x0 = 0, x1 = 1;
            if (m == 1) return 0;

            while (a > 1)
            {
                int q = a / m;
                int t = m;

                m = a % m;
                a = t;
                t = x0;

                x0 = x1 - q * x0;
                x1 = t;
            }

            if (x1 < 0) x1 += m0;
            return x1;
        }
    }
}


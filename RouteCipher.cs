using System;
using System.Collections.Generic;

namespace ClassicalCipherMailApp
{
    public class RouteCipher : ICipher
    {
        private readonly int _cols;

        public RouteCipher(int cols)
        {
            if (cols <= 0) throw new ArgumentException("Sütun sayısı > 0 olmalıdır.");
            _cols = cols;
        }

        public string Encrypt(string plainText)
        {
            string text = TextHelper.Normalize(plainText);
            int cols = _cols;
            int rows = (int)Math.Ceiling(text.Length / (double)cols);

            char[,] matrix = new char[rows, cols];
            int index = 0;

            // Satır satır doldur
            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    if (index < text.Length)
                        matrix[r, c] = text[index++];
                    else
                        matrix[r, c] = '\0';
                }
            }

            var result = new List<char>();

            // Sütun sütun oku (rota)
            for (int c = 0; c < cols; c++)
            {
                for (int r = 0; r < rows; r++)
                {
                    char ch = matrix[r, c];
                    if (ch != '\0')
                        result.Add(ch);
                }
            }

            return new string(result.ToArray());
        }

        public string Decrypt(string cipherText)
        {
            string text = TextHelper.Normalize(cipherText);
            int cols = _cols;
            int rows = (int)Math.Ceiling(text.Length / (double)cols);

            char[,] matrix = new char[rows, cols];
            int index = 0;

            // Sütun sütun doldur
            for (int c = 0; c < cols; c++)
            {
                for (int r = 0; r < rows; r++)
                {
                    if (index < text.Length)
                        matrix[r, c] = text[index++];
                    else
                        matrix[r, c] = '\0';
                }
            }

            var result = new List<char>();

            // Satır satır oku
            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    char ch = matrix[r, c];
                    if (ch != '\0')
                        result.Add(ch);
                }
            }

            return new string(result.ToArray());
        }
    }
}


using System;
using System.Collections.Generic;
using System.Linq;

namespace ClassicalCipherMailApp
{
    public class PermutationCipher : ICipher
    {
        private readonly int[] _perm;       // Örn: [2,0,1] -> 3,1,2
        private readonly int[] _invPerm;

        public PermutationCipher(string key)
        {
            // key: "3,1,2" veya "3 1 2"
            string[] parts = key.Split(new[] { ',', ' ', ';' }, StringSplitOptions.RemoveEmptyEntries);
            _perm = parts.Select(p => int.Parse(p) - 1).ToArray(); // 1 tabanlı -> 0 tabanlı

            int n = _perm.Length;
            _invPerm = new int[n];
            bool[] seen = new bool[n];

            for (int i = 0; i < n; i++)
            {
                int col = _perm[i];
                if (col < 0 || col >= n || seen[col])
                    throw new ArgumentException("Geçersiz permütasyon anahtarı.");
                seen[col] = true;
                _invPerm[col] = i;
            }
        }

        public string Encrypt(string plainText)
        {
            string text = TextHelper.Normalize(plainText);
            int cols = _perm.Length;
            int rows = (int)Math.Ceiling(text.Length / (double)cols);

            // Matris doldur (satır satır), boş kalan hücreler için '\0'
            char[,] matrix = new char[rows, cols];
            int index = 0;

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    if (index < text.Length)
                        matrix[r, c] = text[index++];
                    else
                        matrix[r, c] = '\0'; // boş
                }
            }

            var result = new List<char>();

            // Sütunları permütasyon sırasına göre oku
            for (int pi = 0; pi < cols; pi++)
            {
                int c = _perm[pi];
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
            int cols = _perm.Length;
            int rows = (int)Math.Ceiling(text.Length / (double)cols);

            char[,] matrix = new char[rows, cols];

            // Her sütunun kaç karakter aldığı yaklaşık olarak bilinir
            int fullCells = rows * cols;
            int emptyCells = fullCells - text.Length;

            int index = 0;

            for (int pi = 0; pi < cols; pi++)
            {
                int c = _perm[pi];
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


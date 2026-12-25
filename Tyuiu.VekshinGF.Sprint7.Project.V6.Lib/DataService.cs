using System;
using System.IO;
using System.Text;

namespace Tyuiu.VekshinGF.Sprint7.Project.V6.Lib
{
    public class DataService
    {
        public string[,] LoadFromFileData(string filePath)
        {
            string[] lines = File.ReadAllLines(filePath, Encoding.UTF8);

            int rows = 0;
            for (int i = 1; i < lines.Length; i++)
            {
                if (!string.IsNullOrWhiteSpace(lines[i]))
                {
                    rows++;
                }
            }

            int cols = 11;
            string[,] matrix = new string[rows, cols];

            int currentRow = 0;
            for (int i = 1; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i])) continue;

                string[] parts = lines[i].Split(';');
                for (int j = 0; j < cols; j++)
                {
                    matrix[currentRow, j] = j < parts.Length ? parts[j].Trim() : "";
                }
                currentRow++;
            }

            return matrix;
        }

        public int GetCount(string[,] data)
        {
            return data.GetLength(0);
        }

        public int GetSumDays(string[,] data)
        {
            int sum = 0;
            for (int i = 0; i < data.GetLength(0); i++)
            {
                int days = 0;
                int.TryParse(data[i, 8], out days);
                sum += days;
            }
            return sum;
        }

        public double GetAvgDays(string[,] data)
        {
            int count = GetCount(data);
            if (count == 0) return 0;

            double avg = (double)GetSumDays(data) / count;
            return Math.Round(avg, 2);
        }

        public int GetMinDays(string[,] data)
        {
            int rows = data.GetLength(0);
            if (rows == 0) return 0;

            int min = int.MaxValue;
            for (int i = 0; i < rows; i++)
            {
                int days = 0;
                int.TryParse(data[i, 8], out days);
                if (days < min)
                {
                    min = days;
                }
            }
            return min;
        }

        public int GetMaxDays(string[,] data)
        {
            int rows = data.GetLength(0);
            if (rows == 0) return 0;

            int max = 0;
            for (int i = 0; i < rows; i++)
            {
                int days = 0;
                int.TryParse(data[i, 8], out days);
                if (days > max)
                {
                    max = days;
                }
            }
            return max;
        }
    }
}

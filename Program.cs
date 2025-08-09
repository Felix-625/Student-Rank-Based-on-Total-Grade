using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Student_Rank_Based_on_Total_Grade
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] names = new string[5];
            int[] totals = new int[5];

            // Input student names and grades
            for (int i = 0; i < 5; i++)
            {
                Console.Write($"Enter name of Student #{i + 1}: ");
                names[i] = Console.ReadLine();

                int total = 0;
                for (int j = 0; j < 3; j++)
                {
                    int grade;
                    while (true)
                    {
                        Console.Write($"Enter grade {j + 1} for {names[i]} (0-100): ");
                        bool valid = int.TryParse(Console.ReadLine(), out grade);
                        if (valid && grade >= 0 && grade <= 100)
                            break;
                        Console.WriteLine("Invalid grade. Please enter a number from 0 to 100.");
                    }
                    total += grade;
                }
                totals[i] = total;
            }

            // Rank students based on total score
            Console.WriteLine("\n--- Student Rankings ---");
            for (int rank = 1; rank <= 5; rank++)
            {
                int maxIndex = -1;
                int maxScore = -1;

                // Find student with highest unranked score
                for (int i = 0; i < 5; i++)
                {
                    if (totals[i] > maxScore)
                    {
                        maxScore = totals[i];
                        maxIndex = i;
                    }
                }

                // Display rank and mark as ranked
                Console.WriteLine($"Rank {rank}: {names[maxIndex]} - Total: {totals[maxIndex]}");
                totals[maxIndex] = -1; // Mark as processed
            }
        }
    }
}

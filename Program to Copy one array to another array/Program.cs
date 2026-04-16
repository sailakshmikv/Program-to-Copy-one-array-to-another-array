using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Program_to_Copy_one_array_to_another_array
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Step 1: Create original array
            int[] source = { 10, 20, 30, 40, 50 };

            // Step 2: Create destination array with same length
            int[] destination = new int[source.Length];

            // Step 3: Copy elements one by one
            for (int i = 0; i < source.Length; i++)
            {
                destination[i] = source[i];  // copying each element
            }

            // Step 4: Print copied array
            Console.WriteLine("Copied Array:");
            foreach (int num in destination)
            {
                Console.Write(num + " ");
            }
        }
    }
}

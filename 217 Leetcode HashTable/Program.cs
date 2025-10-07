using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _217_Leetcode_HashTable
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Solution solution = new Solution(); 
            int[] nums = { 1, 1, 1, 3, 3, 4, 3, 2, 4, 2 }; 
            bool result = solution.ContainsDuplicate(nums); 
            Console.WriteLine(result);
        }
    }
}

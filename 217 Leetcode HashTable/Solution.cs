using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _217_Leetcode_HashTable
{
    public class Solution
    {
        public bool ContainsDuplicate(int[] nums)
        {
            HashSet<int> seenNumbers = new HashSet<int>();
            foreach (int num in nums)
            {
                if (!seenNumbers.Add(num))
                {
                    return true;
                }

            }
            return false;
        }
    }
}

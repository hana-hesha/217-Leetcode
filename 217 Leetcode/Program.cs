using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _217_Leetcode
{
    internal class Program
    {
        static bool Selection(int[] nums)
        {
            int minIndex= 0;

            for(int i = 0; i < nums.Length; i++)
            {
                minIndex = i;
                for(int j = i+1; j < nums.Length; j++)
                {
                    if (nums[j] < nums[minIndex])
                    {
                        minIndex= j;
                    }
                    (nums[i], nums[minIndex])= (nums[minIndex], nums[i]);
                }
            }

            foreach(int i in nums)
            {
                Console.WriteLine(i);
            }

            bool isRepeated = false;
            for(int i = 0; i< (nums.Length-1); ++i)
            {
                if (nums[i]== nums[i + 1])
                {
                    isRepeated = true;
                    Console.WriteLine(isRepeated);
              
                }
            }
            return isRepeated;  

        }
        static void Main(string[] args)
        {
            int[] arr = { 1, 2, 3, 1 };
            Selection(arr);
        }
    }
}

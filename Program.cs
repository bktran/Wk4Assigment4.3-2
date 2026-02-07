namespace Wk4Assigment4._3_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Input the number of elements to be stored in the array: ");
            int size = int.Parse(Console.ReadLine());
            int[] nums = new int[size];
            Console.WriteLine($"Input {size} elements in the array: ");
            for (int i = 0; i < size; i++) 
            {
                nums[i] = int.Parse(Console.ReadLine());
            }

            Dictionary<int, int> frequency = new Dictionary<int, int>();
            foreach (int num in nums)
            {
                if (!frequency.ContainsKey(num))
                {
                    frequency.Add(num, 1);
                }
                else
                { 
                    frequency[num]++;
                }
            }
            Console.WriteLine("Frequency of all elements of array: ");
            foreach (var num in frequency)
            {
                Console.WriteLine($"element {num.Key} occurs {num.Value} time{(num.Value > 1 ? "s" : "")}");
            }

        }
    }
}

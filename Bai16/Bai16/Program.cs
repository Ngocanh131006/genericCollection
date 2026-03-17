namespace Bai16
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Nguyen Thi Ngoc Anh - 2415053122201");
            Console.Write("Nhap chuoi: ");
            string input = Console.ReadLine();
            Dictionary<char, int> dict = new Dictionary<char, int>();
            foreach (char c in input)
            {
                if (dict.ContainsKey(c))
                {
                    dict[c]++;
                }
                else
                {
                    dict[c] = 1; 
                }
            }
            Console.WriteLine("\nKet qua:");
            foreach (var item in dict)
            {
                Console.WriteLine(item.Key + " : " + item.Value);
            }
        }
    }
}

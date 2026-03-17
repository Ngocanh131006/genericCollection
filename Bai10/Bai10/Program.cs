namespace Bai10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Nguyen Thi Ngoc Anh - 2415053122201");
            List<int> numbers = new List<int> { 5, 2, 8, 1, 3 };
            Console.WriteLine("Danh sach ban dau la: ");
            foreach (int num in numbers)
            {
                Console.WriteLine(num + " ");
            }
            int min = numbers[0];

            foreach (int num in numbers)
            {
                if (num < min)
                {
                    min = num;
                }
            }
            Console.WriteLine("So nho nhat la: " + min);
        }
    }
}

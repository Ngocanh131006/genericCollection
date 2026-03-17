namespace Bai4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Nguyen Thi Ngoc Anh - 2415053122201");
            List<int> numbers = new List<int> { 1, 4, 5, 7, 6, 9 };
            int dem = 0;
            foreach (int i in numbers)
            {
                if (i % 2 == 0)
                {
                    dem++;
                }

            }
            Console.WriteLine("So luong so chan la: " + dem);
        }

    }
}

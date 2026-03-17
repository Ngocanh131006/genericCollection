namespace Bai9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Nguyen Thi Ngoc Anh - 2415053122201");
            List<int> numbers = new List<int>();

            Console.Write("Nhap so luong phan tu: ");
            int n = int.Parse(Console.ReadLine());
            for (int i = 0; i < n; i++)
            {
                Console.Write($"Nhap phan tu thu {i + 1}: ");
                numbers.Add(int.Parse(Console.ReadLine()));
            }
            List<int> newList = numbers.Distinct().ToList();
            Console.WriteLine("\nDanh sach sau khi loai bo trung:");
            foreach (int num in newList)
            {
                Console.Write(num + " ");
            }
        }
    }
}

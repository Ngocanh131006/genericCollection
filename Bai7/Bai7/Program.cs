namespace Bai7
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
            numbers.Sort();
            Console.WriteLine("Danh sach sau khi sap xep:");
            foreach (int num in numbers)
            {
                Console.Write(num + " ");
            }
        }
    }
}

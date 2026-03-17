namespace Bai8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Nguyen Thi Ngoc Anh - 2415053122201");
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };
            Console.WriteLine("Danh sach ban dau:");
            foreach (int num in numbers)
            {
                Console.Write(num + " ");
            }
            numbers.Reverse();
            Console.WriteLine("\nDanh sach sau khi dao:");
            foreach (int num in numbers)
            {
                Console.Write(num + " ");
            }
        }
    }
}

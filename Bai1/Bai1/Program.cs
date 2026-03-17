namespace Bai1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Nguyen Thi Ngoc Anh - 2415053122201");
            List<int> danhSachSoNguyen = new List<int>();
            danhSachSoNguyen.Add(15);
            danhSachSoNguyen.Add(22);
            danhSachSoNguyen.Add(7);
            danhSachSoNguyen.Add(99);
            danhSachSoNguyen.Add(43);
            Console.WriteLine("Cac so nguyen trong List la:");
            foreach (int so in danhSachSoNguyen)
            {
                Console.WriteLine($"{so}");
            }
        }
    }
}

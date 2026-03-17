namespace Bai6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Nguyen Thi Ngoc Anh - 2415053122201");
            List<string> names = new List<string>{"Anh", "Binh", "Chi", "Dung", "Hanh" };
            Console.WriteLine("Danh sach:");
            foreach (string name in names)
            {
                Console.WriteLine(name);
            }
            Console.Write("Nhap ten can kiem tra: ");
            string input = Console.ReadLine();
            if (names.Contains(input))
            {
                Console.WriteLine("Ten ton tai trong danh sach!");
            }
            else
            {
                Console.WriteLine("Ten khong ton tai!");
            }
        }
    }
}

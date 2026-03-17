namespace Bai5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Nguyen Thi Ngoc Anh - 2415053122201");
            List<string> names = new List<string>{"Anh", "Binh", "Chi", "Dung", "Hanh" };
            Console.WriteLine("Danh sach la:");
            foreach (string name in names)
            {
                Console.WriteLine(name);
            }
            Console.Write("Nhap ten can xoa: ");
            string nameToRemove = Console.ReadLine();

            if (names.Remove(nameToRemove))
            {
                Console.WriteLine("Đa xoa thanh cong!");
            }
            else
            {
                Console.WriteLine("Khong tim thay ten!");
            }
        }
    }
}

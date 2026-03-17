namespace Bai15
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Nguyen Thi Ngoc Anh - 2415053122201");
            Dictionary<string, string> dict = new Dictionary<string, string>()
            {
                { "hello", "xin chao" },
                { "book", "quyen sach" },
                { "computer", "may tinh" },
                { "cat", "con meo" }
            };
            Console.Write("\nNhap tu tieng Anh: ");
            string word = Console.ReadLine();
            if (dict.ContainsKey(word))
            {
                Console.WriteLine("Nghia tieng Viet : " + dict[word]);
            }
            else
            {
                Console.WriteLine("Khong tim thay tu!");
            }
        }
    }
}

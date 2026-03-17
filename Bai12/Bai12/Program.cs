namespace Bai12
{
    class Student
    {
        public int Id;
        public string Name;
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Nguyen Thi Ngoc Anh - 2415053122201");
            List<Student> students = new List<Student>()
        {
            new Student { Id = 1, Name = "Anh" },
            new Student { Id = 2, Name = "Binh" },
            new Student { Id = 3, Name = "Chi" },
            new Student { Id = 4, Name = "An" }
        };
            Console.WriteLine("Danh sach sinh vien:");
            foreach (Student sv in students)
            {
                Console.WriteLine($"{sv.Id} - {sv.Name}");
            }
            Console.Write("\nNhap ten can tim: ");
            string name = Console.ReadLine();
            bool found = false;
            foreach (Student sv in students)
            {
                if (sv.Name.ToLower() == name.ToLower())
                {
                    Console.WriteLine($"Tim thay: {sv.Id} - {sv.Name}");
                    found = true;
                }
            }
            if (!found)
            {
                Console.WriteLine("Khong tim thay sinh vien!");
            }
        }
    }
}

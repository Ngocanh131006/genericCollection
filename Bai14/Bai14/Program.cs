namespace Bai14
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
                new Student { Id = 3, Name = "Chi" }
            };
            Console.WriteLine("Danh sach sinh vien:");
            foreach (Student sv in students)
            {
                Console.WriteLine($"{sv.Id} - {sv.Name}");
            }
            Console.Write("\nNhap ID can xoa: ");
            int id = int.Parse(Console.ReadLine());

            bool found = false;
            for (int i = 0; i < students.Count; i++)
            {
                if (students[i].Id == id)
                {
                    students.RemoveAt(i);
                    found = true;
                    break;
                }
            }
            if (found)
            {
                Console.WriteLine("Đa xoa sinh vien!");
            }
            else
            {
                Console.WriteLine("Khong tim thay ID!");
            }
            Console.WriteLine("\nDanh sách sau khi xóa:");
            foreach (Student sv in students)
            {
                Console.WriteLine($"{sv.Id} - {sv.Name}");
            }
        }

    }
}

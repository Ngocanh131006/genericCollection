namespace Bai11
{
    internal class Program
    {
        class Student
        {
            public int Id;
            public string Name;
        }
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
                Console.WriteLine("ID: " + sv.Id + " Ten: " + sv.Name);
            }
        }
    }
}

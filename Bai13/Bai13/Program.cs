namespace Bai13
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
            new Student { Id = 1, Name = "An" },
            new Student { Id = 2, Name = "Binh" },
            new Student { Id = 3, Name = "Chi" }
        };
            int count = students.Count;

            Console.WriteLine("Tong so sinh vien la: " + count);
        }
    }
}

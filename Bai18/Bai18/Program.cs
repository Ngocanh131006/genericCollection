namespace Bai18
{
    class Student
    {
        public string Name;
        public double Score;
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Nguyen Thi Ngoc Anh - 2415053122201");
            List<Student> danhSach = new List<Student>()
            {
                new Student { Name = "Anh", Score = 7.5 },
                new Student { Name = "Binh", Score = 8.0 },
                new Student { Name = "Chi", Score = 9.2 },
                new Student { Name = "Dung", Score = 8.5 }
            };
            Console.WriteLine("Danh sach sinh vien:");
            foreach (Student sv in danhSach)
            {
                Console.WriteLine($"{sv.Name} - {sv.Score}");
            }
            double diemMax = danhSach[0].Score;
            foreach (Student sv in danhSach)
            {
                if (sv.Score > diemMax)
                {
                    diemMax = sv.Score;
                }
            }
            Console.WriteLine("\nSinh vien co diem cao nhat:");

            foreach (Student sv in danhSach)
            {
                if (sv.Score == diemMax)
                {
                    Console.WriteLine($"{sv.Name} - {sv.Score}");
                }
            }
        }

    }
}

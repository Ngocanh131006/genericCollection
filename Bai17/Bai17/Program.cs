namespace Bai17
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Nguyen Thi Ngoc Anh - 2415053122201");
            List<int> danhSach = new List<int>();
            Console.Write("Nhap so luong phan tu: ");
            int soLuong = int.Parse(Console.ReadLine());
            for (int i = 0; i < soLuong; i++)
            {
                Console.Write($"Nhap phan tu thu {i + 1}: ");
                danhSach.Add(int.Parse(Console.ReadLine()));
            }
            Dictionary<int, int> demSoLan = new Dictionary<int, int>();

            foreach (int so in danhSach)
            {
                if (demSoLan.ContainsKey(so))
                {
                    demSoLan[so]++; 
                }
                else
                {
                    demSoLan[so] = 1; 
                }
            }
            int soLanMax = 0;
            int soXuatHienNhieuNhat = danhSach[0];

            foreach (var phanTu in demSoLan)
            {
                if (phanTu.Value > soLanMax)
                {
                    soLanMax = phanTu.Value;
                    soXuatHienNhieuNhat = phanTu.Key;
                }
            }
            Console.WriteLine("\nSo xuat hien nhieu nhat la: " + soXuatHienNhieuNhat);
            Console.WriteLine("So lan xuat hien: " + soLanMax);
        }
    }
}

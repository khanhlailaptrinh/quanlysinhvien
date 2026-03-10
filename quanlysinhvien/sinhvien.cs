using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace quanlysinhvien
{
    using System;

    class SinhVien
    {
        public string MaSV;
        public string HoTen;
        public DateTime NgaySinh;
        public double DiemTrungBinh;

        public SinhVien(string masv, string hoten, DateTime ngaysinh, double dtb)
        {
            MaSV = masv;
            HoTen = hoten;
            NgaySinh = ngaysinh;
            DiemTrungBinh = dtb;
        }

        public virtual string GetInfor()
        {
            return "Mã SV: " + MaSV +
                   "\nHọ tên: " + HoTen +
                   "\nNgày sinh: " + NgaySinh.ToShortDateString() +
                   "\nĐiểm TB: " + DiemTrungBinh;
        }

        public virtual string XepLoai()
        {
            if (DiemTrungBinh >= 5)
                return "Đạt";
            else
                return "Không đạt";
        }
    }
}
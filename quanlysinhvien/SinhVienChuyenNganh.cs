using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace quanlysinhvien
{
    using System;

    class SinhVienChuyenNganh : SinhVien
    {
        public string ChuyenNganh;

        public SinhVienChuyenNganh(string masv, string hoten,
            DateTime ngaysinh, double dtb, string cn)
            : base(masv, hoten, ngaysinh, dtb)
        {
            ChuyenNganh = cn;
        }

        public override string GetInfor()
        {
            return base.GetInfor()
            + "\nChuyên ngành: " + ChuyenNganh
            + "\nXếp loại: " + XepLoai();
        }

        public override string XepLoai()
        {
            if (ChuyenNganh == "CNTT")
            {
                if (DiemTrungBinh >= 8)
                    return "Giỏi";
            }
            else
            {
                if (DiemTrungBinh >= 8.2)
                    return "Giỏi";
            }

            return base.XepLoai();
        }
    }
}
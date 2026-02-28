using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyQuanNet.Data
{
    public class PhienChoi
    {
        public int ID { get; set; }

        public int MayTinhID { get; set; }
        public int KhachHangID { get; set; }

        public DateTime GioVao { get; set; }
        public DateTime? GioRa { get; set; }
        public int TienGio { get; set; }

        public virtual MayTinh MayTinh { get; set; }
        public virtual KhachHang KhachHang { get; set; }
    }
}

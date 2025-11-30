using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using RxjhServer;

namespace YulgangServer.RxjhServer
{
    public partial class ItemInfo : Form
    {
        private int ItemID = 0;
        private long ItemSeri = 0;
        private string ItemName = "";
        private int Amount = 0;
        private int PhamChat = 0;
        private int CuongHoa = 0;
        private int DangCap = 0;
        private int TheLuc = 0;
        private int Gender = 0;

        private int Option1Type = 0;
        private int Option1Level = 0;

        private int Option2Type = 0;
        private int Option2Level = 0;

        private int Option3Type = 0;
        private int Option3Level = 0;

        private int Option4Type = 0;
        private int Option4Level = 0;

        private int ThuocTinh = 0;
        private int ThuocTinhLevel = 0;

        private int TinhNgo = 0;
        private int TrungCap = 0;

        private int Khoa = 0;
        private int LoaiKho = 0;
        private Players Player;
        private int index = 0;
        private int v1;
        private string v2;
        private int v3;
        private int v4;
        private int v5;
        private int v6;
        private int v7;
        private int v8;
        private int v9;
        private int v10;
        private int v11;
        private int v12;
        private int v13;
        private int v14;
        private int v15;
        private int v16;
        private int v17;
        private int v18;
        private int v19;
        private int v20;
        private Players vplayer;

        public ItemInfo(int ItemID,long ItemSeri, int Amount, string ItemName, int PhamChat, int CuongHoa, int DangCap, int TheLuc, int Gender, int Option1Type, int Option1Level, int Option2Type, int Option2Level, int Option3Type, int Option3Level, int Option4Type, int Option4Level, int ThuocTinh, int ThuocTinhLevel, int TinhNgo, int TrungCap, int Khoa, int LoaiKho, int index, Players Player)
        {
            InitializeComponent();

            this.ItemID = ItemID;
            this.ItemSeri = ItemSeri;
            this.ItemName = ItemName;
            this.Amount = Amount;
            this.PhamChat = PhamChat;
            this.CuongHoa = CuongHoa;
            this.DangCap = DangCap;
            this.TheLuc = TheLuc;
            this.Gender = Gender;
            this.Option1Type = Option1Type;
            this.Option1Level = Option1Level;
            this.Option2Type = Option2Type;
            this.Option2Level = Option2Level;
            this.Option3Type = Option3Type;
            this.Option3Level = Option3Level;
            this.Option4Type = Option4Type;
            this.Option4Level = Option4Level;
            this.ThuocTinh = ThuocTinh;
            this.ThuocTinhLevel = ThuocTinhLevel;
            this.TinhNgo = TinhNgo;
            this.TrungCap = TrungCap;
            this.Khoa = Khoa;
            this.LoaiKho = LoaiKho;
            this.Player = Player;
            this.index = index;

            HienThi();
        }



        private void HienThi()
        {
            HienThiTen();
            HienThiPID();
            HienThiAmount();
            HienThiDangCap();
            HienThiTheLuc();
            HienThiGender();
            HienThiOption1();
            HienThiOption2();
            HienThiOption3();
            HienThiOption4();
            HienThiThuocTinh();
            HienThiTinhNgo();
            HienThiTrungCap();
            HienThiItemKhoa();
            HienThiItemSeri();
        }

        private void HienThiTen()
        {
            string TenTrangBi = ItemName;

            switch (PhamChat)
            {
                case 0:
                    break;
                case 1:
                    TenTrangBi += " (Khá tốt) ";
                    break;
                case 2:
                    TenTrangBi += " (Cao cấp) ";
                    break;
            }

            if (CuongHoa > 0)
            {
                TenTrangBi += "[" + CuongHoa + "]";
            }

            if (TrungCap > 0)
                lblItem.ForeColor = Color.Aqua;

            if (TrungCap == 0 && CuongHoa > 0)
                lblItem.ForeColor = Color.Blue;

            if (TrungCap == 0 && CuongHoa == 0)
                lblItem.ForeColor = Color.White;

            lblItem.Text = TenTrangBi;
        }
        private void HienThiPID()
        {
            lblPID.Text = "PID : " + this.ItemID + "";
        }

        private void HienThiAmount()
        {
            lblAmount.Text = "Amount : " + this.Amount + "";
        }
        private void HienThiDangCap()
        {
            lblLevel.Text = "Đẳng cấp:" + DangCap + "";
        }

        private void HienThiTheLuc()
        {
            string TheLuc = "Thế lực: ";

            switch (this.TheLuc)
            {
                case 0:
                    TheLuc += "Không";
                    break;
                case 1:
                    TheLuc += "Chính phái";
                    break;
                case 2:
                    TheLuc += "Tà phái";
                    break;
            }

            lblZx.Text = TheLuc;
        }

        private void HienThiItemKhoa()
        {
            string ItemLock = "";

            switch (this.Khoa)
            {
                case 0:
                    ItemLock += "Vật Phẩm Không Khóa";
                    lblKhoa.ForeColor = Color.Aquamarine;
                    break;
                case 1:
                    ItemLock += "Đạo cụ sử dụng dịch vụ trói buộc";
                    lblKhoa.ForeColor = Color.Red;
                    break;
            }
            lblKhoa.Text = ItemLock;
        }
        private void HienThiGender()
        {
            string Gender = "Gender: ";

            switch (this.Gender)
            {
                case 0:
                    Gender += "Không";
                    break;
                case 1:
                    Gender += "Nam";
                    break;
                case 2:
                    Gender += "Nữ";
                    break;
            }

            lblGender.Text = Gender;
        }
        private void HienThiOption1()
        {
            string Option1 = "";

            switch (Option1Type)
            {
                case 0:
                    lblOption1.Visible = false;
                    break;
                case 1:
                    Option1 += "Sức tấn công " + Option1Level + " Tăng";
                    break;
                case 2:
                    Option1 += "Sức phòng ngự" + Option1Level + " Tăng";
                    break;
                case 3:
                    Option1 += "Điểm Hp " + Option1Level + " Tăng";
                    break;
                case 4:
                    Option1 += "Mp " + Option1Level + " Tăng";
                    break;
                case 5:
                    Option1 += "Tỉ lệ chính xác " + Option1Level + " Tăng";
                    break;
                case 6:
                    Option1 += "Tỉ lệ tránh né" + Option1Level + " Tăng";
                    break;
                case 7:
                    Option1 += "Sức tấn công của võ công " + Option1Level + " % Tăng";
                    break;
                case 8:
                    Option1 += "Tất cả đẳng cấp khí công " + Option1Level + " Tăng";
                    break;
                case 9:
                    Option1 += "X.suất hợp thành cường hóa thành công " + Option1Level + " % Tăng";
                    break;
                case 10:
                    Option1 += "Thêm điểm đả kích " + Option1Level + " Tăng";
                    break;
                case 11:
                    Option1 += "Sức phòng ngự của võ công " + Option1Level + " Tăng";
                    break;
                case 12:
                    Option1 += "X.suất nhận tiền " + Option1Level + " % Tăng";
                    break;
                case 13:
                    Option1 += "Điểm Exp tổn thất khi chết " + Option1Level + " % Tăng";
                    break;
            }

            lblOption1.Text = Option1;
        }

        private void HienThiOption2()
        {
            string Option2 = "";

            switch (Option2Type)
            {
                case 0:
                    lblOption2.Visible = false;
                    break;
                case 1:
                    Option2 += "Sức tấn công " + Option2Level + " Tăng";
                    break;
                case 2:
                    Option2 += "Sức phòng ngự " + Option2Level + " Tăng";
                    break;
                case 3:
                    Option2 += "Điểm Hp " + Option2Level + " Tăng";
                    break;
                case 4:
                    Option2 += "Mp " + Option2Level + " Tăng";
                    break;
                case 5:
                    Option2 += "Tỉ lệ chính xác " + Option2Level + " Tăng";
                    break;
                case 6:
                    Option2 += "Tỉ lệ tránh né " + Option2Level + " Tăng";
                    break;
                case 7:
                    Option2 += "Sức tấn công của võ công " + Option2Level + " % Tăng";
                    break;
                case 8:
                    Option2 += "Tất cả đẳng cấp khí công " + Option2Level + " Tăng";
                    break;
                case 9:
                    Option2 += "X.suất hợp thành cường hóa thành công " + Option2Level + " % Tăng";
                    break;
                case 10:
                    Option2 += "Thêm điểm đả kích " + Option2Level + " Tăng";
                    break;
                case 11:
                    Option2 += "Sức phòng ngự của võ công " + Option2Level + " Tăng";
                    break;
                case 12:
                    Option2 += "X.suất nhận tiền " + Option2Level + " % Tăng";
                    break;
                case 13:
                    Option2 += "Điểm Exp tổn thất khi chết " + Option2Level + " % Tăng";
                    break;
            }

            lblOption2.Text = Option2;
        }

        private void HienThiOption3()
        {
            string Option3 = "";

            switch (Option3Type)
            {
                case 0:
                    lblOption3.Visible = false;
                    break;
                case 1:
                    Option3 += "Sức tấn công " + Option3Level + " Tăng";
                    break;
                case 2:
                    Option3 += "Sức phòng ngự " + Option3Level + " Tăng";
                    break;
                case 3:
                    Option3 += "Điểm Hp " + Option3Level + " Tăng";
                    break;
                case 4:
                    Option3 += "Mp " + Option3Level + " Tăng";
                    break;
                case 5:
                    Option3 += "Tỉ lệ chính xác " + Option3Level + " Tăng";
                    break;
                case 6:
                    Option3 += "Tỉ lệ tránh né " + Option3Level + " Tăng";
                    break;
                case 7:
                    Option3 += "Sức tấn công của võ công " + Option3Level + " % Tăng";
                    break;
                case 8:
                    Option3 += "Tất cả đẳng cấp khí công " + Option3Level + " Tăng";
                    break;
                case 9:
                    Option3 += "X.suất hợp thành cường hóa thành công " + Option3Level + " % Tăng";
                    break;
                case 10:
                    Option3 += "Thêm điểm đả kích " + Option3Level + " Tăng";
                    break;
                case 11:
                    Option3 += "Sức phòng ngự của võ công " + Option3Level + " Tăng";
                    break;
                case 12:
                    Option3 += "X.suất nhận tiền  " + Option3Level + " % Tăng";
                    break;
                case 13:
                    Option3 += "Điểm Exp tổn thất khi chết " + Option3Level + " % Tăng";
                    break;
            }

            lblOption3.Text = Option3;
        }

        private void HienThiOption4()
        {
            string Option4 = "";

            switch (Option4Type)
            {
                case 0:
                    lblOption4.Visible = false;
                    break;
                case 1:
                    Option4 += "Sức tấn công " + Option4Level + " Tăng";
                    break;
                case 2:
                    Option4 += "Sức phòng ngự " + Option4Level + " Tăng";
                    break;
                case 3:
                    Option4 += "Điểm Hp " + Option4Level + "Tăng";
                    break;
                case 4:
                    Option4 += "Mp " + Option4Level + " Tăng";
                    break;
                case 5:
                    Option4 += "Tỉ lệ chính xác " + Option4Level + " Tăng";
                    break;
                case 6:
                    Option4 += "Tỉ lệ tránh né" + Option4Level + " Tăng";
                    break;
                case 7:
                    Option4 += "Sức tấn công của võ công " + Option4Level + " % Tăng";
                    break;
                case 8:
                    Option4 += "Tất cả đẳng cấp khí công " + Option4Level + " Tăng";
                    break;
                case 9:
                    Option4 += "X.suất hợp thành cường hóa thành công " + Option4Level + " % Tăng";
                    break;
                case 10:
                    Option4 += "Thêm điểm đả kích " + Option4Level + " Tăng";
                    break;
                case 11:
                    Option4 += "Sức phòng ngự của võ công " + Option4Level + " Tăng";
                    break;
                case 12:
                    Option4 += "X.suất nhận tiền " + Option4Level + " % Tăng";
                    break;
                case 13:
                    Option4 += "Điểm Exp tổn thất khi chết " + Option4Level + " % Tăng";
                    break;
            }

            lblOption4.Text = Option4;
        }

        private void HienThiThuocTinh()
        {
            string ThuocTinh = "Tính ";
            switch (this.ThuocTinh)
            {
                case 0:
                    lblThuocTinh.Visible = false;
                    break;
                case 1:
                    ThuocTinh += " Hỏa ";
                    break;
                case 2:
                    ThuocTinh += " Thủy ";
                    break;
                case 3:
                    ThuocTinh += " Phong ";
                    break;
                case 4:
                    ThuocTinh += " Nội ";
                    break;
                case 5:
                    ThuocTinh += " Ngoại ";
                    break;
                case 6:
                    ThuocTinh += " Độc ";
                    break;
            }
            ThuocTinh += +ThuocTinhLevel + "Giai đoạn";
            lblThuocTinh.Text = ThuocTinh;
        }

        private void HienThiTinhNgo()
        {
            string TinhNgo = "Tính ngộ cấp: " + this.TinhNgo + " Giai đoạn";
            if (this.TinhNgo == 0)
                lblTinhNgo.Visible = false;
            lblTinhNgo.Text = TinhNgo;
        }

        private void HienThiTrungCap()
        {
            string TrungCap = "[Trung cấp] ";
            int TrungCapLevel = 0;

            if (this.TrungCap <= 51 && this.TrungCap >= 47)
            {
                TrungCapLevel = this.TrungCap - 46;
                TrungCap += "Hỗn nguyên  " + TrungCapLevel + "%";
            }
            else if (this.TrungCap <= 46 && this.TrungCap >= 42)
            {
                TrungCapLevel = this.TrungCap - 41;
                TrungCap += "Hộ thể" + TrungCapLevel + "%";
            }
            else if (this.TrungCap <= 41 && this.TrungCap >= 37)
            {
                TrungCapLevel = this.TrungCap - 36;
                TrungCap += "Di tinh " + TrungCapLevel + "%";
            }
            else if (this.TrungCap <= 36 && this.TrungCap >= 34)
            {
                TrungCapLevel = this.TrungCap - 33;
                TrungCap += "Phẫn nộ" + TrungCapLevel + "%";
            }
            else if (this.TrungCap <= 33 && this.TrungCap >= 31)
            {
                TrungCapLevel = this.TrungCap - 30;
                TrungCap += "Kỳ duyên " + TrungCapLevel + "%";
            }
            else if (this.TrungCap <= 30 && this.TrungCap >= 28)
            {
                TrungCapLevel = this.TrungCap - 30;
                TrungCap += "Hấp hồn " + TrungCapLevel + "%";
            }
            else if (this.TrungCap <= 27 && this.TrungCap >= 23)
            {
                TrungCapLevel = this.TrungCap - 22;
                TrungCap += "Phục cừu " + TrungCapLevel + "%";
            }
            else if (this.TrungCap == 0)
            {
                lblTrungCap.Visible = false;
            }
            lblTrungCap.Text = TrungCap;
        }
        private void HienThiItemSeri()
        {
            lblItemSeri.Text = "Item Serial : " + this.ItemSeri + "";
        }
        private void HienThiKhoa()
        {
            if (Khoa == 0)
            {
                lblKhoa.Visible = false;
            }
            else
            {
                lblKhoa.Visible = true;
            }
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void lblOption1_Click(object sender, EventArgs e)
        {

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show("Bạn có chắc muốn xóa item này?", "Hệ thống", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (dr == DialogResult.Yes)
            {

                switch (LoaiKho)
                {
                    case 0: //trang bị trên người
                        Player.Item_Wear[index].Byte_Item = new byte[73];
                        Player.GameMessage("ÐaÞ xoìa môòt vâòt phâÒm trên ngýõÌi cuÒa baòn .", 10, "Hêò thôìng");
                        break;
                    case 1: //túi đồ nhân vật                    
                        Player.Item_In_Bag[index].Byte_Item = new byte[73];
                        Player.GameMessage("ÐaÞ xoìa item õÒ ô thýì " + index + 1 + " trong tuìi ðôÌ cuÒa baòn", 10, "Hêò thôìng");
                        break;

                    case 2: //kho riêng
                        Player.WareHouse[index].Byte_Item = new byte[73];
                        Player.GameMessage("ÐaÞ xoìa item õÒ ô thýì " + index + 1 + " trong kho riêng cuÒa baòn", 10, "Hêò thôìng");
                        break;

                    case 3: //kho chung
                        Player.Public_WareHouse[index].Byte_Item = new byte[73];
                        Player.GameMessage("ÐaÞ xoìa item õÒ ô thýì " + index + 1 + " trong kho chung cuÒa baòn", 10, "Hêò thôìng");
                        break;
                }

                Player.Initialize_Equip_Item();
                Player.Update_Equipment_Effectiveness();
                Player.Update_Item_In_Bag();
                Player.Update_Money_Weight();
                this.Close();
            }
        }

        private void lblItem_Click(object sender, EventArgs e)
        {

        }

        private void lblPID_Click(object sender, EventArgs e)
        {

        }
    }
}

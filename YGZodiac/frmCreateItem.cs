//using Grapevine.Interfaces.Server;
//using Grapevine.Server;
//using Grapevine.Server.Attributes;
//using Grapevine.Shared;
//using RxjhServer;
//using RxjhServer.RxjhServer;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using YulgangServer.RxjhServer.YGZodiac;
//using YulgangServer.RxjhServer.YGZodiac.DAO;

using RxjhServer;
using RxjhServer.YGZodiac;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace YulgangServer.RxjhServer.YGZodiac
{
    public partial class frmCreateItem : Form
    {

        public readonly Dictionary<int, string> _listCuonghoa = new Dictionary<int, string>();

        public frmCreateItem()
        {
            InitializeComponent();
        }

        PictureBox ViTriTuiDo;
        List<PictureBox> TuiDoChinh;
        List<PictureBox> TuiDoPhu;

        private void frmCreateItem_Load(object sender, EventArgs e)
        {
            try
            {
                cbNameNpc.AutoCompleteMode = AutoCompleteMode.Suggest;
                cbNameNpc.AutoCompleteSource = AutoCompleteSource.ListItems;
                this.cbNameNpc.DataSource = World.allConnectedChars.Values;
                this.cbNameNpc.DisplayMember = "UserName";
                this.cbNameNpc.ValueMember = "UserName";
                if (World.allConnectedChars.Values.Count > 0)
                {
                    vplayer = World.allConnectedChars.Values.First();
                    //LoadUserInfo();
                    HamTaoTuiDoPhu();
                    HamTaoTuiDoChinh();
                    HamTaoClick();
                    //Reload.Start();
                }
                grbTTCH.Enabled = false;
                grbOnline.Enabled = false;

                this.cbOption1.DataSource = CreateListOp();
                this.cbOption1.DisplayMember = "NameOp";
                this.cbOption1.ValueMember = "IdOp";
                this.cbOption1.SelectedIndex = 0;

                this.cbOption2.DataSource = CreateListOp();
                this.cbOption2.DisplayMember = "NameOp";
                this.cbOption2.ValueMember = "IdOp";
                this.cbOption2.SelectedIndex = 0;

                this.cbOption3.DataSource = CreateListOp();
                this.cbOption3.DisplayMember = "NameOp";
                this.cbOption3.ValueMember = "IdOp";
                this.cbOption3.SelectedIndex = 0;


                this.cbOption4.DataSource = CreateListOp();
                this.cbOption4.DisplayMember = "NameOp";
                this.cbOption4.ValueMember = "IdOp";
                this.cbOption4.SelectedIndex = 0;


                this.cbThuocTinh.DataSource = CreateListTT();
                this.cbThuocTinh.DisplayMember = "NameOp";
                this.cbThuocTinh.ValueMember = "IdOp";
                this.cbThuocTinh.SelectedIndex = 0;

                this.cbType.DataSource = CreateListType();
                this.cbType.DisplayMember = "NameOp";
                this.cbType.ValueMember = "IdOp";
                this.cbType.SelectedIndex = 0;

                this.cboJewelry.DataSource = CreateListJewelry();
                this.cboJewelry.DisplayMember = "NameOp";
                this.cboJewelry.ValueMember = "IdOp";
                this.cboJewelry.SelectedIndex = 0;

                this.cboSoulTrung.DataSource = CreateListSoulMedium();
                this.cboSoulTrung.DisplayMember = "NameOp";
                this.cboSoulTrung.ValueMember = "IdOp";
                this.cboSoulTrung.SelectedIndex = 0;

                this.cbxCHTrangSuc.DataSource = CreateTypeTrangSuc();
                this.cbxCHTrangSuc.DisplayMember = "NameOp";
                this.cbxCHTrangSuc.ValueMember = "IdOp";
                this.cbxCHTrangSuc.SelectedIndex = 0;

                this.cbTHPet.DataSource = CreateTHPet();
                this.cbTHPet.DisplayMember = "NameOp";
                this.cbTHPet.ValueMember = "IdOp";
                this.cbTHPet.SelectedIndex = 0;


            }
            catch (Exception)
            {
                throw;
            }


        }

        private List<ItemOp> CreateListType()
        {
            var ListOp = new List<ItemOp>();
            ListOp.Add(new ItemOp() { IdOp = 0, NameOp = "NONE" });
            ListOp.Add(new ItemOp() { IdOp = 100000, NameOp = "Vũ khí cường hóa" });
            ListOp.Add(new ItemOp() { IdOp = 200000, NameOp = "Trang bị cường hóa" });
            ListOp.Add(new ItemOp() { IdOp = 1, NameOp = "Trang bị như trong database" });
            ListOp.Add(new ItemOp() { IdOp = 2, NameOp = "Máu/sâm siêu thị" });
            ListOp.Add(new ItemOp() { IdOp = 3, NameOp = "Ngọc KC, HNT" });
            ListOp.Add(new ItemOp() { IdOp = 4, NameOp = "Võ công Nhiệt Huyết Thạch" });
            ListOp.Add(new ItemOp() { IdOp = 5, NameOp = "Kỳ ngọc thạch" });
            ListOp.Add(new ItemOp() { IdOp = 6, NameOp = "Cường hóa trang sức" });
            ListOp.Add(new ItemOp() { IdOp = 400000, NameOp = "Cường hóa áo choàng" });
            ListOp.Add(new ItemOp() { IdOp = 1900000, NameOp = "Cường hóa linh thú" });
            ListOp.Add(new ItemOp() { IdOp = 7, NameOp = "Thuộc Tính Thạch" });
            return ListOp;
        }

        private List<ItemOp> CreateListOp()
        {
            var ListOp = new List<ItemOp>();
            ListOp.Add(new ItemOp() { IdOp = 0, NameOp = "No Options" });
            ListOp.Add(new ItemOp() { IdOp = 10000, NameOp = "Công lực" });
            ListOp.Add(new ItemOp() { IdOp = 20000, NameOp = "Lực Phòng Ngự" });
            ListOp.Add(new ItemOp() { IdOp = 30000, NameOp = "Sinh mệnh" });
            ListOp.Add(new ItemOp() { IdOp = 40000, NameOp = "Nội Công" });
            ListOp.Add(new ItemOp() { IdOp = 50000, NameOp = "Chính Xác" });
            ListOp.Add(new ItemOp() { IdOp = 60000, NameOp = "Né Tránh" });
            ListOp.Add(new ItemOp() { IdOp = 70000, NameOp = "Công Lực Võ Công" });
            ListOp.Add(new ItemOp() { IdOp = 80000, NameOp = "Khí Công" });
            ListOp.Add(new ItemOp() { IdOp = 90000, NameOp = "May mắn" });
            ListOp.Add(new ItemOp() { IdOp = 110000, NameOp = "Phòng Ngự võ công" });
            ListOp.Add(new ItemOp() { IdOp = 120000, NameOp = "Tiền" });
            ListOp.Add(new ItemOp() { IdOp = 130000, NameOp = "Giảm tổn Thất Exp" });
            ListOp.Add(new ItemOp() { IdOp = 1100000, NameOp = "Tự thiết lập" });
            return ListOp;
        }

        private List<ItemOp> CreateListSoulMedium()
        {
            var ListOp = new List<ItemOp>();
            ListOp.Add(new ItemOp() { IdOp = 800000046, NameOp = "Hạ cấp kỳ ngọc thạch" });
            ListOp.Add(new ItemOp() { IdOp = 800000047, NameOp = "Trung cấp kỳ ngọc thạch" });
            ListOp.Add(new ItemOp() { IdOp = 800000048, NameOp = "Cao cấp kỳ ngọc thạch" });
            ListOp.Add(new ItemOp() { IdOp = 800000049, NameOp = "Siêu cấp kỳ ngọc thạch" });
            return ListOp;
        }

        private List<ItemOp> CreateListJewelry()
        {
            var ListOp = new List<ItemOp>();
            ListOp.Add(new ItemOp() { IdOp = 0, NameOp = "No Options" });
            if (cbType.SelectedIndex == 5)
            {
                ListOp.Add(new ItemOp() { IdOp = 100000, NameOp = "Công lực" });
                ListOp.Add(new ItemOp() { IdOp = 200000, NameOp = "Lực Phòng Ngự" });
                ListOp.Add(new ItemOp() { IdOp = 300000, NameOp = "Sinh mệnh" });
                ListOp.Add(new ItemOp() { IdOp = 400000, NameOp = "Nội Công" });
                ListOp.Add(new ItemOp() { IdOp = 500000, NameOp = "Chính Xác" });
                ListOp.Add(new ItemOp() { IdOp = 600000, NameOp = "Né Tránh" });
                ListOp.Add(new ItemOp() { IdOp = 700000, NameOp = "Công Lực Võ Công" });
                ListOp.Add(new ItemOp() { IdOp = 800000, NameOp = "Khí Công" });
                ListOp.Add(new ItemOp() { IdOp = 900000, NameOp = "May mắn" });
                ListOp.Add(new ItemOp() { IdOp = 1100000, NameOp = "Phòng Ngự võ công" });
            }
            else if (cbType.SelectedIndex == 11)
            {
                ListOp.Add(new ItemOp() { IdOp = 2001000, NameOp = "Thuộc Tính Hỏa" });
                ListOp.Add(new ItemOp() { IdOp = 2002000, NameOp = "Thuộc Tính Thủy" });
                ListOp.Add(new ItemOp() { IdOp = 2003000, NameOp = "Thuộc Tính Phong" });
                ListOp.Add(new ItemOp() { IdOp = 2004000, NameOp = "Thuộc Tính Nội" });
                ListOp.Add(new ItemOp() { IdOp = 2005000, NameOp = "Thuộc Tính Ngoại" });
                ListOp.Add(new ItemOp() { IdOp = 2006000, NameOp = "Thuộc Tính Độc" });
            }
            return ListOp;
        }

        private List<ItemOp> CreateTHPet()
        {
            var ListOp = new List<ItemOp>();
            ListOp.Add(new ItemOp() { IdOp = 0, NameOp = "Tiến Hóa Bậc 1" });
            ListOp.Add(new ItemOp() { IdOp = 220000001, NameOp = "Tiến Hóa Bậc 2" });
            ListOp.Add(new ItemOp() { IdOp = 220000002, NameOp = "Tiến Hóa Bậc 3" });
            ListOp.Add(new ItemOp() { IdOp = 220000003, NameOp = "Tiến Hóa Bậc 4" });
            return ListOp;
        }

        private List<ItemOp> CreateTrungCap(int num)
        {
            var ListOp = new List<ItemOp>();
            if (num == 1)
            {
                ListOp.Add(new ItemOp() { IdOp = 0, NameOp = "Tỉnh Ngộ Cấp" });
                ListOp.Add(new ItemOp() { IdOp = 1, NameOp = "Tâm" });
                ListOp.Add(new ItemOp() { IdOp = 2, NameOp = "Khí" });
                ListOp.Add(new ItemOp() { IdOp = 3, NameOp = "Thể" });
                ListOp.Add(new ItemOp() { IdOp = 4, NameOp = "Hồn" });
                ListOp.Add(new ItemOp() { IdOp = 5, NameOp = "Phẫn Nộ" });
                ListOp.Add(new ItemOp() { IdOp = 6, NameOp = "Phục Cừu" });
                ListOp.Add(new ItemOp() { IdOp = 7, NameOp = "Hấp Hồn" });
                ListOp.Add(new ItemOp() { IdOp = 8, NameOp = "Kỳ Duyên" });
            }
            else if (num == 2)
            {
                ListOp.Add(new ItemOp() { IdOp = 0, NameOp = "Tỉnh Ngộ Cấp" });
                ListOp.Add(new ItemOp() { IdOp = 1, NameOp = "Tâm" });
                ListOp.Add(new ItemOp() { IdOp = 2, NameOp = "Khí" });
                ListOp.Add(new ItemOp() { IdOp = 3, NameOp = "Thể" });
                ListOp.Add(new ItemOp() { IdOp = 4, NameOp = "Hồn" });
                ListOp.Add(new ItemOp() { IdOp = 5, NameOp = "Hỗn Nguyên" });
                ListOp.Add(new ItemOp() { IdOp = 6, NameOp = "Di Tinh" });
                ListOp.Add(new ItemOp() { IdOp = 7, NameOp = "Hộ Thể" });
            }
            return ListOp;
        }

        private List<ItemOp> CreateOpTrungCap(int num)
        {
            var ListOp = new List<ItemOp>();
            ListOp.Add(new ItemOp() { IdOp = 0, NameOp = "None" });
            if (cbType.SelectedIndex == 1)
            {
                if (num == 0) // tỉnh ngộ cấp
                {
                    ListOp.Add(new ItemOp() { IdOp = 21, NameOp = "+1" });
                    ListOp.Add(new ItemOp() { IdOp = 22, NameOp = "+2" });
                }
                else if (num == 1) // tâm
                {
                    ListOp.Add(new ItemOp() { IdOp = 1, NameOp = "1%" });
                    ListOp.Add(new ItemOp() { IdOp = 2, NameOp = "2%" });
                    ListOp.Add(new ItemOp() { IdOp = 3, NameOp = "3%" });
                    ListOp.Add(new ItemOp() { IdOp = 4, NameOp = "4%" });
                    ListOp.Add(new ItemOp() { IdOp = 5, NameOp = "5%" });
                }
                else if (num == 2) // khí 
                {
                    ListOp.Add(new ItemOp() { IdOp = 6, NameOp = "1%" });
                    ListOp.Add(new ItemOp() { IdOp = 7, NameOp = "2%" });
                    ListOp.Add(new ItemOp() { IdOp = 8, NameOp = "3%" });
                    ListOp.Add(new ItemOp() { IdOp = 9, NameOp = "4%" });
                    ListOp.Add(new ItemOp() { IdOp = 10, NameOp = "5%" });
                }
                else if (num == 3) // thể
                {
                    ListOp.Add(new ItemOp() { IdOp = 11, NameOp = "1%" });
                    ListOp.Add(new ItemOp() { IdOp = 12, NameOp = "2%" });
                    ListOp.Add(new ItemOp() { IdOp = 13, NameOp = "3%" });
                    ListOp.Add(new ItemOp() { IdOp = 14, NameOp = "4%" });
                    ListOp.Add(new ItemOp() { IdOp = 15, NameOp = "5%" });
                }
                else if (num == 4) // hồn
                {
                    ListOp.Add(new ItemOp() { IdOp = 16, NameOp = "1%" });
                    ListOp.Add(new ItemOp() { IdOp = 17, NameOp = "2%" });
                    ListOp.Add(new ItemOp() { IdOp = 18, NameOp = "3%" });
                    ListOp.Add(new ItemOp() { IdOp = 19, NameOp = "4%" });
                    ListOp.Add(new ItemOp() { IdOp = 20, NameOp = "5%" });
                }
                else if (num == 5) // phẫn nộ
                {
                    ListOp.Add(new ItemOp() { IdOp = 34, NameOp = "1%" });
                    ListOp.Add(new ItemOp() { IdOp = 35, NameOp = "2%" });
                    ListOp.Add(new ItemOp() { IdOp = 36, NameOp = "3%" });
                }
                else if (num == 6) // phục cừu
                {
                    ListOp.Add(new ItemOp() { IdOp = 23, NameOp = "1%" });
                    ListOp.Add(new ItemOp() { IdOp = 24, NameOp = "2%" });
                    ListOp.Add(new ItemOp() { IdOp = 25, NameOp = "3%" });
                    ListOp.Add(new ItemOp() { IdOp = 26, NameOp = "4%" });
                    ListOp.Add(new ItemOp() { IdOp = 27, NameOp = "5%" });
                }
                else if (num == 7) // hấp hồn
                {
                    ListOp.Add(new ItemOp() { IdOp = 28, NameOp = "1%" });
                    ListOp.Add(new ItemOp() { IdOp = 29, NameOp = "2%" });
                    ListOp.Add(new ItemOp() { IdOp = 30, NameOp = "3%" });
                }
                else if (num == 8) // kỳ duyên
                {
                    ListOp.Add(new ItemOp() { IdOp = 31, NameOp = "1%" });
                    ListOp.Add(new ItemOp() { IdOp = 32, NameOp = "2%" });
                    ListOp.Add(new ItemOp() { IdOp = 33, NameOp = "3%" });
                }
            }
            else if (cbType.SelectedIndex == 2)
            {
                if (num == 0) // tỉnh ngộ cấp
                {
                    ListOp.Add(new ItemOp() { IdOp = 21, NameOp = "+1" });
                    ListOp.Add(new ItemOp() { IdOp = 22, NameOp = "+2" });
                }
                else if (num == 1) // tâm
                {
                    ListOp.Add(new ItemOp() { IdOp = 1, NameOp = "1%" });
                    ListOp.Add(new ItemOp() { IdOp = 2, NameOp = "2%" });
                    ListOp.Add(new ItemOp() { IdOp = 3, NameOp = "3%" });
                    ListOp.Add(new ItemOp() { IdOp = 4, NameOp = "4%" });
                    ListOp.Add(new ItemOp() { IdOp = 5, NameOp = "5%" });
                }
                else if (num == 2) // khí 
                {
                    ListOp.Add(new ItemOp() { IdOp = 6, NameOp = "1%" });
                    ListOp.Add(new ItemOp() { IdOp = 7, NameOp = "2%" });
                    ListOp.Add(new ItemOp() { IdOp = 8, NameOp = "3%" });
                    ListOp.Add(new ItemOp() { IdOp = 9, NameOp = "4%" });
                    ListOp.Add(new ItemOp() { IdOp = 10, NameOp = "5%" });
                }
                else if (num == 3) // thể
                {
                    ListOp.Add(new ItemOp() { IdOp = 11, NameOp = "1%" });
                    ListOp.Add(new ItemOp() { IdOp = 12, NameOp = "2%" });
                    ListOp.Add(new ItemOp() { IdOp = 13, NameOp = "3%" });
                    ListOp.Add(new ItemOp() { IdOp = 14, NameOp = "4%" });
                    ListOp.Add(new ItemOp() { IdOp = 15, NameOp = "5%" });
                }
                else if (num == 4) // hồn
                {
                    ListOp.Add(new ItemOp() { IdOp = 16, NameOp = "1%" });
                    ListOp.Add(new ItemOp() { IdOp = 17, NameOp = "2%" });
                    ListOp.Add(new ItemOp() { IdOp = 18, NameOp = "3%" });
                    ListOp.Add(new ItemOp() { IdOp = 19, NameOp = "4%" });
                    ListOp.Add(new ItemOp() { IdOp = 20, NameOp = "5%" });
                }
                else if (num == 5) // hỗn nguyên
                {
                    ListOp.Add(new ItemOp() { IdOp = 47, NameOp = "1%" });
                    ListOp.Add(new ItemOp() { IdOp = 48, NameOp = "2%" });
                    ListOp.Add(new ItemOp() { IdOp = 49, NameOp = "3%" });
                    ListOp.Add(new ItemOp() { IdOp = 50, NameOp = "4%" });
                    ListOp.Add(new ItemOp() { IdOp = 51, NameOp = "5%" });
                }
                else if (num == 6) // di tinh
                {
                    ListOp.Add(new ItemOp() { IdOp = 37, NameOp = "1%" });
                    ListOp.Add(new ItemOp() { IdOp = 38, NameOp = "2%" });
                    ListOp.Add(new ItemOp() { IdOp = 39, NameOp = "3%" });
                    ListOp.Add(new ItemOp() { IdOp = 40, NameOp = "4%" });
                    ListOp.Add(new ItemOp() { IdOp = 41, NameOp = "5%" });
                }
                else if (num == 7) // hộ thể
                {
                    ListOp.Add(new ItemOp() { IdOp = 42, NameOp = "1%" });
                    ListOp.Add(new ItemOp() { IdOp = 43, NameOp = "2%" });
                    ListOp.Add(new ItemOp() { IdOp = 44, NameOp = "3%" });
                    ListOp.Add(new ItemOp() { IdOp = 45, NameOp = "4%" });
                    ListOp.Add(new ItemOp() { IdOp = 46, NameOp = "5%" });
                }
            }
            return ListOp;
        }

        private List<ItemOp> CreateListTT()
        {
            var ListOp = new List<ItemOp>();
            ListOp.Add(new ItemOp() { IdOp = 0, NameOp = "No Options" });
            ListOp.Add(new ItemOp() { IdOp = 1, NameOp = "Hỏa Công" });
            ListOp.Add(new ItemOp() { IdOp = 2, NameOp = "Thủy Công" });
            ListOp.Add(new ItemOp() { IdOp = 3, NameOp = "Phong Công" });
            ListOp.Add(new ItemOp() { IdOp = 4, NameOp = "Nội Công" });
            ListOp.Add(new ItemOp() { IdOp = 5, NameOp = "Ngoại Công" });
            ListOp.Add(new ItemOp() { IdOp = 6, NameOp = "Độc Công" });
            return ListOp;
        }

        private List<ItemOp> CreateTypeTrangSuc()
        {
            var ListOp = new List<ItemOp>();
            ListOp.Add(new ItemOp() { IdOp = 0, NameOp = "NONE" });
            ListOp.Add(new ItemOp() { IdOp = 100000, NameOp = "Nhẫn" });
            ListOp.Add(new ItemOp() { IdOp = 200000, NameOp = "Dây chuyền" });
            ListOp.Add(new ItemOp() { IdOp = 300000, NameOp = "Khuyên" });
            return ListOp;
        }

        private static Players vplayer = null;


        private bool ValidateText()
        {
            if (cbType.SelectedIndex != 1 && cbType.SelectedIndex != 3)
            {
                if (string.IsNullOrEmpty(tbCuongHoa.Text))
                {
                    MessageBox.Show("Cường hóa không được để trống");
                    return false;
                }
                else
                {
                    try
                    {
                        int.Parse(tbCuongHoa.Text);
                    }
                    catch (Exception)
                    {
                        MessageBox.Show("Cường hóa Không hợp lệ. Vui lòng thiết lập lại");
                        return false;
                    }
                }
                if (string.IsNullOrEmpty(tbThuocTinh.Text))
                {
                    MessageBox.Show("Thuộc tính không được để trống");
                    return false;
                }
                else
                {
                    try
                    {
                        int.Parse(tbThuocTinh.Text);
                    }
                    catch (Exception)
                    {
                        MessageBox.Show("Thuộc tính Không hợp lệ. Vui lòng thiết lập lại");
                        return false;
                    }
                }
                if (string.IsNullOrEmpty(tbOption1.Text))
                {
                    MessageBox.Show("Option 1 không được để trống");
                    return false;
                }
                else
                {
                    try
                    {
                        int.Parse(tbOption1.Text);
                    }
                    catch (Exception)
                    {
                        MessageBox.Show("Option 1 Không hợp lệ. Vui lòng thiết lập lại");
                        return false;
                    }
                }
                if (string.IsNullOrEmpty(tbOption2.Text))
                {
                    MessageBox.Show("Option 2 không được để trống");
                    return false;
                }
                else
                {
                    try
                    {
                        int.Parse(tbOption2.Text);
                    }
                    catch (Exception)
                    {
                        MessageBox.Show("Option 2 Không hợp lệ. Vui lòng thiết lập lại");
                        return false;
                    }
                }
                if (string.IsNullOrEmpty(tbOption3.Text))
                {
                    MessageBox.Show("Option 3 không được để trống");
                    return false;
                }
                else
                {
                    try
                    {
                        int.Parse(tbOption3.Text);
                    }
                    catch (Exception)
                    {
                        MessageBox.Show("Option 3 Không hợp lệ. Vui lòng thiết lập lại");
                        return false;
                    }
                }
                if (string.IsNullOrEmpty(tbOption4.Text))
                {
                    MessageBox.Show("Option 4 không được để trống");
                    return false;
                }
                else
                {
                    try
                    {
                        int.Parse(tbOption4.Text);
                    }
                    catch (Exception)
                    {
                        MessageBox.Show("Option 4 Không hợp lệ. Vui lòng thiết lập lại");
                        return false;
                    }
                }

            }
            else if (cbType.SelectedIndex == 5)
            {
                if (string.IsNullOrEmpty(txtSLJew.Text))
                {
                    MessageBox.Show("Thuộc tính của Ngọc không được để trống");
                    return false;
                }
                else
                {
                    try
                    {
                        int.Parse(txtSLJew.Text);
                    }
                    catch (Exception)
                    {
                        MessageBox.Show("Thuộc tính của Ngọc Không hợp lệ. Vui lòng thiết lập lại");
                        return false;
                    }
                }
            }
            else if (cbType.SelectedIndex == 7)
            {
                if (string.IsNullOrEmpty(txtTTSoulTrung.Text))
                {
                    MessageBox.Show("Thuộc tính của Ngọc không được để trống");
                    return false;
                }
                else
                {
                    try
                    {
                        var inns = int.Parse(txtTTSoulTrung.Text);
                        GetMinMaxValueOfSould(inns, cboSoulTrung.SelectedIndex);
                    }
                    catch (Exception)
                    {
                        MessageBox.Show("Thuộc tính của Ngọc Không hợp lệ. Vui lòng thiết lập lại");
                        return false;
                    }
                }
            }
            else if (cbType.SelectedIndex == 8)
            {
                if (string.IsNullOrEmpty(txtTSUpgrade.Text))
                {
                    MessageBox.Show("Cấp độ cường hóa trang sức không được để trống");
                    return false;
                }
                else
                {
                    try
                    {
                        var inns = int.Parse(txtTSUpgrade.Text);
                    }
                    catch (Exception)
                    {
                        MessageBox.Show("Cấp độ cường hóa trang sức Không hợp lệ. Vui lòng thiết lập lại");
                        return false;
                    }
                }
            }



            if (string.IsNullOrEmpty(txtSL.Text))
            {
                MessageBox.Show("Số lượng không được để trống");
                return false;
            }
            else
            {
                try
                {
                    var ints = int.Parse(txtSL.Text);
                    if (ints <= 0)
                    {
                        MessageBox.Show("Số lượng Không được nhỏ hơn 1");
                        return false;
                    }
                }
                catch (Exception)
                {
                    MessageBox.Show("Số lượng Không hợp lệ. Vui lòng thiết lập lại");
                    return false;
                }
            }
            return true;
        }

        private bool GetMinMaxValueOfSould(int value, int type)
        {
            var arr = ("0,0").Split(new char[] { ';' });
            switch (type)
            {
                case 0:
                    arr = ("1,22").Split(new char[] { ';' });
                    break;
                case 1:
                    arr = ("23,51").Split(new char[] { ';' });
                    break;
                case 2:
                    arr = ("52,80").Split(new char[] { ';' });
                    break;
                case 3:
                    arr = ("81,99").Split(new char[] { ';' });
                    break;
            }

            if (value <= int.Parse(arr[0]) || value >= int.Parse(arr[1]))
            {
                MessageBox.Show(string.Format("Thuộc tính Không hợp lệ [{0} - {1}]. Vui lòng thiết lập lại", arr[0], arr[1]));
                return false;
            }
            return true;
        }


        private void ClearAttribute()
        {
            txtSL.Text = "0";
            chkSendAll.Checked = false;

        }


        //private void CreateInfoItem()
        //{
        //    try
        //    {
        //        var IdItem = this.tbIDItem.Enabled == true ? int.Parse(this.tbIDItem.Text.Trim()) : 0;
        //        var Valuesch = int.Parse(this.tbCuongHoa.Text);
        //        var Valuestt = int.Parse(this.tbThuocTinh.Text);
        //        var Values1 = int.Parse(this.tbOption1.Text);
        //        var Values2 = int.Parse(this.tbOption2.Text);
        //        var Values3 = int.Parse(this.tbOption3.Text);
        //        var Values4 = int.Parse(this.tbOption4.Text);
        //        var soluong = int.Parse(this.txtSL.Text);
        //        var magic1 = 0;
        //        var magic2 = 0;
        //        var magic3 = 0;
        //        var magic4 = 0;
        //        var thuoctinh = 0;
        //        var cuonghoa = 0;
        //        int vintLock = chkKhoa.Checked ? 1 : 0;
        //        if (this.cbOption1.SelectedIndex < 1)
        //        {
        //            magic1 = 0;
        //        }
        //        else
        //        {
        //            magic1 = int.Parse(this.cbOption1.SelectedValue.ToString() + Values1.ToString("D3"));
        //        }
        //        if (this.cbOption2.SelectedIndex < 1)
        //        {
        //            magic2 = 0;
        //        }
        //        else
        //        {
        //            magic2 = int.Parse(this.cbOption2.SelectedValue.ToString() + Values2.ToString("D3"));
        //        }
        //        if (this.cbOption3.SelectedIndex < 1)
        //        {
        //            magic3 = 0;
        //        }
        //        else
        //        {
        //            magic3 = int.Parse(this.cbOption3.SelectedValue.ToString() + Values3.ToString("D3"));
        //        }
        //        if (this.cbOption4.SelectedIndex < 1)
        //        {
        //            magic4 = 0;
        //        }
        //        else
        //        {
        //            magic4 = int.Parse(this.cbOption4.SelectedValue.ToString() + Values4.ToString("D3"));
        //        }
        //        if (this.cbThuocTinh.SelectedIndex < 1)
        //        {
        //            thuoctinh = 0;
        //        }
        //        else
        //        {
        //            thuoctinh = int.Parse(this.cbThuocTinh.SelectedValue.ToString());
        //        }
        //        string strChTT = "0";
        //        if (thuoctinh > 0)
        //        {
        //            strChTT = "100000" + thuoctinh + (int.Parse(tbThuocTinh.Text) - 1) + "00";
        //        }
        //        var strch = int.Parse(tbCuongHoa.Text).ToString("D2");
        //        switch (this.cbType.SelectedIndex)
        //        {
        //            case 0:
        //                {
        //                    cuonghoa = 0;
        //                    magic1 = 0;
        //                    magic2 = 0;
        //                    magic3 = 0;
        //                    magic4 = 0;
        //                    break;
        //                }
        //            case 1:
        //                {
        //                    cuonghoa = int.Parse("100000" + strch);
        //                    break;
        //                }
        //            case 2:
        //                {
        //                    cuonghoa = int.Parse("200000" + strch);
        //                    break;
        //                }
        //            case 3:
        //                {
        //                    cuonghoa = 1;
        //                    break;
        //                }
        //            case 4:
        //                {
        //                    break;
        //                }
        //            case 9:
        //                {
        //                    cuonghoa = int.Parse("400000" + strch);
        //                    break;
        //                }
        //            case 10:
        //                {
        //                    cuonghoa = int.Parse("1900000" + strch);
        //                    break;
        //                }
        //        }
        //        var hsd = int.Parse(txtHSD.Text) > 0 ? int.Parse(txtHSD.Text) : -1;
        //        ItmeClass Items = ItmeClass.GetItmeID(IdItem);
        //        YZ_EvGiftDetail ygz = new YZ_EvGiftDetail() { IdItem = IdItem, magic0 = 0, magic1 = 0, magic2 = 0, magic3 = 0, Lock = vintLock, CuongHoa = 0, HSD = hsd, ItemGop = false };

        //        if (Items == null)
        //        {
        //            MessageBox.Show("Mã item không tồn tại trong server!");
        //            return;
        //        }
        //        ygz.ItemGop = Items.FLD_SIDE == 1;
        //        int a = 0;
        //        switch (this.cbType.SelectedIndex)
        //        {
        //            case 0://Do trang

        //                break;
        //            case 5://Tạo hàn ngọc thạch, kim cương thạch

        //                var testmagic1 = int.Parse(cboJewelry.SelectedValue.ToString());
        //                if (int.TryParse(txtSLJew.Text, out a))
        //                {
        //                    testmagic1 += a;
        //                }
        //                else
        //                {
        //                    return;
        //                }
        //                ygz.CuongHoa = testmagic1;
        //                PrintYGZItem(ygz);
        //                break;
        //            case 6://Nhieet huyet thach Vo cong
        //                a = 0;
        //                var magic0NHT = int.Parse(txtIDVCNHT.Text);
        //                if (int.TryParse(txtSoKC.Text, out a))
        //                {
        //                    magic0NHT += a;
        //                }
        //                else
        //                {
        //                    return;
        //                }
        //                ygz.CuongHoa = magic0NHT;
        //                PrintYGZItem(ygz);
        //                break;
        //            case 7:
        //                var strTSUpgrade = cbxCHTrangSuc.SelectedValue.ToString() + (int.Parse(txtTSUpgrade.Text)).ToString("D2");
        //                ygz.CuongHoa = int.Parse(strTSUpgrade);
        //                ygz.magic0 = Items.FLD_MAGIC1;
        //                ygz.magic1 = Items.FLD_MAGIC2;
        //                ygz.magic2 = Items.FLD_MAGIC3;
        //                ygz.magic3 = Items.FLD_MAGIC4;
        //                PrintYGZItem(ygz);
        //                break;
        //            case 1:
        //                cuonghoa = cuonghoa + int.Parse(strChTT);
        //                if (strch.Equals("00"))
        //                {
        //                    cuonghoa = 0;
        //                }
        //                ygz.CuongHoa = cuonghoa;
        //                ygz.magic0 = magic1;
        //                ygz.magic1 = magic2;
        //                ygz.magic2 = magic3;
        //                ygz.magic3 = magic4;
        //                PrintYGZItem(ygz);
        //                break;
        //            case 2:
        //                cuonghoa = cuonghoa + int.Parse(strChTT);
        //                if (strch.Equals("00"))
        //                {
        //                    cuonghoa = 0;
        //                }
        //                ygz.CuongHoa = cuonghoa;
        //                ygz.magic0 = magic1;
        //                ygz.magic1 = magic2;
        //                ygz.magic2 = magic3;
        //                ygz.magic3 = magic4;
        //                PrintYGZItem(ygz);
        //                break;
        //            case 9:
        //                cuonghoa = cuonghoa + int.Parse(strChTT);
        //                if (strch.Equals("00"))
        //                {
        //                    cuonghoa = 0;
        //                }
        //                ygz.CuongHoa = cuonghoa;
        //                ygz.magic0 = magic1;
        //                ygz.magic1 = magic2;
        //                ygz.magic2 = magic3;
        //                ygz.magic3 = magic4;
        //                PrintYGZItem(ygz);
        //                break;
        //            case 10:
        //                cuonghoa = cuonghoa + int.Parse(strChTT);
        //                if (strch.Equals("00"))
        //                {
        //                    cuonghoa = 0;
        //                }
        //                ygz.CuongHoa = cuonghoa;
        //                ygz.magic0 = magic1;
        //                ygz.magic1 = magic2;
        //                ygz.magic2 = magic3;
        //                ygz.magic3 = magic4;
        //                PrintYGZItem(ygz);
        //                break;
        //            default:
        //                break;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show(ex.Message);
        //    }

        //}


        //private void PrintYGZItem(YZ_EvGiftDetail ygz)
        //{
        //    StringBuilder result = new StringBuilder();
        //    result.Append("Item_ID (IdItem): " + ygz.IdItem + Environment.NewLine);
        //    result.Append("Magic 1 (CuongHoa): " + ygz.CuongHoa + Environment.NewLine);
        //    result.Append("Magic 2 (magic0): " + ygz.magic0 + Environment.NewLine);
        //    result.Append("Magic 3 (magic1): " + ygz.magic1 + Environment.NewLine);
        //    result.Append("Magic 4 (magic2): " + ygz.magic2 + Environment.NewLine);
        //    result.Append("Magic 5 (magic3): " + ygz.magic3 + Environment.NewLine);
        //    result.Append("Khóa (=0: Không khóa - Lock): " + ygz.Lock + Environment.NewLine);
        //    result.Append("Hạn sử dụng: (=0 Vĩnh viễn -HSD): " + ygz.HSD + Environment.NewLine);
        //    result.Append("Item gộp vào 1 ô (ItemGop): " + ygz.ItemGop + Environment.NewLine);
        //    MessageBox.Show(result.ToString());
        //}

        private void SendItems(Players player)
        {
            int num = player.Find_Package_Empty(player);
            if (num < 0)
            {
                return;
            }

            var IdItem = this.tbIDItem.Enabled == true ? int.Parse(this.tbIDItem.Text.Trim()) : 0;
            var Valuesch = int.Parse(this.tbCuongHoa.Text);
            var Valuestt = int.Parse(this.tbThuocTinh.Text);
            var Values1 = int.Parse(this.tbOption1.Text);
            var Values2 = int.Parse(this.tbOption2.Text);
            var Values3 = int.Parse(this.tbOption3.Text);
            var Values4 = int.Parse(this.tbOption4.Text);
            var Values5 = int.Parse(this.tbTinhNgo.Text);
            var soluong = int.Parse(this.txtSL.Text);
            //var magic0 = 0;
            var magic1 = 0;
            var magic2 = 0;
            var magic3 = 0;
            var magic4 = 0;
            var tinhngo = 0;
            var trungcap = 0;
            var thuoctinh = 0;
            var cuonghoa = 0;
            int vintLock = chkKhoa.Checked ? 1 : 0;

            if (this.cbOption1.SelectedIndex < 1)
            {
                magic1 = 0;
            }
            else
            {
                magic1 = int.Parse(this.cbOption1.SelectedValue.ToString() + Values1.ToString("D3"));
            }
            if (this.cbOption2.SelectedIndex < 1)
            {
                magic2 = 0;
            }
            else
            {
                magic2 = int.Parse(this.cbOption2.SelectedValue.ToString() + Values2.ToString("D3"));
            }
            if (this.cbOption3.SelectedIndex < 1)
            {
                magic3 = 0;
            }
            else
            {
                magic3 = int.Parse(this.cbOption3.SelectedValue.ToString() + Values3.ToString("D3"));
            }
            if (this.cbOption4.SelectedIndex < 1)
            {
                magic4 = 0;
            }
            else
            {
                magic4 = int.Parse(this.cbOption4.SelectedValue.ToString() + Values4.ToString("D3"));
            }
            if (this.cbThuocTinh.SelectedIndex < 1)
            {
                thuoctinh = 0;
            }
            else
            {
                thuoctinh = int.Parse(this.cbThuocTinh.SelectedValue.ToString());
            }
            string strChTT = "0";
            if (thuoctinh > 0)
            {
                strChTT = "100000" + thuoctinh + (int.Parse(tbThuocTinh.Text) - 1) + "00";
            }
            var strch = int.Parse(tbCuongHoa.Text).ToString("D2");
            switch (this.cbType.SelectedIndex)
            {
                case 0:
                    {
                        cuonghoa = 0;
                        magic1 = 0;
                        magic2 = 0;
                        magic3 = 0;
                        magic4 = 0;
                        break;
                    }
                case 1:
                    {
                        cuonghoa = int.Parse("100000" + strch);
                        trungcap = int.Parse(this.cbOpTrungCap.SelectedValue.ToString());
                        if (Values5 >= 10)
                        {
                            tinhngo = 10;
                        }
                        else
                        {
                            tinhngo = Values5;
                        }
                        break;
                    }
                case 2:
                    {
                        cuonghoa = int.Parse("200000" + strch);
                        trungcap = int.Parse(this.cbOpTrungCap.SelectedValue.ToString());
                        if (Values5 >= 10)
                        {
                            tinhngo = 10;
                        }
                        else
                        {
                            tinhngo = Values5;
                        }
                        break;
                    }
                case 3:
                    {
                        cuonghoa = 1;
                        break;
                    }
                case 4:
                    {
                        break;
                    }
                case 9:
                    {
                        cuonghoa = int.Parse("400000" + strch);
                        break;
                    }
                case 10:
                    {
                        cuonghoa = int.Parse("1900000" + strch);
                        magic1 = int.Parse(cbTHPet.SelectedValue.ToString());
                        break;
                    }
            }

            if (vplayer != null)
            {
                var hsd = int.Parse(txtHSD.Text) > 0 ? int.Parse(txtHSD.Text) : -1;
                if (this.cbType.SelectedIndex == 0)//do trang
                {
                    if (soluong > 1)//do khong gop
                    {
                        for (int i = 0; i < soluong; i++)
                        {
                            player.AddItemOptions(IdItem, num, 1, cuonghoa, magic1, magic2, magic3, magic4, 0, 0, 0, vintLock, hsd);
                            num = player.Find_Package_Empty(player);
                            if (num < 0)
                            {
                                player.GameMessage("Khong con cho trong!", 10, "GameMessage");
                                break;
                            }
                        }

                    }
                    else if (soluong == 1)
                    {
                        player.AddItemOptions(IdItem, num, 1, cuonghoa, magic1, magic2, magic3, magic4, 0, 0, 0, vintLock, hsd);
                    }
                    string textlog = DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss") + "Tool Create Item: ";
                    textlog = textlog + ' ' + string.Format("Send User {0}, Itemid {1}, So luong {2}", player.UserName, IdItem, soluong);
                    //logo.gmtools(textlog, player.GM模式);
                }
                else if (this.cbType.SelectedIndex == 3)//do trong shop
                {
                    ItmeClass Items = ItmeClass.GetItmeID(IdItem);
                    if (Items != null)
                    {
                        var itemamount = Items.FLD_WEIGHT;
                        var testmagic1 = Items.FLD_MAGIC1;
                        var testmagic2 = Items.FLD_MAGIC2;
                        var testmagic3 = Items.FLD_MAGIC3;
                        var testmagic4 = Items.FLD_MAGIC4;
                        if (soluong > 1 && Items.FLD_SIDE != 1)//do khong gop
                        {
                            for (int i = 0; i < soluong; i++)
                            {
                                player.AddItemOptions(IdItem, num, 1, Items.FLD_MAGIC0, testmagic1, testmagic2, testmagic3, testmagic4, 0, 0, 0, vintLock, hsd);
                                num = player.Find_Package_Empty(player);
                                if (num < 0)
                                {
                                    player.GameMessage("Khong con cho trong!", 10, "GameMessage");
                                    break;
                                }
                            }
                        }
                        else
                        {
                            player.AddItemOptions(IdItem, num, soluong, Items.FLD_MAGIC0, testmagic1, testmagic2, testmagic3, testmagic4, 0, 0, 0, vintLock, hsd);
                        }

                        string textlog = DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss") + "Tool Create Item: ";
                        textlog = textlog + ' ' + string.Format("Send User {0}, Itemid {1}, So luong {2}", player.UserName, IdItem, soluong);
                        //logo.gmtools(textlog, player.GM模式);
                    }
                }
                else if (this.cbType.SelectedIndex == 4)
                {//Máu sâm siêu thị
                    ItmeClass Items = ItmeClass.GetItmeID(IdItem);
                    if (Items != null)
                    {
                        int a = 0;
                        var testmagic1 = 1110000000;
                        if (int.TryParse(txtSLMau.Text, out a))
                        {
                            testmagic1 += a;
                        }
                        //var itemamount = Items.FLD_WEIGHT;
                        if (soluong > 1 && Items.FLD_SIDE != 1)//do khong gop
                        {
                            for (int i = 0; i < soluong; i++)
                            {
                                player.AddItemOptions(IdItem, num, 1, Items.FLD_MAGIC0, testmagic1, 0, 0, 0, 0, 0, 0, vintLock, hsd);
                                num = player.Find_Package_Empty(player);
                                if (num < 0)
                                {
                                    player.GameMessage("Khong con cho trong!", 10, "GameMessage");
                                    break;
                                }
                            }
                        }
                        else
                        {
                            player.AddItemOptions(IdItem, num, soluong, Items.FLD_MAGIC0, testmagic1, 0, 0, 0, 0, 0, 0, vintLock, hsd);
                        }

                        string textlog = DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss") + "Tool Create Item: ";
                        textlog = textlog + ' ' + string.Format("Send User {0}, Itemid {1}, So luong {2}", player.UserName, IdItem, soluong);
                        //logo.gmtools(textlog, player.GM模式);
                    }
                }
                else if (this.cbType.SelectedIndex == 5)
                {//Han ngoc thach, Kim cuong thach
                    ItmeClass Items = ItmeClass.GetItmeID(IdItem);
                    if (Items != null)
                    {
                        int a = 0;
                        var testmagic1 = int.Parse(cboJewelry.SelectedValue.ToString());
                        if (int.TryParse(txtSLJew.Text, out a))
                        {
                            testmagic1 += a;
                        }
                        else
                        {
                            return;
                        }
                        if (soluong > 1 && Items.FLD_SIDE != 1)//do khong gop
                        {
                            for (int i = 0; i < soluong; i++)
                            {
                                player.AddItemOptions(IdItem, num, 1, testmagic1, 0, 0, 0, 0, 0, 0, 0, vintLock, hsd);
                                num = player.Find_Package_Empty(player);
                                if (num < 0)
                                {
                                    player.GameMessage("Khong con cho trong!", 10, "GameMessage");
                                    break;
                                }
                            }
                        }
                        else
                        {
                            player.AddItemOptions(IdItem, num, soluong, testmagic1, 0, 0, 0, 0, 0, 0, 0, vintLock, hsd);
                        }

                        string textlog = DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss") + "Tool Create Item: ";
                        textlog = textlog + ' ' + string.Format("Send User {0}, Itemid {1}, So luong {2}", player.UserName, IdItem, soluong);
                        //logo.gmtools(textlog, player.GM模式);
                    }
                }
                else if (this.cbType.SelectedIndex == 11)
                {//thuộc tính thạch
                    ItmeClass Items = ItmeClass.GetItmeID(IdItem);
                    if (Items != null)
                    {
                        var testmagic1 = int.Parse(cboJewelry.SelectedValue.ToString());
                        if (soluong > 1 && Items.FLD_SIDE != 1)//do khong gop
                        {
                            for (int i = 0; i < soluong; i++)
                            {
                                player.AddItemOptions(IdItem, num, 1, testmagic1, 0, 0, 0, 0, 0, 0, 0, vintLock, hsd);
                                num = player.Find_Package_Empty(player);
                                if (num < 0)
                                {
                                    player.GameMessage("Khong con cho trong!", 10, "GameMessage");
                                    break;
                                }
                            }
                        }
                        else
                        {
                            player.AddItemOptions(IdItem, num, soluong, testmagic1, 0, 0, 0, 0, 0, 0, 0, vintLock, hsd);
                        }

                        string textlog = DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss") + "Tool Create Item: ";
                        textlog = textlog + ' ' + string.Format("Send User {0}, Itemid {1}, So luong {2}", player.UserName, IdItem, soluong);
                        //logo.gmtools(textlog, player.GM模式);
                    }
                }
                else if (this.cbType.SelectedIndex == 6)
                {//Nhieet huyet thach Vo cong
                    int a = 0;
                    var magic0NHT = int.Parse(txtIDVCNHT.Text);
                    if (int.TryParse(txtSoKC.Text, out a))
                    {
                        magic0NHT += a;
                    }
                    else
                    {
                        return;
                    }
                    for (int i = 0; i < soluong; i++)
                    {
                        player.AddItemOptions(IdItem, num, 1, magic0NHT, 0, 0, 0, 0, 0, 0, 0, vintLock, hsd);
                        num = player.Find_Package_Empty(player);
                        if (num < 0)
                        {
                            player.GameMessage("Khong con cho trong!", 10, "GameMessage");
                            break;
                        }

                    }
                    string textlog = DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss") + "Tool Create Item: ";
                    textlog = textlog + ' ' + string.Format("Send User {0}, Itemid {1}, So luong {2}", player.UserName, IdItem, soluong);
                    //logo.gmtools(textlog, player.GM模式);
                }
                else if (this.cbType.SelectedIndex == 7)
                {//Ky ngoc thach
                    var souldTrung = int.Parse(txtTTSoulTrung.Text);
                    for (int i = 0; i < soluong; i++)
                    {
                        player.AddItemOptions(int.Parse(cboSoulTrung.SelectedValue.ToString()), num, 1, souldTrung, 0, 0, 0, 0, 0, 0, 0, vintLock, hsd);
                        num = player.Find_Package_Empty(player);
                        if (num < 0)
                        {
                            player.GameMessage("Khong con cho trong!", 10, "GameMessage");
                            break;
                        }

                    }
                    string textlog = DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss") + "Tool Create Item: ";
                    textlog = textlog + ' ' + string.Format("Send User {0}, Itemid {1}, So luong {2}", player.UserName, IdItem, soluong);
                    //logo.gmtools(textlog, player.GM模式);
                }
                else if (this.cbType.SelectedIndex == 8)
                {//Trang suc cuong hoa
                    var strTSUpgrade = cbxCHTrangSuc.SelectedValue.ToString() + (int.Parse(txtTSUpgrade.Text)).ToString("D2");
                    ItmeClass Items = ItmeClass.GetItmeID(IdItem);
                    if (Items != null)
                    {
                        var itemamount = Items.FLD_WEIGHT;
                        var testmagic1 = Items.FLD_MAGIC1;
                        var testmagic2 = Items.FLD_MAGIC2;
                        var testmagic3 = Items.FLD_MAGIC3;
                        var testmagic4 = Items.FLD_MAGIC4;
                        if (soluong > 1 && Items.FLD_SIDE != 1)//do khong gop
                        {
                            for (int i = 0; i < soluong; i++)
                            {
                                player.AddItemOptions(IdItem, num, 1, int.Parse(strTSUpgrade), testmagic1, testmagic2, testmagic3, testmagic4, 0, 0, 0, vintLock, hsd);
                                num = player.Find_Package_Empty(player);
                                if (num < 0)
                                {
                                    player.GameMessage("Khong con cho trong!", 10, "GameMessage");
                                    break;
                                }
                            }
                        }
                        else
                        {
                            player.AddItemOptions(IdItem, num, soluong, int.Parse(strTSUpgrade), testmagic1, testmagic2, testmagic3, testmagic4, 0, 0, 0, vintLock, hsd);
                        }

                        string textlog = DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss") + "Tool Create Item: ";
                        textlog = textlog + ' ' + string.Format("Send User {0}, Itemid {1}, So luong {2}", player.UserName, IdItem, soluong);
                        //logo.gmtools(textlog, player.GM模式);
                    }

                }
                else
                {
                    //var magic_op0 = thuoctinh + cuonghoa + (Valuestt >= 10 ? Valuestt = 9 : Valuestt) * 100;
                    if (this.cbType.SelectedIndex == 1 || this.cbType.SelectedIndex == 2)
                    {
                        cuonghoa = cuonghoa + int.Parse(strChTT);
                    }
                    if (strch.Equals("00"))
                    {
                        cuonghoa = 0;
                    }
                    if (soluong > 1)//do khong gop
                    {
                        for (int i = 0; i < soluong; i++)
                        {
                            player.AddItemOptions(IdItem, num, 1, cuonghoa, magic1, magic2, magic3, magic4, tinhngo, trungcap, 0, vintLock, hsd);
                            num = player.Find_Package_Empty(player);
                            if (num < 0)
                            {
                                player.GameMessage("Khong con cho trong!", 10, "GameMessage");
                                break;
                            }
                        }
                    }
                    else if (soluong == 1)
                    {
                        player.AddItemOptions(IdItem, num, 1, cuonghoa, magic1, magic2, magic3, magic4, tinhngo, trungcap, 0, vintLock, hsd);
                    }
                    string textlog = DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss") + "Tool Create Item: ";
                    textlog = textlog + ' ' + string.Format(@"Send User {0}, Itemid {1}, So luong {2}, cuong hoa {3}, option 1 {4},
                        option 2 {5}, option3 {6}, option4 {7}, Lock {8}, han {8}",
                        player.UserName, IdItem, soluong, cuonghoa, magic1, magic2, magic3, magic4, vintLock, hsd);
                    //logo.gmtools(textlog, player.GM模式);
                }
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        //private void chkSendAll_CheckedChanged(object sender, EventArgs e)
        //{
        //    grbOnline.Enabled = chkSendAll.Checked;
        //    rdbAll.Checked = true;
        //}


        private void btnVipSetting_Click(object sender, EventArgs e)
        {
            if (ValidateBoiCanh())
            {
             
            }
        }

        private bool ValidateBoiCanh()
        {
            return true;
        }

        private bool CheckNumber(string text)
        {
            if (string.IsNullOrEmpty(text.Trim()))
            {
                return false;
            }
            try
            {
                if (int.Parse(text.Trim()) >= 0)
                {
                    return true;
                }
            }
            catch (Exception)
            {
                return false;
            }
            return false;
        }


        public void ZodiacSetVipName(Players p_Player, int type, int value, byte[] color1, byte[] color2)
        {
          
        }

        //private void btnVipDelete_Click(object sender, EventArgs e)
        //{
        //    BoiCanhDAO dao = new BoiCanhDAO();
        //    vplayer.GameMessage("YGZodiac: Bôìi caÒnh NickName cuÒa baòn ðaÞ hêìt haòn!", 10, "GameServer");
        //    //ZodiacSetVipName(vplayer, 2, 0, BitConverter.GetBytes(-1), BitConverter.GetBytes(-1));
        //    dao.DeleteBoiCanh(vplayer);
        //}

        private void tbIDItem_TextChanged_1(object sender, EventArgs e)
        {
            if (tbIDItem.Text.Trim().Length > 0)
            {
                try
                {
                    ptbItem.Image = Image.FromFile(Application.StartupPath + "\\items\\" + tbIDItem.Text.Trim() + ".jpg");
                }
                catch (Exception)
                {

                }

            }
        }

        private void cbType_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            switch (cbType.SelectedIndex)
            {
                case 1:
                    grpNgoc.Enabled = false;
                    grbTTCH.Enabled = true;
                    grbMauSt.Enabled = false;
                    grbNHT.Enabled = false;
                    gtbSoulTrung.Enabled = false;
                    tbIDItem.Enabled = true;
                    grbCHTrangSuc.Enabled = false;
                    groupTHPet.Enabled = false;
                    cbThuocTinh.Enabled = true; tbThuocTinh.Enabled = true;
                    cbOption1.Enabled = true; tbOption1.Enabled = true;
                    cbOption2.Enabled = true; tbOption2.Enabled = true;
                    cbOption3.Enabled = true; tbOption3.Enabled = true;
                    cbOption4.Enabled = true; tbOption4.Enabled = true;
                    tboxTinhNgo.Enabled = true; tbTinhNgo.Enabled = true;
                    cbTrungCap.Enabled = true; cbOpTrungCap.Enabled = true;
                    this.cbTrungCap.DataSource = CreateTrungCap(1);
                    this.cbTrungCap.DisplayMember = "NameOp";
                    this.cbTrungCap.ValueMember = "IdOp";
                    this.cbTrungCap.SelectedIndex = 0;
                    break;
                case 2:
                    grpNgoc.Enabled = false;
                    grbTTCH.Enabled = true;
                    grbMauSt.Enabled = false;
                    grbNHT.Enabled = false;
                    gtbSoulTrung.Enabled = false;
                    tbIDItem.Enabled = true;
                    grbCHTrangSuc.Enabled = false;
                    groupTHPet.Enabled = false;
                    cbThuocTinh.Enabled = true; tbThuocTinh.Enabled = true;
                    cbOption1.Enabled = true; tbOption1.Enabled = true;
                    cbOption2.Enabled = true; tbOption2.Enabled = true;
                    cbOption3.Enabled = true; tbOption3.Enabled = true;
                    cbOption4.Enabled = true; tbOption4.Enabled = true;
                    tboxTinhNgo.Enabled = true; tbTinhNgo.Enabled = true;
                    cbTrungCap.Enabled = true; cbOpTrungCap.Enabled = true;
                    this.cbTrungCap.DataSource = CreateTrungCap(2);
                    this.cbTrungCap.DisplayMember = "NameOp";
                    this.cbTrungCap.ValueMember = "IdOp";
                    this.cbTrungCap.SelectedIndex = 0;
                    break;
                case 4:
                    grbTTCH.Enabled = false;
                    grpNgoc.Enabled = false;
                    grbMauSt.Enabled = true;
                    grbNHT.Enabled = false;
                    gtbSoulTrung.Enabled = false;
                    tbIDItem.Enabled = true;
                    grbCHTrangSuc.Enabled = false;
                    groupTHPet.Enabled = false;
                    break;
                case 5:
                    grpNgoc.Enabled = true;
                    grbTTCH.Enabled = false;
                    grbMauSt.Enabled = false;
                    grbNHT.Enabled = false;
                    gtbSoulTrung.Enabled = false;
                    tbIDItem.Enabled = true;
                    grbCHTrangSuc.Enabled = false;
                    groupTHPet.Enabled = false;
                    txtSLJew.Enabled = true;
                    this.cboJewelry.DataSource = CreateListJewelry();
                    this.cboJewelry.DisplayMember = "NameOp";
                    this.cboJewelry.ValueMember = "IdOp";
                    this.cboJewelry.SelectedIndex = 0;
                    break;
                case 11:
                    grpNgoc.Enabled = true;
                    grbTTCH.Enabled = false;
                    grbMauSt.Enabled = false;
                    grbNHT.Enabled = false;
                    gtbSoulTrung.Enabled = false;
                    tbIDItem.Enabled = true;
                    grbCHTrangSuc.Enabled = false;
                    groupTHPet.Enabled = false;
                    txtSLJew.Enabled = false;
                    this.cboJewelry.DataSource = CreateListJewelry();
                    this.cboJewelry.DisplayMember = "NameOp";
                    this.cboJewelry.ValueMember = "IdOp";
                    this.cboJewelry.SelectedIndex = 0;
                    break;
                case 6:
                    grpNgoc.Enabled = true;
                    grbTTCH.Enabled = false;
                    grbMauSt.Enabled = false;
                    grbNHT.Enabled = true;
                    gtbSoulTrung.Enabled = false;
                    tbIDItem.Enabled = true;
                    grbCHTrangSuc.Enabled = false;
                    groupTHPet.Enabled = false;
                    break;
                case 7:
                    grpNgoc.Enabled = false;
                    grbTTCH.Enabled = false;
                    grbMauSt.Enabled = false;
                    grbNHT.Enabled = false;
                    gtbSoulTrung.Enabled = true;
                    tbIDItem.Enabled = false;
                    grbCHTrangSuc.Enabled = false;
                    groupTHPet.Enabled = false;
                    break;
                case 8:
                    grpNgoc.Enabled = false;
                    grbTTCH.Enabled = false;
                    grbMauSt.Enabled = false;
                    grbNHT.Enabled = false;
                    gtbSoulTrung.Enabled = false;
                    tbIDItem.Enabled = false;
                    grbCHTrangSuc.Enabled = true;
                    groupTHPet.Enabled = false;
                    break;
                case 9:
                    grpNgoc.Enabled = false;
                    grbTTCH.Enabled = true;
                    cbThuocTinh.Enabled = false; tbThuocTinh.Enabled = false;
                    cbOption1.Enabled = true; tbOption1.Enabled = true;
                    cbOption2.Enabled = true; tbOption2.Enabled = true;
                    cbOption3.Enabled = true; tbOption3.Enabled = true;
                    cbOption4.Enabled = true; tbOption4.Enabled = true;
                    tboxTinhNgo.Enabled = false; tbTinhNgo.Enabled = false;
                    cbTrungCap.Enabled = false; cbOpTrungCap.Enabled = false;
                    grbMauSt.Enabled = false;
                    grbNHT.Enabled = false;
                    gtbSoulTrung.Enabled = false;
                    tbIDItem.Enabled = true;
                    grbCHTrangSuc.Enabled = false;
                    groupTHPet.Enabled = false;
                    break;
                case 10:
                    grpNgoc.Enabled = false;
                    grbTTCH.Enabled = true;
                    cbThuocTinh.Enabled = false; tbThuocTinh.Enabled = false;
                    cbOption1.Enabled = false; tbOption1.Enabled = false;
                    cbOption2.Enabled = false; tbOption2.Enabled = false;
                    cbOption3.Enabled = false; tbOption3.Enabled = false;
                    cbOption4.Enabled = false; tbOption4.Enabled = false;
                    tboxTinhNgo.Enabled = false; tbTinhNgo.Enabled = false;
                    cbTrungCap.Enabled = false; cbOpTrungCap.Enabled = false;
                    grbMauSt.Enabled = false;
                    grbNHT.Enabled = false;
                    gtbSoulTrung.Enabled = false;
                    tbIDItem.Enabled = true;
                    grbCHTrangSuc.Enabled = false;
                    groupTHPet.Enabled = true;
                    break;
                default:
                    grbTTCH.Enabled = false;
                    grbMauSt.Enabled = false;
                    grpNgoc.Enabled = false;
                    grbNHT.Enabled = false;
                    gtbSoulTrung.Enabled = false;
                    tbIDItem.Enabled = true;
                    grbCHTrangSuc.Enabled = false;
                    groupTHPet.Enabled = false;
                    break;
            }
        }

        private void cbTrungCap_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (cbTrungCap.SelectedIndex)
            {
                case 0:
                    this.cbOpTrungCap.DataSource = CreateOpTrungCap(0);
                    this.cbOpTrungCap.DisplayMember = "NameOp";
                    this.cbOpTrungCap.ValueMember = "IdOp";
                    this.cbOpTrungCap.SelectedIndex = 0;
                    break;
                case 1:
                    this.cbOpTrungCap.DataSource = CreateOpTrungCap(1);
                    this.cbOpTrungCap.DisplayMember = "NameOp";
                    this.cbOpTrungCap.ValueMember = "IdOp";
                    this.cbOpTrungCap.SelectedIndex = 0;
                    break;
                case 2:
                    this.cbOpTrungCap.DataSource = CreateOpTrungCap(2);
                    this.cbOpTrungCap.DisplayMember = "NameOp";
                    this.cbOpTrungCap.ValueMember = "IdOp";
                    this.cbOpTrungCap.SelectedIndex = 0;
                    break;
                case 3:
                    this.cbOpTrungCap.DataSource = CreateOpTrungCap(3);
                    this.cbOpTrungCap.DisplayMember = "NameOp";
                    this.cbOpTrungCap.ValueMember = "IdOp";
                    this.cbOpTrungCap.SelectedIndex = 0;
                    break;
                case 4:
                    this.cbOpTrungCap.DataSource = CreateOpTrungCap(4);
                    this.cbOpTrungCap.DisplayMember = "NameOp";
                    this.cbOpTrungCap.ValueMember = "IdOp";
                    this.cbOpTrungCap.SelectedIndex = 0;
                    break;
                case 5:
                    this.cbOpTrungCap.DataSource = CreateOpTrungCap(5);
                    this.cbOpTrungCap.DisplayMember = "NameOp";
                    this.cbOpTrungCap.ValueMember = "IdOp";
                    this.cbOpTrungCap.SelectedIndex = 0;
                    break;
                case 6:
                    this.cbOpTrungCap.DataSource = CreateOpTrungCap(6);
                    this.cbOpTrungCap.DisplayMember = "NameOp";
                    this.cbOpTrungCap.ValueMember = "IdOp";
                    this.cbOpTrungCap.SelectedIndex = 0;
                    break;
                case 7:
                    this.cbOpTrungCap.DataSource = CreateOpTrungCap(7);
                    this.cbOpTrungCap.DisplayMember = "NameOp";
                    this.cbOpTrungCap.ValueMember = "IdOp";
                    this.cbOpTrungCap.SelectedIndex = 0;
                    break;
                case 8:
                    this.cbOpTrungCap.DataSource = CreateOpTrungCap(8);
                    this.cbOpTrungCap.DisplayMember = "NameOp";
                    this.cbOpTrungCap.ValueMember = "IdOp";
                    this.cbOpTrungCap.SelectedIndex = 0;
                    break;
                case 9:
                    this.cbOpTrungCap.DataSource = CreateOpTrungCap(9);
                    this.cbOpTrungCap.DisplayMember = "NameOp";
                    this.cbOpTrungCap.ValueMember = "IdOp";
                    this.cbOpTrungCap.SelectedIndex = 0;
                    break;
                case 10:
                    this.cbOpTrungCap.DataSource = CreateOpTrungCap(10);
                    this.cbOpTrungCap.DisplayMember = "NameOp";
                    this.cbOpTrungCap.ValueMember = "IdOp";
                    this.cbOpTrungCap.SelectedIndex = 0;
                    break;
                case 11:
                    this.cbOpTrungCap.DataSource = CreateOpTrungCap(11);
                    this.cbOpTrungCap.DisplayMember = "NameOp";
                    this.cbOpTrungCap.ValueMember = "IdOp";
                    this.cbOpTrungCap.SelectedIndex = 0;
                    break;
            }
        }

        private void lblShowKC_LinkClicked_1(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowKC frm = new frmShowKC();
            frm.Show();
        }

        private void linkLabel1_LinkClicked_1(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string strShow = "========Thuộc tính Trung cấp kỳ ngọc thạch=============";
            strShow += Environment.NewLine + "27    Phục cừu    5%  Vũ khí";
            strShow += Environment.NewLine + "30    Hấp hồn    3%  Vũ khí";
            strShow += Environment.NewLine + "33    Kỳ duyên    3%  Vũ khí";
            strShow += Environment.NewLine + "36    Phẫn nộ    3%  Vũ khí";
            strShow += Environment.NewLine + "41    Di tinh    5%  Áo giáp";
            strShow += Environment.NewLine + "46    Hộ thể    5%  Áo giáp";
            strShow += Environment.NewLine + "51    Hỗn Nguyên    5%  Áo giáp";
            strShow += Environment.NewLine + "==========Thuộc tính Hạ cấp kỳ ngọc thạch=========";
            strShow += Environment.NewLine + "5     Tâm      5%";
            strShow += Environment.NewLine + "10     Khí      5%";
            strShow += Environment.NewLine + "15     Thể      5%";
            strShow += Environment.NewLine + "20     Hồn      1%";
            strShow += Environment.NewLine + "21     Tỉnh ngộ cấp      +1";
            strShow += Environment.NewLine + "22     Tỉnh ngộ cấp      +2";
            MessageBox.Show(strShow);
        }

        private void chkSendAll_CheckedChanged_1(object sender, EventArgs e)
        {
            grbOnline.Enabled = chkSendAll.Checked;
            rdbAll.Checked = true;
        }

        private void btAdd_Click_1(object sender, EventArgs e)
        {
            if (ValidateText())
            {
                try
                {
                    if (chkSendAll.Checked)
                    {
                        if (rdbAll.Checked)
                        {
                            if (MessageBox.Show("Bạn có muốn tặng quà cho TOÀN BỘ NGƯỜI CHƠI HAY KHÔNG?", "THÔNG BÁO", MessageBoxButtons.YesNo, MessageBoxIcon.Error) == DialogResult.Yes)
                            {
                                foreach (var item in World.allConnectedChars.Values)
                                {
                                    SendItems(item);
                                    item.GameMessage("Ban da nhan duoc phan qua bi an tu GM. Hay kiem tra tui do!", 10, "GameServer");
                                }
                                MessageBox.Show("Gửi quà cho Tất cả người chơi đang online thành công!");
                            }
                        }
                        else if (rdbAllChinh.Checked)
                        {
                            if (MessageBox.Show("Bạn có muốn tặng quà cho TOÀN BỘ CHÍNH PHÁI KHÔNG?", "THÔNG BÁO", MessageBoxButtons.YesNo, MessageBoxIcon.Error) == DialogResult.Yes)
                            {
                                foreach (var playeri in World.allConnectedChars.Values)
                                {
                                    if (playeri.Player_Zx == 1)
                                    {
                                        SendItems(playeri);
                                        playeri.GameMessage("Ban da nhan duoc phan qua bi an tu GM. Hay kiem tra tui do!", 10, "GameServer");
                                    }
                                }

                                MessageBox.Show("Gửi quà cho Tất cả người chơi chính phái đang online thành công!");
                            }
                        }
                        else if (rdbAllTa.Checked)
                        {
                            if (MessageBox.Show("Bạn có muốn tặng quà cho TOÀN BỘ TÀ PHÁI KHÔNG?", "THÔNG BÁO", MessageBoxButtons.YesNo, MessageBoxIcon.Error) == DialogResult.Yes)
                            {
                                foreach (var playeri in World.allConnectedChars.Values)
                                {
                                    if (playeri.Player_Zx == 2)
                                    {
                                        SendItems(playeri);
                                        playeri.GameMessage("Ban da nhan duoc phan qua bi an tu GM. Hay kiem tra tui do!", 10, "GameServer");
                                    }
                                }
                                MessageBox.Show("Gửi quà cho Tất cả người chơi tà phái đang online thành công!");
                            }
                        }
                    }
                    else
                    {
                        if (MessageBox.Show(string.Format("Bạn có muốn tặng quà cho người chơi {0}?", vplayer.UserName), "THÔNG BÁO", MessageBoxButtons.YesNo, MessageBoxIcon.Error) == DialogResult.Yes)
                        {
                            SendItems(vplayer);
                            vplayer.GameMessage("Ban da nhan duoc phan qua bi an tu GM. Hay kiem tra tui do!", 10, "GameServer");
                        }
                    }
                    ClearAttribute();
                }
                catch
                {
                    //logo.BugTxtLog("Create Items Error: " + ex.ToString());
                }
            }
        }

        private void cbNameNpc_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            foreach (var item in World.allConnectedChars.Values)
            {
                if (item.UserName.Equals(cbNameNpc.SelectedValue))
                {
                    vplayer = item;
                    LoadUserInfo();
                    HamTaoTuiDoPhu();
                    HamTaoTuiDoChinh();
                    HamTaoClick();
                    break;
                }
            };
        }

        private void btnGetInfo_Click(object sender, EventArgs e)
        {
            //CreateInfoItem();
        }


        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
          
        }

        private void LoadGrid()
        {

          
        }

        private void txtBoiCanh_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void label31_Click(object sender, EventArgs e)
        {

        }

        private void tabOne_Click(object sender, EventArgs e)
        {

        }

        // Form thông tin nhân vật và item.

        void LoadUserInfo()
        {
            txtName.Text = vplayer.UserName;
            txtLevel.Text = vplayer.Player_Level.ToString();
            string Job = "";
            switch (vplayer.Player_Job)
            {
                case 1:
                    Job = "Đao Khách";
                    break;
                case 2:
                    Job = "Kiếm Khách";
                    break;
                case 3:
                    Job = "Thương Khách";
                    break;
                case 4:
                    Job = "Cung Thủ";
                    break;
                case 5:
                    Job = "Đại Phu";
                    break;
                case 6:
                    Job = "Thích Khách";
                    break;
                case 7:
                    Job = "Cầm Sư";
                    break;
                case 8:
                    Job = "Hàn Bảo Quân";
                    break;
                case 9:
                    Job = "Đàm Hoa Liên";
                    break;
                case 10:
                    Job = "Quyền Sư";
                    break;
                case 11:
                    Job = "Diệu yến";
                    break;
                case 12:
                    Job = "Tử Hào";
                    break;
                case 13:
                    Job = "Thần Nữ";
                    break;
            }
            txtHePhai.Text = Job;
            string Zx = "";
            switch (vplayer.Player_Zx)
            {
                case 1:
                    Zx = "Chính";
                    break;

                case 2:
                    Zx = "Tà";
                    break;

                default:
                    Zx = "Không";
                    break;
            }
            txtTheLuc.Text = Zx;
            txtJobLv.Text = vplayer.Player_Job_leve.ToString();
            txtMoney.Text = vplayer.Player_Money.ToString("D3");
            txtVoHuan.Text = vplayer.Player_WuXun.ToString("D3");
            txtCash.Text = vplayer.FLD_RXPIONT.ToString("D3");
            //LoadInventor_NTC();
        }
        private void LoadInventor_NTC()
        {
            for (int i = 0; i < 6; i++)
            {
                LoadItem_ngungthanchau(i);
            }
        }
        private void LoadItem_ngungthanchau(int index)
        {
            if (GetItemID_NTC(index, 0) > 0)
            {
                switch (index)
                {
                    case 0:
                        picture_NTC1.Visible = true;
                        picture_NTC1.Image = GetItemImage_NTC(index);
                        break;
                    case 1:
                        picture_NTC2.Visible = true;
                        picture_NTC2.Image = GetItemImage_NTC(index);
                        break;
                    case 2:
                        picture_NTC3.Visible = true;
                        picture_NTC3.Image = GetItemImage_NTC(index);
                        break;
                    case 3:
                        picture_NTC4.Visible = true;
                        picture_NTC4.Image = GetItemImage_NTC(index);
                        break;
                    case 4:
                        picture_NTC5.Visible = true;
                        picture_NTC5.Image = GetItemImage_NTC(index);
                        break;
                    case 5:
                        picture_NTC6.Visible = true;
                        picture_NTC6.Image = GetItemImage_NTC(index);
                        break;
                }
            }
            else
            {
                switch (index)
                {
                    case 0:
                        picture_NTC1.Visible = false;
                        break;
                    case 1:
                        picture_NTC2.Visible = false;
                        break;
                    case 2:
                        picture_NTC3.Visible = false;
                        break;
                    case 3:
                        picture_NTC4.Visible = false;
                        break;
                    case 4:
                        picture_NTC5.Visible = false;
                        break;
                    case 5:
                        picture_NTC6.Visible = false;
                        break;
                }
            }
        }
        private Image GetItemImage_NTC(int index)
        {
            int ItemID = GetItemID_NTC(index, 0);
            if (File.Exists(string.Format(@"Items\{0}.jpg", ItemID)))
            {
                return Image.FromFile(string.Format(@"Items\{0}.jpg", ItemID));
            }
            return null;
        }
        private int GetItemID_NTC(int index, int type)
        {
            if (type == 0)
            {
                return Convert.ToInt32(vplayer.Item_NTC[index].Get物品ID);
            }
            else
            {
                return BitConverter.ToInt32(vplayer.Item_In_Bag[index].物品全局ID, 0);
            }
        }
        private void LoadInventor()
        {
            for (int i = 0; i < 16; i++)
            {
                LoadItem(i);
            }
        }

        private void LoadItem(int index)
        {
            if (GetItemID(index, 0) > 0)
            {
                switch (index)
                {
                    case 0:
                        picAo.Visible = true;
                        picAo.Image = GetItemImage(index);
                        break;
                    case 1:
                        picTayTrai.Visible = true;
                        picTayTrai.Image = GetItemImage(index);
                        break;
                    case 2:
                        picTayPhai.Visible = true;
                        picTayPhai.Image = GetItemImage(index);
                        break;
                    case 3:
                        picVuKhi.Visible = true;
                        picVuKhi.Image = GetItemImage(index);
                        break;
                    case 4:
                        picGiay.Visible = true;
                        picGiay.Image = GetItemImage(index);
                        break;
                    case 5:
                        picGiap.Visible = true;
                        picGiap.Image = GetItemImage(index);
                        break;
                    case 6:
                        picDayChuyen.Visible = true;
                        picDayChuyen.Image = GetItemImage(index);
                        break;
                    case 7:
                        picBongTaiTrai.Visible = true;
                        picBongTaiTrai.Image = GetItemImage(index);
                        break;
                    case 8:
                        picBongTaiPhai.Visible = true;
                        picBongTaiPhai.Image = GetItemImage(index);
                        break;
                    case 9:
                        picNhanTrai.Visible = true;
                        picNhanTrai.Image = GetItemImage(index);
                        break;
                    case 10:
                        picNhanPhai.Visible = true;
                        picNhanPhai.Image = GetItemImage(index);
                        break;
                    case 11:
                        picAoChoang.Visible = true;
                        picAoChoang.Image = GetItemImage(index);
                        break;
                    case 12:
                        picPhuKien.Visible = true;
                        picPhuKien.Image = GetItemImage(index);
                        break;
                    case 13:
                        picAoGuild.Visible = true;
                        picAoGuild.Image = GetItemImage(index);
                        break;
                    case 14:
                        picPet.Visible = true;
                        picPet.Image = GetItemImage(index);
                        break;
                    case 15:
                        picHavenPet.Visible = true;
                        picHavenPet.Image = GetItemImage(index);
                        break;
                }
            }
            else
            {
                switch (index)
                {
                    case 0:
                        picAo.Visible = false;
                        break;
                    case 1:
                        picTayTrai.Visible = false;
                        break;
                    case 2:
                        picTayPhai.Visible = false;
                        break;
                    case 3:
                        picVuKhi.Visible = false;
                        break;
                    case 4:
                        picGiay.Visible = false;
                        break;
                    case 5:
                        picGiap.Visible = false;
                        break;
                    case 6:
                        picDayChuyen.Visible = false;
                        break;
                    case 7:
                        picBongTaiTrai.Visible = false;
                        break;
                    case 8:
                        picBongTaiPhai.Visible = false;
                        break;
                    case 9:
                        picNhanTrai.Visible = false;
                        break;
                    case 10:
                        picNhanPhai.Visible = false;
                        break;
                    case 11:
                        picAoChoang.Visible = false;
                        break;
                    case 12:
                        picPhuKien.Visible = false;
                        break;
                    case 13:
                        picAoGuild.Visible = false;
                        break;
                    case 14:
                        picPet.Visible = false;
                        break;
                    case 15:
                        picHavenPet.Visible = false;
                        break;
                }
            }
        }

        private Image GetItemImage(int index)
        {
            int ItemID = GetItemID(index, 0);
            if (File.Exists(string.Format(@"Items\{0}.jpg", ItemID)))
            {
                return Image.FromFile(string.Format(@"Items\{0}.jpg", ItemID));
            }
            return null;
        }

        private int GetItemID(int index, int type)
        {
            if (type == 0)
            {
                //return Convert.ToInt32(Player.Item_Wear[index].GetItem_ID);FLD_PID
                return (int)vplayer.Item_Wear[index].Get物品ID;
            }
            else
            {
                return (int)vplayer.Item_In_Bag[index].Get物品ID;
            }
        }

        private void HamTaoTuiDoPhu()
        {
            TuiDoPhu = new List<PictureBox>();
            for (int i = 36; i < 66; i++)
            {
                var name = string.Format("Vitri{0}", i);
                ViTriTuiDo = new PictureBox();
                ViTriTuiDo.Tag = i + 100;
                ViTriTuiDo.BackColor = Color.Black;
                ViTriTuiDo.Size = new Size(32, 32);
                ViTriTuiDo.Visible = false;
                int Vitri = (i - 36) % 6;
                int SoDong = (i - 36) / 6;
                int X = 693 + 33 * Vitri;
                int Y = 135 + 35 * SoDong;
                Point point = new Point(X, Y);
                ViTriTuiDo.Location = point;
                this.Controls.Add(ViTriTuiDo);
                TuiDoPhu.Add(ViTriTuiDo);
                ViTriTuiDo.BringToFront();
                ViTriTuiDo.Click += HienThiInfo;
                ViTriTuiDo.Name = name;
            }
            //GetTuiDoPhuItem();
        }
        private void GetTuiDoPhuItem()
        {
            for (int i = 36; i < 66; i++)
            {
                int ItemID = (int)vplayer.Item_In_Bag[i].Get物品ID;
                var name = string.Format("Vitri{0}", i);
                foreach (PictureBox ViTri in TuiDoPhu)
                {
                    if (ViTri.Name == name)
                    {
                        if (File.Exists(string.Format(@"Items\{0}.jpg", ItemID)) && ItemID != 0)
                        {
                            ViTri.Image = Image.FromFile(string.Format(@"Items\{0}.jpg", ItemID));
                            ViTri.Visible = true;
                        }
                        else
                        {
                            ViTri.Visible = false;
                        }
                    }
                }
            }
        }
        private void HideTuiDoPhuItem()
        {
            foreach (PictureBox ViTri in TuiDoPhu)
            {
                ViTri.Visible = false;
            }
        }
        private void HamTaoTuiDoChinh()
        {
            TuiDoChinh = new List<PictureBox>();
            for (int i = 0; i < 36; i++)
            {
                var name = string.Format("Vitri{0}", i);
                ViTriTuiDo = new PictureBox();
                ViTriTuiDo.Tag = i + 100;
                ViTriTuiDo.BackColor = Color.Black;
                ViTriTuiDo.Size = new Size(32, 32);
                ViTriTuiDo.Visible = false;
                int Vitri = i % 6;
                int SoDong = i / 6;
                int X = 948 + 33 * Vitri;
                int Y = 340 + 35 * SoDong;
                Point point = new Point(X, Y);
                ViTriTuiDo.Location = point;
                this.Controls.Add(ViTriTuiDo);
                TuiDoChinh.Add(ViTriTuiDo);
                ViTriTuiDo.BringToFront();
                ViTriTuiDo.Click += HienThiInfo;
                ViTriTuiDo.Name = name;
            }
            //GetTuiDoChinhItem();
        }
        private void GetTuiDoChinhItem()
        {
            for (int i = 0; i < 36; i++)
            {
                int ItemID = (int)vplayer.Item_In_Bag[i].Get物品ID;

                var name = string.Format("Vitri{0}", i);
                foreach (PictureBox ViTri in TuiDoChinh)
                {
                    if (ViTri.Name == name)
                    {
                        if (File.Exists(string.Format(@"Items\{0}.jpg", ItemID)) && ItemID != 0)
                        {
                            ViTri.Image = Image.FromFile(string.Format(@"Items\{0}.jpg", ItemID));
                            ViTri.Visible = true;
                        }
                        else
                        {
                            ViTri.Visible = false;
                        }
                    }
                }
            }
        }

        private void HideTuiDoChinhItem()
        {
            foreach (PictureBox ViTri in TuiDoChinh)
            {
                ViTri.Visible = false;
            }
        }

        private void HamTaoClick()
        {
            this.picAo.Click += HienThiInfo;
            this.picTayTrai.Click += HienThiInfo;
            this.picTayPhai.Click += HienThiInfo;
            this.picVuKhi.Click += HienThiInfo;
            this.picGiay.Click += HienThiInfo;
            this.picGiap.Click += HienThiInfo;
            this.picDayChuyen.Click += HienThiInfo;
            this.picBongTaiTrai.Click += HienThiInfo;
            this.picBongTaiPhai.Click += HienThiInfo;
            this.picNhanTrai.Click += HienThiInfo;
            this.picNhanPhai.Click += HienThiInfo;
            this.picAoChoang.Click += HienThiInfo;
            this.picPhuKien.Click += HienThiInfo;
            this.picAoGuild.Click += HienThiInfo;
            this.picPet.Click += HienThiInfo;
            this.picHavenPet.Click += HienThiInfo;
        }

        private void HienThiInfo(object sender, EventArgs e)
        {
            int index = Convert.ToInt32(((PictureBox)sender).Tag);

            if (index < 100)
            {
                if (GetItemID(index, 0) != 0)
                {
                    ItemInfo Info = new ItemInfo(GetItemID(index, 0), GetItemSeri(index, 0), GetItemAmount(index, 0), GetItemName(index, 0), GetItemPhamChat(index, 0), GetItemCuongHoa(index, 0), GetItemLevel(index, 0), GetItemTheLuc(index, 0), GetItemGender(index, 0), GetItemOptionType(index, 1, 0), GetItemOptionLevel(index, 1, 0), GetItemOptionType(index, 2, 0), GetItemOptionLevel(index, 2, 0), GetItemOptionType(index, 3, 0), GetItemOptionLevel(index, 3, 0), GetItemOptionType(index, 4, 0), GetItemOptionLevel(index, 4, 0), GetThuocTinh(index, 0), GetThuocTinhLevel(index, 0), GetTinhNgo(index, 0), GetTrungCap(index, 0), GetKhoa(index, 0), 0, index, vplayer);
                    Info.ShowDialog();
                }
            }
            else
            {
                index -= 100;
                if (GetItemID(index, 1) != 0)
                {
                    ItemInfo Info = new ItemInfo(GetItemID(index, 1), GetItemSeri(index, 1), GetItemAmount(index, 1), GetItemName(index, 1), GetItemPhamChat(index, 1), GetItemCuongHoa(index, 1), GetItemLevel(index, 1), GetItemTheLuc(index, 1), GetItemGender(index, 1), GetItemOptionType(index, 1, 1), GetItemOptionLevel(index, 1, 1), GetItemOptionType(index, 2, 1), GetItemOptionLevel(index, 2, 1), GetItemOptionType(index, 3, 1), GetItemOptionLevel(index, 3, 1), GetItemOptionType(index, 4, 1), GetItemOptionLevel(index, 4, 1), GetThuocTinh(index, 1), GetThuocTinhLevel(index, 1), GetTinhNgo(index, 1), GetTrungCap(index, 1), GetKhoa(index, 1), 1, index, vplayer);                  
                    Info.ShowDialog();
                }
            }
        }

        private string GetItemName(int index, int type)
        {
            if (type == 0)
            {
                return vplayer.Item_Wear[index].得到物品名称();
            }
            else
            {
                return vplayer.Item_In_Bag[index].得到物品名称();
            }
        }


        private int GetItemAmount(int index, int type)
        {
            if (type == 0)
            {
                return vplayer.Item_Wear[index].Get物品数量;
            }
            else
            {
                return vplayer.Item_In_Bag[index].Get物品数量;
            }
        }
        private long GetItemSeri(int index, int type)
        {
            if (type == 0)
            {
                return vplayer.Item_Wear[index].Get物品全局ID;
            }
            else
            {
                return vplayer.Item_In_Bag[index].Get物品全局ID;
            }
        }

        private int GetItemGender(int index, int type)
        {
            if (type == 0)
            {
                return vplayer.Item_Wear[index].GetGender();
            }
            else
            {
                return vplayer.Item_In_Bag[index].GetGender();
            }
        }
        private int GetItemPhamChat(int index, int type)
        {
            if (type == 0)
            {
                return vplayer.Item_Wear[index].FLD_FJ_进化;
            }
            else
            {
                return vplayer.Item_In_Bag[index].FLD_FJ_进化;
            }
        }
        private int GetItemCuongHoa(int index, int type)
        {
            if (type == 0)
            {
                return vplayer.Item_Wear[index].FLD_强化数量;
            }
            else
            {
                return vplayer.Item_In_Bag[index].FLD_强化数量;
            }
        }
        private int GetItemLevel(int index, int type)
        {
            ItmeClass ITEM;
            if (type == 0)
            {
                ITEM = ItmeClass.GetItmeID(GetItemID(index, 0));
            }
            else
            {
                ITEM = ItmeClass.GetItmeID(GetItemID(index, 1));
            }
            return ITEM.FLD_LEVEL;
        }
        private int GetItemTheLuc(int index, int type)
        {
            ItmeClass ITEM;
            if (type == 0)
            {
                ITEM = ItmeClass.GetItmeID(GetItemID(index, 0));
            }
            else
            {
                ITEM = ItmeClass.GetItmeID(GetItemID(index, 1));
            }
            return ITEM.FLD_ZX;
        }
        private int GetItemOptionType(int index, int SoDong, int type)
        {
            int OptionType = 0;
            if (type == 0)
            {
                switch (SoDong)
                {
                    case 1:
                        OptionType = vplayer.Item_Wear[index].属性1.属性类型;
                        break;
                    case 2:
                        OptionType = vplayer.Item_Wear[index].属性2.属性类型;
                        break;
                    case 3:
                        OptionType = vplayer.Item_Wear[index].属性3.属性类型;
                        break;
                    case 4:
                        OptionType = vplayer.Item_Wear[index].属性4.属性类型;
                        break;
                }
            }
            else
            {
                switch (SoDong)
                {
                    case 1:
                        OptionType = vplayer.Item_In_Bag[index].属性1.属性类型;
                        break;
                    case 2:
                        OptionType = vplayer.Item_In_Bag[index].属性2.属性类型;
                        break;
                    case 3:
                        OptionType = vplayer.Item_In_Bag[index].属性3.属性类型;
                        break;
                    case 4:
                        OptionType = vplayer.Item_In_Bag[index].属性4.属性类型;
                        break;
                }
            }

            return OptionType;
        }
        private int GetItemOptionLevel(int index, int SoDong, int type)
        {
            int OptionLevel = 0;
            if (type == 0)
            {
                switch (SoDong)
                {
                    case 1:
                        OptionLevel = vplayer.Item_Wear[index].属性1.属性数量;
                        break;
                    case 2:
                        OptionLevel = vplayer.Item_Wear[index].属性2.属性数量;
                        break;
                    case 3:
                        OptionLevel = vplayer.Item_Wear[index].属性3.属性数量;
                        break;
                    case 4:
                        OptionLevel = vplayer.Item_Wear[index].属性4.属性数量;
                        break;
                }
            }
            else
            {
                switch (SoDong)
                {
                    case 1:
                        OptionLevel = vplayer.Item_In_Bag[index].属性1.属性数量;
                        break;
                    case 2:
                        OptionLevel = vplayer.Item_In_Bag[index].属性2.属性数量;
                        break;
                    case 3:
                        OptionLevel = vplayer.Item_In_Bag[index].属性3.属性数量;
                        break;
                    case 4:
                        OptionLevel = vplayer.Item_In_Bag[index].属性4.属性数量;
                        break;
                }
            }

            return OptionLevel;
        }
        private int GetThuocTinh(int index, int type)
        {
            if (type == 0)
            {
                return vplayer.Item_Wear[index].物品属性阶段类型;
            }
            else
            {
                return vplayer.Item_In_Bag[index].物品属性阶段类型;
            }
        }
        private int GetThuocTinhLevel(int index, int type)
        {
            if (type == 0)
            {
                return vplayer.Item_Wear[index].物品属性阶段数;
            }
            else
            {
                return vplayer.Item_In_Bag[index].物品属性阶段数;
            }
        }
        private int GetTinhNgo(int index, int type)
        {
            if (type == 0)
            {
                return vplayer.Item_Wear[index].FLD_FJ_觉醒;
            }
            else
            {
                return vplayer.Item_In_Bag[index].FLD_FJ_觉醒;
            }
        }
        private int GetTrungCap(int index, int type)
        {
            if (type == 0)
            {
                return vplayer.Item_Wear[index].FLD_FJ_中级附魂;
            }
            else
            {
                return vplayer.Item_In_Bag[index].FLD_FJ_中级附魂;
            }
        }
        private int GetKhoa(int index, int type)
        {
            bool isKhoa;
            if (type == 0)
            {
                isKhoa = vplayer.Item_Wear[index].物品绑定;
            }
            else
            {
                isKhoa = vplayer.Item_In_Bag[index].物品绑定;
            }
            int Khoa = 0;
            if (isKhoa)
                Khoa = 1;
            return Khoa;
        }

        private void Reload_Tick(object sender, EventArgs e)
        {
            if (chkReload.Checked)
            {
                if (chkLoadinfo.Checked)
                {
                    LoadUserInfo();
                }
                if (chkLoaditem.Checked)
                {
                    LoadInventor();
                    GetTuiDoChinhItem();
                    GetTuiDoPhuItem();
                }
            }
        }

        private void chkReload_CheckedChanged(object sender, EventArgs e)
        {
            if (chkReload.Checked)
            {
                //if (World.allConnectedChars.Values.Count > 0)
                //{
                    Reload.Start();
                //}
            }
            else
            {
                Reload.Stop();
            }
        }

        private void chkLoadinfo_CheckedChanged(object sender, EventArgs e)
        {
            if (chkLoadinfo.Checked)
            {
                if (World.allConnectedChars.Values.Count > 0)
                {
                    LoadUserInfo();
                }
            }
            else
            {
                HideInfo();
            }
        }

        private void chkLoaditem_CheckedChanged(object sender, EventArgs e)
        {
            if (chkLoaditem.Checked)
            {
                if (World.allConnectedChars.Values.Count > 0)
                {
                    LoadInventor();
                    GetTuiDoChinhItem();
                    GetTuiDoPhuItem();
                }
            }
            else
            {
                HideItem();
                HideTuiDoChinhItem();
                HideTuiDoPhuItem();
            }
        }

        private void HideItem()
        {
            for (int i = 0; i < 16; i++)
            {
                HideInventor(i);
            }
        }

        private void HideInfo()
        {
            txtName.Clear();
            txtLevel.Clear();
            txtHePhai.Clear();
            txtTheLuc.Clear();
            txtJobLv.Clear();
            txtMoney.Clear();
            txtVoHuan.Clear();
        }

        private void HideInventor(int index)
        {
            switch (index)
            {
                case 0:
                    picAo.Visible = false;
                    break;
                case 1:
                    picTayTrai.Visible = false;
                    break;
                case 2:
                    picTayPhai.Visible = false;
                    break;
                case 3:
                    picVuKhi.Visible = false;
                    break;
                case 4:
                    picGiay.Visible = false;
                    break;
                case 5:
                    picGiap.Visible = false;
                    break;
                case 6:
                    picDayChuyen.Visible = false;
                    break;
                case 7:
                    picBongTaiTrai.Visible = false;
                    break;
                case 8:
                    picBongTaiPhai.Visible = false;
                    break;
                case 9:
                    picNhanTrai.Visible = false;
                    break;
                case 10:
                    picNhanPhai.Visible = false;
                    break;

                case 11:
                    picAoChoang.Visible = false;
                    break;
                case 12:
                    picPhuKien.Visible = false;
                    break;
                case 13:
                    picAoGuild.Visible = false;
                    break;
                case 14:
                    picPet.Visible = false;
                    break;
                case 15:
                    picHavenPet.Visible = false;
                    break;
            }
        }

        private void ptbItem_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            new CheckStore().ShowDialog();
        }

        private void picVuKhi_Click(object sender, EventArgs e)
        {

        }

        private void picBongTaiTrai_Click(object sender, EventArgs e)
        {

        }

        private void picSubBag_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void picInventor_Click(object sender, EventArgs e)
        {

        }
        // ket thuc thong tin nhan vat va itemmmmmm

    }
}

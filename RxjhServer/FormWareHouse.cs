using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using RxjhServer;
using System.IO;

namespace YulgangServer.RxjhServer
{
    public partial class FormWareHouse : Form
    {
        public FormWareHouse()
        {
            InitializeComponent();
        }
        Players Player;
        private void TxtUsername_TextChanged(object sender, EventArgs e)
        {
            Reload.Stop();
        }
        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (btnSubmit.Text == "Khóa")
            {
                if (txtUsername.Text == "")
                {
                    MessageBox.Show("Bạn phải nhập tên nhân vật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                foreach (Players players in World.allConnectedChars.Values)
                {
                    if (players.UserName == txtUsername.Text.Trim())
                    {
                        txtUsername.Enabled = false;
                        this.Player = players;

                        btnSubmit.Text = "Mở khóa";

                        LoadUserInfo();
                        Reload.Start();

                        HamTaoKhoRieng();
                        HamTaoKhoChung();
                    }
                }
                if (this.Player == null)
                    MessageBox.Show("Tên nhân vật không đúng hoặc nhân vật không online!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (btnSubmit.Text == "Mở khóa")
            {
                btnSubmit.Text = "Khóa";
                Reload.Stop();
                KhoaHet();
            }
        }
        private static Players vplayer = null;
        void LoadUserInfo()
        {
            txtName.Text = Player.UserName;
            txtLevel.Text = Player.Player_Level.ToString();
            string Job = "";
            switch (Player.Player_Job)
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
                    Job = "Tử hào";
                    break;
                case 13:
                    Job = "Thần Nữ";
                    break;
            }
            txtHePhai.Text = Job;
            string Zx = "";
            switch (Player.Player_Zx)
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
            txtJobLv.Text = Player.Player_Job_leve.ToString();
            txtMoney_kho_rieng.Text = Player.WareHouse_Money.ToString("N3");// kho rieng
            txtMoney_kho_chung.Text = Player.WareHouse_chung_Money.ToString("N3"); // kho chung
            txtCash.Text = Player.FLD_RXPIONT.ToString("N3");
        }

        private void KhoaHet()
        {

            txtUsername.Enabled = true;

            txtName.Clear();
            txtLevel.Clear();
            txtHePhai.Clear();
            txtTheLuc.Clear();
            txtJobLv.Clear();
            txtMoney_kho_rieng.Clear();
            txtMoney_kho_chung.Clear();

            Player = null;

            HideInventor();
        }

        private void HideInventor()
        {
            foreach (PictureBox ViTri in KhoChung)
            {
                ViTri.Visible = false;
            }
            foreach (PictureBox ViTri in KhoRieng)
            {
                ViTri.Visible = false;
            }
        }

        PictureBox ViTriKhoDo;
        List<PictureBox> KhoRieng;
        List<PictureBox> KhoChung;

        private void HamTaoKhoRieng()
        {
            KhoRieng = new List<PictureBox>();
            for (int i = 0; i < 60; i++)
            {
                var name = string.Format("KhoRiengViTri{0}", i);
                ViTriKhoDo = new PictureBox();
                ViTriKhoDo.Tag = i;
                ViTriKhoDo.BackColor = Color.Black;
                ViTriKhoDo.Size = new Size(32, 32);
                ViTriKhoDo.Visible = false;
                int Vitri = i % 6;
                int SoDong = i / 6;
                int X = 306 + 33 * Vitri;
                int Y = 94 + 35 * SoDong;
                Point point = new Point(X, Y);
                ViTriKhoDo.Location = point;
                this.Controls.Add(ViTriKhoDo);
                KhoRieng.Add(ViTriKhoDo);
                ViTriKhoDo.BringToFront();
                ViTriKhoDo.Click += HienThiInfo;
                ViTriKhoDo.Name = name;
            }
            GetKhoRiengItem();
        }
        private void GetKhoRiengItem()
        {
            for (int i = 0; i < 60; i++)
            {
                int ItemID = BitConverter.ToInt32(Player.WareHouse[i].物品全局ID, 0);
                var name = string.Format("KhoRiengViTri{0}", i);
                foreach (PictureBox ViTri in KhoRieng)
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
        private void HamTaoKhoChung()
        {
            KhoChung = new List<PictureBox>();
            for (int i = 0; i < 60; i++)
            {
                var name = string.Format("KhoChungViTri{0}", i);
                ViTriKhoDo = new PictureBox();
                ViTriKhoDo.Tag = i + 100;
                ViTriKhoDo.BackColor = Color.Black;
                ViTriKhoDo.Size = new Size(32, 32);
                ViTriKhoDo.Visible = false;
                int Vitri = i % 6;
                int SoDong = i / 6;
                int X = 592 + 33 * Vitri;
                int Y = 94 + 35 * SoDong;
                Point point = new Point(X, Y);
                ViTriKhoDo.Location = point;
                this.Controls.Add(ViTriKhoDo);
                KhoChung.Add(ViTriKhoDo);
                ViTriKhoDo.BringToFront();
                ViTriKhoDo.Click += HienThiInfo;
                ViTriKhoDo.Name = name;
            }
            GetKhoChungItem();
        }

        private void GetKhoChungItem()
        {
            for (int i = 0; i < 60; i++)
            {
                int ItemID = BitConverter.ToInt32(Player.Public_WareHouse[i].物品全局ID, 0);
                var name = string.Format("KhoChungViTri{0}", i);
                foreach (PictureBox ViTri in KhoChung)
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

        private void Reload_Tick(object sender, EventArgs e)
        {
            LoadUserInfo();
            GetKhoRiengItem();
            GetKhoChungItem();
        }

        private void Reload_Tick_2()
        {
            LoadUserInfo();
            GetKhoRiengItem();
            GetKhoChungItem();
        }

        private int GetItemID(int index, int type)
        {
            if (type == 0)
            {
                return BitConverter.ToInt32(Player.WareHouse[index].物品全局ID, 0);
            }
            else
            {
                return BitConverter.ToInt32(Player.Public_WareHouse[index].物品全局ID, 0);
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

        private int GetItemOptionType(int index, int SoDong, int type)
        {
            int OptionType = 0;
            if (type == 0)
            {
                switch (SoDong)
                {
                    case 1:
                        OptionType = Player.WareHouse[index].属性1.属性类型;
                        break;
                    case 2:
                        OptionType = Player.WareHouse[index].属性2.属性类型;
                        break;
                    case 3:
                        OptionType = Player.WareHouse[index].属性3.属性类型;
                        break;
                    case 4:
                        OptionType = Player.WareHouse[index].属性4.属性类型;
                        break;
                }
            }
            else
            {
                switch (SoDong)
                {
                    case 1:
                        OptionType = Player.Public_WareHouse[index].属性1.属性类型;
                        break;
                    case 2:
                        OptionType = Player.Public_WareHouse[index].属性2.属性类型;
                        break;
                    case 3:
                        OptionType = Player.Public_WareHouse[index].属性3.属性类型;
                        break;
                    case 4:
                        OptionType = Player.Public_WareHouse[index].属性4.属性类型;
                        break;
                }
            }

            return OptionType;
        }

        private int GetItemCuongHoa(int index, int type)
        {
            if (type == 0)
            {
                return Player.WareHouse[index].FLD_强化数量;
            }
            else
            {
                return Player.Public_WareHouse[index].FLD_强化数量;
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

        private int GetThuocTinh(int index, int type)
        {
            if (type == 0)
            {
                return Player.WareHouse[index].物品属性阶段类型;
            }
            else
            {
                return Player.Public_WareHouse[index].物品属性阶段类型;
            }
        }

        private int GetThuocTinhLevel(int index, int type)
        {
            if (type == 0)
            {
                return Player.WareHouse[index].物品属性阶段类型;
            }
            else
            {
                return Player.Public_WareHouse[index].物品属性阶段类型;
            }
        }

        private int GetTinhNgo(int index, int type)
        {
            if (type == 0)
            {
                return Player.WareHouse[index].FLD_FJ_觉醒;
            }
            else
            {
                return Player.Public_WareHouse[index].FLD_FJ_觉醒;
            }
        }

        private int GetTrungCap(int index, int type)
        {
            if (type == 0)
            {
                return Player.WareHouse[index].FLD_FJ_中级附魂;
            }
            else
            {
                return Player.Public_WareHouse[index].FLD_FJ_中级附魂;
            }
        }

        private int GetItemPhamChat(int index, int type)
        {
            if (type == 0)
            {
                return Player.WareHouse[index].FLD_FJ_进化;
            }
            else
            {
                return Player.Public_WareHouse[index].FLD_FJ_进化;
            }
        }

        private int GetKhoa(int index, int type)
        {
            bool isKhoa;
            if (type == 0)
            {
                isKhoa = Player.WareHouse[index].物品绑定;
            }
            else
            {
                isKhoa = false;
            }
            int Khoa = 0;
            if (isKhoa)
                Khoa = 1;
            return Khoa;
        }

        private int GetItemOptionLevel(int index, int SoDong, int type)
        {
            int OptionLevel = 0;
            if (type == 0)
            {
                switch (SoDong)
                {
                    case 1:
                        OptionLevel = Player.Public_WareHouse[index].属性1.属性类型;
                        break;
                    case 2:
                        OptionLevel = Player.Public_WareHouse[index].属性2.属性类型;
                        break;
                    case 3:
                        OptionLevel = Player.Public_WareHouse[index].属性3.属性类型;
                        break;
                    case 4:
                        OptionLevel = Player.Public_WareHouse[index].属性4.属性类型;
                        break;
                }
            }
            else
            {
                switch (SoDong)
                {
                    case 1:
                        OptionLevel = Player.Public_WareHouse[index].属性1.属性类型;
                        break;
                    case 2:
                        OptionLevel = Player.Public_WareHouse[index].属性2.属性类型;
                        break;
                    case 3:
                        OptionLevel = Player.Public_WareHouse[index].属性3.属性类型;
                        break;
                    case 4:
                        OptionLevel = Player.Public_WareHouse[index].属性4.属性类型;
                        break;
                }
            }

            return OptionLevel;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //this.Reload.Tick += new System.EventHandler(this.Reload_Tick);
            Reload_Tick_2();
        }

        private void txtMoney_TextChanged(object sender, EventArgs e)
        {

        }

        private void picKhoRieng_Click(object sender, EventArgs e)
        {

        }

        private void picKhoChung_Click(object sender, EventArgs e)
        {

        }

        private void picVuKhi_Click(object sender, EventArgs e)
        {

        }
    }
}

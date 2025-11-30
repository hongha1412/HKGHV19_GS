using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using YulgangServer.RxjhServer;

namespace RxjhServer.YGZodiac
{
    public partial class CheckStore : Form
    {
        Players Player;
        public CheckStore()
        {
            InitializeComponent();
        }
        public static Players vplayer;
        private void HideInventor()
        {
            foreach (PictureBox ViTri in PublicWareHouse)
            {
                ViTri.Visible = false;
            }
            foreach (PictureBox ViTri in WareHouse)
            {
                ViTri.Visible = false;
            }
        }

        PictureBox ViTriKhoDo;
        List<PictureBox> WareHouse;
        List<PictureBox> PublicWareHouse;

        private void HamTaoKhoRieng()
        {
            WareHouse = new List<PictureBox>();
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
                int X = 54 + 33 * Vitri;
                int Y = 97 + 35 * SoDong;
                Point point = new Point(X, Y);
                ViTriKhoDo.Location = point;
                this.Controls.Add(ViTriKhoDo);
                WareHouse.Add(ViTriKhoDo);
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
                int ItemID = (int)Player.WareHouse[i].Get物品ID;//库 - > kho rieng
                var name = string.Format("KhoRiengViTri{0}", i);
                foreach (PictureBox ViTri in WareHouse)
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
            PublicWareHouse = new List<PictureBox>();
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
                int X = 342 + 33 * Vitri;
                int Y = 97 + 35 * SoDong;
                Point point = new Point(X, Y);
                ViTriKhoDo.Location = point;
                this.Controls.Add(ViTriKhoDo);
                PublicWareHouse.Add(ViTriKhoDo);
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
                int ItemID = (int)Player.Public_WareHouse[i].Get物品ID;// 公共仓库 - > kho chung

                var name = string.Format("KhoChungViTri{0}", i);
                foreach (PictureBox ViTri in PublicWareHouse)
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

        public static void SetvPlayer(string name)
        {
            foreach (var item in World.allConnectedChars.Values)
            {
                if (item.UserName == name)
                {
                    CheckStore.vplayer = item;
                    //LoadUserInfo();
                    //HamTaoTuiDoPhu();
                    //HamTaoTuiDoChinh();
                    //HamTaoClick();
                    break;
                }
            }           
        }

        private void CheckStore_Load(object sender, EventArgs e)
        {

        }


        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if(btnSubmit.Text == "Khóa")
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
                txtUsername.Enabled = true;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Reload_Tick();
        }
        private void Reload_Tick()
        {
            GetKhoRiengItem();
            GetKhoChungItem();
        }
    }  
}

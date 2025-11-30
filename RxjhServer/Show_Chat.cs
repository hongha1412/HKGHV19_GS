using RxjhServer.HelperTools;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Threading;
using System.Timers;
using System.Windows.Forms;
namespace RxjhServer
{
    public class Show_Chat : Form
    {
        private System.Windows.Forms.Timer al;
        //private int _b1 = 2;
        private static int b2;
        //private System.Timers.Timer c_c;
        //private static World world;
        //private StatusBarPanel GraphPanel_Paintd_ad;
        //private StatusBarPanel GraphPanel_Painth_ah;
        //private IContainer eval_b0;
        private FlickerFreePanel KhungNen;
        //private int eval_d_d;
        //private Thread eval_h_h;
        //private StatusBarPanel eval_m_m;
        private MainMenu eval_o_o;
        private ImageList eval_w_w;
        private static List<TxtClass> f;
        private DateTime g = DateTime.Now;
        private IContainer components;
        private TextBox TinNhan;
        private TextBox NguoiGui;
        private Button button1;
        private ComboBox comboBox1;
        //private bool k;
        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox NguoiNhan;
        private CheckBox checkBox1;
        private static Thread timerThread;

        static Show_Chat()
        {
            Old_acctor_mc();
        }

        public Show_Chat()
        {
            this.InitializeComponent();
        }

        private void a(object sender, ElapsedEventArgs e)
        {
        }

        private void a(string A_0, int A_1)
        {
        }

        [STAThread]
        private static void c()
        {
            try
            {
                Application.Run(new Show_Chat());
            }
            catch (Exception exception)
            {
                MessageBox.Show("Main 错误" + exception);
            }
        }

        //protected override void Dispose(bool disposing)
        //{
        //    if (disposing && (this.eval_b0 != null))
        //    {
        //        this.eval_b0.Dispose();
        //    }
        //    base.Dispose(disposing);
        //}

        //private void GraphPanel_Paint()
        //{
        //    try
        //    {
        //        while (!this.k)
        //        {
        //            Timer.Slice();
        //            Thread.Sleep(1);
        //        }
        //    }
        //    catch (Exception exception)
        //    {
        //        if (!this.k)
        //        {
        //            this.eval_h_h = new Thread(new ThreadStart(this.GraphPanel_Paint));
        //            this.eval_h_h.Name = "FlushAll";
        //            this.eval_h_h.Start();
        //        }
        //    }
        //}

        private void GraphPanel_Paint(object sender, EventArgs e)
        {
        }

        private void GraphPanel_Paint(object sender, FormClosingEventArgs e)
        {
        }

        private void GraphPanel_Paint(object sender, LayoutEventArgs e)
        {
            if (this.KhungNen.Height != 0)
            {
                b2 = this.KhungNen.Height;
            }
        }

        private void GraphPanel_Paint(object sender, PaintEventArgs e)
        {
            try
            {
                Graphics graphics = e.Graphics;
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                graphics.PixelOffsetMode = PixelOffsetMode.None;
                int num3 = 0;
                foreach (TxtClass class2 in f)
                {
                    switch (class2.type)
                    {
                        case 0:
                            {
                                graphics.DrawString(class2.Txt, DefaultFont, Brushes.White, (PointF)new Point(5, num3 += 17));
                                continue;
                            }
                        case 1:
                            {
                                graphics.DrawString(class2.Txt, DefaultFont, Brushes.Green, (PointF)new Point(5, num3 += 17));
                                continue;
                            }
                        case 2:
                            {
                                graphics.DrawString(class2.Txt, DefaultFont, Brushes.Orange, (PointF)new Point(5, num3 += 17));
                                continue;
                            }
                        case 3:
                            {
                                graphics.DrawString(class2.Txt, DefaultFont, Brushes.Pink, (PointF)new Point(5, num3 += 17));
                                continue;
                            }
                        case 4:
                            {
                                graphics.DrawString(class2.Txt, DefaultFont, Brushes.Yellow, (PointF)new Point(5, num3 += 17));
                                continue;
                            }
                        case 5:
                            {
                                graphics.DrawString(class2.Txt, DefaultFont, Brushes.SaddleBrown, (PointF)new Point(5, num3 += 17));
                                continue;
                            }
                        case 6:
                            {
                                graphics.DrawString(class2.Txt, DefaultFont, Brushes.Red, (PointF)new Point(5, num3 += 17));
                                continue;
                            }
                        case 7:
                            {
                                graphics.DrawString(class2.Txt, DefaultFont, Brushes.White, (PointF)new Point(5, num3 += 17));
                                continue;
                            }
                        case 8:
                            {
                                graphics.DrawString(class2.Txt, DefaultFont, Brushes.Yellow, (PointF)new Point(5, num3 += 17));
                                continue;
                            }
                        case 9:
                            {
                                graphics.DrawString(class2.Txt, DefaultFont, Brushes.RoyalBlue, (PointF)new Point(5, num3 += 17));
                                continue;
                            }
                        case 10:
                            {
                                graphics.DrawString(class2.Txt, DefaultFont, Brushes.MediumSpringGreen, (PointF)new Point(5, num3 += 17));
                                continue;
                            }
                        case 11:
                            {
                                graphics.DrawString(class2.Txt, DefaultFont, Brushes.Teal, (PointF)new Point(5, num3 += 17));
                                continue;
                            }
                        case 12:
                            {
                                graphics.DrawString(class2.Txt, DefaultFont, Brushes.Teal, (PointF)new Point(5, num3 += 17));
                                continue;
                            }
                        case 13:
                            {
                                graphics.DrawString(class2.Txt, DefaultFont, Brushes.MediumVioletRed, (PointF)new Point(5, num3 += 17));
                                continue;
                            }
                        case 14:
                            {
                                graphics.DrawString(class2.Txt, DefaultFont, Brushes.Tan, (PointF)new Point(5, num3 += 17));
                                continue;
                            }
                    }
                    graphics.DrawString(class2.Txt, DefaultFont, Brushes.Lime, (PointF)new Point(5, num3 += 17));
                }
            }
            catch (Exception)
            {
                Form1.WriteLine(1, "lỗi Time Main chat");
            }
        }

        private void GraphPanel_Paint(byte[] A_0, int A_1)
        {
            byte[] dst = new byte[A_1 + 15];
            dst[0] = 170;
            dst[1] = 85;
            Buffer.BlockCopy(BitConverter.GetBytes((int)(A_1 + 9)), 0, dst, 2, 2);
            Buffer.BlockCopy(A_0, 0, dst, 5, A_1);
            dst[dst.Length - 2] = 85;
            dst[dst.Length - 1] = 170;
            Console.WriteLine(Converter.ToString(dst));
        }



        private void GraphPanel_Paint6(object sender, EventArgs e)
        {
            this.KhungNen.Invalidate();
            TimeSpan span = DateTime.Now.Subtract(this.g);
        }

        private void GraphPanel_Paint7(object sender, EventArgs e)
        {
        }

        private void GraphPanel_Paint8(object sender, EventArgs e)
        {
        }

        private void GraphPanel_Paint9(object sender, EventArgs e)
        {
        }

        private void GraphPanel_Painta(object sender, EventArgs e)
        {
            Thread thread = new Thread(new ThreadStart(Form2.FlushAll2));
            thread.Name = "Timer Thread";
            thread.Start();
        }

        private void GraphPanel_Paintb(object sender, EventArgs e)
        {
            Thread thread = new Thread(new ThreadStart(Form2.FlushAll1));
            thread.Name = "Timer Thread";
            thread.Start();
        }

        private void GraphPanel_Paintc(object sender, EventArgs e)
        {
            new BinIP().ShowDialog();
        }


        private void eval_ba(object sender, EventArgs e)
        {
            try
            {
                
                Timer.TimerThread thread = new Timer.TimerThread();
                timerThread = new Thread(new ThreadStart(thread.TimerMain)); 
                timerThread.Name = "Timer Thread";
                timerThread.Start();
                
                //this.eval_h_h = new Thread(new ThreadStart(this.GraphPanel_Paint));
                //this.eval_h_h.Name = "FlushAll";
                //this.eval_h_h.Start();
                //Timer.DelayCall(TimeSpan.FromMilliseconds(1000.0), TimeSpan.FromMilliseconds(1000.0), new TimerCallback(this.InitializeComponent));
                //ClassDllImport.LoadLib();
            }
            catch (Exception)
            {
                Form1.WriteLine(1, "lỗi Time Main");
            }
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.eval_w_w = new System.Windows.Forms.ImageList(this.components);
            this.eval_o_o = new System.Windows.Forms.MainMenu(this.components);
            this.TinNhan = new System.Windows.Forms.TextBox();
            this.NguoiGui = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.KhungNen = new RxjhServer.FlickerFreePanel();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.NguoiNhan = new System.Windows.Forms.TextBox();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.al = new System.Windows.Forms.Timer(this.components);
            this.SuspendLayout();
            // 
            // eval_w_w
            // 
            this.eval_w_w.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit;
            this.eval_w_w.ImageSize = new System.Drawing.Size(16, 16);
            this.eval_w_w.TransparentColor = System.Drawing.Color.Transparent;
            // 
            // TinNhan
            // 
            this.TinNhan.Location = new System.Drawing.Point(1, 323);
            this.TinNhan.Name = "TinNhan";
            this.TinNhan.Size = new System.Drawing.Size(345, 22);
            this.TinNhan.TabIndex = 0;
            this.TinNhan.TextChanged += new System.EventHandler(this.TinNhan_TextChanged);
            this.TinNhan.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.CheckKeys);
            // 
            // NguoiGui
            // 
            this.NguoiGui.Location = new System.Drawing.Point(2, 346);
            this.NguoiGui.Name = "NguoiGui";
            this.NguoiGui.Size = new System.Drawing.Size(88, 22);
            this.NguoiGui.TabIndex = 0;
            this.NguoiGui.Text = "x-GM-x";
            this.NguoiGui.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.CheckKeys);
            // 
            // button1
            // 
            this.button1.Enabled = false;
            this.button1.Location = new System.Drawing.Point(346, 322);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(78, 48);
            this.button1.TabIndex = 1;
            this.button1.Text = "Send";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Items.AddRange(new object[] {
            "0",
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7",
            "8",
            "9",
            "10",
            "11",
            "12",
            "13",
            "14",
            "15",
            "16",
            "17",
            "18",
            "19",
            "20",
            "21",
            "22",
            "23",
            "24",
            "25",
            "26",
            "204"});
            this.comboBox1.Location = new System.Drawing.Point(269, 345);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(56, 24);
            this.comboBox1.TabIndex = 0;
            this.comboBox1.Text = "0";
            // 
            // KhungNen
            // 
            this.KhungNen.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.KhungNen.BackColor = System.Drawing.Color.Black;
            this.KhungNen.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.KhungNen.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.KhungNen.ForeColor = System.Drawing.SystemColors.ControlText;
            this.KhungNen.Location = new System.Drawing.Point(0, 2);
            this.KhungNen.Name = "KhungNen";
            this.KhungNen.Size = new System.Drawing.Size(431, 314);
            this.KhungNen.TabIndex = 0;
            this.KhungNen.Paint += new System.Windows.Forms.PaintEventHandler(this.GraphPanel_Paint);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(235, 348);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(40, 17);
            this.label1.TabIndex = 2;
            this.label1.Text = "Type";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(90, 350);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(45, 17);
            this.label2.TabIndex = 3;
            this.label2.Text = "Name";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(126, 350);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(25, 17);
            this.label3.TabIndex = 4;
            this.label3.Text = "To";
            // 
            // NguoiNhan
            // 
            this.NguoiNhan.Location = new System.Drawing.Point(149, 346);
            this.NguoiNhan.Name = "NguoiNhan";
            this.NguoiNhan.Size = new System.Drawing.Size(87, 22);
            this.NguoiNhan.TabIndex = 5;
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Location = new System.Drawing.Point(326, 351);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(18, 17);
            this.checkBox1.TabIndex = 6;
            this.checkBox1.UseVisualStyleBackColor = true;
            this.checkBox1.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // al
            // 
            this.al.Enabled = true;
            this.al.Interval = 1000;
            this.al.Tick += new System.EventHandler(this.GraphPanel_Paint6);
            // 
            // Show_Chat
            // 
            this.AutoScaleBaseSize = new System.Drawing.Size(6, 15);
            this.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.ClientSize = new System.Drawing.Size(433, 377);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.NguoiNhan);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.TinNhan);
            this.Controls.Add(this.NguoiGui);
            this.Controls.Add(this.KhungNen);
            this.Controls.Add(this.checkBox1);
            this.MaximizeBox = false;
            this.Menu = this.eval_o_o;
            this.Name = "Show_Chat";
            this.Text = "Chat In Game";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.GraphPanel_Paint);
            this.Load += new System.EventHandler(this.eval_ba);
            this.Layout += new System.Windows.Forms.LayoutEventHandler(this.GraphPanel_Paint);
            this.ResumeLayout(false);
            this.PerformLayout();

        }


        private static void Old_acctor_mc()
        {
            f = new List<TxtClass>();
            b2 = 300;
        }

        public void Send单包(byte[] toSendBuff, int len)
        {
            byte[] dst = new byte[BitConverter.ToInt16(toSendBuff, 9) + 7];
            Buffer.BlockCopy(toSendBuff, 5, dst, 0, dst.Length);
            this.GraphPanel_Paint(dst, dst.Length);
        }

        public static void WriteLine(int type, string txtt)
        {
            int num = b2 / 18;
            lock (f)
            {
                
                f.Add(new TxtClass(type, string.Format("{0:HH:mm:ss}", DateTime.Now) + " | " + txtt));
                    int count = f.Count;
                    if (num <= 0)
                    {
                        num = 20;
                    }
                    if (count > num)
                    {
                        for (int i = 0; i < (count - num); ++i)
                        {
                            f.RemoveAt(0);
                        }
                    }
            }
        }

        
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
            if (this.NguoiNhan.Text != "")
            {
                WriteLine(int.Parse(comboBox1.SelectedItem.ToString()), this.NguoiGui.Text + " to " + this.NguoiNhan.Text + ": " + this.TinNhan.Text);
            }
            else
            {
                if (comboBox1.SelectedItem.ToString() != "")
                {
                    WriteLine(int.Parse(comboBox1.SelectedItem.ToString()), this.NguoiGui.Text + ": " + this.TinNhan.Text);
                    //WriteLine(int.Parse(comboBox1.SelectedItem.ToString()), this.NguoiGui.Text + ": " + this.TinNhan.Text);
                }
            }
            foreach (Players players in World.allConnectedChars.Values)
            {
                if (this.NguoiNhan.Text != "")
                {
                    if (players.UserName.ToLower() == this.NguoiNhan.Text.ToLower())
                    {
                        if ((this.TinNhan.Text.Length <= 100) && !players.ParseCommand(this.TinNhan.Text))
                        {
                                players.GameMessage(this.TinNhan.Text, int.Parse(comboBox1.SelectedItem.ToString()), this.NguoiGui.Text);
                                break;
                        }
                    }
                }
                else
                {
                        if (players != null)
                        {
                            players.GameMessage(this.TinNhan.Text, int.Parse(comboBox1.SelectedItem.ToString()), this.NguoiGui.Text);
                        }
                }
            }

            }
            catch
            {
            }

        }

        private void CheckKeys(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)13)
            {
                if (this.TinNhan.Text != "")
                {
                    button1_Click((object)sender, (EventArgs)e);
                }
            }
        }

        private void TinNhan_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.TinNhan.Text == "")
                {
                    this.button1.Enabled = false;
                    return;
                }
                this.button1.Enabled = true;
            }
            catch
            {
            }
        }

        public static void TB_Baotri()
        {
            //if (World.JlMsg == 1)
            //{
            //    WriteLine(0, "Tu dong thong bao bao tri !!!");
            //}
            //if (World.AutoTbBaotri == 1 && World.TextTbBaotri != "")
            //{
            //    foreach (Players players in World.AllConnectedChars.Values)
            //    {
            //        players.GameMessage(World.TextTbBaotri, 8);
            //    }
            //}
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            //if (this.checkBox1.Checked)
            //{
            //    World.TextTbBaotri = this.TinNhan.Text;
            //    World.AutoTbBaotri = 1;
            //}
            //else
            //{
            //    World.AutoTbBaotri = 0;
            //}
        }
    }
}


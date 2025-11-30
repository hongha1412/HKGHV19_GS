using LuaInterface;
using ns0;
using RxjhServer.DbClss;
using RxjhServer.HelperTools;
using RxjhServer.Network;
using RxjhTool;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Timers;
using System.Windows.Forms;
using RxjhServer;
using YulgangServer.RxjhServer;
using YulgangServer.RxjhServer.YGZodiac;

namespace RxjhServer
{
	public class Form1 : Form
	{
		private static List<TxtClass> list_0;

		private static int kjdx;

		private System.Timers.Timer 狮子吼 = new System.Timers.Timer(21000.0);

		private DateTime dateTime_0 = DateTime.Now;

		private int int_0 = 2;

		private System.Timers.Timer 自动连接;

		private int 自动公告ID;

		private static World world;

		private Thread thThreadRead;

		private static Thread timerThread;

		private RxjhServer.Network.Listener listener_0;

		private bool runn;

		private StatusBar statusBar1;

		private StatusBarPanel statusBarPanel1;

		private StatusBarPanel statusBarPanel2;

		private MainMenu mainMenu1;

		private MenuItem menuItem1;

		private MenuItem menuItem2;

		private MenuItem menuItem3;

		private MenuItem menuItem4;

		private MenuItem menuItem5;

		private MenuItem menuItem6;

		private MenuItem menuItem7;

		private ImageList imageList1;

		private MenuItem menuItem8;

		private MenuItem menuItem9;

		private MenuItem menuItem10;

		private MenuItem menuItem11;

		private MenuItem menuItem12;

		private MenuItem menuItem13;

		private MenuItem menuItem14;

		private StatusBarPanel statusBarPanel3;

		private MenuItem menuItem15;

		private MenuItem menuItem16;

		private MenuItem menuItem17;

		private StatusBarPanel statusBarPanel4;

		private MenuItem menuItem18;

		private MenuItem menuItem19;

		private MenuItem menuItem20;

		private FlickerFreePanel GraphPanel;

		private System.Windows.Forms.Timer timer1;

		private MenuItem menuItem21;

		private MenuItem menuItem22;

		private MenuItem menuItem23;

		private ToolStrip toolStrip1;

		private ToolStripTextBox toolStripTextBox1;

		private ToolStripButton toolStripButton1;

		private ToolStripTextBox toolStripTextBox2;

		private ToolStripComboBox toolStripComboBox1;

		private ToolStripButton toolStripButton2;

		private ToolStripSeparator toolStripSeparator1;

		private ToolStripButton toolStripButton3;

		private ToolStripSeparator toolStripSeparator2;

		private ToolStripButton toolStripButton4;

		private MenuItem menuItem25;

		private MenuItem menuItem26;

		private ToolStripComboBox toolStripComboBox2;

		private MenuItem menuItem27;

		private MenuItem menuItem28;

		private MenuItem menuItem29;

		private MenuItem menuItem30;

		private MenuItem menuItem32;

		private MenuItem menuItem33;

		private MenuItem menuItem34;

		private MenuItem menuItem35;

		private MenuItem menuItem36;

		private MenuItem menuItem37;

		private MenuItem menuItem38;

		private MenuItem menuItem39;

		private MenuItem menuItem40;

		private MenuItem menuItem41;

		private MenuItem menuItem42;

		private MenuItem menuItem43;

		private MenuItem menuItem44;

		private MenuItem menuItem45;

		private MenuItem menuItem24;

		private MenuItem menuItem49;

		private MenuItem menuItem50;

		private MenuItem menuItem52;

		private MenuItem menuItem46;

		private MenuItem menuItem53;

		private MenuItem menuItem54;

		private MenuItem menuItem56;

		private MenuItem menuItem57;

		private MenuItem menuItem58;

		private MenuItem menuItem31;

		private MenuItem menuItem51;

		private MenuItem menuItem59;

		private MenuItem menuItem61;

		private MenuItem menuItem62;

		private MenuItem menuItem63;

		private MenuItem menuItem64;

		private MenuItem menuItem60;

		private MenuItem menuItem65;

		private MenuItem menuItem66;

		private MenuItem menuItem67;

		private MenuItem menuItem68;

		private MenuItem menuItem69;

		private MenuItem menuItem70;

		private MenuItem menuItem47;

		private MenuItem menuItem48;

		private MenuItem menuItem55;

		private MenuItem menuItem71;

		private MenuItem menuItem72;

		private MenuItem menuItem73;

		private MenuItem menuItem74;

		private MenuItem menuItem75;
        private MenuItem menuItem76;
        private MenuItem menuItem77;
        private MenuItem menuItem78;
        private CheckBox checkBox_ShowTextNew;
        private RichTextBox richTextBox;
        private CheckBox checkBox1;
        private MenuItem menuItem79;
        private MenuItem menuItem80;
        private IContainer components;

		public Form1()
		{
			Show_Chat.WriteLine(4, "Load Chat Success!!!");
			InitializeComponent();
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing && components != null)
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		private void InitializeComponent()
		{
            this.components = new System.ComponentModel.Container();
            this.statusBar1 = new System.Windows.Forms.StatusBar();
            this.statusBarPanel1 = new System.Windows.Forms.StatusBarPanel();
            this.statusBarPanel2 = new System.Windows.Forms.StatusBarPanel();
            this.statusBarPanel3 = new System.Windows.Forms.StatusBarPanel();
            this.statusBarPanel4 = new System.Windows.Forms.StatusBarPanel();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.mainMenu1 = new System.Windows.Forms.MainMenu(this.components);
            this.menuItem1 = new System.Windows.Forms.MenuItem();
            this.menuItem32 = new System.Windows.Forms.MenuItem();
            this.menuItem3 = new System.Windows.Forms.MenuItem();
            this.menuItem2 = new System.Windows.Forms.MenuItem();
            this.menuItem29 = new System.Windows.Forms.MenuItem();
            this.menuItem17 = new System.Windows.Forms.MenuItem();
            this.menuItem31 = new System.Windows.Forms.MenuItem();
            this.menuItem4 = new System.Windows.Forms.MenuItem();
            this.menuItem5 = new System.Windows.Forms.MenuItem();
            this.menuItem27 = new System.Windows.Forms.MenuItem();
            this.menuItem37 = new System.Windows.Forms.MenuItem();
            this.menuItem20 = new System.Windows.Forms.MenuItem();
            this.menuItem38 = new System.Windows.Forms.MenuItem();
            this.menuItem19 = new System.Windows.Forms.MenuItem();
            this.menuItem15 = new System.Windows.Forms.MenuItem();
            this.menuItem18 = new System.Windows.Forms.MenuItem();
            this.menuItem21 = new System.Windows.Forms.MenuItem();
            this.menuItem26 = new System.Windows.Forms.MenuItem();
            this.menuItem62 = new System.Windows.Forms.MenuItem();
            this.menuItem63 = new System.Windows.Forms.MenuItem();
            this.menuItem33 = new System.Windows.Forms.MenuItem();
            this.menuItem34 = new System.Windows.Forms.MenuItem();
            this.menuItem35 = new System.Windows.Forms.MenuItem();
            this.menuItem36 = new System.Windows.Forms.MenuItem();
            this.menuItem54 = new System.Windows.Forms.MenuItem();
            this.menuItem51 = new System.Windows.Forms.MenuItem();
            this.menuItem66 = new System.Windows.Forms.MenuItem();
            this.menuItem59 = new System.Windows.Forms.MenuItem();
            this.menuItem61 = new System.Windows.Forms.MenuItem();
            this.menuItem6 = new System.Windows.Forms.MenuItem();
            this.menuItem7 = new System.Windows.Forms.MenuItem();
            this.menuItem30 = new System.Windows.Forms.MenuItem();
            this.menuItem28 = new System.Windows.Forms.MenuItem();
            this.menuItem8 = new System.Windows.Forms.MenuItem();
            this.menuItem22 = new System.Windows.Forms.MenuItem();
            this.menuItem23 = new System.Windows.Forms.MenuItem();
            this.menuItem9 = new System.Windows.Forms.MenuItem();
            this.menuItem25 = new System.Windows.Forms.MenuItem();
            this.menuItem10 = new System.Windows.Forms.MenuItem();
            this.menuItem11 = new System.Windows.Forms.MenuItem();
            this.menuItem12 = new System.Windows.Forms.MenuItem();
            this.menuItem13 = new System.Windows.Forms.MenuItem();
            this.menuItem50 = new System.Windows.Forms.MenuItem();
            this.menuItem14 = new System.Windows.Forms.MenuItem();
            this.menuItem16 = new System.Windows.Forms.MenuItem();
            this.menuItem39 = new System.Windows.Forms.MenuItem();
            this.menuItem42 = new System.Windows.Forms.MenuItem();
            this.menuItem43 = new System.Windows.Forms.MenuItem();
            this.menuItem44 = new System.Windows.Forms.MenuItem();
            this.menuItem45 = new System.Windows.Forms.MenuItem();
            this.menuItem24 = new System.Windows.Forms.MenuItem();
            this.menuItem52 = new System.Windows.Forms.MenuItem();
            this.menuItem46 = new System.Windows.Forms.MenuItem();
            this.menuItem53 = new System.Windows.Forms.MenuItem();
            this.menuItem65 = new System.Windows.Forms.MenuItem();
            this.menuItem80 = new System.Windows.Forms.MenuItem();
            this.menuItem40 = new System.Windows.Forms.MenuItem();
            this.menuItem41 = new System.Windows.Forms.MenuItem();
            this.menuItem49 = new System.Windows.Forms.MenuItem();
            this.menuItem64 = new System.Windows.Forms.MenuItem();
            this.menuItem60 = new System.Windows.Forms.MenuItem();
            this.menuItem48 = new System.Windows.Forms.MenuItem();
            this.menuItem55 = new System.Windows.Forms.MenuItem();
            this.menuItem71 = new System.Windows.Forms.MenuItem();
            this.menuItem72 = new System.Windows.Forms.MenuItem();
            this.menuItem73 = new System.Windows.Forms.MenuItem();
            this.menuItem56 = new System.Windows.Forms.MenuItem();
            this.menuItem57 = new System.Windows.Forms.MenuItem();
            this.menuItem58 = new System.Windows.Forms.MenuItem();
            this.menuItem74 = new System.Windows.Forms.MenuItem();
            this.menuItem75 = new System.Windows.Forms.MenuItem();
            this.menuItem67 = new System.Windows.Forms.MenuItem();
            this.menuItem68 = new System.Windows.Forms.MenuItem();
            this.menuItem69 = new System.Windows.Forms.MenuItem();
            this.menuItem70 = new System.Windows.Forms.MenuItem();
            this.menuItem47 = new System.Windows.Forms.MenuItem();
            this.menuItem76 = new System.Windows.Forms.MenuItem();
            this.menuItem77 = new System.Windows.Forms.MenuItem();
            this.menuItem78 = new System.Windows.Forms.MenuItem();
            this.menuItem79 = new System.Windows.Forms.MenuItem();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.toolStripTextBox1 = new System.Windows.Forms.ToolStripTextBox();
            this.toolStripComboBox2 = new System.Windows.Forms.ToolStripComboBox();
            this.toolStripButton1 = new System.Windows.Forms.ToolStripButton();
            this.toolStripTextBox2 = new System.Windows.Forms.ToolStripTextBox();
            this.toolStripComboBox1 = new System.Windows.Forms.ToolStripComboBox();
            this.toolStripButton2 = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripButton3 = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripButton4 = new System.Windows.Forms.ToolStripButton();
            this.checkBox_ShowTextNew = new System.Windows.Forms.CheckBox();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.GraphPanel = new RxjhServer.FlickerFreePanel();
            this.richTextBox = new System.Windows.Forms.RichTextBox();
            ((System.ComponentModel.ISupportInitialize)(this.statusBarPanel1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.statusBarPanel2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.statusBarPanel3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.statusBarPanel4)).BeginInit();
            this.toolStrip1.SuspendLayout();
            this.GraphPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // statusBar1
            // 
            this.statusBar1.Location = new System.Drawing.Point(0, 404);
            this.statusBar1.Name = "statusBar1";
            this.statusBar1.Panels.AddRange(new System.Windows.Forms.StatusBarPanel[] {
            this.statusBarPanel1,
            this.statusBarPanel2,
            this.statusBarPanel3,
            this.statusBarPanel4});
            this.statusBar1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.statusBar1.ShowPanels = true;
            this.statusBar1.Size = new System.Drawing.Size(964, 23);
            this.statusBar1.TabIndex = 6;
            this.statusBar1.Text = "statusBar1";
            // 
            // statusBarPanel1
            // 
            this.statusBarPanel1.Alignment = System.Windows.Forms.HorizontalAlignment.Right;
            this.statusBarPanel1.Name = "statusBarPanel1";
            this.statusBarPanel1.Text = "Connect      1000      Online      1000";
            this.statusBarPanel1.Width = 200;
            // 
            // statusBarPanel2
            // 
            this.statusBarPanel2.Alignment = System.Windows.Forms.HorizontalAlignment.Right;
            this.statusBarPanel2.Name = "statusBarPanel2";
            this.statusBarPanel2.Width = 160;
            // 
            // statusBarPanel3
            // 
            this.statusBarPanel3.Alignment = System.Windows.Forms.HorizontalAlignment.Right;
            this.statusBarPanel3.Name = "statusBarPanel3";
            this.statusBarPanel3.Width = 180;
            // 
            // statusBarPanel4
            // 
            this.statusBarPanel4.Name = "statusBarPanel4";
            this.statusBarPanel4.Text = "statusBarPanel4";
            this.statusBarPanel4.Width = 120;
            // 
            // imageList1
            // 
            this.imageList1.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit;
            this.imageList1.ImageSize = new System.Drawing.Size(16, 16);
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            // 
            // mainMenu1
            // 
            this.mainMenu1.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.menuItem1,
            this.menuItem4,
            this.menuItem6,
            this.menuItem40,
            this.menuItem56,
            this.menuItem67,
            this.menuItem76,
            this.menuItem79});
            // 
            // menuItem1
            // 
            this.menuItem1.Index = 0;
            this.menuItem1.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.menuItem32,
            this.menuItem3,
            this.menuItem2,
            this.menuItem29,
            this.menuItem17,
            this.menuItem31});
            this.menuItem1.Text = "Service";
            // 
            // menuItem32
            // 
            this.menuItem32.Index = 0;
            this.menuItem32.Text = "Start login service";
            this.menuItem32.Click += new System.EventHandler(this.menuItem32_Click);
            // 
            // menuItem3
            // 
            this.menuItem3.Index = 1;
            this.menuItem3.Text = "Stop login service";
            this.menuItem3.Click += new System.EventHandler(this.menuItem3_Click);
            // 
            // menuItem2
            // 
            this.menuItem2.Index = 2;
            this.menuItem2.Text = "Stop the main service";
            this.menuItem2.Click += new System.EventHandler(this.menuItem2_Click);
            // 
            // menuItem29
            // 
            this.menuItem29.Index = 3;
            this.menuItem29.Text = "Thread stop";
            this.menuItem29.Click += new System.EventHandler(this.menuItem29_Click);
            // 
            // menuItem17
            // 
            this.menuItem17.Index = 4;
            this.menuItem17.Text = "Archive character";
            this.menuItem17.Click += new System.EventHandler(this.menuItem17_Click);
            // 
            // menuItem31
            // 
            this.menuItem31.Index = 5;
            this.menuItem31.Text = "Archive all";
            this.menuItem31.Click += new System.EventHandler(this.menuItem31_Click_1);
            // 
            // menuItem4
            // 
            this.menuItem4.Index = 1;
            this.menuItem4.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.menuItem5,
            this.menuItem27,
            this.menuItem37,
            this.menuItem20,
            this.menuItem38,
            this.menuItem19,
            this.menuItem15,
            this.menuItem18,
            this.menuItem21,
            this.menuItem26,
            this.menuItem62,
            this.menuItem33,
            this.menuItem34,
            this.menuItem35,
            this.menuItem36,
            this.menuItem54,
            this.menuItem51,
            this.menuItem66,
            this.menuItem59,
            this.menuItem61});
            this.menuItem4.Text = "Control";
            // 
            // menuItem5
            // 
            this.menuItem5.Index = 0;
            this.menuItem5.Text = "user";
            this.menuItem5.Click += new System.EventHandler(this.menuItem5_Click);
            // 
            // menuItem27
            // 
            this.menuItem27.Index = 1;
            this.menuItem27.Text = "Team up";
            this.menuItem27.Click += new System.EventHandler(this.menuItem27_Click);
            // 
            // menuItem37
            // 
            this.menuItem37.Index = 2;
            this.menuItem37.Text = "Ground items";
            this.menuItem37.Click += new System.EventHandler(this.menuItem37_Click);
            // 
            // menuItem20
            // 
            this.menuItem20.Checked = true;
            this.menuItem20.Index = 3;
            this.menuItem20.Text = "Show record";
            this.menuItem20.Click += new System.EventHandler(this.menuItem20_Click);
            // 
            // menuItem38
            // 
            this.menuItem38.Index = 4;
            this.menuItem38.Text = "Show drop";
            this.menuItem38.Click += new System.EventHandler(this.menuItem38_Click);
            // 
            // menuItem19
            // 
            this.menuItem19.Index = 5;
            this.menuItem19.Text = "Log";
            this.menuItem19.Click += new System.EventHandler(this.menuItem19_Click);
            // 
            // menuItem15
            // 
            this.menuItem15.Index = 6;
            this.menuItem15.Text = "Record packet";
            this.menuItem15.Click += new System.EventHandler(this.menuItem15_Click);
            // 
            // menuItem18
            // 
            this.menuItem18.Index = 7;
            this.menuItem18.Text = "Authentication server";
            this.menuItem18.Click += new System.EventHandler(this.menuItem18_Click);
            // 
            // menuItem21
            // 
            this.menuItem21.Checked = true;
            this.menuItem21.Index = 8;
            this.menuItem21.Text = "Check copy";
            this.menuItem21.Click += new System.EventHandler(this.menuItem21_Click);
            // 
            // menuItem26
            // 
            this.menuItem26.Index = 9;
            this.menuItem26.Text = "Check SQL";
            this.menuItem26.Click += new System.EventHandler(this.menuItem26_Click);
            // 
            // menuItem62
            // 
            this.menuItem62.Index = 10;
            this.menuItem62.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.menuItem63});
            this.menuItem62.Text = "Clear open area data with one click";
            // 
            // menuItem63
            // 
            this.menuItem63.Index = 0;
            this.menuItem63.Text = "OK to clean up?";
            this.menuItem63.Click += new System.EventHandler(this.menuItem63_Click);
            // 
            // menuItem33
            // 
            this.menuItem33.Index = 11;
            this.menuItem33.Text = "Clean up character data";
            this.menuItem33.Click += new System.EventHandler(this.menuItem33_Click);
            // 
            // menuItem34
            // 
            this.menuItem34.Index = 12;
            this.menuItem34.Text = "Clean up personal warehouse";
            this.menuItem34.Click += new System.EventHandler(this.menuItem34_Click);
            // 
            // menuItem35
            // 
            this.menuItem35.Index = 13;
            this.menuItem35.Text = "Clean up the Zonghe warehouse";
            this.menuItem35.Click += new System.EventHandler(this.menuItem35_Click);
            // 
            // menuItem36
            // 
            this.menuItem36.Index = 14;
            this.menuItem36.Text = "Clean up gang data";
            this.menuItem36.Click += new System.EventHandler(this.menuItem36_Click);
            // 
            // menuItem54
            // 
            this.menuItem54.Index = 15;
            this.menuItem54.Text = "Open the training map";
            this.menuItem54.Click += new System.EventHandler(this.menuItem54_Click);
            // 
            // menuItem51
            // 
            this.menuItem51.Index = 16;
            this.menuItem51.Text = "OPEN WAR BULE VS RED 1";
            this.menuItem51.Click += new System.EventHandler(this.menuItem51_Click);
            // 
            // menuItem66
            // 
            this.menuItem66.Index = 17;
            this.menuItem66.Text = "Open War Guild";
            this.menuItem66.Click += new System.EventHandler(this.menuItem66_Click);
            // 
            // menuItem59
            // 
            this.menuItem59.Index = 18;
            this.menuItem59.Text = "Start the war Bule SV Red 2";
            this.menuItem59.Click += new System.EventHandler(this.menuItem59_Click);
            // 
            // menuItem61
            // 
            this.menuItem61.Index = 19;
            this.menuItem61.Text = "Unanimous switch";
            this.menuItem61.Click += new System.EventHandler(this.menuItem61_Click);
            // 
            // menuItem6
            // 
            this.menuItem6.Index = 2;
            this.menuItem6.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.menuItem7,
            this.menuItem30,
            this.menuItem28,
            this.menuItem8,
            this.menuItem22,
            this.menuItem23,
            this.menuItem9,
            this.menuItem25,
            this.menuItem10,
            this.menuItem11,
            this.menuItem12,
            this.menuItem13,
            this.menuItem50,
            this.menuItem14,
            this.menuItem16,
            this.menuItem39,
            this.menuItem42,
            this.menuItem43,
            this.menuItem44,
            this.menuItem45,
            this.menuItem24,
            this.menuItem52,
            this.menuItem46,
            this.menuItem53,
            this.menuItem65,
            this.menuItem80});
            this.menuItem6.Text = "Reread";
            // 
            // menuItem7
            // 
            this.menuItem7.Index = 0;
            this.menuItem7.Text = "Reread all configurations";
            this.menuItem7.Click += new System.EventHandler(this.menuItem7_Click);
            // 
            // menuItem30
            // 
            this.menuItem30.Index = 1;
            this.menuItem30.Text = "Reread martial arts data";
            this.menuItem30.Click += new System.EventHandler(this.menuItem30_Click);
            // 
            // menuItem28
            // 
            this.menuItem28.Index = 2;
            this.menuItem28.Text = "Reread filter";
            this.menuItem28.Click += new System.EventHandler(this.menuItem28_Click);
            // 
            // menuItem8
            // 
            this.menuItem8.Index = 3;
            this.menuItem8.Text = "Reread NPC";
            this.menuItem8.Click += new System.EventHandler(this.menuItem8_Click);
            // 
            // menuItem22
            // 
            this.menuItem22.Index = 4;
            this.menuItem22.Text = "Reread monster data";
            this.menuItem22.Click += new System.EventHandler(this.menuItem22_Click);
            // 
            // menuItem23
            // 
            this.menuItem23.Index = 5;
            this.menuItem23.Text = "Reread BOSS item drop";
            this.menuItem23.Click += new System.EventHandler(this.menuItem23_Click);
            // 
            // menuItem9
            // 
            this.menuItem9.Index = 6;
            this.menuItem9.Text = "Reread item drop";
            this.menuItem9.Click += new System.EventHandler(this.menuItem9_Click);
            // 
            // menuItem25
            // 
            this.menuItem25.Index = 7;
            this.menuItem25.Text = "Reread master monster item drop";
            this.menuItem25.Click += new System.EventHandler(this.menuItem25_Click);
            // 
            // menuItem10
            // 
            this.menuItem10.Index = 8;
            this.menuItem10.Text = "Reread out of the box";
            this.menuItem10.Click += new System.EventHandler(this.menuItem10_Click);
            // 
            // menuItem11
            // 
            this.menuItem11.Index = 9;
            this.menuItem11.Text = "Reread item";
            this.menuItem11.Click += new System.EventHandler(this.menuItem11_Click);
            // 
            // menuItem12
            // 
            this.menuItem12.Index = 10;
            this.menuItem12.Text = "Reread the NPC shop";
            this.menuItem12.Click += new System.EventHandler(this.menuItem12_Click);
            // 
            // menuItem13
            // 
            this.menuItem13.Index = 11;
            this.menuItem13.Text = "Reread teleport";
            this.menuItem13.Click += new System.EventHandler(this.menuItem13_Click);
            // 
            // menuItem50
            // 
            this.menuItem50.Index = 12;
            this.menuItem50.Text = "Reread custom mobile data";
            this.menuItem50.Click += new System.EventHandler(this.menuItem50_Click);
            // 
            // menuItem14
            // 
            this.menuItem14.Index = 13;
            this.menuItem14.Text = "Reread automatic announcements";
            this.menuItem14.Click += new System.EventHandler(this.menuItem14_Click);
            // 
            // menuItem16
            // 
            this.menuItem16.Index = 14;
            this.menuItem16.Text = "Reread configuration file";
            this.menuItem16.Click += new System.EventHandler(this.menuItem16_Click);
            // 
            // menuItem39
            // 
            this.menuItem39.Index = 15;
            this.menuItem39.Text = "Reread script";
            this.menuItem39.Click += new System.EventHandler(this.menuItem39_Click);
            // 
            // menuItem42
            // 
            this.menuItem42.Index = 16;
            this.menuItem42.Text = "Reread the production list";
            this.menuItem42.Click += new System.EventHandler(this.menuItem42_Click);
            // 
            // menuItem43
            // 
            this.menuItem43.Index = 17;
            this.menuItem43.Text = "Reread the data of Baibaoge";
            this.menuItem43.Click += new System.EventHandler(this.menuItem43_Click);
            // 
            // menuItem44
            // 
            this.menuItem44.Index = 18;
            this.menuItem44.Text = "Reread package data";
            this.menuItem44.Click += new System.EventHandler(this.menuItem44_Click);
            // 
            // menuItem45
            // 
            this.menuItem45.Index = 19;
            this.menuItem45.Text = "Reread level rewards";
            this.menuItem45.Click += new System.EventHandler(this.menuItem45_Click);
            // 
            // menuItem24
            // 
            this.menuItem24.Index = 20;
            this.menuItem24.Text = "Redeem reread items";
            this.menuItem24.Click += new System.EventHandler(this.menuItem24_Click);
            // 
            // menuItem52
            // 
            this.menuItem52.Index = 21;
            this.menuItem52.Text = "Reread task data";
            this.menuItem52.Click += new System.EventHandler(this.menuItem52_Click);
            // 
            // menuItem46
            // 
            this.menuItem46.Index = 22;
            this.menuItem46.Text = "Reread Qigong bonus rate";
            this.menuItem46.Click += new System.EventHandler(this.menuItem46_Click);
            // 
            // menuItem53
            // 
            this.menuItem53.Index = 23;
            this.menuItem53.Text = "Reread stone settings";
            this.menuItem53.Click += new System.EventHandler(this.menuItem53_Click);
            // 
            // menuItem65
            // 
            this.menuItem65.Index = 24;
            this.menuItem65.Text = "Re-read item recycling";
            this.menuItem65.Click += new System.EventHandler(this.menuItem65_Click);
            // 
            // menuItem80
            // 
            this.menuItem80.Index = 25;
            this.menuItem80.Text = "Rerad Move Map";
            this.menuItem80.Click += new System.EventHandler(this.menuItem80_Click);
            // 
            // menuItem40
            // 
            this.menuItem40.Index = 3;
            this.menuItem40.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.menuItem41,
            this.menuItem49,
            this.menuItem64,
            this.menuItem60,
            this.menuItem48,
            this.menuItem55,
            this.menuItem71,
            this.menuItem72,
            this.menuItem73});
            this.menuItem40.Text = "Tool";
            // 
            // menuItem41
            // 
            this.menuItem41.Index = 0;
            this.menuItem41.Text = "YBQ editor";
            this.menuItem41.Click += new System.EventHandler(this.menuItem41_Click);
            // 
            // menuItem49
            // 
            this.menuItem49.Index = 1;
            this.menuItem49.Text = "YBI editor";
            this.menuItem49.Click += new System.EventHandler(this.menuItem49_Click);
            // 
            // menuItem64
            // 
            this.menuItem64.Index = 2;
            this.menuItem64.Text = "Online GM tool";
            this.menuItem64.Click += new System.EventHandler(this.menuItem64_Click);
            // 
            // menuItem60
            // 
            this.menuItem60.Index = 3;
            this.menuItem60.Text = "Online rename tool";
            this.menuItem60.Click += new System.EventHandler(this.menuItem60_Click);
            // 
            // menuItem48
            // 
            this.menuItem48.Index = 4;
            this.menuItem48.Text = "Online announcement modification tool";
            this.menuItem48.Click += new System.EventHandler(this.menuItem48_Click_1);
            // 
            // menuItem55
            // 
            this.menuItem55.Index = 5;
            this.menuItem55.Text = "Online store modification tool";
            this.menuItem55.Click += new System.EventHandler(this.menuItem55_Click);
            // 
            // menuItem71
            // 
            this.menuItem71.Index = 6;
            this.menuItem71.Text = "Online item modification tool";
            this.menuItem71.Click += new System.EventHandler(this.menuItem71_Click);
            // 
            // menuItem72
            // 
            this.menuItem72.Index = 7;
            this.menuItem72.Text = "Online Baibaoge modification tool";
            this.menuItem72.Click += new System.EventHandler(this.menuItem72_Click);
            // 
            // menuItem73
            // 
            this.menuItem73.Index = 8;
            this.menuItem73.Text = "Online unboxing data modification tool";
            this.menuItem73.Click += new System.EventHandler(this.menuItem73_Click);
            // 
            // menuItem56
            // 
            this.menuItem56.Index = 4;
            this.menuItem56.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.menuItem57,
            this.menuItem58,
            this.menuItem74,
            this.menuItem75});
            this.menuItem56.Text = "Setup";
            // 
            // menuItem57
            // 
            this.menuItem57.Index = 0;
            this.menuItem57.Text = "Network settings";
            this.menuItem57.Click += new System.EventHandler(this.menuItem57_Click);
            // 
            // menuItem58
            // 
            this.menuItem58.Index = 1;
            this.menuItem58.Text = "Anti-CC setting";
            this.menuItem58.Click += new System.EventHandler(this.menuItem58_Click);
            // 
            // menuItem74
            // 
            this.menuItem74.Index = 2;
            this.menuItem74.Text = "All members cross the line";
            this.menuItem74.Click += new System.EventHandler(this.menuItem74_Click);
            // 
            // menuItem75
            // 
            this.menuItem75.Index = 3;
            this.menuItem75.Text = "Real-time mobile parameters";
            this.menuItem75.Click += new System.EventHandler(this.menuItem75_Click);
            // 
            // menuItem67
            // 
            this.menuItem67.Index = 5;
            this.menuItem67.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.menuItem68,
            this.menuItem69,
            this.menuItem70,
            this.menuItem47});
            this.menuItem67.Text = "Database tools";
            // 
            // menuItem68
            // 
            this.menuItem68.Index = 0;
            this.menuItem68.Text = "Qigong control";
            this.menuItem68.Click += new System.EventHandler(this.menuItem68_Click);
            // 
            // menuItem69
            // 
            this.menuItem69.Index = 1;
            this.menuItem69.Text = "Stone control";
            this.menuItem69.Click += new System.EventHandler(this.menuItem69_Click);
            // 
            // menuItem70
            // 
            this.menuItem70.Index = 2;
            this.menuItem70.Text = "NPC control";
            this.menuItem70.Click += new System.EventHandler(this.menuItem70_Click);
            // 
            // menuItem47
            // 
            this.menuItem47.Index = 3;
            this.menuItem47.Text = "Monster spawning control";
            this.menuItem47.Click += new System.EventHandler(this.menuItem47_Click);
            // 
            // menuItem76
            // 
            this.menuItem76.Index = 6;
            this.menuItem76.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.menuItem77,
            this.menuItem78});
            this.menuItem76.Text = "Tools Gm";
            // 
            // menuItem77
            // 
            this.menuItem77.Index = 0;
            this.menuItem77.Text = "Add Items";
            this.menuItem77.Click += new System.EventHandler(this.menuItem77_Click);
            // 
            // menuItem78
            // 
            this.menuItem78.Index = 1;
            this.menuItem78.Text = "Check Kho";
            this.menuItem78.Click += new System.EventHandler(this.menuItem78_Click);
            // 
            // menuItem79
            // 
            this.menuItem79.Index = 7;
            this.menuItem79.Text = "Chat in game";
            this.menuItem79.Click += new System.EventHandler(this.menuItem79_Click);
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // toolStrip1
            // 
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripTextBox1,
            this.toolStripComboBox2,
            this.toolStripButton1,
            this.toolStripTextBox2,
            this.toolStripComboBox1,
            this.toolStripButton2,
            this.toolStripSeparator1,
            this.toolStripButton3,
            this.toolStripSeparator2,
            this.toolStripButton4});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(964, 28);
            this.toolStrip1.TabIndex = 15;
            this.toolStrip1.Tag = "";
            this.toolStrip1.Text = "toolStrip1";
            // 
            // toolStripTextBox1
            // 
            this.toolStripTextBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.toolStripTextBox1.Name = "toolStripTextBox1";
            this.toolStripTextBox1.Size = new System.Drawing.Size(199, 28);
            // 
            // toolStripComboBox2
            // 
            this.toolStripComboBox2.DropDownWidth = 75;
            this.toolStripComboBox2.IntegralHeight = false;
            this.toolStripComboBox2.Items.AddRange(new object[] {
            "Bình Thường",
            "Mã hóa"});
            this.toolStripComboBox2.Name = "toolStripComboBox2";
            this.toolStripComboBox2.Size = new System.Drawing.Size(90, 28);
            this.toolStripComboBox2.Text = "Bình Thường";
            this.toolStripComboBox2.Click += new System.EventHandler(this.toolStripComboBox2_Click);
            // 
            // toolStripButton1
            // 
            this.toolStripButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButton1.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton1.Name = "toolStripButton1";
            this.toolStripButton1.Size = new System.Drawing.Size(46, 25);
            this.toolStripButton1.Text = "Send";
            this.toolStripButton1.Click += new System.EventHandler(this.toolStripButton1_Click);
            // 
            // toolStripTextBox2
            // 
            this.toolStripTextBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.toolStripTextBox2.Name = "toolStripTextBox2";
            this.toolStripTextBox2.Size = new System.Drawing.Size(100, 28);
            this.toolStripTextBox2.Text = "Nội Dung";
            // 
            // toolStripComboBox1
            // 
            this.toolStripComboBox1.Items.AddRange(new object[] {
            "10",
            "9"});
            this.toolStripComboBox1.Name = "toolStripComboBox1";
            this.toolStripComboBox1.Size = new System.Drawing.Size(90, 28);
            this.toolStripComboBox1.Text = "10";
            // 
            // toolStripButton2
            // 
            this.toolStripButton2.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButton2.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton2.Name = "toolStripButton2";
            this.toolStripButton2.Size = new System.Drawing.Size(46, 25);
            this.toolStripButton2.Text = "Send";
            this.toolStripButton2.Click += new System.EventHandler(this.toolStripButton2_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 28);
            // 
            // toolStripButton3
            // 
            this.toolStripButton3.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButton3.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton3.Name = "toolStripButton3";
            this.toolStripButton3.Size = new System.Drawing.Size(97, 25);
            this.toolStripButton3.Text = "Review users";
            this.toolStripButton3.Click += new System.EventHandler(this.toolStripButton3_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(6, 28);
            // 
            // toolStripButton4
            // 
            this.toolStripButton4.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButton4.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton4.Name = "toolStripButton4";
            this.toolStripButton4.Size = new System.Drawing.Size(57, 25);
            this.toolStripButton4.Text = "Search";
            this.toolStripButton4.Click += new System.EventHandler(this.toolStripButton4_Click);
            // 
            // checkBox_ShowTextNew
            // 
            this.checkBox_ShowTextNew.AutoSize = true;
            this.checkBox_ShowTextNew.Location = new System.Drawing.Point(770, 3);
            this.checkBox_ShowTextNew.Name = "checkBox_ShowTextNew";
            this.checkBox_ShowTextNew.Size = new System.Drawing.Size(57, 21);
            this.checkBox_ShowTextNew.TabIndex = 18;
            this.checkBox_ShowTextNew.Text = "Text";
            this.checkBox_ShowTextNew.UseVisualStyleBackColor = true;
            this.checkBox_ShowTextNew.CheckedChanged += new System.EventHandler(this.checkBox_ShowTextNew_CheckedChanged);
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Location = new System.Drawing.Point(833, 4);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(97, 21);
            this.checkBox1.TabIndex = 19;
            this.checkBox1.Text = "Clead Text";
            this.checkBox1.UseVisualStyleBackColor = true;
            this.checkBox1.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // GraphPanel
            // 
            this.GraphPanel.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.GraphPanel.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.GraphPanel.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.GraphPanel.Controls.Add(this.richTextBox);
            this.GraphPanel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.GraphPanel.ForeColor = System.Drawing.SystemColors.Window;
            this.GraphPanel.Location = new System.Drawing.Point(0, 31);
            this.GraphPanel.Name = "GraphPanel";
            this.GraphPanel.Size = new System.Drawing.Size(964, 367);
            this.GraphPanel.TabIndex = 0;
            this.GraphPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.GraphPanel_Paint);
            // 
            // richTextBox
            // 
            this.richTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.richTextBox.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.richTextBox.Font = new System.Drawing.Font("Lucida Console", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.richTextBox.ForeColor = System.Drawing.SystemColors.Window;
            this.richTextBox.HideSelection = false;
            this.richTextBox.Location = new System.Drawing.Point(-2, 24);
            this.richTextBox.MaxLength = 1024000;
            this.richTextBox.Name = "richTextBox";
            this.richTextBox.ReadOnly = true;
            this.richTextBox.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Horizontal;
            this.richTextBox.Size = new System.Drawing.Size(964, 341);
            this.richTextBox.TabIndex = 19;
            this.richTextBox.Text = "";
            this.richTextBox.WordWrap = false;
            this.richTextBox.TextChanged += new System.EventHandler(this.richTextBox_TextChanged);
            // 
            // Form1
            // 
            this.AutoScaleBaseSize = new System.Drawing.Size(6, 15);
            this.ClientSize = new System.Drawing.Size(964, 427);
            this.Controls.Add(this.checkBox1);
            this.Controls.Add(this.checkBox_ShowTextNew);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.statusBar1);
            this.Controls.Add(this.GraphPanel);
            this.Menu = this.mainMenu1;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "19.0 GS";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.Layout += new System.Windows.Forms.LayoutEventHandler(this.Form1_Layout);
            ((System.ComponentModel.ISupportInitialize)(this.statusBarPanel1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.statusBarPanel2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.statusBarPanel3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.statusBarPanel4)).EndInit();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.GraphPanel.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

		}

		[STAThread]
		private static void Main()
		{
			try
			{
				Application.Run(new Form1());
			}
			catch (Exception ex)
			{
				MessageBox.Show("Main  error" + ex);
			}
		}

		private void Form1_Load(object sender, EventArgs e)
		{
			try
			{
				timerThread = new Thread(new Timer.TimerThread().TimerMain);
				timerThread.Name = "Timer  Thread";
				timerThread.Start();
				world = new World();
				world.SetConfig();
				world.SetConfig3();
				world.SetConfig2();
				if (World.检查数据库配置())
				{
					world.SetMonSter();
					world.SetNpc();
					world.SetDrop();
					world.Set_GSDrop();
					world.SetBossDrop();
					world.SetOpen();
					world.Set套装();
					world.SetBbgItem();
					world.SetLever();
					world.SetWxLever();
					world.SetKONGFU();
					world.SetItme();
					world.SetShop();
					world.SetMover();
					world.Set公告();
					world.Set等级奖励();
					world.Set物品兑换();
					world.Set加载物品回收();
					world.SetMove();
					world.Set制药物品();
					world.Set安全区();
					world.SetKill();
					world.SetJianc();
					world.Set升天气功();
					world.Set制作物品();
					world.SetScript();
					world.Set任务数据新();
					world.SetQG();
					world.Set石头属性();
					world.荣誉门派排行();
					World.更新所有排行数据();
					world.荣誉门派排行();
					World.conn = new Connect();
					World.conn.Sestup();
					listener_0 = new RxjhServer.Network.Listener((ushort)World.游戏服务器端口);
					new AuthServer(World.百宝阁服务器IP, World.百宝阁服务器端口);
					Text = Text + "_" + World.服务器名 + "_" + Assembly.GetExecutingAssembly().GetName().Version.ToString();
					thThreadRead = new Thread(FlushAll);
					thThreadRead.Name = "FlushAll";
					thThreadRead.Priority = ThreadPriority.Lowest;
					thThreadRead.Start();
					World.游戏服务器端口1 = World.游戏服务器端口;
					new WGServer("127.0.0.1", World.转发器网关服务端口).Start();
					World.ycServerConnect = new AtServerConnect();
					World.ycServerConnect.Sestup();
					Timer.DelayCall(TimeSpan.FromMilliseconds(180000.0), TimeSpan.FromMilliseconds(180000.0), 自动公告事件);
					Timer.DelayCall(TimeSpan.FromMilliseconds(360000.0), TimeSpan.FromMilliseconds(360000.0), 自动更新荣誉);
					狮子吼 = new System.Timers.Timer(21000.0);
					狮子吼.Elapsed += 狮子吼事件;
					狮子吼.AutoReset = true;
					狮子吼.Enabled = true;
					自动连接 = new System.Timers.Timer(World.自动连接时间 * 1000);
					自动连接.Elapsed += 自动连接事件;
					自动连接.AutoReset = true;
					自动连接.Enabled = true;
					Thread1();
					ClassDllImport.LoadLib();

					this.richTextBox.ScrollBars = RichTextBoxScrollBars.Both;
					this.richTextBox.Visible = this.checkBox_ShowTextNew.Checked;
				}
			}
			catch (Exception ex)
			{
				WriteLine(1, "Form1_Load  error" + ex.Message);
			}
		}

		public void 自动更新荣誉()
		{
			int num;
			num = 10;
			int num2;
			num2 = 0;
			while (true)
			{
				switch (num2)
				{
				default:
					if (World.jlMsg == 1)
					{
						num2 = 2;
						continue;
					}
					break;
				case 2:
					WriteLine(0, "Refresh honor event");
					num2 = 1;
					continue;
				case 1:
					break;
				}
				break;
			}
			World.更新所有排行数据();
			world.荣誉门派排行();
			WriteLine(2, "Refresh the honor ranking data completed");
		}

		private void 自动连接事件(object sender, ElapsedEventArgs e)
		{
			int num;
			num = 12;
			自动连接.Interval = World.自动连接时间 * 1000;
			if (!World.主Socket)
			{
				menuItem2.Text = "停止主服务";
				if (listener_0 != null)
				{
					listener_0.Stop();
					listener_0 = null;
				}
				int num2;
				num2 = new Random().Next(10, 200);
				listener_0 = new RxjhServer.Network.Listener((ushort)(World.游戏服务器端口 + num2));
				World.端口更换通知();
			}
		}

		private void menuItem32_Click(object sender, EventArgs e)
		{
			int num;
			num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (World.conn != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					World.conn.Dispose();
					World.conn = null;
					num = 1;
					continue;
				case 1:
					break;
				}
				break;
			}
			World.conn = new Connect();
			World.conn.Sestup();
		}

		private void menuItem2_Click(object sender, EventArgs e)
		{
			int num;
			num = 0;
			if (listener_0 != null)
			{
				menuItem2.Text = "开始主服务";
				listener_0.Stop();
				listener_0 = null;
				return;
			}
			menuItem2.Text = "停止主服务";
			int num2;
			num2 = new Random().Next(10, 200);
			World.游戏服务器端口1 = World.游戏服务器端口 + num2;
			listener_0 = new RxjhServer.Network.Listener((ushort)World.游戏服务器端口1);
			World.停止服务器 = false;
			World.端口更换通知();
		}

		private void menuItem3_Click(object sender, EventArgs e)
		{
			int num;
			num = 12;
			int num2;
			num2 = 0;
			World.conn.Dispose();
			List<Players> list;
			list = new List<Players>();
			IEnumerator<Players> enumerator;
			enumerator = World.allConnectedChars.Values.GetEnumerator();
			try
			{
				num2 = 2;
				while (true)
				{
					num2 = 1;
					if (!enumerator.MoveNext())
					{
						break;
					}
					Players current;
					current = enumerator.Current;
					list.Add(current);
					num2 = 3;
				}
				num2 = 4;
				num2 = 0;
			}
			finally
			{
				num2 = 0;
				while (true)
				{
					switch (num2)
					{
					case 1:
						break;
					default:
						if (enumerator != null)
						{
							num2 = 2;
							continue;
						}
						break;
					case 2:
						enumerator.Dispose();
						num2 = 1;
						continue;
					}
					break;
				}
			}
			using (List<Players>.Enumerator enumerator2 = list.GetEnumerator())
			{
				num2 = 2;
				Players players;
				players = null;
				while (true)
				{
					num2 = 1;
					if (!enumerator2.MoveNext())
					{
						break;
					}
					players = enumerator2.Current;
					num2 = 3;
					try
					{
						num2 = 1;
						if (players.Client != null)
						{
							num2 = 0;
							players.Client.Dispose();
							num2 = 3;
						}
						num2 = 2;
					}
					catch (Exception ex)
					{
						WriteLine(1, "Save character data  error" + ex.Message);
					}
				}
				num2 = 4;
				num2 = 0;
			}
			list.Clear();
			World.停止服务器 = true;
		}

		private void 狮子吼事件(object sender, ElapsedEventArgs e)
		{
			World.Process狮子吼Queue();
		}

		private static void Thread1()
		{
			int num;
			num = 2;
			try
			{
				LuaFunction function;
				function = World.脚本.pLuaVM.GetFunction("OpenItmeTrigGer");
				if (function != null)
				{
					object[] args;
					args = new object[4]
					{
						0,
						100,
						0,
						1
					};
					function.Call(args);
				}
			}
			catch (Exception value)
			{
				Console.WriteLine(value);
			}
		}

		private void Form1_FormClosing(object sender, FormClosingEventArgs e)
		{
			int num;
			num = 16;
			try
			{
				int num2;
				num2 = 11;
				int num3;
				num3 = 11;
				while (true)
				{
					switch ((World.SqlPool.Count > 0) ? 2 : 4)
					{
					case 15:
						return;
					case 2:
						num2 = 3;
						num3 = 3;
						goto case 3;
					case 3:
						if (MessageBox.Show("The data queue is not yet complete  " + World.SqlPool.Count, "The data queue is not yet complete", MessageBoxButtons.OKCancel, MessageBoxIcon.Asterisk) == DialogResult.OK)
						{
							num2 = 0;
							num3 = 0;
							goto case 0;
						}
						e.Cancel = true;
						num2 = 5;
						num3 = 5;
						break;
					case 0:
						runn = true;
						timerThread.Abort();
						thThreadRead.Abort();
						num2 = 18;
						num3 = 18;
						goto case 18;
					case 4:
						if (World.allConnectedChars.Count > 0)
						{
							num2 = 16;
							num3 = 16;
							goto case 16;
						}
						runn = true;
						timerThread.Abort();
						thThreadRead.Abort();
						ClassDllImport.FreeLib();
						num2 = 1;
						num3 = 1;
						goto case 1;
					case 1:
						if (listener_0 == null)
						{
							break;
						}
						num2 = 19;
						num3 = 19;
						goto case 19;
					case 16:
						num2 = 9;
						num3 = 9;
						goto case 9;
					case 9:
						if (MessageBox.Show("There are people online  " + World.allConnectedChars.Count, "There are characters online", MessageBoxButtons.OKCancel, MessageBoxIcon.Asterisk) == DialogResult.OK)
						{
							num2 = 7;
							num3 = 7;
							goto case 7;
						}
						e.Cancel = true;
						num2 = 17;
						num3 = 17;
						break;
					case 7:
						runn = true;
						timerThread.Abort();
						thThreadRead.Abort();
						num2 = 6;
						num3 = 6;
						goto case 6;
					case 6:
						if (listener_0 == null)
						{
							break;
						}
						num2 = 14;
						num3 = 14;
						goto case 14;
					case 14:
						listener_0.Dispose();
						listener_0 = null;
						num2 = 12;
						num3 = 12;
						break;
					case 18:
						if (listener_0 == null)
						{
							break;
						}
						num2 = 13;
						num3 = 13;
						goto case 13;
					case 13:
						listener_0.Dispose();
						listener_0 = null;
						num2 = 10;
						num3 = 10;
						break;
					case 19:
						listener_0.Dispose();
						listener_0 = null;
						num2 = 8;
						num3 = 8;
						break;
					default:
						continue;
					case 5:
					case 8:
					case 10:
					case 12:
					case 17:
						break;
					}
					break;
				}
				num2 = 15;
				num3 = 15;
			}
			catch
			{
			}
		}

		private void FlushAll()
		{
			int num;
			num = 4;
			try
			{
				int num2;
				num2 = 4;
				int num3;
				num3 = 4;
				while (true)
				{
					num2 = 12;
					num3 = 12;
					while (true)
					{
						switch (runn ? 10 : 3)
						{
						case 8:
							return;
						case 3:
							if (World.自动开启连接)
							{
								num2 = 9;
								num3 = 9;
								goto case 9;
							}
							goto case 5;
						case 9:
							num2 = 11;
							num3 = 11;
							goto case 11;
						case 11:
							if (World.list.Count - World.allConnectedChars.Count > World.允许最大连接数)
							{
								num2 = 1;
								num3 = 1;
								goto case 1;
							}
							goto case 5;
						case 1:
							num2 = 7;
							num3 = 7;
							goto case 7;
						case 7:
							if (listener_0 != null)
							{
								num2 = 6;
								num3 = 6;
								goto case 6;
							}
							goto case 0;
						case 6:
							listener_0.Stop();
							listener_0 = null;
							num2 = 0;
							num3 = 0;
							goto case 0;
						case 0:
						{
							Random random;
							random = new Random();
							World.游戏服务器端口1 = World.游戏服务器端口 + random.Next(10, 200);
							listener_0 = new RxjhServer.Network.Listener((ushort)World.游戏服务器端口);
							World.端口更换通知();
							num2 = 5;
							num3 = 5;
							goto case 5;
						}
						case 5:
							Timer.Slice();
							Thread.Sleep(1);
							World.ProcessSqlQueue();
							num2 = 2;
							num3 = 2;
							break;
						case 10:
							num2 = 8;
							num3 = 8;
							return;
						case 12:
							continue;
						}
						break;
					}
				}
			}
			catch (Exception ex)
			{
				WriteLine(1, "FlushAll  错误" + ex.Message);
				if (!runn)
				{
					thThreadRead = new Thread(FlushAll);
					thThreadRead.Name = "FlushAll";
					thThreadRead.Start();
				}
			}
		}

		public void 自动公告事件()
		{
			int num;
			num = 19;
			int num2;
			num2 = 0;
			Queue queue;
			queue = null;
			Players players;
			players = null;
			Players players2;
			players2 = null;
			byte[] array;
			array = null;
			IEnumerator<Players> enumerator;
			enumerator = null;
			IEnumerator<Players> enumerator2;
			enumerator2 = null;
			复查用户登陆();
			num2 = 1;
			if (World.公告.Count > 0)
			{
				num2 = 2;
				公告类 公告类;
				公告类 = World.公告[自动公告ID];
				公告发送(公告类.String_0, 公告类.type);
				自动公告ID++;
				num2 = 5;
				if (自动公告ID >= World.公告.Count)
				{
					num2 = 0;
					自动公告ID = 0;
					num2 = 6;
				}
			}
			num2 = 4;
			if (World.自动存档 == 1)
			{
				num2 = 3;
                menuItem17.PerformClick();
				num2 = 8;
			}
			num2 = 7;
			try
			{
				num2 = 12;
				if (World.allConnectedChars.Count > World.list.Count)
				{
					num2 = 3;
					queue = Queue.Synchronized(new Queue());
					enumerator2 = World.allConnectedChars.Values.GetEnumerator();
					num2 = 2;
					try
					{
						num2 = 1;
						while (true)
						{
							num2 = 2;
							if (!enumerator2.MoveNext())
							{
								break;
							}
							Players current;
							current = enumerator2.Current;
							queue.Enqueue(current);
							num2 = 0;
						}
						num2 = 4;
						num2 = 3;
					}
					finally
					{
						num2 = 0;
						while (true)
						{
							switch (num2)
							{
							case 2:
								break;
							case 1:
								enumerator2.Dispose();
								num2 = 2;
								continue;
							default:
								if (enumerator2 != null)
								{
									num2 = 1;
									continue;
								}
								break;
							}
							break;
						}
					}
					while (true)
					{
						num2 = 18;
						if (queue.Count <= 0)
						{
							break;
						}
						players = (Players)queue.Dequeue();
						num2 = 10;
						NetState value;
						if (!World.list.TryGetValue(players.UserSessionID, out value))
						{
							num2 = 8;
							World.allConnectedChars.Remove(players.UserSessionID);
							num2 = 1;
						}
					}
					num2 = 9;
					num2 = 20;
					if (World.allConnectedChars.Count > World.list.Count)
					{
						num2 = 16;
						World.conn.Dispose();
						menuItem3.PerformClick();
						World.自动存档 = 0;
						num2 = 17;
					}
				}
				num2 = 11;
				if (World.是否开放九泉地图 == 1.0)
				{
					num2 = 7;
					enumerator = World.allConnectedChars.Values.GetEnumerator();
					num2 = 13;
					try
					{
						num2 = 3;
						while (true)
						{
							num2 = 1;
							if (!enumerator.MoveNext())
							{
								break;
							}
							players2 = enumerator.Current;
							num2 = 6;
							if (players2.Player_FLD_Map < 23001)
							{
								continue;
							}
							num2 = 2;
							num2 = 4;
							if (players2.Player_FLD_Map <= 24000)
							{
								num2 = 5;
								array = Converter.hexStringToByte("AA5516002C01121708000000000000000000000000000000558D55AA");
								System.Buffer.BlockCopy(BitConverter.GetBytes(World.王龙的金币), 0, array, 10, 8);
								num2 = 8;
								if (players2.Client != null)
								{
									num2 = 10;
									players2.Client.Send(array, array.Length);
									num2 = 9;
								}
							}
						}
						num2 = 7;
						num2 = 0;
					}
					finally
					{
						num2 = 0;
						while (true)
						{
							switch (num2)
							{
							case 2:
								break;
							case 1:
								enumerator.Dispose();
								num2 = 2;
								continue;
							default:
								if (enumerator != null)
								{
									num2 = 1;
									continue;
								}
								break;
							}
							break;
						}
					}
				}
				num2 = 15;
				if (World.物品记录 == 1)
				{
					num2 = 0;
					DBA.ExeSqlCommand("DELETE  FROM  物品记录  WHERE            DateDiff(dd,时间,getdate())>" + World.记录保存天数);
					num2 = 6;
				}
				num2 = 19;
				if (World.登陆记录 == 1)
				{
					num2 = 14;
					DBA.ExeSqlCommand("DELETE  FROM  登陆记录  WHERE            DateDiff(dd,时间,getdate())>" + World.记录保存天数);
					num2 = 5;
				}
				World.最大在线 = World.allConnectedChars.Count + int.Parse(Config.IniReadValue("GameServer", "MaximumOnline").Trim());
				World.conn.发送("更新服务器配置|" + World.服务器ID + "|" + World.最大在线);
				World.week = (int)DateTime.Now.DayOfWeek;
				num2 = 4;
			}
			catch
			{
			}
		}

		private void 公告发送(string string_0, int type)
		{
			try
			{
				IEnumerator<Players> enumerator;
				enumerator = World.allConnectedChars.Values.GetEnumerator();
				try
				{
					Players players;
					players = null;
					while (enumerator.MoveNext())
					{
						players = enumerator.Current;
						if (!players.Client.挂机 && players != null)
						{
							if (type == 0)
							{
								players.THONG_BA0_HE_THONG_Gg(string_0);
							}
							else
							{
								players.THONG_BA0_CHUYEN_KHAI_HE_THONG(string_0);
							}
						}
					}
				}
				finally
				{
					int num2;
					num2 = 1;
					while (true)
					{
						switch (num2)
						{
						case 0:
							break;
						default:
							if (enumerator != null)
							{
								num2 = 2;
								continue;
							}
							break;
						case 2:
							enumerator.Dispose();
							num2 = 0;
							continue;
						}
						break;
					}
				}
			}
			catch (Exception ex)
			{
				WriteLine(1, "SetLogs  error" + ex.Message);
			}
		}

		private void timer1_Tick(object sender, EventArgs e)
		{
			int num;
			num = 10;
			double num2;
			num2 = 0.0;
			string text;
			text = null;
			string text2;
			text2 = null;
			GraphPanel.Invalidate();
			statusBarPanel1.Text = "Connect:" + World.list.Count + "  Online:" + World.allConnectedChars.Count + "  Offline store:" + World.离线数量;
			StatusBarPanel statusBarPanel;
			statusBarPanel = statusBarPanel2;
			string str;
			str = World.ItmeTeM.Count.ToString();
			string str2;
			str2 = MapClass.GetNpcConn().ToString();
			statusBarPanel.Text = "Map items:" + str + "  monster:" + str2;
			double 接收速度;
			接收速度 = World.接收速度;
			double 发送速度;
			发送速度 = World.发送速度;
			double 广播发送速度;
			广播发送速度 = World.广播发送速度;
			string text3;
			text3 = ((!(接收速度 >= 1024.0)) ? (Math.Round(接收速度, 0) + "B") : (Math.Round(World.接收速度 / 1024.0, 0) + "K"));
			string text4;
			text4 = text3;
			text = text4;
			string text5;
			text5 = ((!(发送速度 >= 1024.0)) ? (Math.Round(发送速度, 0) + "B") : (Math.Round(World.发送速度 / 1024.0, 0) + "K"));
			string text6;
			text6 = text5;
			text2 = text6;
			if (广播发送速度 >= 1024.0)
			{
				string text7;
				text7 = Math.Round(World.广播发送速度 / 1024.0, 0) + "K";
			}
			else
			{
				string text8;
				text8 = Math.Round(广播发送速度, 0) + "B";
			}
			statusBarPanel3.Text = "Receive:" + text + "/s  send:" + text2 + "/s  packet:" + Converter.Hexstring.Count;
			World.接收速度 = 0.0;
			World.发送速度 = 0.0;
			World.广播发送速度 = 0.0;
			TimeSpan timeSpan;
			timeSpan = DateTime.Now.Subtract(dateTime_0);
			statusBarPanel4.Text = timeSpan.Days + "Day" + timeSpan.Hours + "H" + timeSpan.Minutes + "M" + timeSpan.Seconds + "S";
		}

		private void menuItem29_Click(object sender, EventArgs e)
		{
			int num;
			num = 7;
			if (!runn)
			{
				runn = true;
				timerThread.Abort();
				thThreadRead.Abort();
				return;
			}
			thThreadRead = new Thread(FlushAll);
			thThreadRead.Name = "FlushAll";
			thThreadRead.Start();
			timerThread = new Thread(new Timer.TimerThread().TimerMain);
			timerThread.Name = "Timer  Thread";
			timerThread.Start();
		}

		private void menuItem5_Click(object sender, EventArgs e)
		{
			new UserList().ShowDialog();
		}

		private void menuItem27_Click(object sender, EventArgs e)
		{
			new FormUser组队().ShowDialog();
		}

		private void menuItem7_Click(object sender, EventArgs e)
		{
			world.SetDrop();
			world.SetOpen();
			world.Set套装();
			world.SetBbgItem();
			world.SetLever();
			world.SetKONGFU();
			world.SetItme();
			world.SetShop();
			world.SetMover();
			world.Set公告();
			world.Set等级奖励();
			world.Set物品兑换();
			world.Set加载物品回收();
			world.Set石头属性();
			//world.SetMove();
			//world.SetWebShop();
		}

		private void menuItem8_Click(object sender, EventArgs e)
		{
			Dictionary<int, NpcClass>.ValueCollection.Enumerator enumerator;
			enumerator = default(Dictionary<int, NpcClass>.ValueCollection.Enumerator);
			Queue queue;
			queue = Queue.Synchronized(new Queue());
			foreach (MapClass value in World.Map.Values)
			{
				foreach (NpcClass value2 in value.npcTemplate.Values)
				{
					queue.Enqueue(value2);
				}
			}
			while (queue.Count > 0)
			{
				((NpcClass)queue.Dequeue()).Dispose();
			}
			world.SetNpc();
		}

		private void menuItem9_Click(object sender, EventArgs e)
		{
			world.SetDrop();
		}

		private void menuItem10_Click(object sender, EventArgs e)
		{
			world.SetOpen();
		}

		private void menuItem11_Click(object sender, EventArgs e)
		{
			world.SetItme();
		}

		private void menuItem12_Click(object sender, EventArgs e)
		{
			world.SetShop();
		}

		private void menuItem13_Click(object sender, EventArgs e)
		{
			world.SetMover();
		}

		private void menuItem14_Click(object sender, EventArgs e)
		{
			world.Set公告();
		}

		private void menuItem15_Click(object sender, EventArgs e)
		{
			if (menuItem15.Checked)
			{
				menuItem15.Checked = false;
				World.Log = 0;
			}
			else
			{
				menuItem15.Checked = true;
				World.Log = 1;
			}
		}

		private void menuItem26_Click(object sender, EventArgs e)
		{
			if (menuItem26.Checked)
			{
				menuItem26.Checked = false;
				World.jlMsg = 0;
			}
			else
			{
				menuItem26.Checked = true;
				World.jlMsg = 1;
			}
		}

		private void menuItem16_Click(object sender, EventArgs e)
		{
			world.SetConfig();
			World.最大在线 = World.allConnectedChars.Count + int.Parse(Config.IniReadValue("GameServer", "MaximumOnline").Trim());
			World.conn.发送("更新服务器配置|" + World.服务器ID + "|" + World.最大在线);
			WriteLine(2, "Reloading the server configuration file is complete");
		}

		private void menuItem17_Click(object sender, EventArgs e)
		{
			int num;
			num = 0;
			int num2;
			num2 = 0;
			List<Players> list;
			list = new List<Players>();
			IEnumerator<Players> enumerator;
			enumerator = World.allConnectedChars.Values.GetEnumerator();
			try
			{
				num2 = 4;
				while (true)
				{
					num2 = 1;
					if (!enumerator.MoveNext())
					{
						break;
					}
					Players current;
					current = enumerator.Current;
					list.Add(current);
					num2 = 2;
				}
				num2 = 0;
				num2 = 3;
			}
			finally
			{
				num2 = 2;
				while (true)
				{
					switch (num2)
					{
					case 1:
						break;
					case 0:
						enumerator.Dispose();
						num2 = 1;
						continue;
					default:
						if (enumerator != null)
						{
							num2 = 0;
							continue;
						}
						break;
					}
					break;
				}
			}
			using (List<Players>.Enumerator enumerator2 = list.GetEnumerator())
			{
				num2 = 4;
				Players players;
				players = null;
				while (true)
				{
					num2 = 1;
					if (!enumerator2.MoveNext())
					{
						break;
					}
					players = enumerator2.Current;
					num2 = 2;
					try
					{
						players.保存人物的数据();
					}
					catch (Exception ex)
					{
						WriteLine(1, "Save character data  error" + ex.Message);
					}
				}
				num2 = 0;
				num2 = 3;
			}
			list.Clear();
			WriteLine(8, "Save character data  carry out");
		}

		private void menuItem18_Click(object sender, EventArgs e)
		{
			if (menuItem18.Checked)
			{
				menuItem18.Checked = false;
				World.验证服务器log = 0;
			}
			else
			{
				menuItem18.Checked = true;
				World.验证服务器log = 1;
			}
		}

		private void menuItem19_Click(object sender, EventArgs e)
		{
			if (menuItem19.Checked)
			{
				menuItem19.Checked = false;
				World.jllog = 0;
			}
			else
			{
				menuItem19.Checked = true;
				World.jllog = 1;
			}
		}

		private void menuItem20_Click(object sender, EventArgs e)
		{
			if (menuItem20.Checked)
			{
				menuItem20.Checked = false;
				World.AlWorldlog = false;
			}
			else
			{
				menuItem20.Checked = true;
				World.AlWorldlog = true;
			}
		}

		private void menuItem21_Click(object sender, EventArgs e)
		{
			int num;
			num = 0;
			try
			{
				if (menuItem21.Checked)
				{
					menuItem21.Checked = false;
					World.AllItmelog = 0;
				}
				else
				{
					menuItem21.Checked = true;
					World.AllItmelog = 1;
				}
			}
			catch (Exception ex)
			{
				WriteLine(1, "Check item error                        error" + ex.Message);
			}
		}

		private void menuItem22_Click(object sender, EventArgs e)
		{
			world.SetMonSter();
		}

		private void menuItem23_Click(object sender, EventArgs e)
		{
			world.SetBossDrop();
		}

		private void menuItem25_Click(object sender, EventArgs e)
		{
			world.Set_GSDrop();
		}

		private void menuItem28_Click(object sender, EventArgs e)
		{
			world.SetKill();
			world.SetJianc();
		}

		private void menuItem30_Click(object sender, EventArgs e)
		{
			world.SetKONGFU();
		}

		private void toolStripButton1_Click(object sender, EventArgs e)
		{
			try
			{
				byte[] array;
				array = Converter.hexStringToByte2(toolStripTextBox1.Text);
				IEnumerator<NetState> enumerator;
				enumerator = World.list.Values.GetEnumerator();
				try
				{
					NetState netState;
					netState = null;
					while (enumerator.MoveNext())
					{
						netState = enumerator.Current;
						if (netState != null)
						{
							if (toolStripComboBox2.Text == "正常")
							{
								System.Buffer.BlockCopy(BitConverter.GetBytes(netState.WorldId), 0, array, 5, 2);
								netState.Send单包(array, array.Length);
							}
							else
							{
								netState.Send多包(array, array.Length);
							}
						}
					}
				}
				finally
				{
					int num2;
					num2 = 0;
					while (true)
					{
						switch (num2)
						{
						case 1:
							break;
						default:
							if (enumerator != null)
							{
								num2 = 2;
								continue;
							}
							break;
						case 2:
							enumerator.Dispose();
							num2 = 1;
							continue;
						}
						break;
					}
				}
			}
			catch
			{
			}
			int_0++;
		}

		public void Send单包(byte[] toSendBuff, int int_1)
		{
			byte[] array;
			array = new byte[BitConverter.ToInt16(toSendBuff, 9) + 7];
			System.Buffer.BlockCopy(toSendBuff, 5, array, 0, array.Length);
			Send封装发送(array, array.Length);
		}

		private void Send封装发送(byte[] toSendBuff, int length)
		{
			byte[] array;
			array = new byte[length + 15];
			array[0] = 170;
			array[1] = 85;
			System.Buffer.BlockCopy(BitConverter.GetBytes(length + 9), 0, array, 2, 2);
			System.Buffer.BlockCopy(toSendBuff, 0, array, 5, length);
			array[array.Length - 2] = 85;
			array[array.Length - 1] = 170;
		}

		private void toolStripButton2_Click(object sender, EventArgs e)
		{
			int num;
			num = 12;
			try
			{
				IEnumerator<Players> enumerator;
				enumerator = World.allConnectedChars.Values.GetEnumerator();
				try
				{
					Players players;
					players = null;
					while (enumerator.MoveNext())
					{
						enumerator.Current?.GameMessage(toolStripTextBox2.Text, int.Parse(toolStripComboBox1.SelectedItem.ToString()), "系统信息");
					}
				}
				finally
				{
					int num2;
					num2 = 0;
					while (true)
					{
						switch (num2)
						{
						case 1:
							break;
						default:
							if (enumerator != null)
							{
								num2 = 2;
								continue;
							}
							break;
						case 2:
							enumerator.Dispose();
							num2 = 1;
							continue;
						}
						break;
					}
				}
			}
			catch
			{
			}
		}

		private void toolStripButton3_Click(object sender, EventArgs e)
		{
			复查用户登陆();
		}

		private void toolStripButton4_Click(object sender, EventArgs e)
		{
			int num;
			num = 5;
			try
			{
				int num2;
				num2 = 0;
				IEnumerator<Players> enumerator;
				enumerator = null;
				List<object>.Enumerator enumerator2;
				enumerator2 = default(List<object>.Enumerator);
				Dictionary<int, NpcClass>.ValueCollection.Enumerator enumerator3;
				enumerator3 = default(Dictionary<int, NpcClass>.ValueCollection.Enumerator);
				Dictionary<int, 组队Class>.ValueCollection.Enumerator enumerator4;
				enumerator4 = default(Dictionary<int, 组队Class>.ValueCollection.Enumerator);
				IEnumerator<Players> enumerator5;
				enumerator5 = null;
				Dictionary<int, MapClass>.ValueCollection.Enumerator enumerator6;
				enumerator6 = World.Map.Values.GetEnumerator();
				num2 = 1;
				try
				{
					num2 = 1;
					while (true)
					{
						num2 = 2;
						if (!enumerator6.MoveNext())
						{
							break;
						}
						MapClass current;
						current = enumerator6.Current;
						enumerator3 = current.npcTemplate.Values.GetEnumerator();
						num2 = 4;
						try
						{
							num2 = 1;
							while (true)
							{
								num2 = 4;
								if (!enumerator3.MoveNext())
								{
									break;
								}
								NpcClass current2;
								current2 = enumerator3.Current;
								current2.getbl();
								num2 = 0;
							}
							num2 = 2;
							num2 = 3;
						}
						finally
						{
							((IDisposable)enumerator3).Dispose();
						}
					}
					num2 = 0;
					num2 = 3;
				}
				finally
				{
					((IDisposable)enumerator6).Dispose();
				}
				enumerator4 = World.W组队.Values.GetEnumerator();
				num2 = 0;
				try
				{
					num2 = 2;
					while (true)
					{
						num2 = 0;
						if (!enumerator4.MoveNext())
						{
							break;
						}
						组队Class current3;
						current3 = enumerator4.Current;
						WriteLine(2, "Team up:" + current3.组队id + "  character：" + current3.队员列表.Count);
						enumerator5 = current3.队员列表.Values.GetEnumerator();
						num2 = 1;
						try
						{
							num2 = 2;
							while (true)
							{
								num2 = 0;
								if (!enumerator5.MoveNext())
								{
									break;
								}
								Players current4;
								current4 = enumerator5.Current;
								WriteLine(2, "Team members:" + current4.Userid + "  character：" + current4.UserName);
								num2 = 1;
							}
							num2 = 4;
							num2 = 3;
						}
						finally
						{
							num2 = 0;
							while (true)
							{
								switch (num2)
								{
								case 2:
									break;
								case 1:
									enumerator5.Dispose();
									num2 = 2;
									continue;
								default:
									if (enumerator5 != null)
									{
										num2 = 1;
										continue;
									}
									break;
								}
								break;
							}
						}
					}
					num2 = 4;
					num2 = 3;
				}
				finally
				{
					((IDisposable)enumerator4).Dispose();
				}
				enumerator = World.allConnectedChars.Values.GetEnumerator();
				num2 = 4;
				try
				{
					num2 = 1;
					while (true)
					{
						num2 = 2;
						if (!enumerator.MoveNext())
						{
							break;
						}
						Players current5;
						current5 = enumerator.Current;
						num2 = 4;
					}
					num2 = 0;
					num2 = 3;
				}
				finally
				{
					num2 = 1;
					while (true)
					{
						switch (num2)
						{
						case 0:
							break;
						default:
							if (enumerator != null)
							{
								num2 = 2;
								continue;
							}
							break;
						case 2:
							enumerator.Dispose();
							num2 = 0;
							continue;
						}
						break;
					}
				}
				enumerator2 = World.locklist3.GetEnumerator();
				num2 = 2;
				try
				{
					num2 = 1;
					while (true)
					{
						num2 = 2;
						if (!enumerator2.MoveNext())
						{
							break;
						}
						object current6;
						current6 = enumerator2.Current;
						WriteLine(2, current6.ToString());
						num2 = 4;
					}
					num2 = 0;
					num2 = 3;
				}
				finally
				{
					((IDisposable)enumerator2).Dispose();
				}
				num2 = 3;
			}
			catch (Exception ex)
			{
				WriteLine(1, ex.ToString());
			}
			GC.Collect();
		}

		public void 复查用户登陆()
		{
			int num;
			num = 15;
			try
			{
				int num2;
				num2 = 0;
				Players players;
				players = null;
				NetState netState;
				netState = null;
				int num3;
				num3 = 0;
				string text;
				text = null;
				int num4;
				num4 = 0;
				string text2;
				text2 = null;
				string text3;
				text3 = null;
				int num5;
				num5 = 0;
				string text4;
				text4 = null;
				string text5;
				text5 = null;
				int num6;
				num6 = 0;
				int num7;
				num7 = 0;
				StringBuilder stringBuilder;
				stringBuilder = new StringBuilder();
				IEnumerator<NetState> enumerator;
				enumerator = World.list.Values.GetEnumerator();
				num2 = 8;
				try
				{
					num2 = 7;
					while (true)
					{
						num2 = 0;
						if (!enumerator.MoveNext())
						{
							break;
						}
						netState = enumerator.Current;
						text = "NULL";
						num3 = 0;
						num2 = 3;
						if (netState.挂机)
						{
							num2 = 6;
							num3 = 1;
							num2 = 4;
						}
						num4 = 0;
						text2 = string.Empty;
						text3 = string.Empty;
						num5 = 0;
						text4 = string.Empty;
						text5 = string.Empty;
						num6 = 0;
						num7 = 0;
						players = World.检查玩家世界ID(netState.WorldId);
						num2 = 1;
						if (players != null)
						{
							num2 = 11;
							text = players.UserName;
							num4 = players.原服务器序号;
							text2 = players.原服务器IP;
							text3 = players.原服务器端口.ToString();
							num5 = players.原服务器ID;
							text4 = players.银币广场服务器IP;
							text5 = players.银币广场服务器端口.ToString();
							num7 = players.Player_Job;
							num2 = 12;
							公有药品类 value;
							if (players.公有药品.TryGetValue(1008000027, out value))
							{
								num2 = 10;
								num6 = 1;
								num2 = 5;
							}
						}
						stringBuilder.Append(netState.Player.Userid);
						stringBuilder.Append("-");
						stringBuilder.Append(netState.ToString());
						stringBuilder.Append("-");
						stringBuilder.Append(netState.绑定帐号);
						stringBuilder.Append("-");
						stringBuilder.Append(num3);
						stringBuilder.Append("-");
						stringBuilder.Append(text);
						stringBuilder.Append("-");
						stringBuilder.Append(num4);
						stringBuilder.Append("-");
						stringBuilder.Append(text2);
						stringBuilder.Append("-");
						stringBuilder.Append(text3);
						stringBuilder.Append("-");
						stringBuilder.Append(num5);
						stringBuilder.Append("-");
						stringBuilder.Append(text4);
						stringBuilder.Append("-");
						stringBuilder.Append(text5);
						stringBuilder.Append("-");
						stringBuilder.Append(netState.WorldId);
						stringBuilder.Append("-");
						stringBuilder.Append(num6);
						stringBuilder.Append("-");
						stringBuilder.Append(num7);
						stringBuilder.Append(",");
						num2 = 2;
					}
					num2 = 9;
					num2 = 8;
				}
				finally
				{
					num2 = 1;
					while (true)
					{
						switch (num2)
						{
						case 2:
							break;
						case 0:
							enumerator.Dispose();
							num2 = 2;
							continue;
						default:
							if (enumerator != null)
							{
								num2 = 0;
								continue;
							}
							break;
						}
						break;
					}
				}
				num2 = 0;
				if (stringBuilder.Length > 0)
				{
					num2 = 2;
					stringBuilder.Remove(stringBuilder.Length - 1, 1);
					num2 = 6;
				}
				num2 = 1;
				World.conn.发送("复查用户登陆|" + stringBuilder);
				num2 = 4;
				if (World.AutGC != 0)
				{
					num2 = 5;
					GC.Collect();
					num2 = 7;
				}
				num2 = 3;
			}
			catch (Exception ex)
			{
				WriteLine(1, "Review user login    error" + ex.Message);
			}
		}

		private void GraphPanel_Paint(object sender, PaintEventArgs e)
		{
			try
			{
				Graphics graphics = e.Graphics;
				graphics.SmoothingMode = SmoothingMode.AntiAlias;
				graphics.PixelOffsetMode = PixelOffsetMode.None;
				string s = string.Concat(new object[] { "Connect:", World.list.Count.ToString(), "/", World.最大在线, " Online:", World.allConnectedChars.Count, " 主Socket:", World.主Socket.ToString(), " nhóm:", World.W组队.Count, " Hàng đợi ngoại tuyến:", World.m_Disposed.Count, " Hàng đợi cơ sở dữ liệu:", World.SqlPool.Count, " Sư tử xếp hàng:", World.狮子吼List.Count.ToString() });
				graphics.DrawString(s, DefaultFont, Brushes.Yellow, (PointF)new Point(20, 5));
				int num3 = 0;

				if (this.richTextBox.Visible)
				{
					bool flag_ScrollToEnd = false;
					foreach (TxtClass txt in list_0)
					{
						switch (txt.type)
						{
							case 0:
								{
									this.AppendTrace(txt.Txt, Color.Lime);
									break;
								}
							case 1:
								{
									this.AppendTrace(txt.Txt, Color.Red);
									break;
								}
							case 2:
								{
									this.AppendTrace(txt.Txt, Color.Lime);
									break;
								}
							case 3:
								{
									this.AppendTrace(txt.Txt, Color.Green);
									break;
								}
							case 4:
							case 44:
								{
									this.AppendTrace(txt.Txt, Color.Teal);
									break;
								}
							case 5:
							case 55:
								{
									this.AppendTrace(txt.Txt, Color.DodgerBlue);
									break;
								}
							case 6:
								{
									this.AppendTrace(txt.Txt, Color.Blue);
									break;
								}
							default:
								{

									this.AppendTrace(txt.Txt, Color.Lime);
									break;
								}
						}
						flag_ScrollToEnd = true;
					}
					if (flag_ScrollToEnd)
					{
						this.richTextBox.ScrollToCaret();
						this.richTextBox.Refresh();
						list_0.Clear();
					}
				}

				foreach (TxtClass class2 in list_0)
				{
					switch (class2.type)
					{
						case 0:
							{
								graphics.DrawString(class2.Txt, DefaultFont, Brushes.Lime, (PointF)new Point(5, num3 += 17));
								continue;
							}
						case 1:
							{
								graphics.DrawString(class2.Txt, DefaultFont, Brushes.Red, (PointF)new Point(5, num3 += 17));
								continue;
							}
						case 2:
							{
								graphics.DrawString(class2.Txt, DefaultFont, Brushes.Lime, (PointF)new Point(5, num3 += 17));
								continue;
							}
						case 3:
							{
								graphics.DrawString(class2.Txt, DefaultFont, Brushes.Green, (PointF)new Point(5, num3 += 17));
								continue;
							}
						case 4:
						case 44:
							{
								graphics.DrawString(class2.Txt, DefaultFont, Brushes.Teal, (PointF)new Point(5, num3 += 17));
								continue;
							}
						case 5:
						case 55:
							{
								graphics.DrawString(class2.Txt, DefaultFont, Brushes.DodgerBlue, (PointF)new Point(5, num3 += 17));
								continue;
							}
						case 6:
							{
								graphics.DrawString(class2.Txt, DefaultFont, Brushes.Blue, (PointF)new Point(5, num3 += 17));
								continue;
							}
					}
					graphics.DrawString(class2.Txt, DefaultFont, Brushes.Lime, (PointF)new Point(5, num3 += 17));
				}
			}
			catch
			{
			}
		}

		private void GraphPanel_Paint_cu(object sender, PaintEventArgs e)
		{
			//int numcheck;
			//numcheck = 0;
			try
			{
				Graphics graphics;
				graphics = e.Graphics;
				graphics.SmoothingMode = SmoothingMode.AntiAlias;
				graphics.PixelOffsetMode = PixelOffsetMode.None;
				string s;
				s = "Connect:" + World.list.Count + "/" + World.最大在线 + "  Online:" + World.allConnectedChars.Count + "  MainSocket:" + World.主Socket + "  SocketState:" + World.SocketState + "  Team up:" + World.W组队.Count + "  Offline queue:" + World.m_Disposed.Count + "  Database queue:" + World.SqlPool.Count + "  Lions lined up:" + World.狮子吼List.Count;
				graphics.DrawString(s, Control.DefaultFont, Brushes.Black, new Point(20, 5));
				int num2;
				num2 = 0;

				using (List<TxtClass>.Enumerator enumerator = list_0.GetEnumerator())
				{
					int num3;
					num3 = 0;
					TxtClass txtClass;
					txtClass = null;
					int num4;
					num4 = 12;
					while (true)
					{
						switch (num4)
						{
							case 9:
								graphics.DrawString(txtClass.Txt, Control.DefaultFont, Brushes.Black, new Point(5, num2 += 17));
                                if (this.richTextBox.Visible)
                                {
                                	this.AppendTrace(txtClass.Txt, Color.Black);
                                }
                                num4 = 6;
								continue;
							case 11:
								switch (num3)
								{
									default:
										num4 = 9;
										continue;
									case 0:
										graphics.DrawString(txtClass.Txt, Control.DefaultFont, Brushes.Black, new Point(5, num2 += 17));
                                        if (this.richTextBox.Visible)
                                        {
                                            this.AppendTrace(txtClass.Txt, Color.Black);
                                        }
                                        num4 = 10;
										continue;
									case 1:
										graphics.DrawString(txtClass.Txt, Control.DefaultFont, Brushes.Red, new Point(5, num2 += 17));
                                        if (this.richTextBox.Visible)
                                        {
                                            this.AppendTrace(txtClass.Txt, Color.Red);
                                        }
                                        num4 = 13;
										continue;
									case 2:
										graphics.DrawString(txtClass.Txt, Control.DefaultFont, Brushes.Black, new Point(5, num2 += 17));
                                        if (this.richTextBox.Visible)
                                        {
                                            this.AppendTrace(txtClass.Txt, Color.Black);
                                        }
                                        num4 = 0;
										continue;
									case 3:
										graphics.DrawString(txtClass.Txt, Control.DefaultFont, Brushes.Green, new Point(5, num2 += 17));
                                        if (this.richTextBox.Visible)
                                        {
                                            this.AppendTrace(txtClass.Txt, Color.Green);
                                        }
                                        num4 = 5;
										continue;
									case 5:
										graphics.DrawString(txtClass.Txt, Control.DefaultFont, Brushes.DodgerBlue, new Point(5, num2 += 17));
										if (this.richTextBox.Visible)
										{
											this.AppendTrace(txtClass.Txt, Color.DodgerBlue);
										}
										num4 = 8;
										continue;
									case 6:
										graphics.DrawString(txtClass.Txt, Control.DefaultFont, Brushes.Blue, new Point(5, num2 += 17));
										if (this.richTextBox.Visible)
										{
											this.AppendTrace(txtClass.Txt, Color.Blue);
										}
										num4 = 7;
										continue;
									case 4:
										break;
								}
								graphics.DrawString(txtClass.Txt, Control.DefaultFont, Brushes.Teal, new Point(5, num2 += 17));
								num4 = 3;
								break;
						}
						num4 = 4;
                        if (!enumerator.MoveNext())
                        {
                            break;
                        }
                        txtClass = enumerator.Current;
						num3 = txtClass.type;
						num4 = 11;
					}
					num4 = 1;
					num4 = 2;
				}
			}
			catch 
			{
				
			}
		}

		public static void WriteLine(int type, string txtt)
		{
			int num;
			num = 13;
			int num2;
			num2 = kjdx / 18;
			lock (list_0)
			{
				int num3;
				num3 = 0;
				int num4;
				num4 = 0;
				int num5;
				num5 = 0;
				int num6;
				num6 = 0;
				int num7;
				num7 = 0;
				int num8;
				num8 = 0;
				switch (type)
				{
				case 101:
					logo.WGTxtLog(txtt);
					list_0.Add(new TxtClass(type, DateTime.Now.ToString() + "  " + txtt));
					num5 = list_0.Count;
					if (num2 <= 0)
					{
						num2 = 20;
					}
					if (num5 > num2)
					{
						for (num8 = 0; num8 < num5 - num2; num8++)
						{
							list_0.RemoveAt(0);
						}
					}
					return;
				case 100:
					logo.FileTxtLog(txtt);
					list_0.Add(new TxtClass(type, DateTime.Now.ToString() + "  " + txtt));
					num3 = list_0.Count;
					if (num2 <= 0)
					{
						num2 = 20;
					}
					if (num3 > num2)
					{
						for (num6 = 0; num6 < num3 - num2; num6++)
						{
							list_0.RemoveAt(0);
						}
					}
					return;
				case 9:
					logo.zhtfTxtLog(txtt);
					return;
				}
				if (!World.AlWorldlog)
				{
					return;
				}
				if (World.jllog == 1)
				{
					switch (type)
					{
					case 1:
						logo.FileTxtLog(txtt);
						break;
					case 2:
						logo.FileCQTxtLog(txtt);
						break;
					case 3:
						logo.FileLoninTxtLog(txtt);
						break;
					case 4:
						logo.FileDropItmeTxtLog(txtt);
						break;
					case 5:
						logo.FileItmeTxtLog(txtt);
						break;
					case 6:
						logo.FileBugTxtLog(txtt);
						break;
					case 7:
						logo.FilePakTxtLog(txtt);
						break;
					case 8:
						logo.SeveTxtLog(txtt);
						break;
					}
				}
				switch (type)
				{
				case 99:
					logo.FileTxtLog(txtt);
					break;
				case 88:
					logo.pzTxtLog(txtt);
					break;
				case 77:
					logo.cfzTxtLog(txtt);
					break;
				}
				list_0.Add(new TxtClass(type, DateTime.Now.ToString() + "  " + txtt));
				num4 = list_0.Count;
				if (num2 <= 0)
				{
					num2 = 20;
				}
				if (num4 > num2)
				{
					for (num7 = 0; num7 < num4 - num2; num7++)
					{
						list_0.RemoveAt(0);
					}
				}
			}
		}

		private void menuItem31_Click(object sender, EventArgs e)
		{
			new BinIP().ShowDialog();
		}

		private void menuItem33_Click(object sender, EventArgs e)
		{
			Thread thread;
			thread = new Thread(Form2.FlushAll1);
			thread.Name = "Timer  Thread";
			thread.Start();
		}

		private void menuItem34_Click(object sender, EventArgs e)
		{
			Thread thread;
			thread = new Thread(Form2.FlushAll2);
			thread.Name = "Timer  Thread";
			thread.Start();
		}

		private void menuItem35_Click(object sender, EventArgs e)
		{
			Thread thread;
			thread = new Thread(Form2.FlushAll3);
			thread.Name = "Timer  Thread";
			thread.Start();
		}

		private void menuItem36_Click(object sender, EventArgs e)
		{
			Thread thread;
			thread = new Thread(Form2.FlushAll4);
			thread.Name = "Timer  Thread";
			thread.Start();
		}

		private void Form1_Layout(object sender, LayoutEventArgs e)
		{
			int num;
			num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 2:
					kjdx = GraphPanel.Height;
					num = 1;
					continue;
				}
				if (GraphPanel.Height != 0)
				{
					num = 2;
					continue;
				}
				return;
			}
		}

		private void menuItem37_Click(object sender, EventArgs e)
		{
			new Form2().ShowDialog();
		}

		private void menuItem38_Click(object sender, EventArgs e)
		{
			if (menuItem38.Checked)
			{
				menuItem38.Checked = false;
				World.Droplog = false;
			}
			else
			{
				menuItem38.Checked = true;
				World.Droplog = true;
			}
		}

		private void menuItem39_Click(object sender, EventArgs e)
		{
			world.SetScript();
		}

		private void menuItem41_Click(object sender, EventArgs e)
		{
			new YbQForm().ShowDialog();
		}

		private void menuItem42_Click(object sender, EventArgs e)
		{
			world.Set制作物品();
		}

		private void menuItem43_Click(object sender, EventArgs e)
		{
			world.SetBbgItem();
		}

		private void menuItem44_Click(object sender, EventArgs e)
		{
			world.Set套装();
		}

		private void menuItem45_Click(object sender, EventArgs e)
		{
			world.Set等级奖励();
		}

		private void menuItem24_Click(object sender, EventArgs e)
		{
			world.Set物品兑换();
		}

		private void menuItem49_Click(object sender, EventArgs e)
		{
			new YbiForm().ShowDialog();
		}

		private void menuItem50_Click(object sender, EventArgs e)
		{
			//world.SetMove();
		}

		private void menuItem52_Click(object sender, EventArgs e)
		{
			world.Set任务数据新();
		}

		private void menuItem46_Click(object sender, EventArgs e)
		{
			world.SetQG();
			world.Set升天气功();
		}

		private void menuItem48_Click(object sender, EventArgs e)
		{
			new NpcList().Show();
		}

		private void menuItem53_Click(object sender, EventArgs e)
		{
			world.Set石头属性();
		}

		private void menuItem54_Click(object sender, EventArgs e)
		{
			int num;
			num = 15;
			if (World.修炼之地开启ID == 0)
			{
				World.修炼之地开启ID = 1;
				World.全局提示("Gợi ý", 6, "Khu vực đào tạo mở cửa và thời gian đào tạo là 2 giờ 。");
				WriteLine(1, "The place of practice opens！");
				menuItem54.Text = "Kết thúc khóa đào tạo ";
			}
			else
			{
				World.修炼之地开启ID = 0;
				World.全局提示("Gợi ý", 6, "thời gian thực tế đã qua 。");
				WriteLine(1, "The place of practice ends！");
				menuItem54.Text = "Nơi bắt đầu đào tạo ";
			}
		}

		private void menuItem57_Click(object sender, EventArgs e)
		{
			int num;
			num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 1:
					new NetSet(listener_0.Server).Show();
					num = 2;
					continue;
				}
				if (listener_0 != null)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private void menuItem58_Click(object sender, EventArgs e)
		{
			new BinIP().ShowDialog();
		}

		private void menuItem31_Click_1(object sender, EventArgs e)
		{
			int num;
			num = 5;
			try
			{
				IEnumerator<Players> enumerator;
				enumerator = World.allConnectedChars.Values.GetEnumerator();
				try
				{
					Players players;
					players = null;
					while (enumerator.MoveNext())
					{
						players = enumerator.Current;
						if (players.Client != null)
						{
							players.保存人物的数据();
							players.保存WareHouse存储过程();
							players.保存综合仓库存储过程();
						}
					}
				}
				finally
				{
					int num2;
					num2 = 0;
					while (true)
					{
						switch (num2)
						{
						case 2:
							break;
						case 1:
							enumerator.Dispose();
							num2 = 2;
							continue;
						default:
							if (enumerator != null)
							{
								num2 = 1;
								continue;
							}
							break;
						}
						break;
					}
				}
			}
			catch (Exception ex)
			{
				WriteLine(1, "保存人物的数据出错|" + ex.Message);
			}
			WriteLine(6, "保存人物所有数据完成");
		}

		private void menuItem51_Click(object sender, EventArgs e)
		{
			int num;
			num = 11;
			if (World.攻城 == null)
			{
				WriteLine(2, "Chiến tranh bao vây tự động đã bắt đầu thành công ");
				World.攻城 = new Class_TLC();
			}
			else
			{
				World.攻城.Dispose();
				WriteLine(2, "Cuộc bao vây đã kết thúc ");
			}
		}

		private void menuItem59_Click(object sender, EventArgs e)
		{
			if (World.eventClass_0 == null)
			{
				World.eventClass_0 = new EventClass();
				foreach (Players players in World.allConnectedChars.Values)
				{
					if (players.Player_Job_leve >= 2 && players.Player_FLD_Map != 801)
					{
						players.发送势力战开始倒计时(300);
						players.Packet_Start_Time_War_Class_All();
					}
				}
				WriteLine(2, "Cuộc TLC đã bắt đầu");
			}
			else
			{
				World.eventClass_0.Dispose();
				WriteLine(2, "Cuộc TLC đã kết thúc");
			}
		}

		private void menuItem61_Click(object sender, EventArgs e)
		{
			int num;
			num = 1;
			if (World.ykts == null)
			{
				World.ykts = new 异口同声();
				WriteLine(2, "Bắt đầu đồng loạt ");
			}
			else
			{
				World.ykts.Dispose();
				WriteLine(2, "Kết thúc đồng thanh ");
			}
		}

		private void menuItem63_Click(object sender, EventArgs e)
		{
			string string_;
			string_ = "DELETE FROM TBL_ACCOUNT";
			string string_5;
			string_5 = "DELETE FROM TBL_XWWL_Char";
			string string_6;
			string_6 = "DELETE FROM EventTop";
			string string_7;
			string_7 = "DELETE FROM TBL_XWWL_Cw";
			string string_8;
			string_8 = "DELETE FROM TBL_XWWL_Guild";
			string string_9;
			string_9 = "DELETE FROM TBL_XWWL_GuildMember";
			string string_10;
			string_10 = "DELETE FROM TBL_XWWL_PublicWarehouse";
			string string_11;
			string_11 = "DELETE FROM TBL_XWWL_Warehouse";
			string string_12;
			string_12 = "DELETE FROM 百宝记录";
			string string_2;
			string_2 = "DELETE FROM 登陆记录";
			string string_3;
			string_3 = "DELETE FROM 物品记录";
			string string_4;
			string_4 = "DELETE FROM 物品记录";
			DBA.ExeSqlCommand(string_, "rxjhaccount");
			DBA.ExeSqlCommand(string_5, "GameServer");
			DBA.ExeSqlCommand(string_6, "GameServer");
			DBA.ExeSqlCommand(string_7, "GameServer");
			DBA.ExeSqlCommand(string_8, "GameServer");
			DBA.ExeSqlCommand(string_9, "GameServer");
			DBA.ExeSqlCommand(string_10, "GameServer");
			DBA.ExeSqlCommand(string_11, "GameServer");
			DBA.ExeSqlCommand(string_12, "GameServer");
			DBA.ExeSqlCommand(string_2, "GameServer");
			DBA.ExeSqlCommand(string_3, "GameServer");
			DBA.ExeSqlCommand(string_4, "GameServer");
			WriteLine(2, "所有账号数据人物数据都已经清理完成~");
		}

		private void menuItem64_Click(object sender, EventArgs e)
		{
			GMGJ gMGJ;
			gMGJ = new GMGJ();
			gMGJ.StartPosition = FormStartPosition.CenterParent;
			gMGJ.ShowDialog();
		}

		private void menuItem60_Click(object sender, EventArgs e)
		{
			Form4 form;
			form = new Form4();
			form.ShowDialog();
		}

		private void menuItem65_Click(object sender, EventArgs e)
		{
			world.Set加载物品回收();
		}

		private void menuItem66_Click(object sender, EventArgs e)
		{
			int num;
			num = 5;
			if (World.帮战 == null)
			{
				World.帮战 = new 帮派战_门战();
				WriteLine(2, "Trạm cổng băng đảng bắt đầu kéo! Hãy chuẩn bị cho các thành viên băng đảng ");
			}
			else
			{
				World.帮战.Dispose();
				WriteLine(2, "Trạm cổng của băng đảng đã kết thúc! Bạn đã làm việc chăm chỉ như vậy chưa? ");
			}
		}

		private void menuItem68_Click(object sender, EventArgs e)
		{
			new SkillContrl().Show();
		}

		private void menuItem69_Click(object sender, EventArgs e)
		{
			new StoneConfig().Show();
		}

		private void menuItem70_Click(object sender, EventArgs e)
		{
			new NpcList().Show();
		}

		private void menuItem47_Click(object sender, EventArgs e)
		{
			Form12 form;
			form = new Form12();
			form.StartPosition = FormStartPosition.CenterParent;
			form.ShowDialog();
		}

		private void menuItem48_Click_1(object sender, EventArgs e)
		{
			游戏公告 游戏公告;
			游戏公告 = new 游戏公告();
			游戏公告.StartPosition = FormStartPosition.CenterParent;
			游戏公告.ShowDialog();
		}

		private void menuItem55_Click(object sender, EventArgs e)
		{
			SELL sELL;
			sELL = new SELL();
			sELL.StartPosition = FormStartPosition.CenterParent;
			sELL.ShowDialog();
		}

		private void menuItem71_Click(object sender, EventArgs e)
		{
			Form7 form;
			form = new Form7();
			form.StartPosition = FormStartPosition.CenterParent;
			form.ShowDialog();
		}

		private void menuItem72_Click(object sender, EventArgs e)
		{
			Form10 form;
			form = new Form10();
			form.StartPosition = FormStartPosition.CenterParent;
			form.ShowDialog();
		}

		private void menuItem73_Click(object sender, EventArgs e)
		{
			Form3 form;
			form = new Form3();
			form.StartPosition = FormStartPosition.CenterParent;
			form.ShowDialog();
		}

		private void menuItem74_Click(object sender, EventArgs e)
		{
			全体跨线 全体跨线;
			全体跨线 = new 全体跨线();
			全体跨线.StartPosition = FormStartPosition.CenterParent;
			全体跨线.ShowDialog();
		}

		private void menuItem75_Click(object sender, EventArgs e)
		{
			Move move;
			move = new Move();
			move.StartPosition = FormStartPosition.CenterParent;
			move.ShowDialog();
		}

		static Form1()
		{
			list_0 = new List<TxtClass>();
			kjdx = 300;
		}

        private void menuItem77_Click(object sender, EventArgs e)
        {
			var form = new frmCreateItem();
			form.Show();
		}

        private void menuItem78_Click(object sender, EventArgs e)
        {
			new FormWareHouse().ShowDialog();
		}

		private void checkBox_ShowTextNew_CheckedChanged(object sender, EventArgs e)
        {
			this.richTextBox.Visible = this.checkBox_ShowTextNew.Checked;		
        }

		private void DeleteLine(int a_line)
		{
			int start_index = richTextBox.GetFirstCharIndexFromLine(a_line);
			int count = richTextBox.Lines[a_line].Length;

			// Eat new line chars
			if (a_line < richTextBox.Lines.Length - 1)
			{
				count += richTextBox.GetFirstCharIndexFromLine(a_line + 1) -
					((start_index + count - 1) + 1);
			}

			richTextBox.Text = richTextBox.Text.Remove(start_index, count);
		}

		public void AppendTrace(string text, Color textcolor)
		{
			// keep textbox trimmed and avoid overflow
			// when kiosk has been running for awhile

			Int32 maxsize = 102400;
			Int32 dropsize = maxsize / 4;

			if (this.richTextBox.Text.Length > maxsize)
			{
				// this method preserves the text colouring
				// find the first end-of-line past the endmarker

				Int32 endmarker = this.richTextBox.Text.IndexOf('\n', dropsize) + 1;
				if (endmarker < dropsize)
					endmarker = dropsize;

				//var clipString = Clipboard.GetText();
				this.richTextBox.Select(0, endmarker);
				this.richTextBox.ReadOnly = false;
				//this.richTextBox.Cut();
				this.richTextBox.SelectedText = "";
				this.richTextBox.ReadOnly = true;
				//Clipboard.SetText(clipString);
			}

			try
			{
				// trap exception which occurs when processing
				// as application shutdown is occurring

				this.richTextBox.SelectionStart = this.richTextBox.Text.Length;
				this.richTextBox.SelectionLength = 0;
				this.richTextBox.SelectionColor = textcolor;
				this.richTextBox.AppendText(text + Environment.NewLine);
			}
			catch (Exception exception)
			{
				WriteLine(1, "AppendTrace 错误" + exception.Message);
			}
		}

        private void richTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
			if (this.richTextBox.Visible)
            {
				//DeleteLine(100);
				list_0.Clear();
			}
        }

        private void toolStripComboBox2_Click(object sender, EventArgs e)
        {

        }

        private void menuItem79_Click(object sender, EventArgs e)
        {
			new Show_Chat().ShowDialog();
		}

        private void menuItem80_Click(object sender, EventArgs e)
        {
			world.SetMove();
		}
    }
}

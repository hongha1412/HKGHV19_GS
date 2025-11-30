using System.Drawing;

namespace YulgangServer.RxjhServer
{
    partial class FormWareHouse
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.btnSubmit = new System.Windows.Forms.Button();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label17 = new System.Windows.Forms.Label();
            this.txtCash = new System.Windows.Forms.TextBox();
            this.txtLevel = new System.Windows.Forms.TextBox();
            this.label15 = new System.Windows.Forms.Label();
            this.txtMoney_kho_chung = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.txtMoney_kho_rieng = new System.Windows.Forms.TextBox();
            this.txtHePhai = new System.Windows.Forms.TextBox();
            this.txtJobLv = new System.Windows.Forms.TextBox();
            this.txtTheLuc = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.Reload = new System.Windows.Forms.Timer(this.components);
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.picKhoChung = new System.Windows.Forms.PictureBox();
            this.picVuKhi = new System.Windows.Forms.PictureBox();
            this.picKhoRieng = new System.Windows.Forms.PictureBox();
            this.button1 = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picKhoChung)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picVuKhi)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picKhoRieng)).BeginInit();
            this.SuspendLayout();
            // 
            // btnSubmit
            // 
            this.btnSubmit.Location = new System.Drawing.Point(208, 28);
            this.btnSubmit.Margin = new System.Windows.Forms.Padding(4);
            this.btnSubmit.Name = "btnSubmit";
            this.btnSubmit.Size = new System.Drawing.Size(100, 28);
            this.btnSubmit.TabIndex = 59;
            this.btnSubmit.Text = "Khóa";
            this.btnSubmit.UseVisualStyleBackColor = true;
            this.btnSubmit.Click += new System.EventHandler(this.btnSubmit_Click);
            // 
            // txtUsername
            // 
            this.txtUsername.Location = new System.Drawing.Point(7, 31);
            this.txtUsername.Margin = new System.Windows.Forms.Padding(4);
            this.txtUsername.MaxLength = 32;
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(192, 22);
            this.txtUsername.TabIndex = 58;
            this.txtUsername.TextChanged += new System.EventHandler(this.TxtUsername_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(3, 11);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(96, 17);
            this.label1.TabIndex = 60;
            this.label1.Text = "Tên nhân vật:";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(15, 185);
            this.label16.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(48, 17);
            this.label16.TabIndex = 49;
            this.label16.Text = "Cash :";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label16);
            this.groupBox1.Controls.Add(this.label17);
            this.groupBox1.Controls.Add(this.txtCash);
            this.groupBox1.Controls.Add(this.txtLevel);
            this.groupBox1.Controls.Add(this.label15);
            this.groupBox1.Controls.Add(this.txtMoney_kho_chung);
            this.groupBox1.Controls.Add(this.label13);
            this.groupBox1.Controls.Add(this.txtMoney_kho_rieng);
            this.groupBox1.Controls.Add(this.txtHePhai);
            this.groupBox1.Controls.Add(this.txtJobLv);
            this.groupBox1.Controls.Add(this.txtTheLuc);
            this.groupBox1.Controls.Add(this.label14);
            this.groupBox1.Controls.Add(this.txtName);
            this.groupBox1.Location = new System.Drawing.Point(7, 64);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox1.Size = new System.Drawing.Size(301, 228);
            this.groupBox1.TabIndex = 61;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Info Item";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(193, 59);
            this.label17.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(37, 17);
            this.label17.TabIndex = 16;
            this.label17.Text = "LV : ";
            // 
            // txtCash
            // 
            this.txtCash.Location = new System.Drawing.Point(97, 182);
            this.txtCash.Margin = new System.Windows.Forms.Padding(4);
            this.txtCash.MaxLength = 10;
            this.txtCash.Name = "txtCash";
            this.txtCash.ReadOnly = true;
            this.txtCash.Size = new System.Drawing.Size(195, 22);
            this.txtCash.TabIndex = 50;
            this.txtCash.TabStop = false;
            this.txtCash.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // txtLevel
            // 
            this.txtLevel.Location = new System.Drawing.Point(240, 55);
            this.txtLevel.Margin = new System.Windows.Forms.Padding(4);
            this.txtLevel.MaxLength = 10;
            this.txtLevel.Name = "txtLevel";
            this.txtLevel.ReadOnly = true;
            this.txtLevel.Size = new System.Drawing.Size(52, 22);
            this.txtLevel.TabIndex = 15;
            this.txtLevel.TabStop = false;
            this.txtLevel.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(15, 154);
            this.label15.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(124, 17);
            this.label15.TabIndex = 11;
            this.label15.Text = "Money kho chung:";
            // 
            // txtMoney_kho_chung
            // 
            this.txtMoney_kho_chung.Location = new System.Drawing.Point(151, 150);
            this.txtMoney_kho_chung.Margin = new System.Windows.Forms.Padding(4);
            this.txtMoney_kho_chung.MaxLength = 10;
            this.txtMoney_kho_chung.Name = "txtMoney_kho_chung";
            this.txtMoney_kho_chung.ReadOnly = true;
            this.txtMoney_kho_chung.Size = new System.Drawing.Size(141, 22);
            this.txtMoney_kho_chung.TabIndex = 12;
            this.txtMoney_kho_chung.TabStop = false;
            this.txtMoney_kho_chung.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(15, 122);
            this.label13.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(117, 17);
            this.label13.TabIndex = 9;
            this.label13.Text = "Money kho riêng:";
            // 
            // txtMoney_kho_rieng
            // 
            this.txtMoney_kho_rieng.Location = new System.Drawing.Point(151, 118);
            this.txtMoney_kho_rieng.Margin = new System.Windows.Forms.Padding(4);
            this.txtMoney_kho_rieng.MaxLength = 10;
            this.txtMoney_kho_rieng.Name = "txtMoney_kho_rieng";
            this.txtMoney_kho_rieng.ReadOnly = true;
            this.txtMoney_kho_rieng.Size = new System.Drawing.Size(141, 22);
            this.txtMoney_kho_rieng.TabIndex = 10;
            this.txtMoney_kho_rieng.TabStop = false;
            this.txtMoney_kho_rieng.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtMoney_kho_rieng.TextChanged += new System.EventHandler(this.txtMoney_TextChanged);
            // 
            // txtHePhai
            // 
            this.txtHePhai.Location = new System.Drawing.Point(19, 86);
            this.txtHePhai.Margin = new System.Windows.Forms.Padding(4);
            this.txtHePhai.MaxLength = 10;
            this.txtHePhai.Name = "txtHePhai";
            this.txtHePhai.ReadOnly = true;
            this.txtHePhai.Size = new System.Drawing.Size(131, 22);
            this.txtHePhai.TabIndex = 8;
            this.txtHePhai.TabStop = false;
            this.txtHePhai.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtJobLv
            // 
            this.txtJobLv.Location = new System.Drawing.Point(240, 86);
            this.txtJobLv.Margin = new System.Windows.Forms.Padding(4);
            this.txtJobLv.MaxLength = 10;
            this.txtJobLv.Name = "txtJobLv";
            this.txtJobLv.ReadOnly = true;
            this.txtJobLv.Size = new System.Drawing.Size(52, 22);
            this.txtJobLv.TabIndex = 7;
            this.txtJobLv.TabStop = false;
            this.txtJobLv.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtTheLuc
            // 
            this.txtTheLuc.Location = new System.Drawing.Point(159, 86);
            this.txtTheLuc.Margin = new System.Windows.Forms.Padding(4);
            this.txtTheLuc.MaxLength = 10;
            this.txtTheLuc.Name = "txtTheLuc";
            this.txtTheLuc.ReadOnly = true;
            this.txtTheLuc.Size = new System.Drawing.Size(72, 22);
            this.txtTheLuc.TabIndex = 6;
            this.txtTheLuc.TabStop = false;
            this.txtTheLuc.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(15, 33);
            this.label14.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(100, 17);
            this.label14.TabIndex = 0;
            this.label14.Text = "Tên nhân vật :";
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(19, 55);
            this.txtName.Margin = new System.Windows.Forms.Padding(4);
            this.txtName.MaxLength = 10;
            this.txtName.Name = "txtName";
            this.txtName.ReadOnly = true;
            this.txtName.Size = new System.Drawing.Size(165, 22);
            this.txtName.TabIndex = 0;
            this.txtName.TabStop = false;
            this.txtName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.Location = new System.Drawing.Point(787, 119);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(4);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(43, 39);
            this.pictureBox1.TabIndex = 65;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Tag = "3";
            this.pictureBox1.Visible = false;
            // 
            // picKhoChung
            // 
            this.picKhoChung.Image = global::RxjhServer.Properties.Resources.npc_window_store02;
            this.picKhoChung.Location = new System.Drawing.Point(733, 13);
            this.picKhoChung.Margin = new System.Windows.Forms.Padding(4);
            this.picKhoChung.Name = "picKhoChung";
            this.picKhoChung.Size = new System.Drawing.Size(373, 583);
            this.picKhoChung.TabIndex = 64;
            this.picKhoChung.TabStop = false;
            this.picKhoChung.Click += new System.EventHandler(this.picKhoChung_Click);
            // 
            // picVuKhi
            // 
            this.picVuKhi.BackColor = System.Drawing.Color.Transparent;
            this.picVuKhi.Location = new System.Drawing.Point(409, 119);
            this.picVuKhi.Margin = new System.Windows.Forms.Padding(4);
            this.picVuKhi.Name = "picVuKhi";
            this.picVuKhi.Size = new System.Drawing.Size(43, 39);
            this.picVuKhi.TabIndex = 63;
            this.picVuKhi.TabStop = false;
            this.picVuKhi.Tag = "3";
            this.picVuKhi.Visible = false;
            this.picVuKhi.Click += new System.EventHandler(this.picVuKhi_Click);
            // 
            // picKhoRieng
            // 
            this.picKhoRieng.Image = global::RxjhServer.Properties.Resources.npc_window_store01;
            this.picKhoRieng.Location = new System.Drawing.Point(355, 13);
            this.picKhoRieng.Margin = new System.Windows.Forms.Padding(4);
            this.picKhoRieng.Name = "picKhoRieng";
            this.picKhoRieng.Size = new System.Drawing.Size(373, 583);
            this.picKhoRieng.TabIndex = 62;
            this.picKhoRieng.TabStop = false;
            this.picKhoRieng.Click += new System.EventHandler(this.picKhoRieng_Click);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.button1.Location = new System.Drawing.Point(208, 299);
            this.button1.Margin = new System.Windows.Forms.Padding(4);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(100, 28);
            this.button1.TabIndex = 66;
            this.button1.Text = "Reload";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // FormWareHouse
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1108, 599);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.picKhoChung);
            this.Controls.Add(this.picVuKhi);
            this.Controls.Add(this.btnSubmit);
            this.Controls.Add(this.txtUsername);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.picKhoRieng);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "FormWareHouse";
            this.Text = "FormWareHouse";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picKhoChung)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picVuKhi)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picKhoRieng)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox picKhoChung;
        private System.Windows.Forms.PictureBox picVuKhi;
        private System.Windows.Forms.Button btnSubmit;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.TextBox txtCash;
        private System.Windows.Forms.TextBox txtLevel;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.TextBox txtMoney_kho_chung;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox txtMoney_kho_rieng;
        private System.Windows.Forms.TextBox txtHePhai;
        private System.Windows.Forms.TextBox txtJobLv;
        private System.Windows.Forms.TextBox txtTheLuc;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Timer Reload;
        private System.Windows.Forms.PictureBox picKhoRieng;
        private System.Windows.Forms.Button button1;
    }
}
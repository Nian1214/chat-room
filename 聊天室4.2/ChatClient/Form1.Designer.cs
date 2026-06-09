using System.Windows.Forms;

namespace ChatClient
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.listMsg = new System.Windows.Forms.ListBox();
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtMsg = new System.Windows.Forms.TextBox();
            this.btnConnect = new System.Windows.Forms.Button();
            this.btnSend = new System.Windows.Forms.Button();
            this.txtIp = new System.Windows.Forms.TextBox();
            this.labelIp = new System.Windows.Forms.Label();
            this.labelName = new System.Windows.Forms.Label();
            this.btnDisconnect = new System.Windows.Forms.Button();
            this.listOnline = new System.Windows.Forms.ListBox();
            this.labelOnline = new System.Windows.Forms.Label();
            this.btnSendFileImage = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // listMsg
            // 
            this.listMsg.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.listMsg.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(252)))), ((int)(((byte)(252)))));
            this.listMsg.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.listMsg.FormattingEnabled = true;
            this.listMsg.ItemHeight = 25;
            this.listMsg.Location = new System.Drawing.Point(20, 20);
            this.listMsg.Name = "listMsg";
            this.listMsg.Size = new System.Drawing.Size(440, 314);
            this.listMsg.TabIndex = 0;
            this.listMsg.DrawMode = DrawMode.OwnerDrawFixed;
            //this.listMsg.ItemHeight = 40;   // 适当增加行高，也可保持原31
            this.listMsg.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.listMsg_DrawItem);
            // 
            // txtName
            // 
            this.txtName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.txtName.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.txtName.Location = new System.Drawing.Point(248, 352);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(120, 39);
            this.txtName.TabIndex = 1;
            this.txtName.Text = "游客";
            // 
            // txtMsg
            // 
            this.txtMsg.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtMsg.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.txtMsg.Location = new System.Drawing.Point(20, 392);
            this.txtMsg.Name = "txtMsg";
            this.txtMsg.Size = new System.Drawing.Size(408, 39);
            this.txtMsg.TabIndex = 2;
            // 
            // btnConnect
            // 
            this.btnConnect.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnConnect.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(179)))), ((int)(((byte)(90)))));
            this.btnConnect.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConnect.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.btnConnect.ForeColor = System.Drawing.Color.White;
            this.btnConnect.Location = new System.Drawing.Point(380, 350);
            this.btnConnect.Name = "btnConnect";
            this.btnConnect.Size = new System.Drawing.Size(100, 30);
            this.btnConnect.TabIndex = 3;
            this.btnConnect.Text = "连接服务器";
            this.btnConnect.UseVisualStyleBackColor = false;
            this.btnConnect.Click += new System.EventHandler(this.btnConnect_Click);
            // 
            // btnSend
            // 
            this.btnSend.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSend.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(118)))), ((int)(((byte)(224)))));
            this.btnSend.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSend.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.btnSend.ForeColor = System.Drawing.Color.White;
            this.btnSend.Location = new System.Drawing.Point(434, 392);
            this.btnSend.Name = "btnSend";
            this.btnSend.Size = new System.Drawing.Size(100, 30);
            this.btnSend.TabIndex = 4;
            this.btnSend.Text = "发送消息";
            this.btnSend.UseVisualStyleBackColor = false;
            this.btnSend.Click += new System.EventHandler(this.btnSend_Click);
            // 
            // txtIp
            // 
            this.txtIp.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.txtIp.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.txtIp.Location = new System.Drawing.Point(58, 352);
            this.txtIp.Name = "txtIp";
            this.txtIp.Size = new System.Drawing.Size(130, 39);
            this.txtIp.TabIndex = 5;
            this.txtIp.Text = "127.0.0.1";
            // 
            // labelIp
            // 
            this.labelIp.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.labelIp.AutoSize = true;
            this.labelIp.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.labelIp.Location = new System.Drawing.Point(20, 355);
            this.labelIp.Name = "labelIp";
            this.labelIp.Size = new System.Drawing.Size(60, 31);
            this.labelIp.TabIndex = 6;
            this.labelIp.Text = "IP：";
            // 
            // labelName
            // 
            this.labelName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.labelName.AutoSize = true;
            this.labelName.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.labelName.Location = new System.Drawing.Point(200, 355);
            this.labelName.Name = "labelName";
            this.labelName.Size = new System.Drawing.Size(86, 31);
            this.labelName.TabIndex = 8;
            this.labelName.Text = "昵称：";
            // 
            // btnDisconnect
            // 
            this.btnDisconnect.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnDisconnect.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(52)))), ((int)(((byte)(52)))));
            this.btnDisconnect.Enabled = false;
            this.btnDisconnect.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDisconnect.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.btnDisconnect.ForeColor = System.Drawing.Color.White;
            this.btnDisconnect.Location = new System.Drawing.Point(490, 350);
            this.btnDisconnect.Name = "btnDisconnect";
            this.btnDisconnect.Size = new System.Drawing.Size(100, 30);
            this.btnDisconnect.TabIndex = 7;
            this.btnDisconnect.Text = "断开连接";
            this.btnDisconnect.UseVisualStyleBackColor = false;
            this.btnDisconnect.Click += new System.EventHandler(this.btnDisconnect_Click);
            // 
            // listOnline
            // 
            this.listOnline.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.listOnline.BackColor = System.Drawing.Color.White;
            this.listOnline.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.listOnline.FormattingEnabled = true;
            this.listOnline.ItemHeight = 31;
            this.listOnline.Location = new System.Drawing.Point(466, 20);
            this.listOnline.Name = "listOnline";
            this.listOnline.Size = new System.Drawing.Size(174, 314);
            this.listOnline.TabIndex = 11;
            this.listOnline.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.listOnline_MouseDoubleClick);
            // 
            // labelOnline
            // 
            this.labelOnline.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.labelOnline.AutoSize = true;
            this.labelOnline.BackColor = System.Drawing.Color.Transparent;
            this.labelOnline.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.labelOnline.ForeColor = System.Drawing.Color.Black;
            this.labelOnline.Location = new System.Drawing.Point(462, 3);
            this.labelOnline.Name = "labelOnline";
            this.labelOnline.Size = new System.Drawing.Size(158, 31);
            this.labelOnline.TabIndex = 12;
            this.labelOnline.Text = "在线用户列表";
            // 
            // btnSendFileImage
            // 
            this.btnSendFileImage.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSendFileImage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(118)))), ((int)(((byte)(224)))));
            this.btnSendFileImage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSendFileImage.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.btnSendFileImage.ForeColor = System.Drawing.Color.White;
            this.btnSendFileImage.Location = new System.Drawing.Point(540, 392);
            this.btnSendFileImage.Name = "btnSendFileImage";
            this.btnSendFileImage.Size = new System.Drawing.Size(100, 30);
            this.btnSendFileImage.TabIndex = 13;
            this.btnSendFileImage.Text = "发送图片/文件";
            this.btnSendFileImage.UseVisualStyleBackColor = false;
            this.btnSendFileImage.Click += new System.EventHandler(this.btnSendFileImage_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(14F, 31F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(660, 440);
            this.Controls.Add(this.btnSendFileImage);
            this.Controls.Add(this.labelOnline);
            this.Controls.Add(this.listOnline);
            this.Controls.Add(this.labelName);
            this.Controls.Add(this.labelIp);
            this.Controls.Add(this.btnDisconnect);
            this.Controls.Add(this.btnSend);
            this.Controls.Add(this.btnConnect);
            this.Controls.Add(this.txtMsg);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.txtIp);
            this.Controls.Add(this.listMsg);
            this.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "TCP多人聊天室｜群聊+私聊｜IP切换·断开重连·跨电脑通信";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.ListBox listMsg;
        private System.Windows.Forms.ListBox listOnline;
        private System.Windows.Forms.Label labelOnline;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtMsg;
        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.Button btnSend;
        private System.Windows.Forms.TextBox txtIp;
        private System.Windows.Forms.Label labelIp;
        private System.Windows.Forms.Label labelName;
        private System.Windows.Forms.Button btnDisconnect;
        private System.Windows.Forms.Button btnSendFileImage;
    }
}
namespace ChatServer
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
            this.listUsers = new System.Windows.Forms.ListBox();
            this.btnStart = new System.Windows.Forms.Button();
            this.labelLog = new System.Windows.Forms.Label();
            this.labelOnline = new System.Windows.Forms.Label();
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
            this.listMsg.ItemHeight = 31;
            this.listMsg.Location = new System.Drawing.Point(20, 40);
            this.listMsg.Name = "listMsg";
            this.listMsg.Size = new System.Drawing.Size(460, 345);
            this.listMsg.TabIndex = 0;
            // 
            // listUsers
            // 
            this.listUsers.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.listUsers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(248)))), ((int)(((byte)(252)))));
            this.listUsers.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.listUsers.FormattingEnabled = true;
            this.listUsers.ItemHeight = 31;
            this.listUsers.Location = new System.Drawing.Point(500, 40);
            this.listUsers.Name = "listUsers";
            this.listUsers.Size = new System.Drawing.Size(160, 345);
            this.listUsers.TabIndex = 1;
            // 
            // btnStart
            // 
            this.btnStart.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnStart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(82)))), ((int)(((byte)(162)))));
            this.btnStart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStart.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.btnStart.ForeColor = System.Drawing.Color.White;
            this.btnStart.Location = new System.Drawing.Point(20, 415);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(120, 32);
            this.btnStart.TabIndex = 2;
            this.btnStart.Text = "启动服务";
            this.btnStart.UseVisualStyleBackColor = false;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // labelLog
            // 
            this.labelLog.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.labelLog.AutoSize = true;
            this.labelLog.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.labelLog.Location = new System.Drawing.Point(20, 20);
            this.labelLog.Name = "labelLog";
            this.labelLog.Size = new System.Drawing.Size(134, 31);
            this.labelLog.TabIndex = 5;
            this.labelLog.Text = "服务端日志";
            // 
            // labelOnline
            // 
            this.labelOnline.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.labelOnline.AutoSize = true;
            this.labelOnline.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.labelOnline.Location = new System.Drawing.Point(500, 20);
            this.labelOnline.Name = "labelOnline";
            this.labelOnline.Size = new System.Drawing.Size(158, 31);
            this.labelOnline.TabIndex = 4;
            this.labelOnline.Text = "在线用户列表";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(14F, 31F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(680, 460);
            this.Controls.Add(this.labelLog);
            this.Controls.Add(this.labelOnline);
            this.Controls.Add(this.btnStart);
            this.Controls.Add(this.listUsers);
            this.Controls.Add(this.listMsg);
            this.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "TCP聊天室服务端｜监听0.0.0.0:8888｜群聊·私聊协议转发";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.ListBox listMsg;
        private System.Windows.Forms.ListBox listUsers;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Label labelLog;
        private System.Windows.Forms.Label labelOnline;
    }
}
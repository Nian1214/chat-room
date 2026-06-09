namespace ChatClient
{
    partial class PrivateChatForm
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

        #region Windows 窗体设计器生成的代码
        private void InitializeComponent()
        {
            this.listMsg = new System.Windows.Forms.ListBox();
            this.txtMsg = new System.Windows.Forms.TextBox();
            this.btnSend = new System.Windows.Forms.Button();
            this.btnSendFileImage = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // listMsg
            // 
            this.listMsg.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.listMsg.FormattingEnabled = true;
            this.listMsg.ItemHeight = 24;
            this.listMsg.Location = new System.Drawing.Point(0, 0);
            this.listMsg.Margin = new System.Windows.Forms.Padding(6);
            this.listMsg.Name = "listMsg";
            this.listMsg.Size = new System.Drawing.Size(789, 556);
            this.listMsg.TabIndex = 0;
            // 
            // txtMsg
            // 
            this.txtMsg.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtMsg.Location = new System.Drawing.Point(15, 570);
            this.txtMsg.Margin = new System.Windows.Forms.Padding(6);
            this.txtMsg.Name = "txtMsg";
            this.txtMsg.Size = new System.Drawing.Size(436, 35);
            this.txtMsg.TabIndex = 1;
            // 
            // btnSend
            // 
            this.btnSend.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSend.Location = new System.Drawing.Point(458, 568);
            this.btnSend.Margin = new System.Windows.Forms.Padding(6);
            this.btnSend.Name = "btnSend";
            this.btnSend.Size = new System.Drawing.Size(130, 45);
            this.btnSend.TabIndex = 0;
            this.btnSend.Text = "发送消息";
            this.btnSend.UseVisualStyleBackColor = true;
            this.btnSend.Click += new System.EventHandler(this.btnSend_Click);
            // 
            // btnSendFileImage
            // 
            this.btnSendFileImage.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSendFileImage.Location = new System.Drawing.Point(592, 568);
            this.btnSendFileImage.Margin = new System.Windows.Forms.Padding(6);
            this.btnSendFileImage.Name = "btnSendFileImage";
            this.btnSendFileImage.Size = new System.Drawing.Size(190, 45);
            this.btnSendFileImage.TabIndex = 2;
            this.btnSendFileImage.Text = "发送图片/文件";
            this.btnSendFileImage.UseVisualStyleBackColor = true;
            this.btnSendFileImage.Click += new System.EventHandler(this.btnSendFileImage_Click);
            // 
            // PrivateChatForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(789, 618);
            this.Controls.Add(this.btnSendFileImage);
            this.Controls.Add(this.btnSend);
            this.Controls.Add(this.txtMsg);
            this.Controls.Add(this.listMsg);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(6);
            this.MaximizeBox = false;
            this.Name = "PrivateChatForm";
            this.Text = "私聊";
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        #endregion

        private System.Windows.Forms.ListBox listMsg;
        private System.Windows.Forms.TextBox txtMsg;
        private System.Windows.Forms.Button btnSend;
        private System.Windows.Forms.Button btnSendFileImage;
    }
}
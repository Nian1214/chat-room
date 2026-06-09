using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Xml.Linq;
using System.IO;

namespace ChatClient
{
    public partial class PrivateChatForm : Form
    {
        private string toUserName;
        private Form1 mainForm;

        // 私聊统一存储：图片 + 文件
        public class ChatItem
        {
            public bool IsFile { get; set; }
            public object Data { get; set; }
        }

        public List<ChatItem> chatItems = new List<ChatItem>();

        public PrivateChatForm(string userName, Form1 main)
        {
            InitializeComponent();
            toUserName = userName;
            mainForm = main;
            this.Text = userName;
            listMsg.DoubleClick += ListMsg_DoubleClick;
        }

        // 发送消息
        private void btnSend_Click(object sender, EventArgs e)
        {
            string content = txtMsg.Text.Trim();
            if (content == "") return;

            mainForm.SendPrivateMessage(toUserName, content);
            AddMessage(mainForm.myName, content);
            txtMsg.Clear();
        }

        // 私聊显示文本
        public void AddMessage(string user, string msg)
        {
            listMsg.Items.Add($"{DateTime.Now:HH:mm:ss} {user}：{msg}");
            listMsg.TopIndex = listMsg.Items.Count - 1;
            chatItems.Add(new ChatItem { Data = null, IsFile = false });
        }

        // 私聊显示图片
        public void AddImageMessage(string user, byte[] imgBytes)
        {
            string text = $"{DateTime.Now:HH:mm:ss} {user}：（图片）";
            listMsg.Items.Add(text);
            listMsg.TopIndex = listMsg.Items.Count - 1;
            chatItems.Add(new ChatItem { Data = imgBytes, IsFile = false });
        }

        // 私聊显示文件
        public void AddFileMessage(string user, string fileName, byte[] fileBytes)
        {
            string text = $"{DateTime.Now:HH:mm:ss} {user}：（文件：{fileName}）";
            listMsg.Items.Add(text);
            listMsg.TopIndex = listMsg.Items.Count - 1;
            chatItems.Add(new ChatItem { Data = fileBytes, IsFile = true });
        }

        // 私聊发图片/件
        private void btnSendFileImage_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(toUserName)) return;

            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "图片/文件|*.jpg;*.png;*.bmp;*.*";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string path = ofd.FileName;
                    byte[] bytes = File.ReadAllBytes(path);
                    string base64 = Convert.ToBase64String(bytes);
                    string fileName = Path.GetFileName(path);
                    string ext = Path.GetExtension(path).ToLower();
                    bool isImage = ext == ".jpg" || ext == ".png" || ext == ".bmp";

                    if (isImage)
                    {
                        mainForm.SendPrivateImage(toUserName, base64);
                        AddImageMessage(mainForm.myName, bytes);
                    }
                    else
                    {
                        mainForm.SendPrivateFile(toUserName, fileName, base64);
                        AddFileMessage(mainForm.myName, fileName, bytes);
                    }
                }
                catch
                {
                    MessageBox.Show("发送失败");
                }
            }
        }

        // 双击：图片预览/文件保存
        private void ListMsg_DoubleClick(object sender, EventArgs e)
        {
            if (listMsg.SelectedIndex < 0 || listMsg.SelectedIndex >= chatItems.Count)
                return;

            var item = chatItems[listMsg.SelectedIndex];
            if (item.Data == null) return;

            if (item.IsFile)
            {
                string text = listMsg.Items[listMsg.SelectedIndex].ToString();
                string fileName = "未知文件";
                int start = text.IndexOf("（文件：") + 4;
                int end = text.LastIndexOf("）");
                if (start > 4 && end > start)
                {
                    fileName = text.Substring(start, end - start);
                }

                byte[] data = (byte[])item.Data;
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.FileName = fileName;
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    File.WriteAllBytes(sfd.FileName, data);
                    MessageBox.Show("保存成功！");
                }
            }
            else
            {
                byte[] img = (byte[])item.Data;
                Form f = new Form();
                f.Text = "图片预览";
                f.Size = new Size(800, 600);
                f.StartPosition = FormStartPosition.CenterParent;

                PictureBox pb = new PictureBox();
                pb.Dock = DockStyle.Fill;
                pb.SizeMode = PictureBoxSizeMode.Zoom;
                pb.Image = mainForm.ByteToImage(img);

                f.Controls.Add(pb);
                f.ShowDialog();
            }
        }

        // 关闭窗口时从主界面移除
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            mainForm.RemovePrivateForm(toUserName);
            base.OnFormClosing(e);
        }
    }
}
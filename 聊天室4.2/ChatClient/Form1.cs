using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace ChatClient
{
    public partial class Form1 : Form
    {
        // 全局变量
        private Socket clientSocket;
        private bool isConnected = false;
        public string myName;

        // 私聊管理
        private readonly Dictionary<string, PrivateChatForm> privateChatForms = new Dictionary<string, PrivateChatForm>();
        private readonly HashSet<string> unread = new HashSet<string>();
        private readonly Dictionary<string, List<object>> cache = new Dictionary<string, List<object>>();

        public Form1()
        {
            InitializeComponent();
          //  CheckForIllegalCrossThreadCalls = false; 
            listMsg.DoubleClick += ListMsg_DoubleClick; // 公聊消息双击事件
            listOnline.DrawMode = DrawMode.OwnerDrawFixed; // 在线列表自定义绘制
            listOnline.DrawItem += listOnline_DrawItem; // 在线列表绘制事件
            listOnline.ItemHeight = 18; // 调整行高
        }

        // 通用发送：带长度头 解决粘包/文件乱码
        private void SendMessage(string msg)
        {
            if (!isConnected || clientSocket == null) return;
            byte[] data = Encoding.UTF8.GetBytes(msg);
            byte[] lenHead = BitConverter.GetBytes(data.Length);
            clientSocket.Send(lenHead);
            clientSocket.Send(data);
           // Thread.Sleep(20);
        }

        // 连接服务器
        private void btnConnect_Click(object sender, EventArgs e)
        {
            if (isConnected) return;
            if (string.IsNullOrWhiteSpace(txtIp.Text)) { MessageBox.Show("请输入IP地址"); return; }

            clientSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            IPEndPoint point = new IPEndPoint(IPAddress.Parse(txtIp.Text), 8888);

            try
            {
                clientSocket.Connect(point);
                isConnected = true;
                AddMsg("✅ 连接服务器成功");

                string sendName = txtName.Text.Trim();
                SendMessage("LOGIN|" + sendName);

                Thread th = new Thread(ReceiveMsg);
                th.IsBackground = true;
                th.Start();
            }
            catch
            {
                MessageBox.Show("连接失败，请检查IP和端口");
            }
        }

        // 断开连接
        private void btnDisconnect_Click(object sender, EventArgs e)
        {
            if (clientSocket != null && isConnected)
            {
                SendMessage("QUIT");
                clientSocket.Close();
                isConnected = false;

                btnConnect.Enabled = true;
                btnDisconnect.Enabled = false;
                txtIp.Enabled = true;
                txtName.Enabled = true;
                AddMsg("❌ 已断开连接");
            }
        }

        // 接收消息
        private void ReceiveMsg()
        {
            while (isConnected)
            {
                try
                {
                    // 读4字节长度头
                    byte[] lenBuffer = new byte[4];
                    int readLen = clientSocket.Receive(lenBuffer);
                    if (readLen < 4) break;

                    int msgLength = BitConverter.ToInt32(lenBuffer, 0);
                    byte[] fullMsg = new byte[msgLength];
                    int received = 0;

                    while (received < msgLength)
                    {
                        int r = clientSocket.Receive(fullMsg, received, msgLength - received, SocketFlags.None);
                        if (r <= 0) goto DisconnectEnd;
                        received += r;
                    }

                    string msg = Encoding.UTF8.GetString(fullMsg);
                    Parse(msg);
                }
                catch
                {
                    break;
                }
            }

        DisconnectEnd:
            Invoke(new MethodInvoker(() =>
            {
                isConnected = false;
                btnConnect.Enabled = true;
                btnDisconnect.Enabled = false;
                txtIp.Enabled = true;
                txtName.Enabled = true;
                AddMsg("❌ 与服务器断开连接");
            }));
        }

        // 协议解析
        void Parse(string msg)
        {
            string[] arr = msg.Split('|');
            if (arr.Length < 2) return;

            this.Invoke(new MethodInvoker(() =>
            {
                switch (arr[0])
                {
                    case "YOURNAME":
                        myName = arr[1];
                        txtName.Text = myName;
                        AddMsg($"你是：{myName}");
                        btnConnect.Enabled = false;
                        btnDisconnect.Enabled = true;
                        txtIp.Enabled = false;
                        txtName.Enabled = false;
                        break;

                    case "CHAT":
                        bool isSelfChat = (arr[1] == myName);
                        AddMsg($"{arr[1]}：{arr[2]}", isSelfChat);
                        break;

                    case "WHISPER":
                        string from = arr[1];
                        string content = arr[2];
                        if (!cache.ContainsKey(from)) cache[from] = new List<object>();
                        cache[from].Add(content);
                        if (!unread.Contains(from)) unread.Add(from);

                        if (privateChatForms.ContainsKey(from))
                        {
                            privateChatForms[from].AddMessage(from, content);
                            unread.Remove(from);
                        }
                        RefreshList();
                        break;

                    case "IMAGE":
                        bool isSelfImg = (arr[1] == myName);
                        byte[] imgBytes = Convert.FromBase64String(arr[2]);
                        AddMsgWithData($"{arr[1]}：（图片）", imgBytes, false, isSelfImg);
                        break;

                    case "WHISPER_IMAGE":
                        string fromUser = arr[2];
                        string toUser = arr[1];
                        string imgBase64 = arr[3];
                        byte[] bytes = Convert.FromBase64String(imgBase64);

                        if (!cache.ContainsKey(fromUser)) cache[fromUser] = new List<object>();
                        cache[fromUser].Add("__IMAGE__");
                        cache[fromUser].Add(bytes);
                        unread.Add(fromUser);

                        if (privateChatForms.TryGetValue(fromUser, out var chatForm))
                        {
                            chatForm.AddImageMessage(fromUser, bytes);
                            unread.Remove(fromUser);
                        }
                        RefreshList();
                        break;

                    case "FILE":
                        if (arr.Length == 4)
                        {
                            bool isSelfFile = (arr[1] == myName);
                            string fromWho = arr[1];
                            string fileName = arr[2];
                            string fileBase64 = arr[3];
                            byte[] fileData = Convert.FromBase64String(fileBase64);
                            AddMsgWithData($"{fromWho}：（文件：{fileName}）", fileData, true, isSelfFile);
                        }
                        else if (arr.Length == 5)
                        {
                            string toUserF = arr[1];
                            string fromUserF = arr[2];
                            string fileNameF = arr[3];
                            string fileBase64F = arr[4];
                            byte[] fileDataF = Convert.FromBase64String(fileBase64F);

                            if (!cache.ContainsKey(fromUserF))
                                cache[fromUserF] = new List<object>();
                            cache[fromUserF].Add("__FILE__");
                            cache[fromUserF].Add(fileNameF);
                            cache[fromUserF].Add(fileDataF);
                            unread.Add(fromUserF);

                            if (privateChatForms.ContainsKey(fromUserF))
                            {
                                var f = privateChatForms[fromUserF];
                                f.AddFileMessage(fromUserF, fileNameF, fileDataF);
                                unread.Remove(fromUserF);
                            }
                            RefreshList();
                        }
                        break;

                    case "SERVER":
                        AddMsg($"【系统】{arr[1].Trim()}");
                        if (arr[1].Contains("昵称已被占用"))
                        {
                            isConnected = false;
                            clientSocket?.Close();
                            btnConnect.Enabled = true;
                            btnDisconnect.Enabled = false;
                            txtIp.Enabled = true;
                            txtName.Enabled = true;
                        }
                        break;

                    case "USERLIST":
                        listOnline.Items.Clear();
                        string[] users = arr[1].Split(',');

                        // 将自己放在第一位，名字显示为：xxx(自己)，颜色为灰色
                        if (!string.IsNullOrEmpty(myName))
                        {
                            listOnline.Items.Add($"{myName} (自己)");
                        }

                        // 显示其他在线用户
                        foreach (string u in users)
                        {
                            if (!string.IsNullOrEmpty(u) && u != myName)
                            {
                                listOnline.Items.Add(u);
                            }
                        }
                        RefreshList();
                        labelOnline.Text = $"在线用户列表 ({listOnline.Items.Count})";
                        break;
                }
            }));
        }

        // 公聊发送
        private void btnSend_Click(object sender, EventArgs e)
        {
            if (!isConnected) { MessageBox.Show("未连接服务器"); return; }
            string content = txtMsg.Text.Trim();
            if (content == "") return;
            SendMessage($"SAY|{content}");
            txtMsg.Clear();
        }

        // 发送图片/文件
        private void btnSendFileImage_Click(object sender, EventArgs e)
        {
            if (!isConnected)
            {
                MessageBox.Show("未连接服务器！");
                return;
            }

            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "图片/所有文件|*.jpg;*.png;*.bmp;*.*";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        byte[] bytes = File.ReadAllBytes(ofd.FileName);
                        string base64 = Convert.ToBase64String(bytes);
                        string fileName = Path.GetFileName(ofd.FileName);
                        string ext = Path.GetExtension(ofd.FileName).ToLower();
                        bool isImage = (ext == ".jpg" || ext == ".png" || ext == ".bmp");

                        if (isImage)
                        {
                            SendMessage($"IMAGE|{myName}|{base64}");
                        }
                        else
                        {
                            SendMessage($"FILE|{myName}|{fileName}|{base64}");
                        }
                    }
                    catch
                    {
                        MessageBox.Show("发送失败！");
                    }
                }
            }
        }

        // 私聊文字消息
        public void SendPrivateMessage(string to, string content)
        {
            SendMessage($"WHISPER|{to}|{content}");
        }

        // 私聊图片消息
        public void SendPrivateImage(string to, string base64Img)
        {
            SendMessage($"WHISPER_IMAGE|{to}|{base64Img}");
        }

        // 私聊文件消息
        public void SendPrivateFile(string to, string fileName, string base64File)
        {
            SendMessage($"FILE|{to}|{myName}|{fileName}|{base64File}");
        }

        // 在线用户列表，双击打开私聊窗口
        private void listOnline_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (listOnline.SelectedItem == null) return;
            string target = listOnline.SelectedItem.ToString().Replace(" ●", "");

            // 不允许和自己私聊
            if (target.Contains("(自己)"))
            {
                return;
            }

            unread.Remove(target);
            RefreshList();

            if (!privateChatForms.ContainsKey(target))
            {
                PrivateChatForm f = new PrivateChatForm(target, this);
                privateChatForms.Add(target, f);

                if (cache.ContainsKey(target))
                {
                    var list = cache[target];
                    for (int i = 0; i < list.Count; i++)
                    {
                        if (list[i] is string s && s == "__IMAGE__")
                        {
                            if (i + 1 < list.Count && list[i + 1] is byte[] imgBytes)
                            {
                                f.AddImageMessage(target, imgBytes);
                                i++;
                            }
                        }
                        else if (list[i] is string txt && txt == "__FILE__")
                        {
                            string fileName = (string)list[i + 1];
                            byte[] fileBytes = (byte[])list[i + 2];
                            f.AddFileMessage(target, fileName, fileBytes);
                            i += 2;
                        }
                        else if (list[i] is string text)
                        {
                            f.AddMessage(target, text);
                        }
                    }
                    cache.Remove(target);
                }
                f.Show();
            }
            else
            {
                privateChatForms[target].Focus();
            }
        }

        // 在线列表自定义绘制：自己显示灰色，其他正常
        private void listOnline_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;
            string txt = listOnline.Items[e.Index].ToString();
            e.DrawBackground();

            if (txt.Contains("(自己)"))
                e.Graphics.DrawString(txt, e.Font, Brushes.Gray, e.Bounds);
            else
                e.Graphics.DrawString(txt, e.Font, Brushes.Black, e.Bounds);

            e.DrawFocusRectangle();
        }

        // 公聊消息自定义绘制：自己的消息蓝色，别人黑色
        private void listMsg_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;
            ListItemData item = listMsg.Items[e.Index] as ListItemData;
            if (item == null) return;

            e.DrawBackground();
            Color textColor = item.IsSelf ? Color.Blue : Color.Black;
            using (Brush brush = new SolidBrush(textColor))
            {
                e.Graphics.DrawString(item.Text, e.Font, brush, e.Bounds);
            }
            e.DrawFocusRectangle();
        }


        // 移除私聊窗口
        public void RemovePrivateForm(string user)
        {
            if (privateChatForms.ContainsKey(user))
                privateChatForms.Remove(user);
        }

        // 刷新在线列表
        void RefreshList()
        {
            for (int i = 0; i < listOnline.Items.Count; i++)
            {
                string u = listOnline.Items[i].ToString().Replace(" ●", "");
                listOnline.Items[i] = unread.Contains(u) ? u + " ●" : u;
            }
        }

        // 消息显示
        // 消息显示
        void AddMsg(string text, bool isSelf = false)
        {
            if (listMsg.InvokeRequired)
            {
                listMsg.Invoke(new Action(() => AddMsg(text, isSelf)));
                return;
            }
            else
            {
                ListItemData item = new ListItemData(null, false, $"{DateTime.Now:HH:mm:ss} {text}", isSelf);
                listMsg.Items.Add(item);
                listMsg.TopIndex = listMsg.Items.Count - 1;
            }
        }

        void AddMsgWithData(string text, object data, bool isFile, bool isSelf = false)
        {
            listMsg.Invoke(new Action(() =>
            {
                string showText = $"{DateTime.Now:HH:mm:ss} {text}";
                ListItemData item = new ListItemData(data, isFile, showText, isSelf);
                listMsg.Items.Add(item);
                listMsg.TopIndex = listMsg.Items.Count - 1;
            }));
        }

        // 存储数据
        // 存储数据
        public class ListItemData
        {
            public object Data { get; }
            public bool IsFile { get; }
            public string Text { get; }
            public bool IsSelf { get; set; }   // 新增

            public ListItemData(object data, bool isFile, string text, bool isSelf = false)
            {
                Data = data;
                IsFile = isFile;
                Text = text;
                IsSelf = isSelf;
            }
            public override string ToString() { return Text; }
        }

        // 双击保存/预览
        private void ListMsg_DoubleClick(object sender, EventArgs e)
        {
            if (listMsg.SelectedItem is ListItemData item)
            {
                if (item.IsFile)
                {
                    string text = item.Text;
                    string fileName = "未知文件";

                    int start = text.IndexOf("（文件：") + 4;
                    int end = text.LastIndexOf("）");
                    if (start > 4 && end > start)
                    {
                        fileName = text.Substring(start, end - start);
                    }

                    byte[] fileData = item.Data as byte[];
                    if (fileData == null) return;

                    SaveFileDialog sfd = new SaveFileDialog();
                    sfd.FileName = fileName;
                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        File.WriteAllBytes(sfd.FileName, fileData);
                        MessageBox.Show("保存成功！");
                    }
                }
                else
                {
                    byte[] imgBytes = item.Data as byte[];
                    if (imgBytes == null) return;

                    Form f = new Form();
                    f.Text = "图片预览（右键保存图片）";
                    f.Size = new Size(800, 600);
                    f.StartPosition = FormStartPosition.CenterScreen;
                    f.BackgroundImageLayout = ImageLayout.Zoom; 

                    PictureBox pb = new PictureBox();
                    pb.Dock = DockStyle.Fill;
                    pb.SizeMode = PictureBoxSizeMode.Zoom;
                    pb.Image = ByteToImage(imgBytes);
                    // 加一个右键菜单：保存图片
                    ContextMenuStrip cms = new ContextMenuStrip();
                    ToolStripMenuItem tsbSave = new ToolStripMenuItem("保存图片");
                    cms.Items.Add(tsbSave);
                    pb.ContextMenuStrip = cms;

                    // 点击保存
                    tsbSave.Click += (a, b) =>
                    {
                        SaveFileDialog sfd = new SaveFileDialog();
                        sfd.Filter = "PNG图片|*.png|JPG图片|*.jpg";
                        sfd.FileName = "预览图片_" + DateTime.Now.Ticks + ".png";
                        if (sfd.ShowDialog() == DialogResult.OK)
                        {
                            using (FileStream fs = new FileStream(sfd.FileName, FileMode.Create))
                            {
                                fs.Write(imgBytes, 0, imgBytes.Length);
                            }
                            MessageBox.Show("图片已保存：" + sfd.FileName, "成功");
                        }
                    };

                    f.Controls.Add(pb);
                    f.ShowDialog();
                }
            }
        }

        // 字节转图片
        public Image ByteToImage(byte[] bytes)
        {
            using (MemoryStream ms = new MemoryStream(bytes))
                return Image.FromStream(ms);
        }

        // 关闭窗口
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (clientSocket != null && isConnected)
            {
                SendMessage("QUIT");
                clientSocket.Close();
            }
            base.OnFormClosing(e);
        }

    }
}
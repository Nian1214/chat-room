using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace ChatServer
{
    public partial class Form1 : Form
    {
        public List<ClientUser> clientList = new List<ClientUser>();
        private Socket serverSocket;
        private static int globalVisitorId = 1;
        private static long globalClientID = 1; // 全局唯一ID，永不重复

        public Form1()
        {
            InitializeComponent();
            CheckForIllegalCrossThreadCalls = false;
        }

        // 启动服务
        private void btnStart_Click(object sender, EventArgs e)
        {
            serverSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            IPEndPoint point = new IPEndPoint(IPAddress.Parse("0.0.0.0"), 8888);
            serverSocket.Bind(point);
            serverSocket.Listen(10);

            AddMsg("✅ 服务启动成功");
            btnStart.Enabled = false;

            Thread th = new Thread(ListenClientConnect);
            th.IsBackground = true;
            th.Start();
        }

        // 监听客户端连接
        private void ListenClientConnect()
        {
            while (true)
            {
                Socket clientSocket = serverSocket.Accept();
                ClientUser user = new ClientUser(clientSocket, this, globalClientID++);
                clientList.Add(user);
                Thread th = new Thread(user.ReceiveMsg);
                th.IsBackground = true;
                th.Start();
            }
        }

        // 发送消息给指定客户端
        public void SendMsgToClient(ClientUser user, string msg)
        {
            try 
            {
                byte[] body = Encoding.UTF8.GetBytes(msg); // 消息体
                byte[] len = BitConverter.GetBytes(body.Length);// 消息长度（4字节）
                user.ClientSocket.Send(len);
                user.ClientSocket.Send(body);
                Thread.Sleep(10);// 避免消息粘连
            }
            catch { }
        }

        // 发送消息给所有客户端
        public void SendMsgToAll(string msg)
        {
            foreach (var user in clientList)
                try 
                {
                    byte[] body = Encoding.UTF8.GetBytes(msg); // 消息体
                    byte[] len = BitConverter.GetBytes(body.Length);// 消息长度（4字节）
                    user.ClientSocket.Send(len);
                    user.ClientSocket.Send(body);
                    Thread.Sleep(10);// 避免消息粘连
                }
                catch { }
        }

        // 广播当前在线用户列表
        public void BroadcastUserList()
        {
            List<string> nameList = new List<string>();
            foreach (var u in clientList)
            {
                nameList.Add(u.UserName);
            }
            SendMsgToAll("USERLIST|" + string.Join(",", nameList));
        }

        // 在消息列表中添加一条消息
        public void AddMsg(string msg)
        {
            Invoke(new MethodInvoker(() =>
            {
                listMsg.Items.Add($"{DateTime.Now:HH:mm:ss} {msg}");
                listMsg.TopIndex = listMsg.Items.Count - 1;
            }));
        }

        // 更新在线用户列表
        public void UpdateUserList()
        {
            Invoke(new MethodInvoker(() =>
            {
                listUsers.Items.Clear();
                foreach (var u in clientList)
                    listUsers.Items.Add($"[{u.ClientID}] {u.UserName}");
            }));
            BroadcastUserList();
        }

        // 移除用户
        public void RemoveUser(ClientUser user)
        {
            clientList.Remove(user);
            AddMsg($"[{user.ClientID}] {user.UserName} 下线");
            UpdateUserList();
            SendMsgToAll($"SERVER|{user.UserName} 退出聊天室");
        }

        // 获取下一个游客昵称
        public string GetNextVisitor()
        {
            return $"游客{globalVisitorId++}";
        }

        // 根据ID获取用户
        public ClientUser GetUserByID(long id)
        {
            foreach (var u in clientList)
            {
                if (u.ClientID == id) return u;
            }
            return null;
        }
    }

    // 客户端用户类
    public class ClientUser
    {
        public Socket ClientSocket { get; set; }
        public string UserName { get; set; }
        public long ClientID { get; } // 唯一ID，永不改变
        private Form1 form;

        public ClientUser(Socket s, Form1 f, long clientID)
        {
            ClientSocket = s;
            form = f;
            ClientID = clientID;
        }

        // 接收消息
        public void ReceiveMsg()
        {
            while (true)
            {
                try
                {
                    byte[] lenBuf = new byte[4]; // 先接收4字节的消息长度
                    int r = ClientSocket.Receive(lenBuf);
                    if (r <= 0) break;

                    int bodyLen = BitConverter.ToInt32(lenBuf, 0); // 获取消息体长度
                    byte[] body = new byte[bodyLen];
                    int received = 0;

                    // 循环接收完整的消息体
                    while (received < bodyLen)
                    {
                        int len = ClientSocket.Receive(body, received, bodyLen - received, SocketFlags.None);
                        if (len == 0) break;
                        received += len;
                    }
                    
                    string msg = Encoding.UTF8.GetString(body); // 解码消息体
                    string[] arr = msg.Split('|'); 

                    if (arr[0] == "LOGIN")
                    {
                        string requestedName = arr.Length > 1 ? arr[1].Trim() : "";

                        // 1. 处理游客自动命名
                        if (string.IsNullOrWhiteSpace(requestedName) || requestedName == "游客")
                        {
                            UserName = form.GetNextVisitor();
                        }
                        else
                        {
                            // 2. 检查昵称是否已被占用（不区分大小写可自行决定）
                            bool nameExists = form.clientList.Exists(u => u.UserName == requestedName);
                            if (nameExists)
                            {
                                // 昵称冲突：发送错误消息并断开连接
                                form.SendMsgToClient(this, "SERVER|昵称已被占用，请重新连接并换一个名字");
                                ClientSocket.Close();   // 关闭连接，客户端会收到异常并触发断开处理
                                return;                 // 直接退出，不再继续后续代码
                            }
                            UserName = requestedName;
                        }

                        // 登录成功的后续处理
                        form.AddMsg($"[{ClientID}] {UserName} 登录");
                        form.UpdateUserList();
                        form.SendMsgToAll($"SERVER|{UserName} 加入聊天室");
                        form.SendMsgToClient(this, $"YOURNAME|{UserName}");
                        form.BroadcastUserList(); // 广播更新后的用户列表
                    }
                    else if (arr[0] == "SAY")// 群聊消息
                    {
                        string content = arr[1]; 
                        form.AddMsg($"[{ClientID}] {UserName}：{content}");
                        form.SendMsgToAll($"CHAT|{UserName}|{content}");
                    }
                    else if (arr[0] == "WHISPER")// 私聊消息
                    {
                        string targetName = arr[1];
                        string content = arr[2];

                        form.AddMsg($"[{ClientID}] {UserName} → {targetName}：{content}");
                        foreach (var u in form.clientList)
                        {
                            if (u.UserName == targetName)
                            {
                                form.SendMsgToClient(u, $"WHISPER|{UserName}|{content}");
                                break;
                            }
                        }
                    }
                    else if (arr[0] == "IMAGE")// 群聊图片
                    {
                        string base64 = arr[2];
                        form.AddMsg($"[{ClientID}] {UserName} 发送了图片");
                        form.SendMsgToAll($"IMAGE|{UserName}|{base64}");
                    }
                    else if (arr[0] == "WHISPER_IMAGE")// 私聊图片
                    {
                        string targetName = arr[1];
                        string base64 = arr[2];

                        form.AddMsg($"[{ClientID}] {UserName} → {targetName} (发送私聊图片)");
                        foreach (var u in form.clientList)
                        {
                            if (u.UserName == targetName)
                            {
                                form.SendMsgToClient(u, $"WHISPER_IMAGE|{targetName}|{UserName}|{base64}");
                                break;
                            }
                        }
                    }
                    else if (arr[0] == "FILE" && arr.Length == 4)// 群聊文件
                    {
                        string fromName = arr[1];
                        string fileName = arr[2];
                        string base64 = arr[3];

                        // 服务端显示文件传输
                        form.AddMsg($"[{ClientID}] {fromName} 发送文件：{fileName}");

                        // 广播给所有人
                        form.SendMsgToAll($"FILE|{fromName}|{fileName}|{base64}");
                    }
                    else if (arr[0] == "FILE" && arr.Length == 5)// 私聊文件
                    {
                        string targetName = arr[1];    // 接收人
                        string fromName = arr[2];     // 发送人
                        string fileName = arr[3];     // 文件名
                        string base64 = arr[4];       // 文件数据

                        form.AddMsg($"[{ClientID}] {fromName} → {targetName} (发送文件：{fileName})");

                        // 转发给目标用户
                        foreach (var u in form.clientList)
                        {
                            if (u.UserName == targetName)
                            {
                                form.SendMsgToClient(u, $"FILE|{targetName}|{fromName}|{fileName}|{base64}");
                                break;
                            }
                        }
                    }
                    else if (arr[0] == "QUIT") break;
                }
                catch
                {
                    break;
                }
            }
            form.RemoveUser(this);
        }
    }
}
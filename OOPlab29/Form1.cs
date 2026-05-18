using System.Net;
using System.Net.Sockets;
using System.Text;

namespace OOPlab29
{
    public partial class Form1 : Form
    {
        bool alive = false;
        UdpClient client;
        const int TTL = 20;
        IPAddress groupAddress;
        string userName;

        public Form1()
        {
            InitializeComponent();
            loginButton.Enabled = true;
            logoutButton.Enabled = false;
            sendButton.Enabled = false;
            chatTextBox.ReadOnly = true;
            groupAddress = IPAddress.Parse(hostTextBox.Text);
        }

        private void loginButton_Click(object sender, EventArgs e)
        {
            userName = userNameTextBox.Text;
            userNameTextBox.ReadOnly = true;
            hostTextBox.ReadOnly = true;
            portTextBox.ReadOnly = true;

            int port;
            if (!int.TryParse(portTextBox.Text, out port) || port < 1 || port > 65535)
            {
                MessageBox.Show("Невірний порт.");
                hostTextBox.ReadOnly = false;
                portTextBox.ReadOnly = false;
                userNameTextBox.ReadOnly = false;
                return;
            }

            try
            {
                groupAddress = IPAddress.Parse(hostTextBox.Text);
                client = new UdpClient(port);
                client.JoinMulticastGroup(groupAddress, TTL);

                Task receiveTask = new Task(ReceiveMessages);
                receiveTask.Start();

                string message = userName + " увійшов у чат";
                byte[] data = Encoding.Unicode.GetBytes(message);
                client.Send(data, data.Length, hostTextBox.Text, port);

                loginButton.Enabled = false;
                logoutButton.Enabled = true;
                sendButton.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void ReceiveMessages()
        {
            alive = true;
            try
            {
                while (alive)
                {
                    IPEndPoint remoteIp = null;
                    byte[] data = client.Receive(ref remoteIp);
                    string message = Encoding.Unicode.GetString(data);

                    this.Invoke(new MethodInvoker(() =>
                    {
                        string time = DateTime.Now.ToShortTimeString();
                        chatTextBox.Text = time + " " + message + "\r\n"
                            + chatTextBox.Text;
                    }));
                }
            }
            catch (ObjectDisposedException)
            {
                if (!alive)
                    return;
                throw;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void sendButton_Click(object sender, EventArgs e)
        {
            try
            {
                int port = int.Parse(portTextBox.Text);
                string message = String.Format("{0}: {1}", userName,
                    messageTextBox.Text);
                byte[] data = Encoding.Unicode.GetBytes(message);
                client.Send(data, data.Length, hostTextBox.Text, port);
                messageTextBox.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void logoutButton_Click(object sender, EventArgs e)
        {
            ExitChat();
        }

        private void ExitChat()
        {
            int port = int.Parse(portTextBox.Text);
            string message = userName + " покидає чат";
            byte[] data = Encoding.Unicode.GetBytes(message);
            client.Send(data, data.Length, hostTextBox.Text, port);
            client.DropMulticastGroup(groupAddress);
            alive = false;
            client.Close();

            loginButton.Enabled = true;
            logoutButton.Enabled = false;
            sendButton.Enabled = false;
            userNameTextBox.ReadOnly = false;
            hostTextBox.ReadOnly = false;
            portTextBox.ReadOnly = false;
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (alive)
                ExitChat();
        }

        private void fontButton_Click(object sender, EventArgs e)
        {
            fontDialog1.Font = chatTextBox.Font;
            if (fontDialog1.ShowDialog() == DialogResult.OK)
            {
                chatTextBox.Font = fontDialog1.Font;
                messageTextBox.Font = fontDialog1.Font;
            }
        }

        private void saveLogButton_Click(object sender, EventArgs e)
        {
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    File.WriteAllText(saveFileDialog1.FileName, chatTextBox.Text);
                    MessageBox.Show("Лог збережено успішно.", "Збереження",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Помилка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}

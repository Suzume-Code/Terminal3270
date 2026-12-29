using System;
using System.Drawing;
using System.Windows.Forms;
using Terminal3270;

namespace Terminal3270Test
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Application.Run(new MainForm());
        }
    }

    public class MainForm : Form
    {
        private Terminal3270Control terminal;

        private TextBox txtHost;
        private NumericUpDown numPort;

        private Button btnConnect;
        private Button btnDisconnect;
        private Button btnRefresh;
        private Button btnEnter;

        public MainForm()
        {
            Text = "Terminal3270 Test";
            ClientSize = new Size(900, 600);
            //ClientSize = new Size(780, 600);
            StartPosition = FormStartPosition.CenterScreen;

            InitializeControls();
        }

        private void InitializeControls()
        {
            // Host
            Label lblHost = new Label();
            lblHost.Text = "Host:";
            lblHost.Location = new Point(10, 15);
            lblHost.AutoSize = true;
            Controls.Add(lblHost);

            txtHost = new TextBox();
            txtHost.Location = new Point(55, 10);
            txtHost.Width = 200;
            txtHost.Text = "localhost";
            Controls.Add(txtHost);

            // Port
            Label lblPort = new Label();
            lblPort.Text = "Port:";
            lblPort.Location = new Point(270, 15);
            lblPort.AutoSize = true;
            Controls.Add(lblPort);

            numPort = new NumericUpDown();
            numPort.Location = new Point(310, 10);
            numPort.Width = 80;
            numPort.Minimum = 1;
            numPort.Maximum = 65535;
            numPort.Value = 3270;
            Controls.Add(numPort);

            // Connect
            btnConnect = new Button();
            btnConnect.Text = "Connect";
            btnConnect.Location = new Point(410, 8);
            btnConnect.Width = 90;
            btnConnect.Click += BtnConnect_Click;
            Controls.Add(btnConnect);

            // Disconnect
            btnDisconnect = new Button();
            btnDisconnect.Text = "Disconnect";
            btnDisconnect.Location = new Point(510, 8);
            btnDisconnect.Width = 90;
            btnDisconnect.Click += BtnDisconnect_Click;
            Controls.Add(btnDisconnect);

            // Refresh
            btnRefresh = new Button();
            btnRefresh.Text = "Refresh";
            btnRefresh.Location = new Point(610, 8);
            btnRefresh.Width = 90;
            btnRefresh.Click += BtnRefresh_Click;
            Controls.Add(btnRefresh);

            // Enter
            btnEnter = new Button();
            btnEnter.Text = "Enter";
            btnEnter.Location = new Point(710, 8);
            btnEnter.Width = 90;
            btnEnter.Click += BtnEnter_Click;
            Controls.Add(btnEnter);

            // Terminal3270Control
            terminal = new Terminal3270Control();
            terminal.Location = new Point(10, 50);
            terminal.Size = new Size(880, 540);
            terminal.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Bottom |
                AnchorStyles.Left |
                AnchorStyles.Right;
            terminal.CapsOn = true;
            terminal.EnterKeyEnabled = false;
            terminal.RightCtrlEnterEnabled = true;
            terminal.ForeColor = Color.FromArgb(185, 126, 84);

            Controls.Add(terminal);
        }

        private void BtnConnect_Click(object sender, EventArgs e)
        {
            try
            {
                terminal.Connect(
                    txtHost.Text.Trim(),
                    (int)numPort.Value);

                terminal.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Connection Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void BtnDisconnect_Click(object sender, EventArgs e)
        {
            try
            {
                terminal.Disconnect();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            try
            {
                terminal.RefreshScreen();
                terminal.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void BtnEnter_Click(object sender, EventArgs e)
        {
            try
            {
                terminal.SendEnter();
                terminal.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
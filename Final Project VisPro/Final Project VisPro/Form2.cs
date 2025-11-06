using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Net;
using System.Threading.Tasks;


namespace Final_Project_VisPro
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void txtStartIP_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click_1(object sender, EventArgs e)
        {

        }

        private void Form2_Load(object sender, EventArgs e)
        {
            dgvResult.Columns.Add("ip", "IP Address");
            dgvResult.Columns.Add("status", "Status");
            dgvResult.Columns.Add("time", "Response Time (ms)");
        }

        private void btnPing_Click(object sender, EventArgs e)
        {
            string ip = txtPingAddress.Text;
            Ping ping = new Ping();

            try
            {
                PingReply reply = ping.Send(ip, 1000);
                if (reply.Status == IPStatus.Success)
                {
                    lblPingResult.Text = $"Online - {reply.RoundtripTime} ms";
                    lblPingResult.ForeColor = Color.Green;
                }
                else
                {
                    lblPingResult.Text = "Offline";
                    lblPingResult.ForeColor = Color.Red;
                }
            }
            catch
            {
                lblPingResult.Text = "Host tidak ditemukan";
                lblPingResult.ForeColor = Color.Red;
            }
        }

        private async void btnScan_Click(object sender, EventArgs e)
        {
            dgvResult.Rows.Clear();
            string startIP = txtStartIP.Text.Trim();
            string endIP = txtEndIP.Text.Trim();

            // 🔹 VALIDASI 1: Cek apakah kosong
            if (string.IsNullOrEmpty(startIP) || string.IsNullOrEmpty(endIP))
            {
                MessageBox.Show("Kolom IP tidak boleh kosong.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string[] sip = startIP.Split('.');
            string[] eip = endIP.Split('.');

            // 🔹 VALIDASI 2: Format IP harus 4 bagian (xxx.xxx.xxx.xxx)
            if (sip.Length != 4 || eip.Length != 4)
            {
                MessageBox.Show("Format IP tidak valid. Pastikan menggunakan format 192.168.1.x", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 🔹 VALIDASI 3: Pastikan setiap bagian angka valid (0–255)
            for (int j = 0; j < 4; j++)
            {
                if (!int.TryParse(sip[j], out int sVal) || !int.TryParse(eip[j], out int eVal) ||
                    sVal < 0 || sVal > 255 || eVal < 0 || eVal > 255)
                {
                    MessageBox.Show("Nilai IP harus berupa angka antara 0–255.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            // 🔹 VALIDASI 4: Pastikan IP di range yang sama (misalnya 192.168.1.x)
            if (sip[0] != eip[0] || sip[1] != eip[1] || sip[2] != eip[2])
            {
                MessageBox.Show("Start IP dan End IP harus dalam subnet yang sama (contoh: 192.168.1.x).",
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int start = int.Parse(sip[3]);
            int end = int.Parse(eip[3]);

            if (start > end)
            {
                MessageBox.Show("Start IP tidak boleh lebih besar dari End IP.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string baseIP = $"{sip[0]}.{sip[1]}.{sip[2]}.";

            progressBar1.Maximum = end - start + 1;
            progressBar1.Value = 0;

            for (int i = start; i <= end; i++)
            {
                string currentIP = baseIP + i;
                await Task.Run(() => ScanIP(currentIP));
                progressBar1.Value = i - start + 1;
            }

            MessageBox.Show("Scanning selesai!");
        }


        private void ScanIP(string ip)
        {
            Ping p = new Ping();
            try
            {
                PingReply reply = p.Send(ip, 500);

                string status = (reply.Status == IPStatus.Success) ? "Online" : "Offline";
                string time = (reply.Status == IPStatus.Success) ? reply.RoundtripTime + " ms" : "-";

                // Amanin invoke biar UI bisa diakses dari thread mana pun
                if (this.IsHandleCreated && !this.IsDisposed)
                {
                    this.Invoke(new Action(() =>
                    {
                        dgvResult.Rows.Add(ip, status, time);
                    }));
                }
            }
            catch
            {
                if (this.IsHandleCreated && !this.IsDisposed)
                {
                    this.Invoke(new Action(() =>
                    {
                        dgvResult.Rows.Add(ip, "Error", "-");
                    }));
                }
            }
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form3 about = new Form3();
            about.ShowDialog();
        }


        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

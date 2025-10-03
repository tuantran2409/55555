using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lab031
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnOpen_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "AVI file|*.avi|MPEG File|*.mpeg|Wav File|*.wav|Midi File|*.midi|Mp4 File|*.mp4|MP3|*.mp3";
            if (ofd.ShowDialog() == DialogResult.OK) 
            { 
                axWindowsMediaPlayer1.URL = ofd.FileName;
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            this.lblSSCurrentDayTime.Text = string.Format("Hôm nay là ngày {0} - Bây giờ là {1}", DateTime.Now.ToString("dd/MM/yyyy"), DateTime.Now.ToString("HH:mm:ss"));
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}

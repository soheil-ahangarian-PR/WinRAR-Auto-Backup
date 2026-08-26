using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Diagnostics;

namespace AutoSaveFolder
{
    public partial class Form1 : Form
    {
        Process WinRARproc = new Process();
        string textPart;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                string exeName = System.IO.Path.GetFileNameWithoutExtension(Application.ExecutablePath);
                int numberPart = int.Parse(exeName.Substring(exeName.Length - 2));
                textPart = exeName.Substring(0, exeName.Length - 2);

                WinRARproc.StartInfo.FileName = @"C:\Program Files\WinRAR\WinRAR.exe";
                timer1_Tick(null, null);
                timer1.Interval = numberPart * 60 * 1000;
                timer1.Enabled = true;
            }
            catch { MessageBox.Show("Exe Name = Folder Name + Timer Time(2Digit Minute)!"); Close(); }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            WinRARproc.StartInfo.Arguments = "a -r -ep1 " + "\"" + textPart + "_" + DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss") + "\"" + " " + "\"" + textPart + "\"";
            WinRARproc.Start();
        }
    }
}

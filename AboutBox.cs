using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace BorgDesktop
{
    public partial class AboutBox : Form
    {
        public AboutBox()
        {
            InitializeComponent();
        }

        private void AboutBox_Load(object sender, EventArgs e)
        {
            CenterToScreen();
            System.Reflection.Assembly assembly = System.Reflection.Assembly.GetExecutingAssembly();
            Icon = new Icon(assembly.GetManifestResourceStream("BorgDesktop.Resources.Borg.ico"));

            FileVersionInfo info = FileVersionInfo.GetVersionInfo(Application.ExecutablePath);
            label1.Text = info.ProductName;
            label2.Text = "Version " + info.FileVersion;
        }

        private void AboutBox_FormClosed(object sender, FormClosedEventArgs e)
        {
            Program.aboutBox = null;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void AboutBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (!e.Control && !e.Alt && !e.Shift && e.KeyCode == Keys.Escape)
            {
                Close();
            }
        }
    }
}
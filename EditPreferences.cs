using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace BorgDesktop
{
    public partial class EditPreferences : Form
    {
        private static string[] localeList = new string[] { "Chinese (Simplified, PRC)", "English (Australia)", "English (Belize)", "English (Canada)", "English (Carribean)", "English (Great Britain)", "English (India)", "English (Ireland)", "English (Jamaica)", "English (New Zealand)", "Engliish (Phillipines)", "English (South Africa)", "English (Trinidad)", "English (United States)", "French (Canada)", "French (France)", "German (Germany)", "Japanese (Japan)", "Portuguese (Brazil)" };
        private static string[] localeCodeList = new string[] { "zh-CN", "en-AU", "en-BZ", "en-CA", "en-CB", "en-GB", "en-IN", "en-IE", "en-JM", "en-NZ", "en-PH", "en-ZA", "en-TT", "en-US", "fr-CA", "fr-FR", "de-DE", "ja-JP", "pt-BR" };

        public EditPreferences()
        {
            InitializeComponent();
        }

        private void EditPreferences_Load(object sender, EventArgs e)
        {
            localeComboItem item;
            RegistryKey keyWindowsRun;

            CenterToScreen();
            Icon = new Icon(System.Reflection.Assembly.GetEntryAssembly().GetManifestResourceStream("BorgDesktop.Resources.Borg.ico"));
            for (int nIndex = 0; nIndex < localeList.GetLength(0); nIndex++)
            {
                item = new localeComboItem();
                item.itemText = localeList[nIndex];
                item.itemCode = localeCodeList[nIndex];
                comboBox1.Items.Add(item);
                if (item.itemCode == Program.localePicture)
                {
                    comboBox1.SelectedIndex = nIndex;
                }
            }
            keyWindowsRun = Registry.CurrentUser.CreateSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Run");
            checkBox1.Checked = (keyWindowsRun.GetValue("Borg Desktop", "").ToString().ToUpper() == ("\"" + Application.ExecutablePath + "\"").ToUpper());
            keyWindowsRun.Close();

            EnableControls();
        }

        private void EditPreferences_FormClosed(object sender, FormClosedEventArgs e)
        {
            Program.editPreferences = null;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            button3_Click(sender, e);
            Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            RegistryKey keyBorgDesktop;
            RegistryKey keyWindowsRun;
            localeComboItem item;

            item = comboBox1.SelectedItem as localeComboItem;
            if (item == null)
                return;
            if (item.itemCode != Program.localePicture)
            {
                keyBorgDesktop = Registry.CurrentUser.CreateSubKey("Software\\BorgWorld\\Borg Desktop");
                Program.localePicture = item.itemCode;
                keyBorgDesktop.SetValue("locale", Program.localePicture, RegistryValueKind.String);
                keyBorgDesktop.Close();

                // Set new URL flag to force an attempt to set picture.
                Program.bNewUrl = true;

                // Attempt to set picture.
                Program.asyncExecuteTimer.Enabled = true;
            }
            if (checkBox1.Checked)
            {
                keyWindowsRun = Registry.CurrentUser.CreateSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Run");
                keyWindowsRun.SetValue("Borg Desktop", "\"" + Application.ExecutablePath + "\"", RegistryValueKind.String);
                keyWindowsRun.Close();
            }
            else
            {
                keyWindowsRun = Registry.CurrentUser.CreateSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Run");
                keyWindowsRun.DeleteValue("Borg Desktop", false);
                keyWindowsRun.Close();
            }
            EnableControls();
        }

        private void comboBox1_SelectionChangeCommitted(object sender, EventArgs e)
        {
            EnableControls();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            EnableControls();
        }

        private void EnableControls()
        {
            localeComboItem item;
            RegistryKey keyWindowsRun;
            bool bWindowsRunValueExists;

            keyWindowsRun = Registry.CurrentUser.CreateSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Run");
            bWindowsRunValueExists = (keyWindowsRun.GetValue("Borg Desktop", "").ToString().ToUpper() == ("\"" + Application.ExecutablePath + "\"").ToUpper());
            keyWindowsRun.Close();
            
            item = comboBox1.SelectedItem as localeComboItem;
            if (item == null)
                return;
            button3.Enabled = ((item.itemCode != Program.localePicture) || (bWindowsRunValueExists != checkBox1.Checked));
        }

        private void EditPreferences_KeyDown(object sender, KeyEventArgs e)
        {
            if (!e.Control && !e.Alt && !e.Shift && e.KeyCode == Keys.Escape && !comboBox1.DroppedDown)
            {
                Close();
            }
        }
    }

    public class localeComboItem
    {
        public string itemText;
        public string itemCode;

        public override string ToString()
        {
            return itemText;
        }
    }
}
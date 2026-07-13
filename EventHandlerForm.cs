using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace BorgDesktop
{
    public partial class EventHandlerForm : Form
    {
        private delegate void ExitMessageLoopDelegate();

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == 0x0011)
            {
                string message;
                int idCurrentThread;

                idCurrentThread = Thread.CurrentThread.ManagedThreadId;

                // Format Message.
                message = String.Format("Session ending: {0} at {1}.  Current Thread ID: {2}. WM_QUERYENDSESSION message received. Posting message to main thread.", "SystemShutdown", DateTime.Now.ToString("HH:mm:ss yyyy-MM-dd"), idCurrentThread);

                #if DEBUG
                // Log Shutdown Message.
                File.WriteAllText(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "SessionEnd1.txt"), message);
                #endif

                Program.mainForm.Invoke(new ExitMessageLoopDelegate(Program.ExitMessageLoop));
                Thread.Sleep(200);
                Application.ExitThread();
            }
            base.WndProc(ref m);
        }

        public static void ExitMessageLoop()
        {
            string message;
            int idCurrentThread;

            idCurrentThread = Thread.CurrentThread.ManagedThreadId;

            // Format Message.
            message = String.Format("Thread exiting: {0} at {1}.  Current Thread ID: {2}.", "Event Handler Thread Exit", DateTime.Now.ToString("HH:mm:ss yyyy-MM-dd"), idCurrentThread);

            #if DEBUG
            // Log Shutdown Message.
            File.WriteAllText(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "ThreadExit1.txt"), message);
            #endif

            Application.ExitThread();
        }

        public EventHandlerForm()
        {
            InitializeComponent();
        }

        private void EventHandlerForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Program.eventHandlerForm = null;
        }

        private void EventHandlerForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
            }
        }

        private void EventHandlerForm_VisibleChanged(object sender, EventArgs e)
        {
            if (Visible)
            {
                Visible = false;
            }
        }
    }
}
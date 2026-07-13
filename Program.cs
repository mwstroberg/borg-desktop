using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Net;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace BorgDesktop
{
    static class Program
    {
        static Mutex mutex = new Mutex(true, "{976A8244-DEBA-4352-B341-B52A6BAA6388}");
        private static Thread m_threadEventHandler;
        public static bool bNewUrl = false;
        private static string contentMetaData;
        private static string urlPicture;
        public static string descriptionPicture;
        private const string urlMetaData = "http://www.bing.com/HPImageArchive.aspx?format=xml&idx=0&n=1&mkt=";
        private const string urlBingBase = "http://www.bing.com";
        private const int SPI_SETDESKWALLPAPER = 20;
        private const int SPIF_UPDATEINIFILE = 0x01;
        private const int SPIF_SENDWININICHANGE = 0x02;
        public static System.Windows.Forms.Timer asyncExecuteTimer;
        private static System.Windows.Forms.Timer timer1;
        private static System.Windows.Forms.Timer timer2;
        private static System.Windows.Forms.Timer timer3;
        private static MenuItem menuItem1;
        private static MenuItem menuItem2;
        private static MenuItem menuItem3;
        private static MenuItem menuItem4;
        private static MenuItem menuItem5;
        private static MenuItem menuItem6;
        private static MenuItem menuItem7;
        private static MenuItem menuItem8;
        private static ContextMenu contextMenu1;
        private static NotifyIcon notifyIcon1;
        public static EditPreferences editPreferences;
        public static AboutBox aboutBox;
        public static MainForm mainForm;
        public static EventHandlerForm eventHandlerForm;
        private static List<string> listLinks;
        public static string localePicture;
        private delegate void ExitMessageLoopDelegate();
        private static bool bWin98;
        private static Rectangle rWorkArea;
        private static bool bInitialWorkArea = true;

        [DllImport("BDMessagePopup.dll", EntryPoint = "SetJapaneseFont", CharSet = CharSet.Unicode, CallingConvention = CallingConvention.Cdecl)]
        private static extern void SetPopupJapaneseFont();

        [DllImport("BDMessagePopup.dll", EntryPoint = "SetChineseFont", CharSet = CharSet.Unicode, CallingConvention = CallingConvention.Cdecl)]
        private static extern void SetPopupChineseFont();

        [DllImport("BDMessagePopup.dll", EntryPoint = "SetWEuroFont", CharSet = CharSet.Unicode, CallingConvention = CallingConvention.Cdecl)]
        private static extern void SetPopupWEuroFont();

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern int SystemParametersInfo(int uAction, int uParam, string lpvParam, int fuWinIni);

        [DllImport("BDMessagePopup.dll", EntryPoint = "Show", CharSet = CharSet.Unicode, CallingConvention = CallingConvention.Cdecl)]
        private static extern void ShowMessagePopup(string text, string textTitle, UInt32 uTimerDelay);

        [DllImport("BDMessagePopup.dll", EntryPoint = "Hide", CharSet = CharSet.Unicode, CallingConvention = CallingConvention.Cdecl)]
        private static extern void HideMessagePopup();

        [DllImport("BDMessagePopup.dll", CharSet = CharSet.Unicode, CallingConvention = CallingConvention.Cdecl)]
        private static extern void DestroyPopup();

        public enum Style : int
        {
            Tiled,
            Centered,
            Stretched
        }

        private static ThreadStart EventHandlerProc = delegate()
        {
            string message;
            int idCurrentThread;

            idCurrentThread = Thread.CurrentThread.ManagedThreadId;

            // Format Message.
            message = String.Format("Thread starting: {0} at {1}.  Current Thread ID: {2}.", "Event Handler Thread Start", DateTime.Now.ToString("HH:mm:ss yyyy-MM-dd"), idCurrentThread);

            #if DEBUG
            // Log Shutdown Message.
            File.WriteAllText(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "ThreadStart1.txt"), message);
            #endif

            eventHandlerForm = new EventHandlerForm();
            Application.Run(eventHandlerForm);     
        };

        public static void ExitMessageLoop()
        {
            string message;
            int idCurrentThread;

            idCurrentThread = Thread.CurrentThread.ManagedThreadId;

            // Format Message.
            message = String.Format("Session ending: {0} at {1}.  Current Thread ID: {2}. Message posted to quit Borg Desktop application.", "SystemShutdown", DateTime.Now.ToString("HH:mm:ss yyyy-MM-dd"), idCurrentThread);

            #if DEBUG
            // Log Shutdown Message.
            File.WriteAllText(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "SessionEnd2.txt"), message);
            #endif

            Application.ExitThread();
        }

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static int Main()
        {
            OperatingSystem os;

            RegistryKey keyBorgDesktop;
            string message;
            int idCurrentThread;

            // Instance lock.
            if (!mutex.WaitOne(TimeSpan.Zero, true))
            {

                mutex = null;
                return -1;

            }

            os = Environment.OSVersion;
            bWin98 = !((os.Version.Major > 4) || (os.Version.Major == 4) && (os.Version.Minor >= 90));

            idCurrentThread = Thread.CurrentThread.ManagedThreadId;

            // Format Message.
            message = String.Format("Borg Desktop starting. Current Thread ID: {0}.", idCurrentThread);

            #if DEBUG
            // Log Startup Message.
            File.WriteAllText(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "BorgDesktopStart.txt"), message);
            #endif

            // Create Event Handler Window Thread.
            m_threadEventHandler = new Thread(EventHandlerProc);

            // Set thread piority to Normal.
            m_threadEventHandler.Priority = ThreadPriority.Normal;

            // Set thread apartment state to STA.
            m_threadEventHandler.SetApartmentState(ApartmentState.STA);

            // Start thread.
            m_threadEventHandler.Start();

            // Create menu items.
            menuItem1 = new MenuItem();
            menuItem2 = new MenuItem();
            menuItem3 = new MenuItem();
            menuItem4 = new MenuItem();
            menuItem5 = new MenuItem();
            menuItem6 = new MenuItem();
            menuItem7 = new MenuItem();
            menuItem8 = new MenuItem();

            // Create context menu.
            contextMenu1 = new ContextMenu();

            // Add menu items to context menu.
            contextMenu1.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] { menuItem1, menuItem2, menuItem3, menuItem4, menuItem5, menuItem6, menuItem7, menuItem8 });

            // Initialize menu item 1.
            menuItem1.Index = 0;
            menuItem1.Text = "Show Picture &Description";
            menuItem1.Click += new System.EventHandler(menuItem1_Click);

            // Initialize menu item 2.
            menuItem2.Index = 1;
            menuItem2.Text = "&Copy Picture Description to Clipboard";
            menuItem2.Click += new System.EventHandler(menuItem2_Click);

            // Initialize menu item 3.
            menuItem3.Index = 2;
            menuItem3.Text = "-";

            // Initialize menu item 4.
            menuItem4.Index = 3;
            menuItem4.Text = "Edit &Preferences";
            menuItem4.Click += new System.EventHandler(menuItem4_Click);

            // Initialize menu item 5.
            menuItem5.Index = 4;
            menuItem5.Text = "-";

            // Initialize menu item 6.
            menuItem6.Index = 5;
            menuItem6.Text = "&About Borg Desktop";
            menuItem6.Click += new System.EventHandler(menuItem6_Click);

            // Initialize menu item 7.
            menuItem7.Index = 6;
            menuItem7.Text = "-";

            // Initialize menu item 8.
            menuItem8.Index = 7;
            menuItem8.Text = "E&xit";
            menuItem8.Click += new System.EventHandler(menuItem8_Click);

            // Create the NotifyIcon.
            notifyIcon1 = new System.Windows.Forms.NotifyIcon();

            // The Icon property sets the icon that will appear
            // in the systray for this application.
            notifyIcon1.Icon = new Icon(System.Reflection.Assembly.GetEntryAssembly().GetManifestResourceStream("BorgDesktop.Resources.Borg.ico"));

            // The ContextMenu property sets the menu that will
            // appear when the systray icon is right clicked.
            notifyIcon1.ContextMenu = contextMenu1;

            // The Text property sets the text that will be displayed,
            // in a tooltip, when the mouse hovers over the systray icon.
            notifyIcon1.BalloonTipIcon = ToolTipIcon.Info;
            notifyIcon1.BalloonTipTitle = "Borg Desktop Image Description";
            notifyIcon1.Text = "Borg Desktop";
            notifyIcon1.Visible = true;
            notifyIcon1.BalloonTipText = "Not available yet.";

            notifyIcon1.BalloonTipClicked += new EventHandler(notifyIcon1_BallonTipClicked);

            // Handle the DoubleClick event to edit preferences.
            notifyIcon1.DoubleClick += new System.EventHandler(notifyIcon1_DoubleClick);

            // Set up system display setting event handler.
            SystemEvents.DisplaySettingsChanged += new EventHandler(SystemEvents_DisplaySettingsChanged);

            // Set up timers.
            asyncExecuteTimer = new System.Windows.Forms.Timer();
            asyncExecuteTimer.Interval = 500;
            asyncExecuteTimer.Tick += new System.EventHandler(timer1_Tick);
            timer1 = new System.Windows.Forms.Timer();
            timer1.Interval = 60000;
            timer1.Tick += new System.EventHandler(timer1_Tick);
            timer2 = new System.Windows.Forms.Timer();
            timer2.Interval = 300000;
            timer2.Tick += new System.EventHandler(timer2_Tick);
            if (bWin98)
            {
                timer3 = new System.Windows.Forms.Timer();
                timer3.Interval = 1000;
                timer3.Tick += new System.EventHandler(timer3_Tick);
            }

            // Start Timers.
            asyncExecuteTimer.Enabled = true;
            timer1.Enabled = true;
            timer2.Enabled = true;
            if (bWin98)
            {
                timer3.Enabled = true;
            }

            // Clear existing URL registry data and set locale.
            keyBorgDesktop = Registry.CurrentUser.CreateSubKey("Software\\BorgWorld\\Borg Desktop");
            keyBorgDesktop.DeleteValue ("PictureUrl", false);
            localePicture = keyBorgDesktop.GetValue("locale", "en-US").ToString();
            keyBorgDesktop.SetValue("locale", localePicture, RegistryValueKind.String);
            keyBorgDesktop.Close();

            // Create list of links.
            listLinks = new List<string>();

            // Create Main Form object;
            mainForm = new MainForm();

            // Run message loop.
            Application.Run(mainForm);

            if (bWin98)
            {
                DestroyPopup();
            }

            // Remove icon from System Tray.
            notifyIcon1.Visible = false;

            // Stop timers.
            if (bWin98)
            {
                timer3.Stop();
            }
            timer2.Stop();
            timer1.Stop();
            asyncExecuteTimer.Stop();

            // Clear list of links.
            listLinks.Clear();

            // Clean up resources.
            asyncExecuteTimer = null;
            timer1 = null;
            timer2 = null;
            if (bWin98)
            {
                timer3 = null;
            }
            contentMetaData = null;
            urlPicture = null;
            descriptionPicture = null;
            localePicture = null;
            notifyIcon1 = null;
            contextMenu1 = null;
            menuItem8 = null;
            menuItem7 = null;
            menuItem6 = null;
            menuItem5 = null;
            menuItem4 = null;
            menuItem3 = null;
            menuItem2 = null;
            menuItem1 = null;
            listLinks = null;

            SystemEvents.DisplaySettingsChanged -= SystemEvents_DisplaySettingsChanged;

            System.Media.SystemSounds.Asterisk.Play();

            // Format Message.
            message = String.Format("Exiting Borg Desktop at {0}.", DateTime.Now.ToString("HH:mm:ss yyyy-MM-dd"));

            #if DEBUG
            // Log Exit Message.
            File.WriteAllText(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "ExitBorgDesktop1.txt"), message);
            #endif

            // Release Mutex.
            mutex.ReleaseMutex();

            // Clean up mutex.
            mutex = null;

            #if DEBUG
            // Log Exit Message.
            File.WriteAllText(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "ExitBorgDesktop2.txt"), message);
            #endif

            // Wait on event handler thread to close.
            m_threadEventHandler.Join ( );

            m_threadEventHandler = null;

            #if DEBUG
            // Log Exit Message.
            File.WriteAllText(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "ExitBorgDesktop3.txt"), message);
            #endif

            // And return.
            return 0;
        }

        public static void timer1_Tick(object sender, EventArgs e)
        {

            // Kill Async Execute Timer.
            asyncExecuteTimer.Enabled = false;

            // Download Desktop Picture MetaData. did it work?
            if (GetMetaData())
            {
                // If so, download picture. Did it work?
                if (GetPictures())
                {
                    // If so, hide message popup window if we are running on Windows 98 FE/SE.
                    if (bWin98)
                    {
                        HideMessagePopup();
                    }

                    // Set wallpaper. Did it work?
                    if (SetWallpaper())
                    {

                        // If so, show balloon tooltip.
                        ShowBalloonTip();

                        // And clear first time flag.
                        bNewUrl = false;

                    }
                }
            }
        }

        private static void timer2_Tick(object sender, EventArgs e)
        {
            string tempPathBase;
            string pathDst;
            string pathOld;
            RegistryKey key;

            tempPathBase = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures);
            pathDst = Path.Combine(tempPathBase, "BorgWorld\\BorgWallpaper.bmp");

            key = Registry.CurrentUser.OpenSubKey("Control Panel\\Desktop");

            pathOld = key.GetValue("WallPaper", String.Empty).ToString();

            key.Close();

            // Is new wallpaper path different from that of the current wallpaper?
            if (sender == null || pathOld.ToUpper() != pathDst.ToUpper())
            {
                // If so, hide message popup window if we are running on Windows 98 FE/SE.
                if (bWin98)
                {
                    HideMessagePopup();
                }

                // And set wallpaper. Did it work?
                if (SetWallpaper())
                {
                    // If os, show balloon tooltip.
                    ShowBalloonTip();

                    // And clear first time flag.
                    bNewUrl = false;

                }
            }
        }

        private static void timer3_Tick(object sender, EventArgs e)
        {
            Rectangle rNewWorkArea;

            rNewWorkArea = Screen.PrimaryScreen.WorkingArea;

            if (bInitialWorkArea)
            {
                bInitialWorkArea = false;
                rWorkArea = rNewWorkArea;
                return;
            }

            if (rNewWorkArea != rWorkArea)
            {
                rWorkArea = rNewWorkArea;
                HideMessagePopup();
            }
        }

        private static void menuItem1_Click(object Sender, EventArgs e)
        {
            ShowBalloonTip();
        }

        private static void menuItem2_Click(object Sender, EventArgs e)
        {
            string toolTipText;

            if (notifyIcon1 != null && notifyIcon1.BalloonTipText != null)
            {
                toolTipText = notifyIcon1.BalloonTipText;
                Clipboard.SetText(toolTipText);
            }
        }

        private static void menuItem4_Click(object Sender, EventArgs e)
        {
            if (editPreferences == null)
            {
                editPreferences = new EditPreferences();
                editPreferences.Show();
            }
            editPreferences.Focus();
        }

        private static void menuItem6_Click(object Sender, EventArgs e)
        {
            if (aboutBox == null)
            {
                aboutBox = new AboutBox();
                aboutBox.Show();
            }
            aboutBox.Focus();
        }

        private static void menuItem8_Click(object Sender, EventArgs e)
        {
            string message;
            int idCurrentThread;

            idCurrentThread = Thread.CurrentThread.ManagedThreadId;

            // Format Message.
            message = String.Format("Exit command selected from menu: {0} at {1}.  Current Thread ID: {2}.", "Exit Command Chosen", DateTime.Now.ToString("HH:mm:ss yyyy-MM-dd"), idCurrentThread);

            #if DEBUG
            // Log Shutdown Message.
            File.WriteAllText(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "ExitCommand1.txt"), message);
            #endif

            eventHandlerForm.Invoke(new ExitMessageLoopDelegate(EventHandlerForm.ExitMessageLoop));

            // Exit message loop.
            Application.ExitThread();
        }

        private static void notifyIcon1_DoubleClick(object Sender, EventArgs e)
        {
            menuItem6_Click(null, null);
        }

        private static void SystemEvents_DisplaySettingsChanged(object Sender, EventArgs e)
        {
            bInitialWorkArea = true;
            timer2_Tick(null, null);
        }

        private static void notifyIcon1_BallonTipClicked(object sender, EventArgs e)
        {
            Process myProcess;
            int nIndex;

            for (nIndex = 0; nIndex < listLinks.Count; nIndex++)
            {

                myProcess = new Process();

                try
                {
                    myProcess.StartInfo.UseShellExecute = true;
                    myProcess.StartInfo.FileName = listLinks [ nIndex ];
                    myProcess.Start();
                }
                catch
                {
                }

                Thread.Sleep((nIndex == 0) ? 5000 : 1000 );

            }
        }

        private static bool GetMetaData()
        {
            WebRequest request;
            WebResponse response;
            Stream stream;
            StreamReader reader;
            RegistryKey keyBorgDesktop;
            string urlPictureBase;
            string urlPictureOld;
            int nPos;

            try
            {
                request = WebRequest.Create(urlMetaData + localePicture);
                request.Method = "GET";
                response = request.GetResponse();
                stream = response.GetResponseStream();
                reader = new StreamReader(stream);
                contentMetaData = reader.ReadToEnd();
                reader.Close();
                response.Close();
            }
            catch
            {
                return false;
            }

            nPos = contentMetaData.IndexOf("<urlBase>");
            if (nPos < 0)
            {
                return false;
            }
            urlPictureBase = contentMetaData.Substring(nPos + 9);
            nPos = urlPictureBase.IndexOf("</urlBase>");
            if (nPos < 0)
            {
                return false;
            }
            urlPictureBase = urlPictureBase.Substring(0, nPos);
            urlPicture = urlBingBase + urlPictureBase;

            // Create/Open Borg Desktop registry key.
            keyBorgDesktop = Registry.CurrentUser.CreateSubKey("Software\\BorgWorld\\Borg Desktop");
            urlPictureOld = keyBorgDesktop.GetValue("PictureUrl", String.Empty).ToString();
            keyBorgDesktop.Close();

            nPos = contentMetaData.IndexOf("<copyright>");
            if (nPos < 0)
            {
                return false;
            }
            descriptionPicture = contentMetaData.Substring(nPos + 11);
            nPos = descriptionPicture.IndexOf("</copyright>");
            if (nPos < 0)
            {
                return false;
            }
            descriptionPicture = descriptionPicture.Substring(0, nPos);

            // Set description of picture in Balloon Tooltip object.
            notifyIcon1.BalloonTipText = null;
            notifyIcon1.BalloonTipText = descriptionPicture;

            if (urlPictureOld != urlPicture)
            {
                bNewUrl = true;
                keyBorgDesktop = Registry.CurrentUser.CreateSubKey("Software\\BorgWorld\\Borg Desktop");
                keyBorgDesktop.SetValue("PictureUrl", urlPicture, RegistryValueKind.String);
                keyBorgDesktop.Close();
                return true;
            }

            return bNewUrl;
        }

        private static bool GetPictures()
        {
            string tempPathBase;
            string tempPathBase16;
            string path;
            string path16;

            tempPathBase = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures);
            tempPathBase16 = tempPathBase;
            tempPathBase = Path.Combine(tempPathBase, "BorgWorld");
            if (!Directory.Exists(tempPathBase))
            {
                Directory.CreateDirectory(tempPathBase);
            }        

            try
            {
                using (WebClient client = new WebClient())
                {
                    path = Path.Combine(tempPathBase, "BorgWallpaper_W.jpg");
                    client.DownloadFile(urlPicture + "_1366x768.jpg", path);
                    path16 = Path.Combine(tempPathBase16, "Borg_W.jpg");
                    File.Copy(path, path16, true);                    
                }
            }
            catch
            {
                return false;
            }

            try
            {
                using (WebClient client = new WebClient())
                {
                    path = Path.Combine(tempPathBase, "BorgWallpaper_R.jpg");
                    client.DownloadFile(urlPicture + "_1024x768.jpg", path);
                    path16 = Path.Combine(tempPathBase16, "Borg_R.jpg");
                    File.Copy(path, path16, true);                   
                }
            }
            catch
            {
                return false;
            }

            // Fill list of links.
            FillLinkList();

            System.Media.SystemSounds.Asterisk.Play();

            return true;
        }

        private static void FillLinkList()
        {
            string hotspots;
            string hotspot;
            string link;
            string codeHotSpots;
            string codeHotSpotsEnd;
            string codeHotSpot;
            string codeHotSpotEnd;
            string codeLink;
            string codeLinkEnd;
            int nPos;

            // Clear list of links.
            listLinks.Clear();

            // Get hotspot list from metadata.
            nPos = contentMetaData.IndexOf("<hotspots>");
            if (nPos < 0 || (contentMetaData.IndexOf("</hotspots>") < (nPos + 15)))
            {
                nPos = contentMetaData.IndexOf("<messages>");
                if (nPos < 0)
                {
                    return;
                }
                codeHotSpots = "<messages>";
                codeHotSpotsEnd = "</messages>";
                codeHotSpot = "<message>";
                codeHotSpotEnd = "</message>";
                codeLink = "<msglink>";
                codeLinkEnd = "</msglink>";
            }
            else
            {
                codeHotSpots = "<hotspots>";
                codeHotSpotsEnd = "</hotspots>";
                codeHotSpot = "<hotspot>";
                codeHotSpotEnd = "</hotspot>";
                codeLink = "<link>";
                codeLinkEnd = "</link>";
            }
            hotspots = contentMetaData.Substring(nPos + codeHotSpots.Length);

            nPos = hotspots.IndexOf(codeHotSpotsEnd);
            if (nPos < 0)
            {
                return;
            }
            hotspots = hotspots.Substring(0, nPos);

            nPos = hotspots.IndexOf(codeHotSpot);

            while (nPos >= 0)
            {
                // Get next hotspot from hotspot list.
                hotspot = hotspots.Substring(nPos + codeHotSpot.Length);
                hotspots = hotspot;

                nPos = hotspot.IndexOf(codeHotSpotEnd);
                if (nPos < 0)
                {
                    nPos = hotspots.IndexOf(codeHotSpot);
                    continue;
                }
                hotspot = hotspot.Substring(0, nPos);

                // Get link from hotspot.
                nPos = hotspot.IndexOf(codeLink);
                if (nPos < 0)
                {
                    nPos = hotspots.IndexOf(codeHotSpot);
                    continue;
                }
                link = hotspot.Substring(nPos + codeLink.Length);

                nPos = link.IndexOf(codeLinkEnd);
                if (nPos < 0)
                {
                    nPos = hotspots.IndexOf(codeHotSpot);
                    continue;
                }
                link = link.Substring(0, nPos);

                listLinks.Add(link);

                nPos = hotspots.IndexOf(codeHotSpot);
            }

        }

        private static bool SetWallpaper()
        {
            string tempPathBase;
            string pathSrc;
            string pathDst;
            System.IO.Stream s;
            System.Drawing.Image img_W;
            System.Drawing.Image img_R;
            System.Drawing.Image img;
            System.Drawing.Rectangle rDest;
            System.Drawing.Bitmap b;
            System.Drawing.Graphics g;
            RegistryKey key;
//          System.IO.MemoryStream ms;
            float srcAR;
            float dstAR;
            float aveAR;
            float srcWidth;
            int xSrc;
            int destWidth;
            int destHeight;

            try
            {
                tempPathBase = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures);

                System.Drawing.Rectangle resolution = Screen.PrimaryScreen.Bounds;
                destWidth = resolution.Size.Width;
                destHeight = resolution.Size.Height;

                pathSrc = Path.Combine(tempPathBase, "BorgWorld\\BorgWallpaper_W.jpg");
                s = new System.Net.WebClient().OpenRead(pathSrc);

                img_W = System.Drawing.Image.FromStream(s);

                s.Close();

                pathSrc = Path.Combine(tempPathBase, "BorgWorld\\BorgWallpaper_R.jpg");
                s = new System.Net.WebClient().OpenRead(pathSrc);

                img_R = System.Drawing.Image.FromStream(s);

                s.Close();

                img = ((((double)destWidth) / ((double)destHeight)) > 1.4) ? img_W : img_R;

                pathDst = Path.Combine(tempPathBase, "BorgWorld\\BorgWallpaper.bmp");

                rDest = new System.Drawing.Rectangle(0, 0, img.Width, img.Height);

                b = new System.Drawing.Bitmap(img.Width, img.Height);
                g = System.Drawing.Graphics.FromImage((System.Drawing.Image)b);
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.DrawImage(img, rDest, 0, 0, img.Width, img.Height, System.Drawing.GraphicsUnit.Pixel);

                b.Save(pathDst, System.Drawing.Imaging.ImageFormat.Bmp);

                key = Registry.CurrentUser.OpenSubKey(@"Control Panel\Desktop", true);

                key.SetValue("WallpaperStyle", 2.ToString());
                key.SetValue("TileWallpaper", 0.ToString());

                key.Close();

                SystemParametersInfo(SPI_SETDESKWALLPAPER,
                    0,
                    pathDst,
                    SPIF_UPDATEINIFILE | SPIF_SENDWININICHANGE);

                //ms = new System.IO.MemoryStream();

                destWidth = 1600;
                destHeight = 1200;

                srcAR = ((float)img_R.Width) / ((float)img_R.Height);
                dstAR = ((float)destWidth) / ((float)destHeight);
                aveAR = (srcAR + dstAR * 8.0f) / 9.0f;
                srcWidth = (float)Math.Min((double)(((float)img_R.Height) * aveAR), (double)img_R.Width);
                xSrc = (img_R.Width - ((int)srcWidth)) / 2;

                rDest = new System.Drawing.Rectangle(0, 0, destWidth, destHeight);

                b = new System.Drawing.Bitmap(destWidth, destHeight);
                g = System.Drawing.Graphics.FromImage((System.Drawing.Image)b);
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.DrawImage(img_R, rDest, xSrc, 0, ((int)srcWidth), img_R.Height, System.Drawing.GraphicsUnit.Pixel);
                pathDst = Path.Combine(tempPathBase, "Borg1600.jpg");
                b.Save(pathDst, System.Drawing.Imaging.ImageFormat.Jpeg);

                b = new System.Drawing.Bitmap(destWidth, destHeight);
                g = System.Drawing.Graphics.FromImage((System.Drawing.Image)b);
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.DrawImage(img_W, rDest, 0, 0, img_W.Width, img_W.Height, System.Drawing.GraphicsUnit.Pixel);
                pathDst = Path.Combine(tempPathBase, "Borw1600.jpg");
                b.Save(pathDst, System.Drawing.Imaging.ImageFormat.Jpeg);

                destWidth = 1400;
                destHeight = 1050;

                srcAR = ((float)img_R.Width) / ((float)img_R.Height);
                dstAR = ((float)destWidth) / ((float)destHeight);
                aveAR = (srcAR + dstAR * 8.0f) / 9.0f;
                srcWidth = (float)Math.Min((double)(((float)img_R.Height) * aveAR), (double)img_R.Width);
                xSrc = (img_R.Width - ((int)srcWidth)) / 2;

                rDest = new System.Drawing.Rectangle(0, 0, destWidth, destHeight);

                b = new System.Drawing.Bitmap(destWidth, destHeight);
                g = System.Drawing.Graphics.FromImage((System.Drawing.Image)b);
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.DrawImage(img_R, rDest, xSrc, 0, ((int)srcWidth), img_R.Height, System.Drawing.GraphicsUnit.Pixel);
                pathDst = Path.Combine(tempPathBase, "Borg1400.jpg");
                b.Save(pathDst, System.Drawing.Imaging.ImageFormat.Jpeg);

                b = new System.Drawing.Bitmap(destWidth, destHeight);
                g = System.Drawing.Graphics.FromImage((System.Drawing.Image)b);
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.DrawImage(img_W, rDest, 0, 0, img_W.Width, img_W.Height, System.Drawing.GraphicsUnit.Pixel);
                pathDst = Path.Combine(tempPathBase, "Borw1400.jpg");
                b.Save(pathDst, System.Drawing.Imaging.ImageFormat.Jpeg);

                destWidth = 1280;
                destHeight = 1024;

                srcAR = ((float)img_R.Width) / ((float)img_R.Height);
                dstAR = ((float)destWidth) / ((float)destHeight);
                aveAR = (srcAR + dstAR * 8.0f) / 9.0f;
                srcWidth = (float)Math.Min((double)(((float)img_R.Height) * aveAR), (double)img_R.Width);
                xSrc = (img_R.Width - ((int)srcWidth)) / 2;

                rDest = new System.Drawing.Rectangle(0, 0, destWidth, destHeight);

                b = new System.Drawing.Bitmap(destWidth, destHeight);
                g = System.Drawing.Graphics.FromImage((System.Drawing.Image)b);
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.DrawImage(img_R, rDest, xSrc, 0, ((int)srcWidth), img_R.Height, System.Drawing.GraphicsUnit.Pixel);
                pathDst = Path.Combine(tempPathBase, "Borg1280.jpg");
                b.Save(pathDst, System.Drawing.Imaging.ImageFormat.Jpeg);

                b = new System.Drawing.Bitmap(destWidth, destHeight);
                g = System.Drawing.Graphics.FromImage((System.Drawing.Image)b);
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.DrawImage(img_W, rDest, 0, 0, img_W.Width, img_W.Height, System.Drawing.GraphicsUnit.Pixel);
                pathDst = Path.Combine(tempPathBase, "Borw1280.jpg");
                b.Save(pathDst, System.Drawing.Imaging.ImageFormat.Jpeg);

                destWidth = 1152;
                destHeight = 864;

                srcAR = ((float)img_R.Width) / ((float)img_R.Height);
                dstAR = ((float)destWidth) / ((float)destHeight);
                aveAR = (srcAR + dstAR * 8.0f) / 9.0f;
                srcWidth = (float)Math.Min((double)(((float)img_R.Height) * aveAR), (double)img_R.Width);
                xSrc = (img_R.Width - ((int)srcWidth)) / 2;

                rDest = new System.Drawing.Rectangle(0, 0, destWidth, destHeight);

                b = new System.Drawing.Bitmap(destWidth, destHeight);
                g = System.Drawing.Graphics.FromImage((System.Drawing.Image)b);
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.DrawImage(img_R, rDest, xSrc, 0, ((int)srcWidth), img_R.Height, System.Drawing.GraphicsUnit.Pixel);
                pathDst = Path.Combine(tempPathBase, "Borg1152.jpg");
                b.Save(pathDst, System.Drawing.Imaging.ImageFormat.Jpeg);

                b = new System.Drawing.Bitmap(destWidth, destHeight);
                g = System.Drawing.Graphics.FromImage((System.Drawing.Image)b);
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.DrawImage(img_W, rDest, 0, 0, img_W.Width, img_W.Height, System.Drawing.GraphicsUnit.Pixel);
                pathDst = Path.Combine(tempPathBase, "Borw1152.jpg");
                b.Save(pathDst, System.Drawing.Imaging.ImageFormat.Jpeg);

                destWidth = 1024;
                destHeight = 768;

                srcAR = ((float)img_R.Width) / ((float)img_R.Height);
                dstAR = ((float)destWidth) / ((float)destHeight);
                aveAR = (srcAR + dstAR * 8.0f) / 9.0f;
                srcWidth = (float)Math.Min((double)(((float)img_R.Height) * aveAR), (double)img_R.Width);
                xSrc = (img_R.Width - ((int)srcWidth)) / 2;

                rDest = new System.Drawing.Rectangle(0, 0, destWidth, destHeight);

                b = new System.Drawing.Bitmap(destWidth, destHeight);
                g = System.Drawing.Graphics.FromImage((System.Drawing.Image)b);
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.DrawImage(img_R, rDest, xSrc, 0, ((int)srcWidth), img_R.Height, System.Drawing.GraphicsUnit.Pixel);
                pathDst = Path.Combine(tempPathBase, "Borg1024.jpg");
                b.Save(pathDst, System.Drawing.Imaging.ImageFormat.Jpeg);

                b = new System.Drawing.Bitmap(destWidth, destHeight);
                g = System.Drawing.Graphics.FromImage((System.Drawing.Image)b);
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.DrawImage(img_W, rDest, 0, 0, img_W.Width, img_W.Height, System.Drawing.GraphicsUnit.Pixel);
                pathDst = Path.Combine(tempPathBase, "Borw1024.jpg");
                b.Save(pathDst, System.Drawing.Imaging.ImageFormat.Jpeg);

                destWidth = 800;
                destHeight = 600;

                srcAR = ((float)img_R.Width) / ((float)img_R.Height);
                dstAR = ((float)destWidth) / ((float)destHeight);
                aveAR = (srcAR + dstAR * 8.0f) / 9.0f;
                srcWidth = (float)Math.Min((double)(((float)img_R.Height) * aveAR), (double)img_R.Width);
                xSrc = (img_R.Width - ((int)srcWidth)) / 2;

                rDest = new System.Drawing.Rectangle(0, 0, destWidth, destHeight);

                b = new System.Drawing.Bitmap(destWidth, destHeight);
                g = System.Drawing.Graphics.FromImage((System.Drawing.Image)b);
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.DrawImage(img_R, rDest, xSrc, 0, ((int)srcWidth), img_R.Height, System.Drawing.GraphicsUnit.Pixel);
                pathDst = Path.Combine(tempPathBase, "Borg0800.jpg");
                b.Save(pathDst, System.Drawing.Imaging.ImageFormat.Jpeg);

                b = new System.Drawing.Bitmap(destWidth, destHeight);
                g = System.Drawing.Graphics.FromImage((System.Drawing.Image)b);
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.DrawImage(img_W, rDest, 0, 0, img_W.Width, img_W.Height, System.Drawing.GraphicsUnit.Pixel);
                pathDst = Path.Combine(tempPathBase, "Borw0800.jpg");
                b.Save(pathDst, System.Drawing.Imaging.ImageFormat.Jpeg);

                destWidth = 640;
                destHeight = 480;

                srcAR = ((float)img_R.Width) / ((float)img_R.Height);
                dstAR = ((float)destWidth) / ((float)destHeight);
                aveAR = (srcAR + dstAR * 8.0f) / 9.0f;
                srcWidth = (float)Math.Min((double)(((float)img_R.Height) * aveAR), (double)img_R.Width);
                xSrc = (img_R.Width - ((int)srcWidth)) / 2;

                rDest = new System.Drawing.Rectangle(0, 0, destWidth, destHeight);

                b = new System.Drawing.Bitmap(destWidth, destHeight);
                g = System.Drawing.Graphics.FromImage((System.Drawing.Image)b);
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.DrawImage(img_R, rDest, xSrc, 0, ((int)srcWidth), img_R.Height, System.Drawing.GraphicsUnit.Pixel);
                pathDst = Path.Combine(tempPathBase, "Borg0640.jpg");
                b.Save(pathDst, System.Drawing.Imaging.ImageFormat.Jpeg);

                b = new System.Drawing.Bitmap(destWidth, destHeight);
                g = System.Drawing.Graphics.FromImage((System.Drawing.Image)b);
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.DrawImage(img_W, rDest, 0, 0, img_W.Width, img_W.Height, System.Drawing.GraphicsUnit.Pixel);
                pathDst = Path.Combine(tempPathBase, "Borw0640.jpg");
                b.Save(pathDst, System.Drawing.Imaging.ImageFormat.Jpeg);

                pathDst = Path.Combine(tempPathBase, "BorgDesk.txt");
                using (StreamWriter writer = new StreamWriter(pathDst, false, Encoding.GetEncoding("iso-8859-1")))
                {
                    writer.WriteLine(descriptionPicture);
                    writer.Close();
                }
                

            }
            catch
            {
                return false;
            }

            return true;
        }

        private static void ShowBalloonTip()
        {
            if (!bWin98)
            {
                notifyIcon1.ShowBalloonTip(30);
            }
            else
            {
                if (descriptionPicture == null)
                {
                    return;
                }
                if (localePicture == "ja-JP")
                {
                    SetPopupJapaneseFont();
                }
                else if (localePicture == "zh-CN")
                {
                    SetPopupChineseFont();
                }
                else
                {
                    SetPopupWEuroFont();
                }
                ShowMessagePopup(descriptionPicture, "Borg Desktop Image Description", 15);
            }
        }
    }
}
using System;
using System.Diagnostics;
using System.Windows.Forms;

namespace PerformSwitch
{
    public partial class Form1 : Form
    {

        private NotifyIcon? trayIcon;
        private ContextMenuStrip? perfMenu;
        private ContextMenuStrip? exitMenu;


        //DE GUID VOOR DE PERFORMANCE VAN JE COMPUTER
        private const string BALANCED = "381b4222-f694-41f0-9685-ff5bb260df2e";
        private const string HIGH = "419fb91b-9550-4aa8-8462-c04d74c03b2e";
        private const string ULTIMATE = "f4ac255a-0e98-40c5-bec0-d2b600140b2b";
        private ContextMenuStrip? trayMenu;

        public Form1()
        {
            InitializeComponent();
            SetupTray();

            ShowInTaskbar = false;
            WindowState = FormWindowState.Minimized;
            Hide();
        }

        private void SetupTray()
        {

            //DE KNOPPEN VAN JE MUIS

            // Performance menu (voor linksklik)
            perfMenu = new ContextMenuStrip();
            perfMenu.Items.Add("Balanced (stil / programmeren)", null, (_, __) => SetPowerPlan(BALANCED));
            perfMenu.Items.Add("High Performance (snel)", null, (_, __) => SetPowerPlan(HIGH));
            perfMenu.Items.Add("Ultimate Performance (gaming)", null, (_, __) => SetPowerPlan(ULTIMATE));

            // Exit menu (voor rechtsklik)
            exitMenu = new ContextMenuStrip();
            exitMenu.Items.Add("Exit", null, (_, __) => Application.Exit());

            //DE ICOON VOOR DE APPLICATIE
            trayIcon = new NotifyIcon
            {
                Icon = new Icon("PFS.ico"),
                Text = "PerformSwitch",
                Visible = true,

                //rechtsklik menu = exit menu
                ContextMenuStrip = exitMenu
            };

            //linksklik afvangen
            trayIcon.MouseUp += TrayIcon_MouseUp;
        }



        //------------------------METHODES-------------------//

        //rechtsklik kom je bij menu EXIT
        private void TrayIcon_MouseUp(object? sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && perfMenu != null)
            {
                perfMenu.Show(Cursor.Position);
            }
        }

        private void SetPowerPlan(string guid)
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = "powercfg",
                Arguments = $"/setactive {guid}",
                CreateNoWindow = true,
                UseShellExecute = false
            });
        }
    }
}

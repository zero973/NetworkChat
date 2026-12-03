using NetworkChat.Core.ApplicationContext;
using NetworkChat.Forms;
using System;
using System.Windows.Forms;

namespace NetworkChat
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Container.InitContainer();

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}
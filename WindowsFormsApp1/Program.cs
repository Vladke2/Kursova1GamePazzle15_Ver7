using System;
using System.Windows.Forms;

namespace Puzzle15
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            SoundManager.Init();

            Application.Run(new MenuForm());
        }
    }
}
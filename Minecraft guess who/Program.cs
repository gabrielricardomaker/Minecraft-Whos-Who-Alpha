using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Reflection.Emit;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Minecraft_guess_who
{
    internal static class Program
    {
        /// <summary>
        /// Ponto de entrada principal para o aplicativo.
        /// </summary>
        [STAThread]
        static void Main()
        {
            try { 
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(true);
            Application.Run(new Splash());
            } catch(Exception e)
            {
                Console.WriteLine($"Error: {e.Message}");
                MessageBox.Show($"Error: \n{e.Message}", "Could not Run");
            }
        }
    }
}

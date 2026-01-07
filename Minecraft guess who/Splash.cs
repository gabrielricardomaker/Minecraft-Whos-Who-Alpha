using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Minecraft_guess_who
{
    public partial class Splash : Form
    {
        public Splash()
        {
            InitializeComponent();
        }

        private async void Splash_Load(object sender, EventArgs e)
        {
           //Create your private font collection object.
            PrivateFontCollection CFont = new PrivateFontCollection();
            //Select your font from the resources.
            int fontLength = Properties.Resources.Minecraft.Length;
            // create a buffer to read in to
            byte[] fontdata = Properties.Resources.Minecraft;
            // create an unsafe memory block for the font data
            System.IntPtr data = Marshal.AllocCoTaskMem(fontLength);
            // copy the bytes to the unsafe memory block
            Marshal.Copy(fontdata, 0, data, fontLength);
            // pass the font to the font collection
            CFont.AddMemoryFont(data, fontLength);
            
            // Create and import custom font, i hope
            //After that we can create font and assign font to label
            lblTitle.Font = new Font(CFont.Families[0], lblTitle.Font.Size);
            lblSubTitle.Font = new Font(CFont.Families[0], lblSubTitle.Font.Size);


            Form Menu = new GameMenu();
            await Task.Delay (5000);
            Menu.Show();
            this.Hide();
        }
    }
}

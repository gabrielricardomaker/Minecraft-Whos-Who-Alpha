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

    public partial class GameMenu : Form
    {
        public GameMenu()
        {
            InitializeComponent();
        }

        private void GameMenu_Load(object sender, EventArgs e)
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
           
            lblMenuTitle.Font = new Font(CFont.Families[0], lblMenuTitle.Font.Size+10);

            btn3x3.Font = new Font(CFont.Families[0], btn3x3.Font.Size);
            btn4x4.Font = new Font(CFont.Families[0], btn4x4.Font.Size);
            btnExit.Font = new Font (CFont.Families [0], btnExit.Font.Size);
        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
           Application.Exit();
        }

        private void btn3x3_Click(object sender, EventArgs e)
        {
            Form GameEasy = new GameEasy();
            GameEasy.Show();
            this.Hide();
        }

        private void btn4x4_Click(object sender, EventArgs e)
        {
            Form GameHard = new GameHard();
            GameHard.Show();
            this.Hide();
        }

        private void lblMenuTitle_Click(object sender, EventArgs e)
        {
            MessageBox.Show("You Found An Easter Egg! 🥚🥚🥚", "Congratulations!");
        }
    }
}

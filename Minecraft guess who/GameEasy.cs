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
    public partial class GameEasy : Form
    {

        //vibe coded section starts here
       private List<Mob> allMobs = new List<Mob>();
       private List<Mob> activeMobs = new List<Mob>();
       private List<Mob> possibleMobs = new List<Mob>();
       private Mob secretMob;
       private List<PictureBox> mobBoxes = new List<PictureBox>();
        //vibe coded section ends here, for now, at least.



        public GameEasy()
        {
            InitializeComponent();
        }

        private void GameEasy_Load(object sender, EventArgs e)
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
            btnKill.Font = new Font(CFont.Families[0], btnKill.Font.Size);
            btnGuess.Font = new Font(CFont.Families[0], btnGuess.Font.Size);
            label1.Font = new Font(CFont.Families[0], label1.Font.Size);
            label2.Font = new Font(CFont.Families[0], label2.Font.Size);
            buttonExit.Font = new Font(CFont.Families[0], buttonExit.Font.Size);

            //Create Mobs
            // Create Mobs with Name, Color, ID, and properties
            Mob Allay = new Mob("Allay", "Blue", 1, false, true, false, false, true);
            Mob Breeze = new Mob("Breeze", "Blue", 2, false, false, false, false, true);
            Mob Cat = new Mob("Cat", "Brown", 3, false, true, false, false, false);
            Mob Chicken = new Mob("Chicken", "White", 4, false, true, false, false, false);
            Mob Creeper = new Mob("Creeper", "Green", 5, false, false, false, false, false);
            Mob Donkey = new Mob("Donkey", "Brown", 6, false, true, false, false, false);
            Mob Frog = new Mob("Frog", "Brown", 7, false, true, false, true, false);
            Mob Ghast = new Mob("Ghast", "White", 8, false, false, false, false, false);
            Mob Husk = new Mob("Husk", "Brown", 9, false, false, true, false, false);
            Mob Mule = new Mob("Mule", "Brown", 10, false, true, false, false, false);
            Mob Pig = new Mob("Pig", "Pink", 11, false, true, false, false, false);
            Mob PiglinBrute = new Mob("Piglin Brute", "Pink", 12, false, false, false, false, true);
            Mob Pillager = new Mob("Pillager", "Gray", 13, false, false, false, false, true);
            Mob Rabbit = new Mob("Rabbit", "Brown", 14, false, true, false, false, false);
            Mob Shulker = new Mob("Shulker", "Purple", 15, false, false, false, false, true);
            Mob Silverfish = new Mob("Silverfish", "Gray", 16, false, false, false, false, true);
            Mob Squid = new Mob("Squid", "Blue", 17, false, true, false, true, false);
            Mob Strider = new Mob("Strider", "Purple", 18, false, true, false, false, false);
            Mob Witch = new Mob("Witch", "Purple", 19, false, false, false, false, true);
            Mob Zoglin = new Mob("Zoglin", "Pink", 20, false, false, true, false, false);

            
            //Add Mobs to List 
            allMobs.Add(Allay);
            allMobs.Add(Breeze);
            allMobs.Add(Cat);
            allMobs.Add(Chicken);
            allMobs.Add(Creeper);
            allMobs.Add(Donkey);
            allMobs.Add(Frog);
            allMobs.Add(Ghast);
            allMobs.Add(Husk);
            allMobs.Add(Mule);
            allMobs.Add(Pig);
            allMobs.Add(PiglinBrute);
            allMobs.Add(Pillager);
            allMobs.Add(Rabbit);
            allMobs.Add(Shulker);
            allMobs.Add(Silverfish);
            allMobs.Add(Squid); 
            allMobs.Add(Strider);
            allMobs.Add(Witch);
            allMobs.Add(Zoglin);


            Random rng = new Random();

            activeMobs = allMobs
                .OrderBy(x => rng.Next())
                .Take(9)
                .ToList();

            possibleMobs = new List<Mob>(activeMobs);

            secretMob = activeMobs[rng.Next(activeMobs.Count)];


            // Beware, this whole section was vibe-coded, because i'm rushing to finish this project before the deadline.
            // The above comment was also vibe-coded. And this one probably is too. I dunno.

            mobBoxes = TL3x3.Controls
            .OfType<PictureBox>()
            .OrderBy(pb => pb.Name)
            .ToList();


            List<Question> questions = new List<Question>
            {
            new Question { Text = "Is it passive?", Check = m => m.isPassive },
            new Question { Text = "Is it undead?",  Check = m => m.isUndead },
            new Question { Text = "Is it aquatic?", Check = m => m.isAquatic },
            new Question { Text = "Is it dungeon mob?", Check = m => m.isDungeon }
            };

            cmbGuess.DataSource = activeMobs;
            cmbGuess.DisplayMember = "Name"; // shows the names

            cmbQuestion.DataSource = questions;
            cmbQuestion.DisplayMember = "Text";

            int count = Math.Min(mobBoxes.Count, activeMobs.Count);

            for (int i = 0; i < count; i++)
            {
                mobBoxes[i].Tag = activeMobs[i];
                mobBoxes[i].Image =
                    (Image)Properties.Resources.ResourceManager.GetObject($"mob{activeMobs[i].mobID}");
                mobBoxes[i].Enabled = true;
                Console.WriteLine($"ID: {activeMobs[i].mobID} \nName: {activeMobs[i].Name}");
                //Debug, but i'm leaving it in because i got tired of removing them, i am desperate. i'm sorry.
                //In Nomine C et GCC et Malloc(); Santi, Amen();
                //Holy be Thy Compiler, who art in Silicon, Deliver us from SegFaults, Protect us from NullRefs and forgive us our spaghetti code, Amen();
                //Save us from 0xDEADBEEF, O blessed compiler, that we may praise Thee forever and ever. Amen();
            }

        }

        private void RefreshGuessCombo() //Combobox only with live mobs
        {
            // Filter only alive mobs
            var aliveMobs = activeMobs.Where(m => !m.isDead).ToList();

            // Rebind the combo box
            cmbGuess.DataSource = null;          // Clear previous binding
            cmbGuess.DataSource = aliveMobs;     // Bind alive mobs
            cmbGuess.DisplayMember = "Name";     // Show names
        }

        private void RefreshMobUI(Mob mob)
        {
            PictureBox pb = mobBoxes.First(b => b.Tag == mob);
            pb.Enabled = !mob.isDead;
            pb.Image = mob.isDead
                ? Properties.Resources.dead
                : (Image)Properties.Resources.ResourceManager.GetObject($"mob{mob.mobID}");
        }


        private void btnKill_Click(object sender, EventArgs e)
        {
            Question q = (Question)cmbQuestion.SelectedItem;
            Random rng = new Random();

            // All alive mobs except secret
            var aliveCandidates = activeMobs
                .Where(m => !m.isDead && m != secretMob)
                .ToList();

            if (aliveCandidates.Count == 0) return; // nothing to kill

            // Pick one random survivor from ALL alive candidates (except secret)
            Mob survivor = aliveCandidates[rng.Next(aliveCandidates.Count)];

            // Kill everyone else that would match the question
            foreach (var mob in aliveCandidates)
            {
                if (mob != survivor && q.Check(mob))
                {
                    mob.isDead = true;
                    RefreshMobUI(mob);
                }
            }

            // Make sure survivor stays alive
            survivor.isDead = false;
            RefreshMobUI(survivor);

            // Refresh guess combo to show only alive mobs
            RefreshGuessCombo();
        }

        private void btnGuess_Click(object sender, EventArgs e)
        {
            if (cmbGuess.SelectedItem is Mob guessed)
            {
                if (guessed == secretMob)
                {
                    MessageBox.Show("Correct! You found the secret mob!","You Won!");
                }
                else
                {
                    MessageBox.Show($"Wrong! You guessed {guessed.Name}. The secret mob was {secretMob.Name}.","GAME OVER");
                }
            }
            else
            {
                MessageBox.Show("Please select a mob to guess.", "You need to select a mob,yakno?");
            }
        }
        private void buttonExit_Click(object sender, EventArgs e)
        {
            Form Menu = new GameMenu();
            this.Close();
            Menu.Show();
        }
    }

}

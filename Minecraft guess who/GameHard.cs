using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Reflection.Emit;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Minecraft_guess_who
{
    // This whole thing is a vibecoded mess based on GameEasy.cs but adjusted for HARD mode (16 mobs), and it WORKS, so imma just leave it like this for now.
    public partial class GameHard : Form
    {
        private List<Mob> allMobs = new List<Mob>();
        private List<Mob> activeMobs = new List<Mob>();
        private List<Mob> possibleMobs = new List<Mob>();
        private Mob secretMob;
        private List<PictureBox> mobBoxes = new List<PictureBox>();

        public GameHard()
        {
            InitializeComponent();
        }

        private void Gamehard_Load(object sender, EventArgs e)
        {
            // Font setup
            PrivateFontCollection CFont = new PrivateFontCollection();
            byte[] fontdata = Properties.Resources.Minecraft;
            int fontLength = fontdata.Length;
            IntPtr data = Marshal.AllocCoTaskMem(fontLength);
            Marshal.Copy(fontdata, 0, data, fontLength);
            CFont.AddMemoryFont(data, fontLength);

            btnKill.Font = new Font(CFont.Families[0], btnKill.Font.Size);
            btnGuess.Font = new Font(CFont.Families[0], btnGuess.Font.Size);
            label1.Font = new Font(CFont.Families[0], label1.Font.Size);
            label2.Font = new Font(CFont.Families[0], label2.Font.Size);
            buttonExit.Font = new Font(CFont.Families[0], buttonExit.Font.Size);

            // --- CREATE ALL MOBS ---
            allMobs.Add(new Mob("Allay", "Blue", 1, false, true, false, false, true));
            allMobs.Add(new Mob("Breeze", "Blue", 2, false, false, false, false, true));
            allMobs.Add(new Mob("Cat", "Brown", 3, false, true, false, false, false));
            allMobs.Add(new Mob("Chicken", "White", 4, false, true, false, false, false));
            allMobs.Add(new Mob("Creeper", "Green", 5, false, false, false, false, false));
            allMobs.Add(new Mob("Donkey", "Brown", 6, false, true, false, false, false));
            allMobs.Add(new Mob("Frog", "Brown", 7, false, true, false, false, false));
            allMobs.Add(new Mob("Ghast", "White", 8, false, false, false, false, false));
            allMobs.Add(new Mob("Husk", "Brown", 9, false, false, true, false, false));
            allMobs.Add(new Mob("Mule", "Brown", 10, false, true, false, false, false));
            allMobs.Add(new Mob("Pig", "Pink", 11, false, true, false, false, false));
            allMobs.Add(new Mob("Piglin Brute", "Pink", 12, false, false, false, false, true));
            allMobs.Add(new Mob("Pillager", "Gray", 13, false, false, false, false, true));
            allMobs.Add(new Mob("Rabbit", "Brown", 14, false, true, false, false, false));
            allMobs.Add(new Mob("Shulker", "Purple", 15, false, false, false, false, true));
            allMobs.Add(new Mob("Silverfish", "Gray", 16, false, false, false, false, true));
            allMobs.Add(new Mob("Squid", "Blue", 17, false, true, false, true, false));
            allMobs.Add(new Mob("Strider", "Purple", 18, false, true, false, false, false));
            allMobs.Add(new Mob("Witch", "Purple", 19, false, false, false, false, true));
            allMobs.Add(new Mob("Zoglin", "Pink", 20, false, false, true, false, false));

            Random rng = new Random();

            // --- SELECT 16 ACTIVE MOBS ---
            activeMobs = allMobs
                .OrderBy(x => rng.Next())
                .Take(16)  // HARD mode takes 16
                .ToList();

            possibleMobs = new List<Mob>(activeMobs);

            secretMob = activeMobs[rng.Next(activeMobs.Count)];

            // --- GET PICTUREBOXES ---
            // Make sure your form has 16 picture boxes arranged for HARD mode
            // Example: TL4x4 panel with 16 PictureBoxes
            mobBoxes = TL4x4.Controls
                .OfType<PictureBox>()
                .OrderBy(pb => pb.Name)
                .ToList();

            int count = Math.Min(mobBoxes.Count, activeMobs.Count);

            for (int i = 0; i < count; i++)
            {
                mobBoxes[i].Tag = activeMobs[i];
                mobBoxes[i].Image = (Image)Properties.Resources.ResourceManager.GetObject($"mob{activeMobs[i].mobID}");
                mobBoxes[i].Enabled = true;
            }

            // --- QUESTIONS ---
            List<Question> questions = new List<Question>
            {
                new Question { Text = "Is it passive?", Check = m => m.isPassive },
                new Question { Text = "Is it undead?",  Check = m => m.isUndead },
                new Question { Text = "Is it aquatic?", Check = m => m.isAquatic },
                new Question { Text = "Is it dungeon mob?", Check = m => m.isDungeon }
            };

            cmbGuess.DataSource = activeMobs;
            cmbGuess.DisplayMember = "Name";

            cmbQuestion.DataSource = questions;
            cmbQuestion.DisplayMember = "Text";
        }

        private void RefreshGuessCombo()
        {
            var aliveMobs = activeMobs.Where(m => !m.isDead).ToList();
            cmbGuess.DataSource = null;
            cmbGuess.DataSource = aliveMobs;
            cmbGuess.DisplayMember = "Name";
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

            var aliveCandidates = activeMobs
                .Where(m => !m.isDead && m != secretMob)
                .ToList();

            if (aliveCandidates.Count == 0) return;

            Mob survivor = aliveCandidates[rng.Next(aliveCandidates.Count)];

            foreach (var mob in aliveCandidates)
            {
                if (mob != survivor && q.Check(mob))
                {
                    mob.isDead = true;
                    RefreshMobUI(mob);
                }
            }

            survivor.isDead = false;
            RefreshMobUI(survivor);

            RefreshGuessCombo();
        }

        private void btnGuess_Click(object sender, EventArgs e)
        {
            if (cmbGuess.SelectedItem is Mob guessed)
            {
                if (guessed == secretMob)
                    MessageBox.Show("Correct! You found the secret mob!", "You Won!");
                else
                    MessageBox.Show($"Wrong! You guessed {guessed.Name}. The secret mob was {secretMob.Name}.", "GAME OVER");
            }
            else
            {
                MessageBox.Show("Please select a mob to guess.", "Select a mob");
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

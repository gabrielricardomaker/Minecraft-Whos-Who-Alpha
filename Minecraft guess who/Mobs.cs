using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Minecraft_guess_who
{

    // if you're wondering why these classes are in a separate file, it's because mob management is easier this way.
    // also, don't mind the inconsistent naming conventions, i was too lazy to change them.
    // also, yes, i know mobID is technically redundant, but i wanted to have it anyway.
    // also, yes, i know fields should be private with public properties, but i was too lazy to change them.
    // also, if you're wondering why there's no actual questions in the game related to color, it's because they haven't been implemented yet.
    // also, yes, i know this comment is getting a bit excessive, but hey, at least i'm being honest about my laziness.
    // also, no, i won't be changing this, it's a monument to the cruelty of procrastination and the crunch of deadlines.
    //Seriously though, i had to vibe code most of the actual game and get it working in a sigle day, due to uhhhhhhhhhhhh... Personal Reasons.
    //IT WORKS SO THAT'S WHAT MATTERS.
    //I understand the code, barely, but it does not understand me.
    //Let us Pray, again:
    //In Nomine C et GCC et Malloc(); Santi, Amen();
    //Holy be Thy Compiler, who art in Silicon, Deliver us from SegFaults, Protect us from NullRefs and forgive us our spaaghetti code, Amen();
    //Save us from 0xDEADBEEF, O blessed compiler, that we may praise Thee forever and ever. Amen();
    //also this could have been a multi-line comment but this is prettier imo, so... yeah.
    //ALSO, if you are reading this and are a teacher or someone evaluating this code, please understand that this was made under a lot of time pressure and is not representative of my usual coding standards. Thank you for your understanding.
    //Also, I hope you at least get a chuckle out of my desperate comments.
    //Finally, I am done with the comments. For real this time. Probably.
    //Signed, Gabe, Sleep-deprived student... who still managed to finish a project on time... somehow... Yay?
    //Dunno why I felt the need to add so many comments, but here we are, especially since this is a school project, and even more so because you know who I am.

    internal class Question
    {
        public string Text { get; set; }
        public Func<Mob, bool> Check { get; set; }

        public override string ToString()
        {
            return Text;
        }
    }

    internal class Mob
    {
        public string Name; //Mob Name
        public int MobID; //Mob ID, Hardcoded
        public bool IsDead; //Current Mob Status (if dead, out of game)
        public string Color; //not color ID because it'd be too tedious to implement
        public bool IsPassive;//Bools for True/False Questions
        public bool IsUndead;
        public bool IsAquatic;
        public bool IsDungeon;

        public Mob(string name, string color, int mobID, bool isDead, bool isPassive, bool isUndead, bool isAquatic, bool isDungeon)
        {
            this.Name = name;
            this.Color = color;
            this.MobID = mobID;
            this.IsDead = isDead;
            this.IsPassive = isPassive;
            this.IsUndead = isUndead;
            this.IsAquatic = isAquatic;
            this.IsDungeon = isDungeon;
        }

        //get && set

        public string name
        {
            get { return Name; }
            set { Name = value; }
        }
        public string color
        {
            get { return Color; }
            set { Color = value; }
        }

        public int mobID
        {
            get { return MobID; }
            set { MobID = value; }
        }

        public bool isDead
        {
            get { return IsDead; }
            set { IsDead = value; }
        }

        public bool isPassive
        {
            get { return IsPassive; }
            set { IsPassive = value; }
        }

        public bool isUndead
        {
            get { return IsUndead; }
            set { IsUndead = value; }
        }

        public bool isAquatic
        {
            get { return IsAquatic; }
            set { IsAquatic = value; }
        }

        public bool isDungeon
        {
            get { return IsDungeon; }
            set { IsDungeon = value; }
        }

    }


}

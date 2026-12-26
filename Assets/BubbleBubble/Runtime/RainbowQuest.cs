using System;
using UnityEngine;

namespace BubbleBubble
{
    [Serializable]
    public partial class RainbowQuest
    {
        public enum Chapter { Welcome, Adopt, Cook, Mail, Class, Twins, Manor, Cannon, Journey, Mirror, Invite, Party, Letter, Home }
        public Chapter chapter;
        public RainbowQuiz quiz=new();
        public int[] drawing=new int[20*13];
        public int treeDay,petDay;
        public int money=15000, owned, hunger=2, love, day=1, harvest, orders, planted, donations, fish, feed;
        public int cleared, spell, selected, room, ribbons=3, lives=3, entered, cursor, other=8;
        public bool following, letter, key, unlocked, failed, thanks;
        public float timeout, patrol;
        public Vector2[] decor=new Vector2[12];
        static RainbowData Content => RainbowData.Load();
        public static string[] Places => Content.places;
        public static string[] Bosses => Content.bosses;
        public static string[] Monsters => Content.monsters;
        public static string[] Goods => Content.goods;
        public static string[] Icons => Content.icons;
        public static int[] Prices => Content.prices;
        public static string[] Spells => Content.spells;
        public static string[] Effects => Content.effects;
        public static string[] Recipes => Content.recipes;
        public static int[] Masks => Content.masks;
        public int Recipe=>orders%(chapter==Chapter.Home?6:5);
        public int Colors=>cleared/5;
        public bool Has(int i)=>(owned & (1<<i))!=0;
        public bool Knows(int i)=>i>=0 && i<10 && (i<Colors || i==8 || i==7 && love>=3 || i==9 && Colors==7);
        public bool Buy(int i)
        {
            if(i<0 || i>=Prices.Length || money<Prices[i]) return false;
            Prepare();
            owned|=1<<i;
            money-=Prices[i];
            if(i==8) feed+=6;
            if(i==9) fish++;
            Collect(i);
            if(Has(0)&&Has(1)&&chapter==Chapter.Adopt) chapter=Chapter.Cook;
            return true;
        }
        public void Rest()
        {
            Prepare(); NextMorning(); day++;
            if(planted>0){harvest+=3;planted=0;}
            if(letter){thanks=true;letter=false;}
            if(failed){failed=false;room=0;lives=ribbons=3;key=unlocked=false;}
        }
        public bool Serve()
        {
            if(selected!=Masks[Recipe] || harvest<1) return false;
            money+=3500+Recipe*1500;
            orders++;harvest--;selected=0;
            if(chapter==Chapter.Cook) chapter=Chapter.Mail;
            return true;
        }
        public bool Win(int wave)
        {
            if(chapter!=Chapter.Journey || wave!=25+cleared || cleared>=35)return false;
            money+=++cleared%5==0?15000:2000;
            if(cleared%5==0) spell=Colors-1;
            if(cleared==35){chapter=Chapter.Mirror;spell=9;}
            return true;
        }
        public int ButtonCell=>new[]{2,6,0}[room];
        public int KeyCell=>new[]{6,2,7}[room];
        public int Door=>new[]{8,0,2}[room];
        public int Guard=>new[]{1,4,7,4,3,4,5,4}[(int)patrol%8];
        public void Move(int cell,bool second)
        {
            if(chapter!=Chapter.Manor || failed || timeout>0 || cell<0 || cell>8)return;
            int old=second?other:cursor;
            if(Math.Abs(old/3-cell/3)+Math.Abs(old%3-cell%3)>1)return;
            if(second) other=cell; else cursor=cell;
            if(cell==ButtonCell)unlocked=true;
            if(cell==KeyCell && unlocked)key=true;
            if(cell!=Door || !key)return;
            key=unlocked=false;cursor=0;other=8;patrol=0;
            if(room==2)chapter=Chapter.Cannon;else room++;
        }
    }
}

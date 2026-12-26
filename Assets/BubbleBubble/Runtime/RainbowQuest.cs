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
        public static readonly string[] Places={"빨간 하트 숲","주황 모래 동굴","노란 별의 산","초록 마법 정원","하늘색 구름 마을","파란 얼음 성","보라색 귀신의 집"};
        public static readonly string[] Bosses={"하트 도깨비","모래 귀신","별똥 귀신","꽃잎 귀신","구름 귀신","얼음 거미","변신 귀신"};
        public static readonly string[] Monsters={"baby","sand","spark","puff","fang","spider","boot"};
        public static readonly string[] Goods={"하트 방석","고양이","노트","연필과 지우개","마법책","젤리","인형","신발","고양이 밥","생선","시계","컴퓨터","치유 도구","색연필","크레파스"};
        public static readonly string[] Icons={"bed","kitty","notebook","pen","book","sweet","doll","shoes","food","fish","clock","pc","heart","pen","pen"};
        public static readonly int[] Prices={3000,10000,100,500,1000,200,750,1700,20000,5000,3000,500000,100000,700,900};
        public static readonly string[] Spells={"하트","모래","번개","자연","구름","얼음","변신","사랑","해독","무지개"};
        public static readonly string[] Effects={"목숨 한 칸 회복","모든 적을 잠시 묶기","적과 보스에 번개","6초 보호막","공중에서 한 번 더 점프","부하를 눈덩이로","유령으로 변해 공격 피하기","친구와 목숨 두 칸 회복","불꽃과 마법탄 지우기","모든 적을 얼리고 보스 강타"};
        public static readonly string[] Recipes={"기본","채소","치즈","고양이","마법","무지개"};
        public static readonly int[] Masks={3,13,19,9,35,63};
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

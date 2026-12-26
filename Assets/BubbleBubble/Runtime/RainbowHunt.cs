using System;
using System.Collections.Generic;
using UnityEngine;

namespace BubbleBubble
{
    // Character growth is shared. A player joining late never needs to catch up.
    [Serializable]
    public partial class HeroGrowth
    {
        // Zero means the character default in saves created before selectable roles.
        public int heroRole,heartRole,archer;
        public CombatRole Role(bool heart){
            int saved=heart?heartRole:heroRole;
            return saved>=1 && saved<=3?(CombatRole)(saved-1):heart?CombatRole.Mage:CombatRole.Warrior;
        }
        public int cards, weaponCard, ribbonCard;
        public bool CardSet=>weaponCard>0 && weaponCard==ribbonCard;
        public bool Wear(int card,bool ribbon){
            if(card<0 || card>7 || card>0 && (cards & (1<<(card-1)))==0)return false;
            if(ribbon)ribbonCard=card;else weaponCard=card;
            return true;
        }
        public int difficulty, catGift, accessory, awards;
        public int Rank=>1+Math.Min(3,gear/3);
        public static readonly int[] Goals={5,25,60,120,200,300};
        public bool Claim(int i){
            if(i<0 || i>=Goals.Length || hunts<Goals[i] || (awards&(1<<i))!=0)return false;
            awards|=1<<i;shards+=3+i;return true;
        }
        public bool Equip(int i){
            if(i<0 || i>3 || (i>0 && (awards&(1<<(i-1)))==0))return false;
            accessory=i;return true;
        }
        public bool AcceptGift(RainbowQuest r,int gift)
        {
            if(catGift!=0 || r.love<3 || !r.Has(1) || gift<1 || gift>2)return false;
            catGift=gift;return true;
        }
        public string GiftName=>catGift==1?"발톱 부적 · 공격 +3":catGift==2?"발바닥 부적 · 이동 +20":"고양이와 친해져 보세요";
        public string Mode=>difficulty==1?"쉬움":difficulty==2?"도전":"보통";
        public int Incoming(int area,bool boss)=>Mathf.Max(1,Mathf.RoundToInt((6+area*3+(boss?9+area*4:0)-(accessory==2?Rank*2:0))*(difficulty==1?.55f:difficulty==2?1.55f:1f)));
        public float Warning(bool boss)=>(boss?1.05f:.76f)*(difficulty==1?1.5f:difficulty==2?.8f:1f);
        public int power, agility, vitality, knight, mage, gear, shards, hunts;
        public int Points(int level)=>Math.Max(0,level-1-power-agility-vitality);
        public int Stars(int job)=>Math.Max(0,job-1-knight-mage-archer);
        public int Health(int level)=>(100+level*6+vitality*14)*((seals&1)!=0?115:100)/100;
        public int Attack(int level)=>9+(accessory==1?Rank*3:0)+level/2+power*2+gear*4+(catGift==1?3:0);
        public float Speed=>((seals&2)!=0?199:181)+(accessory==3?Rank*15:0)+(catGift==2?20:0)+Mathf.Min(120,agility*6);
        public float Interval=>.24f+.3f/(1+agility*.16f);
        public bool Spend(int n,int level,int job)
        {
            if((n<3?Points(level):Stars(job))<1)return false;
            switch(n){
                case 0:power++;break;
                case 1:agility++;break;
                case 2:vitality++;break;
                case 3:knight++;break;
                case 4:mage++;break;
                case 5:archer++;break;
                default:return false;
            }
            return true;
        }
        public bool Forge()
        {
            if(shards<gear+3 || gear>=10)return false;
            shards-=gear+3; gear++;return true;
        }
    }

    [Serializable]
    public partial class RainbowHunt
    {
        [Serializable] public class Mob
        {
            public int kind, hp, max;
            public bool boss,elite;
            public int pattern, casts, lastHero;
            public int Phase=>!boss?0:hp*10<=max?3:hp*10<=max*4?2:hp*10<=max*7?1:0;
            public float combo, recovery, support;
            public float Radius=>!boss?kind%2==1?74:58:pattern==0?124:82;
            public int Spots=>pattern==0?1:pattern==3 || pattern==4?5:3;
            public Vector2 Spot(int i){
                if(i==0)return aim;
                if(pattern==4)return aim+new Vector2(i%2==0?117:-117,i>2?117:-117);
                float offset=i%2==0?144:-144;
                return aim+(pattern==2 || i>2?Vector2.up:Vector2.right)*offset;
            }
            public bool Hits(Vector2 p){
                for(int i=0;i<Spots;i++)if((p-Spot(i)).sqrMagnitude<Radius*Radius)return true;
                return false;
            }
            public void WindUp(Vector2 target,int area,HeroGrowth stats){
                aim=target;
                bool angry=Phase>=2;
                pattern=!boss?(kind==2?1+casts%2:0):Phase>=1 && casts%2==0?(area>=3 && area%2==1?4:3):(area+casts)%3;
                if(!boss && kind==6)aim=Clamp(Vector2.MoveTowards(pos,target,245));
                if(Phase==2 && casts%2==1)pattern=4;
                if(Phase==3)pattern=3+casts%2;
                casts++;
                telegraph=duration=stats.Warning(boss)+(pattern>=3?.32f:0);
                reload=angry?.3f:Phase==1?.47f:boss?.65f:1.3f;
            }
            public Vector2 pos, aim, home;
            public float reload, duration, telegraph, stun, flash;
        }
        [Serializable] public class Drop {public Vector2 pos; public bool collected;}
        public List<Mob> enemies=new();
        public List<Drop> drops=new();
        public int storyId;
        public int wave,hp,mp=60,focus=-1;
        public float attack1,attack2,ability1,ability2,shield,spellDelay,regen,flight,disguise,boost;
        public Vector2 hero=new(310,460), ally=new(250,490), end;
        public bool walking,practice,lesson;
        public int explored;
        public void SetupLesson(){
            lesson=true;
            enemies.Clear();
            foreach(var p in new[]{new Vector2(506,460),new Vector2(574,448),new Vector2(723,466)})
                enemies.Add(new Mob{pos=p,home=p,hp=30,max=30});
        }
        public int Area=>wave/5;
        public bool Boss=>wave%5==4;
        public bool Victory=>enemies.TrueForAll(m=>m.hp<=0);
        public int Left {get{int n=0;foreach(var m in enemies)if(m.hp>0)n++;return n;}}
        public static readonly Vector2 Exit=new(1340,195);
        public static Vector2 Clamp(Vector2 p)=>new(Mathf.Clamp(p.x,100,1430),Mathf.Clamp(p.y,155,767));
        public static RainbowHunt Create(BirthdayQuest q,int wave,bool practice)
        {
            var h=new RainbowHunt{wave=wave,practice=practice,hp=q.growth.Health(q.Level)};
            int extra=wave<5?0:q.growth.difficulty==1?-1:q.growth.difficulty==2?1:0;
            int count=(h.Boss?3:4+h.Floor)+extra;
            for(int i=0;i<count;i++){
                bool boss=h.Boss && i==count-1;
                float scale=q.growth.difficulty==1?.75f:q.growth.difficulty==2?1.26f:1;
                int life=Mathf.RoundToInt((boss?540+h.Area*300:42+h.Area*28+wave%5*7)*scale);
                // Limit the jump for characters starting directly in part two.
                if(q.growth.difficulty!=1){
                    float challenge=q.growth.difficulty==2?1f:0f;
                    float ramp=Mathf.Clamp01((wave+1)/18f);
                    float multiplier=boss?1.65f+challenge*.65f+ramp:1.12f+ramp*(.45f+.3f*challenge);
                    int cap=q.growth.Attack(q.Level)*(boss?54:8);
                    life=Mathf.Max(life,Mathf.Min(cap,Mathf.RoundToInt(life*multiplier)));
                }
                bool elite=!boss && i==count-1 && (h.Floor==1 || h.Floor==3 || q.growth.difficulty==2 && wave>4);
                if(elite)life=life*3/2;
                var p=boss?new Vector2(1180,366):((h.Area+h.Floor)%4) switch{
                    0=>new Vector2(530+i*113,238+(i*197+wave*83)%450),
                    1=>new Vector2(510+(i/2)*225,300+i%2*290),
                    2=>new Vector2(680+(i%3)*240,240+(i/3)*205),
                    _=>new Vector2(490+i*118,460+195*Mathf.Sin(i*1.24f))
                };
                h.enemies.Add(new Mob{kind=boss?Math.Max(0,h.Area-5):(i*3+wave+h.Area)%7,boss=boss,elite=elite,
                    max=life,hp=life,pos=p,home=p,reload=.5f+i*.15f});
            }
            return h;
        }
        public int Nearest(Vector2 p,float range)
        {
            int id=-1;
            for(int i=0;i<enemies.Count;i++){
                float d=Vector2.Distance(enemies[i].pos,p);
                if(enemies[i].hp>0 && d<range){range=d;id=i;}
            }
            return id;
        }
        public bool Strike(BirthdayQuest q,Mob m,int damage)
        {
            if(m.hp<=0 || damage<=0)return false;
            m.flash=.2f;
            int phase=m.Phase;
            m.hp=Math.Max(0,m.hp-damage);
            if(m.boss && m.Phase>phase && m.telegraph<=0)m.reload=0;
            if(m.hp>0)return false;
            q.experience+=m.boss?80:18;
            q.practice+=m.boss?45:9;
            q.growth.hunts++;
            if(m.elite || m.boss)q.growth.cards|=1<<m.kind;
            drops.Add(new Drop{pos=m.pos});
            return true;
        }
        public bool Loot(BirthdayQuest q,Vector2 pos,float range)
        {
            bool any=false;
            foreach(var d in drops)
                if(!d.collected && (d.pos-pos).magnitude<=range){
                    d.collected=true;any=true;
                    q.growth.shards++;
                    if(wave>=25)q.rainbow.money+=300;
                    else q.bag.coins+=5;
                }
            return any;
        }
    }
}

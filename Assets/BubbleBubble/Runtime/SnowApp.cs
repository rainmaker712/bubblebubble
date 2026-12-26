using System.Collections.Generic;
using UnityEngine;

namespace BubbleBubble
{
    [System.Serializable] public class SnowRound
    {
        // Coordinates are measured at the feet, down from the top of the screen.
        public readonly Rect[] floors;
        public bool Arena => wave % 5 == 4;
        public bool HoneyBee => wave==2;
        public int MaxHP => HoneyBee?10:12+Stage*5;
        [field: SerializeField] public float SpikeX {get;private set;}
        public const float SpikeRadius=112;
        [SerializeField] bool spikeHit;
        public bool SpikeWarning => HoneyBee && hp>0 && bossTime>=2.5f && bossTime<4;
        public bool SpikesUp => HoneyBee && hp>0 && !spikeHit && bossTime>=4 && bossTime<8;
        public int hp;
        public float time, flash, warning = 3;
        public Vector2 boss;
        public List<Vector2> hazards = new();
        public List<float> targets = new();
        public System.Action<string> Sound;
        [SerializeField] int volley;
        public float Y(Cloud c) => c.falling ? c.y : floors[c.floor].y -
            (c.kind==Rival.Bunny && c.burst>0 ? 500*c.burst*(.81f-c.burst) : 0);
        public bool Dropping(Cloud c) => !c.rolling && c.snow<3 && !c.falling && c.floor!=0 && c.wait<=0;
        public float Edge(Cloud c) => c.direction>0 ? floors[c.floor].xMax : floors[c.floor].xMin;

        Rect[] Layout()
        {
            int pattern=(Rainbow?Region*3+wave%5:Stage+wave%5)%5;
            Rect[] map = pattern switch
            {
                0 => new Rect[]{new(0,490,960,50),new(40,365,360,24),new(560,365,360,24),new(265,240,430,24)},
                1 => new Rect[]{new(0,490,960,50),new(40,385,300,24),new(290,275,330,24),new(570,165,330,24),new(670,380,240,24)},
                2 => new Rect[]{new(0,490,960,50),new(310,375,340,24),new(40,260,300,24),new(620,260,300,24),new(350,155,260,24)},
                3 => new Rect[]{new(0,490,960,50),new(70,365,820,24),new(170,235,220,24),new(570,235,220,24)},
                _ => new Rect[]{new(0,490,960,50),new(40,390,230,24),new(360,300,240,24),new(690,390,230,24),new(100,185,300,24),new(560,185,300,24)}
            };
            for(int i=1;i<map.Length;i++)
            {
                if(wave%2==1) map[i].x=960-map[i].xMax;
                if(Rainbow){
                    float shift=32*Mathf.Sin((i+wave)*2.1f);
                    map[i].x=Mathf.Clamp(map[i].x+shift,12,948-map[i].width);
                    map[i].y+=8*Mathf.Cos(wave+i);
                }
                map[i].y += Stage * (i%2==0 ? 3 : 5);
            }
            return map;
        }

        public const float ShotRange=160, DeathDuration=1.05f;
        [System.NonSerialized] public Hero fallen;
        public float deathLeft;
        public bool Dying => fallen!=null;
        public Vector2 Spawn => new(wave%2==0 ? (fallen==first?100:176) : (fallen==first?860:784),490);
        [System.NonSerialized] public SnowPantry inventory;
        public bool breadShield,ribbonShield,twin,heartHeal,rebound;
        public float bubbleTime, bubbleCooldown;
        public int magicBoost;
        public bool Bubble(Hero caster)
        {
            if(bubbleTime<=0 || bubbleCooldown>0 || Dying || Finished) return false;
            int remaining=twin?2:1;
            foreach(var c in clouds)
            {
                if(c.snow>=3 || c.trap>0 || !Near(c,caster.pos,190)) continue;
                c.trap=bubbleTime;
                c.burst=c.windup=0;
                if(--remaining==0) break;
            }
            if(remaining==(twin?2:1)) return false;
            bubbleCooldown=System.Math.Max(1f,3f-magicBoost*.35f);
            Sound?.Invoke("bounce");
            return true;
        }
        public const int PopHits = 3;
        [field: SerializeField] public int balloonHits { get; private set; }
        [SerializeField] float bounce;
        public float BalloonX => wave%2==0 ? 238 : 722;
        public float BalloonY => 461 - 1050*bounce*(.48f-bounce) + 3*Mathf.Sin(time*4);
        [field: SerializeField] public bool GiftGlove { get; private set; }
        [field: SerializeField] public bool GiftReady { get; private set; }
        [field: SerializeField] public bool GiftTaken { get; private set; }
        public string GiftName => GiftGlove ? "얼음 장갑" : "보호막";
        void Bounce()
        {
            bounce=.48f;
            if(++balloonHits==PopHits)
            {
                GiftGlove = new System.Random().Next(2)==1;
                Sound?.Invoke("pop");
            }
            else Sound?.Invoke("bounce");
        }
        void CollectGift()
        {
            if(balloonHits<PopHits || GiftTaken || bounce>0) return;
            var spot = new Vector2(BalloonX,490);
            if((player-spot).sqrMagnitude>42*42 && (!coop || (second.pos-spot).sqrMagnitude>42*42)) return;
            GiftReady=GiftTaken=true;
            Sound?.Invoke("magic");
        }
        public System.Action Save;
        public int startingLives=3;
        public bool CanSkip => inventory!=null && inventory.skips>0 && lives<startingLives && !Dying && !Finished;
        public bool skipped;
        public bool Skip()
        {
            if(!CanSkip) return false;
            inventory.skips--;
            skipped=true;
            clouds.Clear();
            targets.Clear();
            hazards.Clear();
            bolts.Clear();
            hp=0;
            Sound?.Invoke("win");
            return true;
        }
        [SerializeField] int ringCharges;
        [field: SerializeField] public bool UsedRing { get; private set; }
        public int RingCharges => Finished?0:ringCharges;
        void EquipRing()
        {
            if(UsedRing || inventory==null || !inventory.UseRing()) return;
            UsedRing=true;
            ringCharges=3;
            Sound?.Invoke("magic");
            Save?.Invoke();
        }
        void Contact(Cloud c,Hero h)
        {
            if(Dying || c.snow<0 || c.snow>=3) return;
            if(ringCharges>0) { c.snow=-1; return; }
            if(shield>0) return;
            bool freeGlove=GiftReady && GiftGlove;
            if(freeGlove || (inventory!=null && inventory.gloves>0))
            {
                if(freeGlove) GiftReady=false;
                else inventory.gloves--;
                c.armor=0;
                c.snow=3;
                c.burst=c.windup=0;
                Sound?.Invoke("ice");
                if(!freeGlove) Save?.Invoke();
                return;
            }
            Hurt(h);
        }
        enum Attack { Contact, Fire, Boss }
        void Hurt(Hero h,Attack attack=Attack.Contact)
        {
            if(shield>0 || Dying || lives<=0) return;
            if(attack!=Attack.Contact && ringCharges>0)
            {
                ringCharges--;
                Sound?.Invoke(ringCharges==0?"pop":"magic");
                if(attack==Attack.Boss) return;
            }
            if(breadShield || ribbonShield)
            {
                if(breadShield) breadShield=false;
                else ribbonShield=false;
                shield=1.35f;
                Sound?.Invoke("magic");
                return;
            }
            if(GiftReady && !GiftGlove)
            {
                GiftReady=false;
                shield=1.35f;
                Sound?.Invoke("magic");
                return;
            }
            if(inventory!=null && inventory.guards>0)
            {
                inventory.guards--;
                shield=1.35f;
                Sound?.Invoke("magic");
                Save?.Invoke();
                return;
            }
            lives--;
            fallen=h;
            deathLeft=DeathDuration;
            Sound?.Invoke("hurt");
        }
        void Recover(float dt)
        {
            deathLeft-=dt;
            if(deathLeft>0) return;
            if(lives>0)
            {
                fallen.pos=Spawn;
                fallen.velocity=fallen.cooldown=0;
                fallen.grounded=true;
                fallen.facing=wave%2==0?1:-1;
                shield=1.35f;
            }
            fallen=null;
            Sound?.Invoke(lives==0?"lose":Finished?"win":"return");
        }
        bool InReach(Cloud c,Hero h) =>
            (new Vector2(c.x,Y(c))-h.pos).sqrMagnitude<=200*200;

        void Damage(int amount)
        {
            hp=System.Math.Max(0,hp-amount);
            flash=.11f;
            Sound?.Invoke("hit");
            if(hp==0) { hazards.Clear(); targets.Clear(); }
        }
        void BeeTick(float dt)
        {
            if(SpikeWarning && bossTime-dt<2.5f)
            {
                SpikeX=Mathf.Clamp(player.x,SpikeRadius,960-SpikeRadius);
                Sound?.Invoke("warn");
            }
            if(!SpikesUp) return;
            if(bossTime-dt<4) Sound?.Invoke("pop");
            bool Touching(Hero h)=>h.pos.y>=465 && Mathf.Abs(h.pos.x-SpikeX)<=SpikeRadius;
            var victim=Touching(first)?first:coop && Touching(second)?second:null;
            if(victim==null || shield>0) return;
            spikeHit=true;
            Hurt(victim,Attack.Boss);
        }
        void BossTick(float dt)
        {
            flash-=dt;
            // Alternate between the ground and ledges so both heroes can attack.
            var ledge=floors[(int)(bossTime/4)%4];
            boss=new(ledge.center.x+(ledge.width/2-60)*Mathf.Sin(bossTime*(.8f+Stage*.13f)),ledge.y-46);
            if(HoneyBee){ BeeTick(dt); return; }
            warning-=dt;
            if(warning<=1.15f && targets.Count==0)
            {
                float aim=coop && volley%2==1 ? second.pos.x : player.x;
                targets.Add(aim);
                if(Rainbow){
                    // Telegraph a distinct formation for each guardian.
                    void Mark(float x)=>targets.Add(Mathf.Repeat(x,960));
                    switch(Region){
                        case 0: Mark(aim-105);Mark(aim+105);break;
                        case 1: for(int i=1;i<=3;i++)Mark(aim+i*81*(volley%2==0?1:-1));break;
                        case 2: for(int i=0;i<4;i++)Mark(120+240*i+volley*60);break;
                        case 3: Mark(960-aim);Mark(480);Mark(aim+480);break;
                        case 4: for(int i=-2;i<=2;i++)if(i!=0)Mark(aim+i*156);break;
                        case 5: for(int i=0;i<7;i++)if(i!=volley%7)Mark(i*136+65);break;
                        case 6: for(int i=0;i<5;i++)Mark(boss.x+volley*73+i*192);break;
                    }
                }else for(int i=1;i<=Stage;i++)
                    targets.Add((aim+i*960f/(Stage+1))%960);
                Sound?.Invoke("warn");
            }
            if(warning<=0)
            {
                foreach(float x in targets) hazards.Add(new(x,94));
                targets.Clear();
                volley++;
                warning=3.45f-Stage*.38f;
            }
            for(int i=hazards.Count-1;i>=0;i--)
            {
                var p=hazards[i]+=Vector2.up*(dt*(210+Stage*32));
                var victim=(p-player+Vector2.up*26).sqrMagnitude<1100?first:
                    coop && (p-second.pos+Vector2.up*26).sqrMagnitude<1100?second:null;
                if(victim!=null) Hurt(victim,Attack.Boss);
                if(victim!=null || p.y>500) hazards.RemoveAt(i);
            }
        }
        public enum Rival { Cloud, Pepper, Bunny, Owl, Knight }
        [System.Serializable] public class Bolt
        {
            public Vector2 pos;
            public float speed;
        }
        public List<Bolt> bolts=new();
        public float VentX => 320+160*(wave%3);
        public float VentClock => time%(5.6f-Stage*.45f);
        public bool VentWarning => Stage>=2 && VentClock>=1.9f && VentClock<3;
        public bool VentActive => Stage>=2 && VentClock>=3 && VentClock<3.65f;

        Rival Pick(int slot)
        {
            if(wave==0) return Rival.Cloud;
            int types=wave<3?3:wave<5?4:5;
            if(Stage>=2) return (Rival)(1+(wave+slot)%4);
            return (Rival)((wave+slot)%types);
        }
        void Obstacles(float dt)
        {
            if(VentActive)
            {
                if(player.y>421 && Mathf.Abs(player.x-VentX)<49) Hurt(first);
                if(coop && second.pos.y>421 && Mathf.Abs(second.pos.x-VentX)<49) Hurt(second);
            }
            for(int i=bolts.Count-1;i>=0;i--)
            {
                var b=bolts[i];
                b.pos.x+=b.speed*dt;
                if(b.pos.x<0 || b.pos.x>960 || clouds.Exists(c=>c.rolling &&
                    Mathf.Abs(c.x-b.pos.x)<38 && Mathf.Abs(Y(c)-25-b.pos.y)<38))
                {
                    bolts.RemoveAt(i);
                    continue;
                }
                Hero victim=(b.pos-player+Vector2.up*25).sqrMagnitude<900?first:
                    coop && (b.pos-second.pos+Vector2.up*25).sqrMagnitude<900?second:null;
                if(victim!=null) { Hurt(victim,Attack.Fire); bolts.RemoveAt(i); }
            }
        }
        void Tactic(Cloud c,float dt)
        {
            if(c.kind==Rival.Cloud || c.kind==Rival.Knight || c.rolling || c.snow>=3) return;
            if(c.burst>0)
            {
                c.burst=Mathf.Max(0,c.burst-dt);
                return;
            }
            if(c.windup>0)
            {
                c.windup-=dt;
                if(c.windup>0) return;
                c.direction=c.aim;
                c.timer=3.5f-Stage*.32f;
                if(c.kind==Rival.Owl)
                {
                    bolts.Add(new Bolt{pos=new(c.x,Y(c)-25),speed=c.aim*(205+Stage*24)});
                    Sound?.Invoke("warn");
                }
                else c.burst=c.kind==Rival.Bunny?.81f:.54f;
                return;
            }
            c.timer-=dt;
            if(c.timer>0 || (c.floor!=0 && c.kind!=Rival.Owl)) return;
            Vector2 here=new(c.x,Y(c));
            Vector2 goal=coop && (second.pos-here).sqrMagnitude<(player-here).sqrMagnitude?second.pos:player;
            if(c.kind!=Rival.Bunny && Mathf.Abs(goal.y-here.y)>65) return;
            c.aim=goal.x<c.x?-1:1;
            c.windup=.72f;
        }
        void Hit(Cloud c)
        {
            if(c.armor>0)
            {
                c.armor--;
                Sound?.Invoke("hit");
                return;
            }
            if(c.trap>0)
            {
                c.trap=0;
                c.snow=2;
                if(heartHeal) shield=Mathf.Max(shield,1.6f);
            }
            if(++c.snow==3)
            {
                c.burst=c.windup=0;
                Sound?.Invoke("ice");
            }
        }
        void Patrol(Cloud c,float dt)
        {
            if(c.falling)
            {
                c.speed+=1100*dt;
                float bottom=c.y+c.speed*dt;
                int landing=-1;
                for(int i=0;i<floors.Length;i++)
                {
                    var f=floors[i];
                    if(c.x>=f.xMin && c.x<=f.xMax && f.y>c.y && f.y<=bottom)
                    {
                        landing=i;
                        bottom=f.y;
                    }
                }
                c.y=bottom;
                if(landing>=0)
                {
                    c.falling=false;
                    c.floor=landing;
                    c.wait=1.5f;
                    if(!c.rolling) c.direction=player.x>c.x?1:-1;
                }
                return;
            }
            if(!c.rolling && c.snow==3) return;
            Tactic(c,dt);
            if(c.windup>0) return;
            c.wait-=dt;
            var floor=floors[c.floor];
            float pace=(wave==0?60:85+Stage*15+wave%5*4)-22*c.snow;
            if(c.burst>0) pace+=c.kind==Rival.Pepper?265:94;
            c.x+=c.direction*(c.rolling?520:pace)*dt;
            if(c.rolling || Dropping(c))
            {
                if(c.floor!=0 && (c.x<=floor.xMin || c.x>=floor.xMax))
                {
                    c.x=Edge(c);
                    c.falling=true;
                    c.y=floor.y;
                    c.speed=0;
                }
            }
            else
            {
                if(c.x>=floor.xMax-24) c.direction=-1;
                if(c.x<=floor.xMin+24) c.direction=1;
            }
        }
        [System.Serializable] public class Cloud
        {
            public int floor, snow, direction = 1;
            public float x;
            public bool rolling, falling;
            public float y, speed, wait, timer, windup, burst, trap;
            public bool bounced;
            public Rival kind;
            public int aim, armor;
        }
        public List<Cloud> clouds = new();
        [System.Serializable] public struct Shot
        {
            public Vector2 pos;
            public float remaining;
            public int direction;
            public bool heart;
        }
        public List<Shot> shots = new();
        [System.Serializable] public class Hero
        {
            public Vector2 pos = new(100,490);
            public int facing = 1;
            public float velocity, cooldown;
            public bool grounded = true, airborneJump;
        }
        public Hero first = new(), second = new();
        public readonly bool coop;
        public bool heart;
        public Vector2 player { get => first.pos; set => first.pos = value; }
        public int lives = 3;
        public float shield;
        public bool Finished => !Dying && (lives == 0 || (clouds.Count == 0 && hp==0));
        public void Swap() { if (!coop && !Finished && !Dying) heart = !heart; }

        public readonly int wave;
        public bool Rainbow => wave>=25;
        public int Region => wave/5-5;
        // Physical difficulty stays within the original timing and platform bounds.
        public int Stage => Rainbow ? 2+Region/3 : wave/5;
        public bool shoes;
        public float castDelay, disguise, flight;
        public bool Cast(int id)
        {
            if(!Rainbow || Dying || Finished || castDelay>0 || id<0 || id>9)return false;
            castDelay=12;
            Sound?.Invoke("magic");
            if(id==0 || id==7) lives=System.Math.Min(startingLives+1,lives+(id==7?2:1));
            if(id==3 || id==6 || id==9)shield=Mathf.Max(shield,6);
            if(id==6)disguise=6;
            if(id==4)flight=9;
            if(id==8 || id==9){bolts.Clear();hazards.Clear();targets.Clear();warning=3;shield=Mathf.Max(shield,2);}
            if(id==9)freeze=4;
            if((id==2 || id==9) && hp>0)Damage(id==2?5:14);
            foreach(var c in clouds){
                if(id==1)c.trap=4;
                if(id==2 || id==5 || id==9){c.armor=0;c.trap=0;c.snow=id==2?System.Math.Min(3,c.snow+2):3;}
            }
            return true;
        }
        public int Cleared => wave * 4 + 4 - clouds.Count;
        public bool Complete => Finished && lives > 0 && Cleared == 100;
        public float magic, freeze;
        [SerializeField] float bossTime;
        public bool Super => inventory!=null && inventory.Has(SnowPantry.SuperId);
        public SnowRound Next() => !Finished || Complete ? this :
            new SnowRound(lives == 0 ? wave : wave + 1, coop, heart);

        public SnowRound(int wave = 0, bool coop = false, bool heart = false)
        {
            this.wave = wave;
            this.coop = coop;
            this.heart = heart && !coop;
            floors=Layout();
            hp=Arena || HoneyBee?MaxHP:0;
            if (wave % 2 == 1)
            {
                first.pos.x = 860;
                first.facing = -1;
            }
            int facing = first.facing;
            second.facing = facing;
            second.pos.x = player.x + facing * 76;
            for (int i=0;i<4;i++)
            {
                int index=i==0?0:1+(i-1+Stage)%(floors.Length-1);
                var kind=Pick(i);
                clouds.Add(new Cloud {floor=index,wait=i*(wave==0?3f:1.25f-Stage*.14f),kind=kind,
                    timer=1.5f+i*.57f,armor=kind==Rival.Knight?2:0,
                    x=facing==1?floors[index].xMax-80:floors[index].xMin+80,direction=-facing});
            }
        }

        public void Tick(float dt, int move, bool jump, bool fire, bool potion = false,
            int move2 = 0, bool jump2 = false, bool fire2 = false)
        {
            if (Dying) { Recover(dt); return; }
            if (Finished) return;
            EquipRing();
            time+=dt;
            freeze=Mathf.Max(0,freeze-dt);
            bubbleCooldown-=dt; castDelay-=dt; flight-=dt; disguise-=dt;
            magic -= dt;
            shield -= dt;
            if (potion && magic <= 0)
            {
                Sound?.Invoke("magic");
                magic = 12;
                shield = Mathf.Max(shield,1);
                if(Super)
                {
                    freeze=3;
                    bolts.Clear();
                    hazards.Clear();
                    targets.Clear();
                    warning=2;
                }
                foreach (var target in clouds)
                    if(Super || InReach(target,first) || (coop && InReach(target,second)))
                    {
                        target.trap=target.windup=target.burst=0;
                        if(Super) { target.armor=0; target.snow=3; }
                        else if(target.armor>0) target.armor=0;
                        else target.snow=3;
                    }
            }
            if(hp>0 && (freeze<=0 || bossTime==0))
            {
                bossTime+=dt;
                BossTick(dt);
            }
            Obstacles(dt);
            if(Dying) return;
            Move(first,heart,dt,move,jump,fire);
            if (coop) Move(second,true,dt,move2,jump2,fire2);
            bounce=Mathf.Max(0,bounce-dt);
            CollectGift();
            for (int i = shots.Count - 1; i >= 0; i--)
            {
                var shot=shots[i];
                float step=Mathf.Min(shot.remaining,dt*490);
                shot.remaining-=step;
                shot.pos.x+=shot.direction*step;
                shots[i]=shot;
                var point=shot.pos;
                var hit = clouds.Find(c => c.snow < 3 && Near(c, point, 30));
                bool bossHit=hp>0 && hit==null && (point-Vector2.up*22-boss).sqrMagnitude<2800;
                if(bossHit) Damage(1);
                if (hit != null) Hit(hit);
                bool balloonHit = !bossHit && hit==null && balloonHits<PopHits &&
                    (point-new Vector2(BalloonX,BalloonY+25)).sqrMagnitude<30*30;
                if(balloonHit) Bounce();
                if (balloonHit || bossHit || hit != null || shot.remaining<=0 || point.x < 0 || point.x > 960)
                {
                    shots.RemoveAt(i);
                }
            }
            foreach (var c in clouds)
            {
                if(c.trap>0) { c.trap-=dt; continue; }
                Patrol(c,dt);
                if(rebound && c.rolling && !c.bounced && (c.x<0 || c.x>960))
                {
                    c.direction*=-1;
                    c.x=Mathf.Clamp(c.x,1,959);
                    c.bounced=true;
                }
                if(c.rolling && hp>0 && (new Vector2(c.x,Y(c)-26)-boss).sqrMagnitude<4900)
                {
                    Damage(8);
                    c.snow=-1;
                }
                if(c.snow>=3 || c.rolling) continue;
                if(Near(c,player,39)) Contact(c,first);
                if(coop && Near(c,second.pos,39)) Contact(c,second);
            }
            foreach (var ball in clouds)
                if (ball.rolling && ball.snow>=0)
                    foreach (var c in clouds)
                        if (!c.rolling && Mathf.Abs(Y(c)-Y(ball))<40 && Mathf.Abs(c.x-ball.x) < 46)
                            c.snow = -1;
            if (clouds.RemoveAll(c => c.snow < 0 || c.x < 0 || c.x > 960)>0) Sound?.Invoke("pop");
            if(Finished) Sound?.Invoke(lives>0?"win":"lose");
        }
        void Move(Hero h,bool isHeart,float dt,int move,bool jump,bool fire)
        {
            h.cooldown -= dt;
            if (move != 0) h.facing = move;
            h.pos.x = Mathf.Clamp(h.pos.x + move * (shoes?1.12f:1f) * (isHeart ? 245 : 285) * dt, 24, 936);
            if(h.grounded) h.airborneJump=false;
            if (jump && (h.grounded || flight>0 && !h.airborneJump)) { h.airborneJump=!h.grounded; h.velocity = isHeart ? -710 : -660; Sound?.Invoke("jump"); }
            h.velocity += 1350 * dt;
            float next = h.pos.y + h.velocity * dt;
            h.grounded = false;
            foreach (var floor in floors)
                if (h.pos.x >= floor.xMin && h.pos.x <= floor.xMax &&
                    h.pos.y <= floor.y && next >= floor.y)
                {
                    next = floor.y;
                    h.velocity = 0;
                    h.grounded = true;
                    break;
                }
            h.pos.y = next;
            if (fire && h.cooldown <= 0)
            {
                h.cooldown = .19f;
                shots.Add(new Shot {pos=h.pos,remaining=ShotRange,direction=h.facing,heart=isHeart});
                Sound?.Invoke(isHeart?"heart":"shot");
                foreach (var cloud in clouds)
                    if (cloud.snow == 3 && !cloud.rolling && Near(cloud,h.pos,68))
                    {
                        cloud.rolling = true;
                        Sound?.Invoke("kick");
                        cloud.direction = cloud.x >= h.pos.x ? 1 : -1;
                        break;
                    }
            }
        }
        public bool HeartShot(int i) => shots[i].heart;
        bool Near(Cloud c, Vector2 p, float radius) =>
            Mathf.Abs(c.x-p.x) < radius && Mathf.Abs(Y(c)-p.y) < 36;
    }

    [System.Serializable]
    public class SnowPantry
    {
        public int carried,owned,gloves,guards,skips,donated;
        public const int SuperId=6, RingId=7, CutterId=8;
        public bool UseRing()
        {
            if(!Has(RingId)) return false;
            owned &= ~(1<<RingId);
            return true;
        }
        public static readonly int[] Prices={150,250,300,500,1000,1500,3500,1000,6000};
        public bool Has(int id) => (owned & (1<<id))!=0;
        public bool Buy(int id)
        {
            if(id<0 || id>=Prices.Length || Has(id) || coins<Prices[id]) return false;
            coins-=Prices[id];
            owned|=1<<id;
            if(id==3) gloves=2;
            if(id==4) guards=10;
            if(id==5) skips=7;
            return true;
        }
        public bool Donate()
        {
            if(coins<50) return false;
            coins-=50;
            donated+=50;
            return true;
        }
        public bool Transfer(bool take)
        {
            if(take ? stored<=0 : carried<=0) return false;
            stored+=take?-1:1;
            carried+=take?1:-1;
            return true;
        }
        public bool UseBag(bool sell)
        {
            if(carried<=0) return false;
            carried--;
            if(sell) coins+=Price;
            return true;
        }
        public const int Price=100;
        public bool fresh;
        public int stored, coins;
        public enum Choice { Eat, Store, Sell }
        public bool Choose(Choice choice)
        {
            if(choice==Choice.Store && !fresh) return false;
            if(fresh) fresh=false;
            else if(stored>0) stored--;
            else return false;
            if(choice==Choice.Store) stored++;
            if(choice==Choice.Sell) coins+=Price;
            return true;
        }
    }

    public partial class SnowApp : MonoBehaviour
    {
        [System.Serializable]
        public class Story { public string title, hero, partner, ending, heroImage; public string[] intro, places, foods; }
        Story story;
        SnowRound round = new();
        Texture2D sketch, bosses, lands, rivals, disc;
        SnowSound sound;
        Font font;
        int page = -1;
        bool Playing => page >= story.intro.Length;
        float delay;
        bool paused;

        const string PantryKey="Snow.Pantry.v1";
        SnowPantry pantry;
        bool fridge;
        string receipt;
        bool Kitchen => fridge || pantry.fresh || receipt!=null;

        void SaveMeal()
        {
            if(trial) return;
            if(birthdayMode) { SaveBirthday(); return; }
            PlayerPrefs.SetString(PantryKey,JsonUtility.ToJson(pantry));
            PlayerPrefs.Save();
        }
        void Choose(SnowPantry.Choice action)
        {
            if(receipt!=null || !pantry.Choose(action)) return;
            SaveMeal();
            sound.Play(action==SnowPantry.Choice.Sell?"win":"pop");
            receipt=action switch {
                SnowPantry.Choice.Store=>"냉장고에 햄버거 한 개를 넣었어요!",
                SnowPantry.Choice.Sell=>$"햄버거를 팔아 {SnowPantry.Price}코인을 벌었어요!",
                _=>"냠냠! 포치코와 하트링이 반씩 나눠 먹었어요!"
            };
        }
        void Home()
        {
            receipt=null;
            fridge=false;
            page=-1;
            round=new SnowRound();
        }
        bool Button(float x,float y,float width,string text,Color color)
        {
            Rect r=new(x,y,width,42);
            Pill(x,y+4,width,42,new(.04f,.07f,.17f));
            Pill(x,y,width,42,r.Contains(Event.current.mousePosition)?Color.white:color);
            GUI.Label(r,text,CachedLabelStyle(18,Ink));
            return GUI.Button(r,GUIContent.none,GUIStyle.none);
        }
        void MealPanel()
        {
            Color pink=new(1,.68f,.8f), gold=new(1,.84f,.43f);
            for(int i=0;i<40;i++)
            {
                Color tile=i%2==0?pink:Ice;
                Paint(new(80+i*20,69,18,7),tile);
                Paint(new(80+i*20,464,18,7),tile);
            }
            Label(87,fridge?"우리 집 냉장고":"재료 5개를 다 모았어요!",30);
            Friend(4,307,195,128);
            Friend(0,653,195,128);
            if(!fridge) { Friend(2,180,195,98); Friend(1,780,195,98); }
            if(pantry.fresh || fridge && pantry.stored>0) Burger(5);
            else Friend(1,480,195,92);
            Label(248,receipt ?? (fridge ? pantry.stored>0?"햄버거 한 개를 꺼낼까요?":"아직 보관한 햄버거가 없어요." : story.ending),18);
            Label(305,$"냉장고   {pantry.stored}개          지갑   {pantry.coins:N0} 코인",21);
            if(receipt!=null || fridge && pantry.stored==0)
            {
                if(Button(235,376,224,"Enter   처음으로",Ice)) Home();
                if(Button(500,376,224,"가게 가기",Pink)) { Home(); OpenCafe(); }
                return;
            }
            if(Button(146,358,190,"1   먹기",pink)) Choose(SnowPantry.Choice.Eat);
            if(fridge)
            {
                if(Button(353,358,210,"2   가방에 꺼내기",Ice)) TakeOut();
                if(Button(400,411,160,"Esc   닫기",Ice)) Home();
            }
            else if(Button(353,358,210,"2   보관하기",Ice)) Choose(SnowPantry.Choice.Store);
            if(Button(580,358,234,$"3   팔기  +{SnowPantry.Price} 코인",gold)) Choose(SnowPantry.Choice.Sell);
        }

        void Awake()
        {
            pantry=JsonUtility.FromJson<SnowPantry>(PlayerPrefs.GetString(PantryKey,"{}")) ?? new SnowPantry();
            cafeArt=Resources.Load<Texture2D>("Snow/cafe");
            furniture=Resources.Load<Texture2D>("Snow/furniture");
            tools=Resources.Load<Texture2D>("Snow/tools");
            story = JsonUtility.FromJson<Story>(Resources.Load<TextAsset>("Snow/story").text);
            sketch = Resources.Load<Texture2D>(story.heroImage);
            bosses = Resources.Load<Texture2D>("Snow/bosses");
            rivals = Resources.Load<Texture2D>("Snow/rivals");
            lands = Resources.Load<Texture2D>("Snow/lands");
            sound = new SnowSound(gameObject,birthdayMode);
            font = Resources.Load<Font>("Fonts/NotoSansKR");
            gameObject.AddComponent<Camera>().clearFlags = CameraClearFlags.SolidColor;
            disc = new Texture2D(64,64);
            for (int y=0; y<64; y++)
                for (int x=0; x<64; x++)
                    disc.SetPixel(x,y,new Color(1,1,1,Mathf.Clamp01(32-Vector2.Distance(new(x,y),new(31.5f,31.5f)))));
            disc.Apply();
            if(birthdayMode) { LoadBirthday(); return; }
            if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-snowShopTrial")>=0) Trial();
            else if(!pantry.fresh && System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-burgerOrders")>=0) OpenCafe(4);
            Debug.Log($"Snow ready: {story.title}, artwork {sketch?.width}, bosses {bosses?.width}, scenery {lands?.width}");
        }
        void OnDestroy() { foreach(var texture in portraits)if(texture)Destroy(texture);sound?.Dispose(); Destroy(disc); if(sky)Destroy(sky); }

        void Update()
        {
            if(birthdayMode) BirthdayMusic();
            if(HandleSettings()) return;
            if(birthdayMode && duelMenu){DuelUpdate();return;}
            if(birthdayMode && HandleFiles()) return;
            if(birthdayMode && !Kitchen && !cafe && !Playing) { VillageUpdate(); return; }
            if(!Kitchen && !round.Dying && Input.GetKeyDown(KeyCode.T))
            {
                if(cafe) cafe=false;
                else OpenCafe();
                return;
            }
            if(!birthdayMode)
            {
                if(Input.GetKeyDown(KeyCode.M)) sound.Toggle();
                sound.Track(Playing && round.hp>0 && !round.Finished,paused,round.Stage);
            }
            round.Sound=sound.Play;
            round.inventory=pantry;
            round.Save=SaveMeal;
            if(cafe)
            {
                if(Input.GetKeyDown(KeyCode.Escape)) cafe=false;
                return;
            }
            bool enter = Input.GetKeyDown(KeyCode.Return);
            if(Kitchen)
            {
                if(receipt!=null || fridge && pantry.stored==0)
                {
                    if(enter || Input.GetKeyDown(KeyCode.Escape)) Home();
                }
                else if(fridge && Input.GetKeyDown(KeyCode.Escape)) Home();
                else if(Input.GetKeyDown(KeyCode.Alpha1)) Choose(SnowPantry.Choice.Eat);
                else if(Input.GetKeyDown(KeyCode.Alpha2))
                {
                    if(fridge) TakeOut();
                    else Choose(SnowPantry.Choice.Store);
                }
                else if(Input.GetKeyDown(KeyCode.Alpha3)) Choose(SnowPantry.Choice.Sell);
                return;
            }
            if (page < 0 && Input.GetKeyDown(KeyCode.T)) { Trial(); return; }
            if (page < 0 && Input.GetKeyDown(KeyCode.S)) { OpenCafe(); return; }
            if (page < 0 && Input.GetKeyDown(KeyCode.C)) { fridge=true; return; }
            if (page < 0)
            {
                if (enter || Input.GetKeyDown(KeyCode.Alpha1)) round = new SnowRound();
                else if (Input.GetKeyDown(KeyCode.Alpha2)) round = new SnowRound(0,false,true);
                else if (Input.GetKeyDown(KeyCode.Alpha3)) round = new SnowRound(0,true);
                else return;
                page = 0;
                return;
            }
            if (!Playing)
            {
                if (enter || Input.GetKeyDown(KeyCode.Space)) page++;
                else if (Input.GetKeyDown(KeyCode.Backspace)) page--;
                return;
            }
            if(birthdayMode)
            {
                if(round.Finished && round.lives>0) return;
                if((paused || round.lives==0) && Input.GetKeyDown(KeyCode.H)) { ReturnTown(); return; }
                if(Input.GetKeyDown(KeyCode.R) || (round.lives==0 && enter)) { EnterGate(); return; }
                if(!paused && round.Rainbow) SpellInput();
                if(!paused && Input.GetKeyDown(KeyCode.B))
                {
                    if(!round.Bubble(round.first) && round.coop) round.Bubble(round.second);
                }
            }
            if (Input.GetKeyDown(KeyCode.R))
            {
                round = new SnowRound(round.wave,round.coop,round.heart);
                paused = false;
                return;
            }
            if (round.Finished)
            {
                delay -= Time.deltaTime;
                if (enter || (round.lives > 0 && round.wave % 5 != 4 && delay <= 0))
                    round = round.Next();
                return;
            }
            delay = 1.2f;
            if (Input.GetKeyDown(KeyCode.Escape)) paused = !paused;
            if (paused) return;
            if(Input.GetKeyDown(KeyCode.Alpha7) && round.Skip()) { FinishWave(); return; }
            if (Input.GetKeyDown(KeyCode.Tab)) round.Swap();
            int leftKeys = (Input.GetKey(KeyCode.D)?1:0) - (Input.GetKey(KeyCode.A)?1:0);
            int move2 = (Input.GetKey(KeyCode.RightArrow)?1:0) - (Input.GetKey(KeyCode.LeftArrow)?1:0);
            bool jump2 = Input.GetKeyDown(KeyCode.UpArrow);
            bool fire2 = Input.GetKey(KeyCode.Period);
            int move = round.heart ? move2 : leftKeys;
            bool jump = round.heart ? jump2 : Input.GetKeyDown(KeyCode.W);
            bool fire = round.heart ? fire2 : Input.GetKey(KeyCode.F);
            for (float t=Mathf.Min(Time.deltaTime,.1f); t>0; t-=.01f)
            {
                round.Tick(Mathf.Min(t,.01f),move,jump,fire,Input.GetKeyDown(KeyCode.X),
                    move2,jump2,fire2);
                jump2 = false;
                jump = false;
            }
            if(round.Finished && round.lives>0) FinishWave();
        }

        void FinishWave()
        {
            if(birthdayMode) { BirthdayWin(); return; }
            if(!round.skipped) pantry.coins+=round.Arena?100:25;
            if(round.Complete) pantry.fresh=true;
            SaveMeal();
        }

        void Paint(Rect rect, Color color, Texture2D texture = null)
        {
            GUI.color = color;
            GUI.DrawTexture(rect,texture ?? Texture2D.whiteTexture,ScaleMode.StretchToFill);
            GUI.color = Color.white;
        }
        void Dot(float x,float y,float size,Color color) =>
            Paint(new(x-size/2,y-size/2,size,size),color,disc);
        void Label(float y,string value,int size)
        {
            GUI.Label(new Rect(0,y,960,48),value,CachedLabelStyle(size,Color.white));
        }
        static readonly Color Ink = new(.08f,.12f,.28f), Ice = new(.65f,.93f,1);
        static readonly Color[] Skies = {
            new(.23f,.36f,.65f), new(.08f,.46f,.49f), new(.65f,.31f,.47f),
            new(.29f,.23f,.56f), new(.12f,.27f,.51f)
        };
        void Friend(int id,float x,float y,float size)
        {
            var rect = new Rect(x-size/2,y-size/2,size,size);
            if (id == 3)
            {
                GUI.DrawTextureWithTexCoords(rect,bosses,Cell(5));
                return;
            }
            Rect uv = id switch
            {
                0 => new Rect(.04f,.54f,.42f,.42f),
                1 => new Rect(.54f,.54f,.42f,.42f),
                2 => new Rect(.02f,.02f,.45f,.45f),
                _ => new Rect(.49f,.02f,.5f,.5f)
            };
            Color previous = GUI.color;
            if (id == 0) GUI.color = new Color(1f,.55f,.76f);
            GUI.DrawTextureWithTexCoords(rect,sketch,uv);
            GUI.color = previous;
            if(id==0 && birthdayMode && leaf<0 && size>8 && quest.step>=BirthdayQuest.Step.Trial)
                MagicHat(x,y,size);
        }
        void MagicHat(float x,float y,float size)
        {
            float scale=size/76f;
            x-=5*scale;
            y-=20*scale;
            for(int j=0;j<14;j++)
                Pill(x-(4+j)*scale,y+(j-16)*scale,(8+j*2)*scale,4*scale,new(.54f,.33f,.82f));
            Pill(x-21*scale,y-4*scale,42*scale,6*scale,new(.35f,.22f,.64f));
            Dot(x+5*scale,y-16*scale,8*scale,quest.card==1?Ice:Gold);
            float height=Time.time%3.6f<.16f?1:3;
            for(int side=-1;side<=1;side+=2)
                Pill(x+(side*4-1.5f)*scale,y-8*scale,3*scale,height*scale,Ink);
        }
        void Pill(float x,float y,float width,float height,Color color)
        {
            if(width<=height){Dot(x+width/2,y+height/2,width,color);return;}
            Dot(x+height/2,y+height/2,height,color);
            Dot(x+width-height/2,y+height/2,height,color);
            Paint(new(x+height/2,y,width-height,height),color);
        }
        void Burger(int count)
        {
            Color bread = new(1,.71f,.31f);
            if(count>=1) Pill(426,229,108,18,bread);
            if(count>=2) Pill(422,218,116,12,new(.48f,.85f,.25f));
            if(count>=3) Pill(428,207,104,12,new(1,.3f,.27f));
            if(count>=4) Pill(424,198,112,10,Color.yellow);
            if(count>=5)
            {
                Pill(426,181,108,18,new(.55f,.23f,.13f));
                Pill(426,151,108,30,bread);
                for(int i=0;i<5;i++) Dot(450+i*15,162+i%2*6,4,Color.white);
            }
        }
        void SparkRing(float x,float y,float radius,int charges)
        {
            float t=Time.time;
            Dot(x,y,2*radius,new(1,.82f,.34f,.18f));
            for(int i=0;i<52;i++){
                float a=i*2*Mathf.PI/52+t;
                Dot(x+radius*Mathf.Cos(a),y+radius*Mathf.Sin(a),radius*.135f,i%4==0?Paper:Gold);
            }
            for(int i=0;i<charges;i++){
                float a=i*2.0944f+t*1.7f;
                float px=x+radius*Mathf.Cos(a),py=y+radius*Mathf.Sin(a);
                float r=radius*(.24f+.05f*Mathf.Sin(t*6+i));
                Dot(px,py,r*2,Gold);
                for(int j=-3;j<=3;j++){
                    float d=j*r*.4f,w=r*(.95f-.22f*Mathf.Abs(j));
                    Dot(px+d,py,w,Color.white);
                    Dot(px,py+d,w,Color.white);
                }
            }
        }
        void DrawHero(SnowRound.Hero h,bool heart)
        {
            if(h==round.fallen) return;
            if(round.disguise>0){Sticker("baby",h.pos.x,h.pos.y-32,66,64);return;}
            var pos=h.pos;
            if(round.RingCharges>0) SparkRing(pos.x,pos.y-33,44,round.RingCharges);
            if(round.shield>0)
            {
                float pulse=Mathf.Sin(round.shield*18);
                Dot(pos.x,pos.y-29,78+pulse*5,new(.65f,1,1,.38f+.18f*pulse));
                for(int i=0;i<6;i++)
                {
                    float a=i*1.0472f+round.shield*4;
                    Dot(pos.x+36*Mathf.Cos(a),pos.y-29+36*Mathf.Sin(a),6,Color.white);
                }
            }
            Friend(heart?0:4,pos.x,pos.y-(heart?34:31),heart?72:76);
            if(pantry.Has(0)) Goods(0,pos.x-h.facing*18,pos.y-14,26);
        }
        void Defeat()
        {
            var h=round.fallen;
            float t=Mathf.Clamp01(1-round.deathLeft/SnowRound.DeathDuration);
            bool heart=h==round.second || round.heart;
            var origin=h.pos-Vector2.up*30;
            var tint=heart?new Color(1,.52f,.74f):Ice;
            Paint(new(0,54,960,446),new(.12f,.04f,.23f,.34f*Mathf.Sin(t*Mathf.PI)));
            if(t<.19f) Dot(origin.x,origin.y,95+410*t,new(1,.9f,.7f,.85f-t*4));
            for(int i=0;i<24;i++)
            {
                float angle=i*2.4f, distance=(110+i%5*48)*t;
                var p=origin+new Vector2(Mathf.Cos(angle)*distance,Mathf.Sin(angle)*distance+195*t*t-70*t);
                if(p.y>490 || p.y<60 || p.x<0 || p.x>960) continue;
                Dot(p.x,p.y,(9+i%4*3)*(1-t),i%3==0?Color.white:tint);
            }
            float flight=Mathf.Max(0,(t-.09f)/.91f);
            var center=origin+new Vector2(-h.facing*76*flight,600*flight*flight-435*flight);
            if(center.y<490)
            {
                var old=GUI.matrix;
                GUI.matrix=old*Around(center,-h.facing*360*flight);
                Friend(heart?0:4,center.x,center.y,78*Mathf.Min(1,(1-flight)*3));
                GUI.matrix=old;
            }
            if(round.lives>0 && t>.6f)
            {
                var spawn=round.Spawn;
                Pill(spawn.x-40,484,80,6,tint);
                Dot(spawn.x,455,(t-.6f)*190,new(.8f,1,1,.5f));
            }
            Pill(320,104,320,40,Ink);
            Label(100,round.lives==0?"마지막 목숨을 잃었어요":$"{(heart?story.partner:story.hero)}   ·   남은 목숨 {round.lives}",20);
        }
        string Team => round.coop ? "포치코 + 하트링" : round.heart ? story.partner : story.hero;
        static readonly string[] BossNames={"빵곰 대장","양상추 개굴왕","토마토 집게왕","치즈 마법사","북극 버거왕"};
        static Rect Cell(int id) => new Rect(id%2*.5f+.003f,(2-id/2)/3f+.004f,.494f,1f/3-.008f);
        void DrawBee(Vector2 b)
        {
            float x=b.x,y=b.y,t=round.time;
            if(round.SpikeWarning || round.SpikesUp)
            {
                float left=round.SpikeX-SnowRound.SpikeRadius;
                Pill(left,482,2*SnowRound.SpikeRadius,10,Ink);
                if(round.SpikeWarning)
                {
                    Pill(left,480,2*SnowRound.SpikeRadius,8,Mathf.Sin(t*21)>0?Gold:Color.red);
                    Pill(left+12,414,200,35,Ink);
                    Caption(left+12,414,200,35,"가시 조심! 위로 점프!",17,Gold);
                }
                else for(int i=0;i<8;i++)
                {
                    float cx=left+14+i*28;
                    for(int j=0;j<9;j++)
                    {
                        float w=4+2.7f*j;
                        Paint(new(cx-w/2,459+3*j,w,4),Ink);
                        if(j>0) Paint(new(cx-w/2+3,460+3*j,w-6,3),j<5?Gold:new(1,.45f,.14f));
                    }
                }
            }
            Color honey=round.flash>0?Pink:Gold;
            for(int side=-1;side<=1;side+=2)
            {
                float wing=y-17+6*Mathf.Sin(t*28);
                Dot(x+side*39,wing,44,Ink);
                Dot(x+side*39,wing,38,Ice);
                Dot(x+side*44,wing-7,13,Paper);
                for(int j=0;j<9;j++) Dot(x+side*(13+j),y-29-2*j,4,Ink);
                Dot(x+side*21,y-45,10,Ink);
            }
            Dot(x,y+17,59,Ink);
            Dot(x,y+17,52,honey);
            Pill(x-27,y+25,54,9,Ink);
            Pill(x-40,y-34,80,58,Ink);
            Pill(x-36,y-30,72,50,honey);
            for(int side=-1;side<=1;side+=2){
                Pill(x+side*15-4,y-12,8,14,Ink);
                Dot(x+side*15-1,y-9,3,Paper);
                Dot(x+side*24,y+4,10,Pink);
            }
            for(int j=-5;j<=5;j++) Dot(x+j,y+7-j*j*.12f,3,Ink);
        }
        void DrawBoss()
        {
            if(round.hp<=0) return;
            foreach(float x in round.targets)
            {
                Paint(new(x-20,94,40,396),new(1,.12f,.23f,.23f));
                Dot(x,108,26,Color.red);
                Paint(new(x-2,99,4,11),Color.white);
                Dot(x,115,4,Color.white);
            }
            foreach(var p in round.hazards)
            {
                Dot(p.x,p.y,32,Ink);
                Dot(p.x,p.y,26,new(1,.21f,.39f));
                Dot(p.x-5,p.y-5,9,Color.white);
            }
            var b=round.boss;
            float size=round.flash>0?100:116;
            GUI.color=round.flash>0?new Color(1,.48f,.5f):Color.white;
            bool shadow=birthdayMode && round.wave==24 && round.hp<=round.MaxHP/2;
            if(round.Rainbow){
                Dot(b.x,b.y,size+14,new(.13f,.07f,.21f,.48f));
                Sticker(RainbowQuest.Monsters[round.Region],b.x,b.y,size,size+6*Mathf.Sin(round.time*5));
            }
            else if(round.HoneyBee) DrawBee(b);
            else if(shadow)
            {
                Dot(b.x,b.y,128,new(.18f,.06f,.31f,.45f));
                for(int i=0;i<32;i++)
                {
                    float width=20+2*i;
                    Pill(b.x-width/2+12*Mathf.Sin(i*.11f),b.y-52+i*2,width,5,Plum);
                }
                Pill(b.x-58,b.y+5,116,36,Plum);
                Dot(b.x-15,b.y+16,10,Color.red);
                Dot(b.x+15,b.y+16,10,Color.red);
            }
            else GUI.DrawTextureWithTexCoords(new(b.x-size/2,b.y-size/2,size,size),bosses,Cell(round.Stage));
            GUI.color=Color.white;
            Pill(285,55,390,35,Ink);
            Pill(454,66,195,12,new(.28f,.22f,.38f));
            Pill(454,66,12+183f*round.hp/round.MaxHP,12,new(1,.38f,.54f));
            GUI.Label(new Rect(298,57,148,30),round.Rainbow?RainbowQuest.Bosses[round.Region]:round.HoneyBee?"꿀벌 대장":shadow?"마법 모자의 그림자":BossNames[round.Stage],
                CachedLabelStyle(17,Color.white));
        }
        void RivalArt(SnowRound.Cloud c,float x,float y,float size)
        {
            if(round.Rainbow){
                float bounce=3*Mathf.Sin(round.time*8+x*.04f);
                Dot(x,y+24,size*.45f,new(.09f,.04f,.15f,.25f));
                Sticker(RainbowQuest.Monsters[((int)c.kind+round.Region)%7],x,y+bounce,size,size-bounce);
                return;
            }
            if(c.kind==SnowRound.Rival.Cloud) { Friend(3,x,y,size); return; }
            int cell=(int)c.kind-1;
            GUI.DrawTextureWithTexCoords(new(x-size/2,y-size/2,size,size),rivals,
                new Rect(cell%2*.5f+.002f,cell<2?.502f:.002f,.496f,.496f));
        }
        void DrawTraps()
        {
            if(round.Stage>=2)
            {
                float x=round.VentX;
                Pill(x-40,486,80,10,round.VentWarning?Color.red:Ink);
                if(round.VentWarning)
                {
                    Paint(new(x-36,421,72,65),new(1,.15f,.1f,.25f));
                    for(int j=-1;j<=1;j++) Dot(x+22*j,470-8*Mathf.Sin(round.time*16),10,Color.red);
                }
                if(round.VentActive)
                    for(int j=-1;j<=1;j++)
                    {
                        float top=421+8*Mathf.Abs(j);
                        Pill(x-10+22*j,top,20,490-top,new(.1f,.37f,.74f));
                        Pill(x-7+22*j,top+2,14,484-top,Ice);
                        Dot(x-2+22*j,top+10,6,Color.white);
                    }
            }
            foreach(var b in round.bolts)
            {
                Dot(b.pos.x,b.pos.y,24,Ink);
                Dot(b.pos.x,b.pos.y,18,new(1,.35f,.17f));
                Dot(b.pos.x,b.pos.y,10,Color.yellow);
            }
        }
        void DrawBalloon()
        {
            if(round.GiftTaken || round.Finished) return;
            float x=round.BalloonX, y=round.BalloonY;
            bool popped=round.balloonHits==SnowRound.PopHits;
            if(popped)
            {
                Dot(x-7,y-12,16,Gold);
                Dot(x+7,y-12,16,Gold);
                Paint(new(x-18,y-11,36,31),Ink);
                Paint(new(x-15,y-8,30,25),Pink);
                Paint(new(x-20,y-10,40,9),Color.white);
                Paint(new(x-4,y-10,8,27),Gold);
            }
            else
            {
                for(int i=16;i<27;i++) Dot(x+2*Mathf.Sin(i*.55f),y+i,2,Ink);
                Paint(new(x-20,y-24,40,47),Ink,disc);
                Paint(new(x-17,y-21,34,41),new(1,.29f,.52f),disc);
                Dot(x-8,y-12,7,Color.white);
                Dot(x-5,y,4,Ink);
                Dot(x+5,y,4,Ink);
                for(int i=0;i<SnowRound.PopHits;i++)
                    Dot(x+(i-1)*9,y+10,6,i<round.balloonHits?Gold:Ink);
            }
            Pill(x-70,y-52,140,25,Ink);
            Caption(x-70,y-52,140,25,popped?"다가가서 줍기":$"선물 풍선  {round.balloonHits}/3",14,Gold);
        }
        void Board()
        {
            foreach(var f in round.floors)
            {
                Pill(f.x,f.y+3,f.width,f.height,Ink);
                Pill(f.x,f.y,f.width,f.height,round.Rainbow?Spectrum[round.Region]:Skies[round.Stage]);
                Pill(f.x,f.y,f.width,13,Ice);
                Pill(f.x+4,f.y,f.width-8,7,Color.white);
            }
            DrawTraps();
            DrawBoss();
            DrawBalloon();
            foreach(var c in round.clouds)
            {
                float y=round.Y(c);
                if(round.Dropping(c) && Mathf.Abs(c.x-round.Edge(c))<80)
                {
                    float bottom=490;
                    foreach(var f in round.floors)
                        if(f.y>y && round.Edge(c)>=f.xMin && round.Edge(c)<=f.xMax)
                            bottom=Mathf.Min(bottom,f.y);
                    Pill(round.Edge(c)-18,bottom-7,36,7,new(1,.32f,.2f));
                }
                if(c.trap>0)
                {
                    Dot(c.x,y-25,67,Color.white);
                    Dot(c.x,y-25,63,new(.32f,.8f,1f));
                    RivalArt(c,c.x,y-25,45);
                    Dot(c.x-14,y-44,10,Color.white);
                    Dot(c.x+20,y-12,6,Pink);
                }
                else if(c.snow==3)
                {
                    Dot(c.x,y-26,54,Ice);
                    Dot(c.x,y-28,48,Color.white);
                    RivalArt(c,c.x,y-26,36);
                    if (!c.rolling) Dot(c.x,y-63,10,Color.yellow);
                }
                else
                {
                    if(c.windup>0)
                    {
                        Dot(c.x,y-71,21,new(.85f,.1f,.15f));
                        Paint(new(c.x-2,y-79,4,10),Color.white);
                        Dot(c.x,y-65,4,Color.white);
                        for(int j=1;j<=4;j++) Dot(c.x+c.aim*(24+j*10),y-23,6,Color.red);
                    }
                    if(c.burst>0 && c.kind==SnowRound.Rival.Pepper)
                        Pill(c.x-(c.direction>0?53:0),y-26,53,10,new(1,.36f,.12f,.7f));
                    RivalArt(c,c.x,y-27,56);
                    for(int j=0;j<c.armor;j++) Dot(c.x-6+j*12,y-60,10,Color.yellow);
                    for(int i=0;i<c.snow;i++) Dot(c.x-9+i*18,y-9,22,Color.white);
                }
            }
            for(int i=0;i<round.shots.Count;i++)
            {
                var shot=round.shots[i];
                var p=shot.pos;
                float scale=Mathf.Min(1,shot.remaining/44);
                Color tint=shot.heart?new Color(1,.35f,.68f):Ice;
                Dot(p.x-shot.direction*10,p.y-22,9*scale,tint);
                Dot(p.x,p.y-22,16*scale,tint);
                Dot(p.x-2,p.y-25,6*scale,Color.white);
            }
            if(round.freeze>0)
            {
                float elapsed=3-round.freeze;
                if(round.hp>0) Dot(round.boss.x,round.boss.y,130,new(.4f,.9f,1,.5f));
                Paint(new(0,54,960,445),new(.25f,.86f,1,.08f+.25f*Mathf.Max(0,1-elapsed*2)));
                for(int i=0;i<52;i++)
                {
                    float x=(i*113+elapsed*55)%960, y=64+(i*79+elapsed*142)%420;
                    Paint(new(x-5,y,12,2),Color.white);
                    Paint(new(x,y-5,2,12),Color.white);
                }
            }
            DrawHero(round.first,round.heart);
            if(round.coop) DrawHero(round.second,true);
            if(round.Dying) Defeat();
            Paint(new(0,0,960,54),Ink);
            if(round.Rainbow) SpellHud();
            else Label(3,$"{story.places[round.Stage]}     {round.wave%5+1} / 5       {Team}  목숨 {round.lives}       부하 {round.Cleared} / 100       재료 {round.Stage} / 5",19);
            if(pantry.gloves+pantry.guards>0)
            {
                Pill(8,57,218,31,Ink);
                Caption(8,57,218,31,$"장갑 {pantry.gloves}회    보호 {pantry.guards}회",16,Color.white);
            }
            if(round.RingCharges>0){
                Pill(735,93,213,31,Ink);
                Caption(735,93,213,31,$"반짝 고리   {round.RingCharges} / 3",17,Gold);
            }
            if(round.GiftReady)
            {
                Pill(8,92,218,31,Ink);
                Caption(8,92,218,31,$"이번 판 선물  ·  {round.GiftName} 1회",15,Gold);
            }
            if(birthdayMode)
            {
                Pill(8,128,218,30,Ink);
                Caption(8,128,218,30,round.bubbleCooldown>0?$"거품  {Mathf.CeilToInt(round.bubbleCooldown)}초":"B  거품  +  눈 한 발",16,Ice);

            }
            if(round.CanSkip)
            {
                Pill(734,57,218,31,Ink);
                Caption(734,57,218,31,$"7   건너뛰기  ·  {pantry.skips}회",16,Color.yellow);
            }
            Paint(new(0,500,960,40),Ink);
            string magic=round.magic<=0?"준비 완료":$"{Mathf.CeilToInt(round.magic)}초";
            string controls = round.coop ? "포치코 A D W F     하트링 ← → ↑ ." :
                (round.heart ? "← → 이동   ↑ 점프   . 쏘기 · 굴리기" : "A D 이동   W 점프   F 쏘기 · 굴리기") + "   Tab 교대";
            Label(494,$"{controls}     X {(round.Super?"초능력":"주변 얼리기")} {magic}    Esc 쉬기    T 가게    M {(sound.Muted?"소리 켜기":"음소거")}",15);
        }
        void Book()
        {
            Paint(new(65,62,830,416),new(.09f,.12f,.28f,.94f));
            if(Kitchen) { MealPanel(); return; }
            Pill(369,61,222,5,new(1,.63f,.78f));
            if (page < 0)
            {
                if(Button(159,423,254,$"C   냉장고   {pantry.stored}개",Ice)) fridge=true;
                if(Button(425,423,376,$"S   쇼핑카페 · 내 집     {pantry.coins:N0} 코인",new(1,.76f,.8f))) OpenCafe();
                Label(76,story.title,38);
                Friend(4,375,211,152);
                Friend(0,585,211,165);
                Label(293,"눈구름 부하 100명을 막고 생일 햄버거 재료를 찾아요!",21);
                Label(332,"1   포치코 혼자         2   하트링 혼자         3   둘이서",22);
                Label(371,"포치코   A D 이동 · W 점프 · F 공격       하트링   ← → 이동 · ↑ 점프 · . 공격",17);
                return;
            }
            if (!Playing)
            {
                Label(76,page==0?story.title:"사라진 생일 햄버거",34);
                Friend(page==1?2:page==3?1:4,385,207,152);
                Friend(page==3?2:0,575,207,152);
                Label(288,story.intro[page],22);
                Label(351,$"{Team}     방패를 깨고 눈을 세 번 맞혀 굴려요!",18);
                Label(395,$"{page+1} / {story.intro.Length}       Enter / Space  다음       Backspace  이전",18);
                return;
            }
            if (paused || round.lives==0)
            {
                Friend(1,480,183,150);
                Label(275,paused?"잠깐 쉬어 가요":"쥬공록이 물약을 챙겨 왔어요. 여기서 다시 해 봐요!",23);
                if(birthdayMode && Button(282,421,280,"기록 · F5 저장 / F9 불러오기",Gold))OpenFiles(false);
                if(birthdayMode && Button(572,421,106,"O 설정",Ice))ToggleSettings();
                if(!birthdayMode && paused && Button(405,421,150,"O  설정",Ice))ToggleSettings();
                if(birthdayMode)Label(324,"H  마을로 돌아가기",17);
                Label(369,paused?"Esc  계속하기":"Enter  재도전",20);
                return;
            }
            Label(82,story.foods[round.Stage]+" 찾았다!",32);
            Burger(round.Stage+1);
            Friend(4,321,197,122);
            Friend(0,639,197,122);
            Label(294,$"하트링과 함께 {round.Cleared}명을 눈덩이로 굴렸어요!\n다음 재료는 {story.foods[round.Stage+1]}예요.",21);
            Label(395,"Enter  다음 장소로",19);
        }
        void OnGUI()
        {
            float s=Mathf.Min(Screen.width/960f,Screen.height/540f);
            var previous=GUI.matrix;
            GUI.matrix=Matrix4x4.TRS(new((Screen.width-960*s)/2,(Screen.height-540*s)/2,0),Quaternion.identity,new(s,s,1));
            if(settingsOpen){SettingsGUI();GUI.matrix=previous;return;}
            if(birthdayMode && duelMenu){DuelGUI();GUI.matrix=previous;return;}
            if(birthdayMode && files){FileGUI();GUI.matrix=previous;return;}
            if(birthdayMode && hunting && huntPaused){
                HuntGUI();
                Paint(new(0,0,960,540),new(.07f,.05f,.17f,.58f));
                Panel(210,166,540,210,Plum);Panel(210,160,540,210,Paper);
                Caption(230,180,500,52,"잠깐 쉬어 가요",28,Plum);
                Caption(230,234,500,40,"창 전환 또는 일시정지로 사냥이 멈췄어요.",17,Ink);
                if(Button(250,294,215,"Esc  계속하기",Gold))huntPaused=false;
                if(Button(495,294,215,"O  설정",Ice))ToggleSettings();
                GUI.matrix=previous;return;
            }
            if(birthdayMode && !Kitchen && !cafe && !Playing) { VillageGUI(); AudioToast(); GUI.matrix=previous; return; }
            if(cafe) { CafePanel(); AudioToast(); GUI.matrix=previous; return; }
            GUI.DrawTextureWithTexCoords(new(0,0,960,540),lands,Cell(Playing?round.Stage:5));
            for(int i=0;i<60;i++) Dot(i*137%960,(i*73+Time.time*(14+i%7))%540,2+i%4,Color.white);
            if(Playing && !Kitchen) { if(round.Rainbow) RainbowBackdrop(); Board(); }
            if(Kitchen || !Playing || paused || round.lives==0 || (round.Finished && round.wave%5==4)) Book();
            else if(!round.Dying && (round.Finished || round.time<2.4f))
            {
                Pill(240,94,480,39,Ink);
                Label(89,round.Finished?(round.skipped?"다음 구간으로 이동해요":"잘했어!   +25 코인"):round.Arena?
                    "빨간 줄을 피하고 보스에게 눈덩이를 굴려요!":
                    round.wave switch {
                        0=>"눈을 세 번 맞히고 가까이서 한 번 더 쏘면 굴러가요!",
                        1=>"스프링 토끼   ·   뛰어오를 때 밑으로 지나가요!",
                        2=>"꿀벌 대장   ·   바닥이 깜빡이면 위로 올라가요!",
                        3=>"나팔 부엉이   ·   날아오는 불꽃을 뛰어넘어요!",
                        5=>"방패 기사   ·   두 발로 방패부터 깨요!",
                        10=>"바닥이 빨개지면 얼음 기둥을 피해요!",
                        _ when round.Rainbow=>"Q로 물약을 고르고 E로 대포 발사!",
                        _=>story.places[round.Stage]+"   ·   "+story.foods[round.Stage]+" 찾기"
                    },19);
            }
            if(!Kitchen && !cafe && (!Playing || paused))
                if(Button(365,484,230,trial?"T   체험 가게 가기":"T   가게 가기",Pink)) OpenCafe();
            AudioToast();
            GUI.matrix=previous;
        }
    }
}

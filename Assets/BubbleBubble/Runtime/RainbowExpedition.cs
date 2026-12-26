using UnityEngine;

namespace BubbleBubble
{
    public partial class HeroGrowth
    {
        public int treasures, seals, charm, bond;
        public bool EquipCharm(int id){
            if(id<0 || id>12 || id>0 && (treasures & (1<<(id-1)))==0)return false;
            charm=id;return true;
        }
        public int CharmPower=>charm==0?0:1+(charm-1)%3;
    }

    public partial class RainbowHunt
    {
        public float evade, chainTime, blink, rescue;
        public int chain, bestChain;
        public bool guarded;
        public Vector2 turtle;
        public Vector2 Cache=>new(350+(wave*317%890),wave%2==0?710:180);
        public bool Claim(HeroGrowth g,Vector2 p){
            if(lesson || (g.treasures & (1<<Area))!=0 || Vector2.Distance(p,Cache)>57)return false;
            g.treasures|=1<<Area;g.shards+=3;
            if(g.charm==0)g.EquipCharm(Area+1);
            return true;
        }
        public bool Evade(CombatRole role,Vector2 direction){
            if(evade>0 || hp<=0)return false;
            if(direction.sqrMagnitude<.01f){
                int id=Nearest(hero,2000);
                direction=id<0?Vector2.right:hero-enemies[id].pos;
                if(direction.sqrMagnitude<.01f)direction=Vector2.left;
            }
            if(role!=CombatRole.Warrior){
                hero=Clamp(hero+direction.normalized*(role==CombatRole.Mage?185:125));
                walking=false;focus=-1;
            }
            shield=Mathf.Max(shield,role==CombatRole.Warrior?1.1f:.48f);
            evade=3;blink=.32f;return true;
        }
        public bool RecordHit(){
            chain=chainTime>0?chain+1:1;chainTime=1.65f;
            bestChain=Mathf.Max(bestChain,chain);
            return chain%5==0;
        }
        public bool Protect(int maxHp){
            if(guarded || hp<=0 || hp*3>maxHp)return false;
            guarded=true;rescue=2;shield=Mathf.Max(shield,2);return true;
        }
    }

    public partial class SnowApp
    {
        static readonly string[] Dodges={"방패 막기","순간이동","회피 구르기"};
        static readonly string[] Emblems={"딸기","새싹","산호","달빛","눈꽃","불꽃","모래","번개","꽃잎","구름","얼음","무지개"};
        static readonly string[] BossMoves={"빵망치 밀치기","개굴 도약","집게 끌어당기기","치즈 늪","얼음 숨결","하트 흡수","모래 밀치기","별똥 도약","덩굴 감기","구름 돌진","얼음 그물","거울 순간이동"};
        void BossImpact(RainbowHunt.Mob m){
            var h=Hunt;
            if(h.Area==1 || h.Area==7 || h.Area==9 || h.Area==11)m.pos=RainbowHunt.Clamp(m.aim);
            if(h.shield>0 || !(m.Hits(h.hero)||duo && m.Hits(h.ally)))return;
            switch(h.Area){
                case 0:case 6:
                    if(m.Hits(h.hero))h.hero=RainbowHunt.Clamp(h.hero+(h.hero-m.pos).normalized*87);
                    if(duo && m.Hits(h.ally))h.ally=RainbowHunt.Clamp(h.ally+(h.ally-m.pos).normalized*87);
                    break;
                case 2:
                    if(m.Hits(h.hero))h.hero=Vector2.MoveTowards(h.hero,m.pos,96);
                    if(duo && m.Hits(h.ally))h.ally=Vector2.MoveTowards(h.ally,m.pos,96);
                    break;
                case 5:h.mp=Mathf.Max(0,h.mp-6);break;
                case 3:case 4:case 8:case 10:h.snared=1.3f;break;
            }
        }
        void ExpeditionStep(float dt){
            var h=Hunt;
            h.chainTime-=dt;h.evade-=dt;h.blink-=dt;h.rescue-=dt;
            if(h.lesson)return;
            var goal=RainbowHunt.Clamp(h.hero+new Vector2(15,82));
            if(h.turtle==Vector2.zero)h.turtle=goal;
            h.turtle=Vector2.MoveTowards(h.turtle,goal,dt*(Stats.Speed+105));
            if(h.Protect(Stats.Health(quest.Level))){
                if(Stats.bond>=10)h.hp=Mathf.Min(Stats.Health(quest.Level),h.hp+20);
                if(Stats.bond>=25)h.mp=60;
                sound.Play("magic");hits.Add((h.hero,"꼬부이의 등껍질 방어!",Time.time,Ice));
            }
            if(h.Claim(Stats,h.hero) || duo && h.Claim(Stats,h.ally)){
                h.jump=1;sound.Play("crystal");Hint(Emblems[h.Area]+" 부적 발견!   별 조각 +3   ·   L 지도에서 장착");SaveBirthday();
            }
        }
        void ExpeditionArt(){
            var h=Hunt;
            if(h.lesson)return;
            if((Stats.treasures & 1<<h.Area)==0){
                var p=h.Cache-view;
                Dot(p.x,p.y,54,Plum);Sticker(Landmarks[h.Area],p.x,p.y,44,44);
                Caption(p.x-18,p.y-45+3*Mathf.Sin(Time.time*4),36,30,"★",24,Gold);
            }
            var t=h.turtle-view;
            var old=GUI.matrix;
            float bob=16*Mathf.Abs(Mathf.Sin(h.jump*6.28f))+3*Mathf.Abs(Mathf.Sin(Time.time*5));
            GUI.matrix=old*Matrix4x4.TRS(new Vector3(t.x,t.y-bob,0),Quaternion.identity,Vector3.one*.32f)*Matrix4x4.Translate(new Vector3(-308,-230,0));
            DrawKkobui(h.hp>Stats.Health(quest.Level)/3);
            GUI.matrix=old;
            if(h.rescue>0)Dot(t.x,t.y,58,new(.3f,.84f,1,.35f));
            if(Stats.charm>0){
                var p=h.hero-view;
                Dot(p.x+31,p.y-29,25,Plum);Sticker(Landmarks[Stats.charm-1],p.x+31,p.y-29,20,20);
            }
        }
        void FieldHud(){
            var h=Hunt;
            if(h.lesson)return;
            int role=(int)Stats.Role(leadHeart);
            Pill(10,442,203,30,Plum);
            Caption(10,442,203,30,h.evade>0?$"Shift   {h.evade:F1}초":"Shift   "+Dodges[role],15,Ice);
            if(Button(861,159,90,"C 캠프",Ice)){h.camp=true;return;}
            Pill(10,406,203,29,Plum);
            Caption(10,406,203,29,h.charge>=5?"Z  "+FinishNames[role]:$"필살기   {h.charge} / 5",15,Gold);
            if(h.Roaming && h.Complete){
                Pill(716,441,231,31,Plum);
                Caption(716,441,231,31,$"다시 등장   {Mathf.CeilToInt(18-h.restock)}초",16,Paper);
            }
            if(h.chainTime>0 && h.chain>=2){
                Pill(12,212,134,31,Plum);
                Caption(12,212,134,31,$"{h.chain} 연속 공격",16,Gold);
            }
            if(h.Boss){
                var m=h.enemies[h.enemies.Count-1];
                if(m.hp>0){
                    Pill(335,403,350,28,Plum);
                    Caption(335,403,350,28,$"{BossMoves[h.Area]}   ·   {m.Phase+1}단계",15,Gold);
                }
            }
            if((Stats.treasures & 1<<h.Area)==0){
                var p=h.Cache;
                Caption(700+p.x*.088f,4+p.y*.087f,20,22,"★",16,Gold);
            }
            if(h.Complete && h.hp>0){
                Pill(280,357,400,35,Plum);
                Caption(280,357,400,35,$"꼬부이와 성공!   최고 {h.bestChain}연타   ·   P 기념사진",16,Paper);
            }
        }
    }
}

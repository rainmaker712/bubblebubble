using System.Collections.Generic;
using UnityEngine;

namespace BubbleBubble
{
    public enum CombatRole { Warrior, Mage, Archer }

    public static class CombatRules
    {
        public static int Element(int spell)=>spell switch{0 or 2=>0,1 or 3=>1,4 or 5=>2,_=>-1};
        public static float Match(int spell,int area){
            int element=Element(spell);
            if(area<5 || element<0)return 1;
            return ((element-(area-5)+9)%3) switch{0=>1.5f,1=>.7f,_=>1f};
        }
        public static float Reach(CombatRole role)=>role==CombatRole.Warrior?122:role==CombatRole.Mage?258:330;
        public static float Pace(CombatRole role)=>role==CombatRole.Warrior?1:role==CombatRole.Mage?1.36f:.65f;
        public static bool Covers(CombatRole role,bool skill,Vector2 origin,Vector2 aim,Vector2 enemy)
        {
            Vector2 ray=aim-origin, delta=enemy-origin;
            var dir=ray.sqrMagnitude<.01f?Vector2.right:ray.normalized;
            if(role==CombatRole.Warrior)
                return skill?delta.magnitude<=182:delta.magnitude<=122 && Vector2.Dot(dir,delta.normalized)>=.35f;
            if(role==CombatRole.Mage)return Vector2.Distance(aim,enemy)<=(skill?158:86);
            float along=Vector2.Dot(dir,delta);
            return skill && along>=0 && along<=420 && (delta-along*dir).sqrMagnitude<=42*42;
        }
    }

    public partial class SnowApp
    {
        static readonly string[] Roles={"전사","마법사","궁수"};
        static readonly string[] Moves={"방패 회전베기","별빛 폭발 · 치유","관통 사격"};
        static readonly string[] Tactics={"앞쪽을 넓게 베어요","적 주변까지 터져요","멀리서 빠르게 쏴요"};
        readonly List<(CombatRole role,bool heart,bool skill,Vector2 start,Vector2 end,float time)> strokes=new();
        void ChooseRole(bool heart,int index)
        {
            if((int)Stats.Role(heart)==index)return;
            if(heart)Stats.heartRole=index+1;else Stats.heroRole=index+1;
            sound.Play("select");SaveBirthday();
            if(hunting)Hint(Roles[index]+"  ·  "+Tactics[index]+"    "+Moves[index]);
        }
        void FieldAction(Vector2 pos,bool heart,bool right,bool basic,bool special)
        {
            var h=Hunt;
            var role=Stats.Role(heart);
            int k=(int)role;
            float reach=CombatRules.Reach(role);
            bool cast=special && h.mp>=12 && (right?h.ability2:h.ability1)<=0;
            if(!cast && (!basic || (right?h.attack2:h.attack1)>0))return;
            float range=cast && k==2?420:cast && k==0?182:reach;
            int id=right?-1:h.focus;
            if(id<0 || h.enemies[id].hp<=0 || Vector2.Distance(pos,h.enemies[id].pos)>range){
                if(!right && h.focus>=0 && !cast)return;
                id=h.Nearest(pos,range+.01f);
            }
            if(id<0 && (!cast || k==2)){
                if(cast)Hint("화살이 닿는 곳에 적이 없어요.");
                return;
            }
            Vector2 aim=id<0?pos:h.enemies[id].pos;
            int rank=k==0?Stats.knight:k==1?Stats.mage:Stats.archer;
            int power=Stats.Attack(quest.Level)+(h.boost>0?6:0);
            if(cast){
                if(right)h.ability2=3;else h.ability1=3;
                h.mp-=12;
                if(k==0)h.shield=Mathf.Max(h.shield,1.6f);
                if(k==1)h.hp=Mathf.Min(Stats.Health(quest.Level),h.hp+18+rank*3);
                hits.Add((pos,Moves[k],Time.time,k==1?Pink:Gold));
            }else{
                float delay=Stats.Interval*CombatRules.Pace(role);
                if(right)h.attack2=delay;else h.attack1=delay;
            }
            strokes.Add((role,heart,cast,pos,aim,Time.time));
            sound.Play(k==0?cast?"crystal":"kick":k==1?cast?"magic":"heart":cast?"gate":"shot");
            for(int i=0;i<h.enemies.Count;i++){
                var m=h.enemies[i];
                if(m.hp<=0 || (i!=id && !CombatRules.Covers(role,cast,pos,aim,m.pos)))continue;
                if(cast)m.stun=Mathf.Max(m.stun,m.boss?.12f:(k==1?1.35f:.5f)+(quest.Job>=16?.4f:0));
                bool combo=m.combo>0 && m.lastHero!=(heart?2:1);
                m.lastHero=heart?2:1;m.combo=1.2f;
                if(combo)hits.Add((m.pos+Vector2.up*26,"★ 합동",Time.time,Gold));
                if(!m.boss && m.telegraph<=0 && k==0)m.pos=RainbowHunt.Clamp(m.pos+(m.pos-pos).normalized*(cast?18:4));
                float scale=cast?(k==2?2.25f:1.65f):k==0?1.32f:k==1?1.39f:.68f;
                if(!cast && k==1 && i!=id)scale*=.65f;
                if(combo)scale*=1.25f;
                if(m.recovery>0)scale*=1.2f;
                hitPause=Mathf.Max(hitPause,cast || combo?.095f:.034f);
                if(cast && m.boss)shake=.16f;
                DamageField(m,Mathf.Max(1,Mathf.RoundToInt((power+rank)*scale)+(cast?rank*3+12:0)));
            }
        }
        static Vector2 Turn(Vector2 d,float angle)=>new(d.x*Mathf.Cos(angle)-d.y*Mathf.Sin(angle),d.x*Mathf.Sin(angle)+d.y*Mathf.Cos(angle));
        void WeaponLine(Vector2 a,Vector2 b,float width,Color c){
            var matrix=GUI.matrix;
            GUIUtility.RotateAroundPivot(Vector2.SignedAngle(Vector2.right,b-a),a);
            Paint(new(a.x,a.y-width/2,(b-a).magnitude,width),c);
            GUI.matrix=matrix;
        }
        void HeldWeapon(Vector2 center,bool heart,bool battle){
            var role=Stats.Role(heart);
            Vector2 dir=new(.6f,-.8f);
            float draw=0;
            bool active=false;
            if(battle){
                for(int i=strokes.Count-1;i>=0;i--){
                    var s=strokes[i];
                    float t=(Time.time-s.time)/.32f;
                    if(s.heart!=heart || s.role!=role || t>1)continue;
                    dir=(s.end-s.start).normalized;
                    if(dir.sqrMagnitude<.01f)dir=Vector2.right;
                    if(role==CombatRole.Warrior)dir=Turn(dir,s.skill?t*6.28f:t*2.42f-1.21f);
                    if(role==CombatRole.Archer)draw=Mathf.Clamp01(1-Mathf.Abs(t-.22f)*5);
                    active=true;break;
                }
            }
            if(role==CombatRole.Archer && !active)dir=Vector2.right;
            var n=new Vector2(-dir.y,dir.x);
            var hand=center+(active?dir*27:new Vector2(26,9));
            Vector2 P(float x,float y=0)=>hand+dir*x+n*y;
            void Trim(Vector2 a,Vector2 b,float w,Color c){
                WeaponLine(a,b,w+3,Ink);WeaponLine(a,b,w,c);
            }
            if(role==CombatRole.Warrior){
                Trim(P(-10),P(12),6,Plum);
                Trim(P(9),P(45),11,Ice);
                Trim(P(43,-5),P(56),3,Ice);Trim(P(43,5),P(56),3,Ice);
                WeaponLine(P(10),P(52),4,Color.white);
                Trim(P(12,-13),P(12,13),5,Gold);
                Dot(P(12).x,P(12).y,8,Pink);
            }else if(role==CombatRole.Mage){
                Trim(P(-20),P(37),6,Plum);
                Trim(P(25,-7),P(25,7),4,Gold);
                for(int i=0;i<5;i++){
                    var a=Turn(dir,i*1.256637f);
                    Trim(P(41),P(41)+a*14,6,Gold);
                }
                Dot(P(41).x,P(41).y,12,Pink);
                Dot(P(41).x,P(41).y,6,Paper);
            }else{
                for(int sign=-1;sign<=1;sign+=2){
                    Trim(P(2),P(-4,19*sign),5,Gold);
                    Trim(P(-4,19*sign),P(-17,31*sign),4,Gold);
                    WeaponLine(P(-17,31*sign),P(-17-12*draw),2,Ink);
                }
                if(!active || draw>0)Arrow(P(23-12*draw),dir,false);
            }
        }
        void Arrow(Vector2 head,Vector2 d,bool skill){
            Vector2 n=new(-d.y,d.x);
            WeaponLine(head-d*48,head,6,Ink);WeaponLine(head-d*48,head,3,Gold);
            for(int j=-1;j<=1;j+=2){
                WeaponLine(head,head-d*13+n*8*j,7,Ink);
                WeaponLine(head,head-d*13+n*8*j,4,skill?Ice:Paper);
                WeaponLine(head-d*36,head-d*46+n*6*j,5,Pink);
            }
        }
        void CombatEffects(){
            strokes.RemoveAll(s=>Time.time-s.time>.32f);
            foreach(var s in strokes){
                float t=Mathf.Clamp01((Time.time-s.time)/.32f);
                Vector2 a=s.start-view,b=s.end-view,d=(b-a).normalized;
                if(d.sqrMagnitude<.01f)d=Vector2.right;
                if(s.role==CombatRole.Warrior){
                    float angle=s.skill?6.28f*t:2.42f*t-1.21f;
                    float len=s.skill?165:105;
                    for(int i=0;i<12;i++){
                        float arc=angle-i*.07f;
                        WeaponLine(a+Turn(d,arc)*len,a+Turn(d,arc-.08f)*len,13-i,i<4?Paper:Ice);
                    }
                }else if(s.role==CombatRole.Mage){
                    if(t<.36f)WeaponLine(a+d*68,b,5,Pink);
                    for(int i=0;i<10;i++){
                        float angle=i*Mathf.PI/5+t;
                        float radius=(s.skill?158:86)*Mathf.Min(1,t*2);
                        Vector2 p=b+Turn(d,angle)*radius;
                        WeaponLine(p,b+Turn(d,angle+.62832f)*radius,4,Pink);
                        if(i%2==0)WeaponLine(p,b+Turn(d,angle+2.51327f)*radius,3,Gold);
                    }
                }else if(t>.22f){
                    Vector2 head=Vector2.Lerp(a+d*42,s.skill?a+d*420:b,(t-.22f)/.78f);
                    if(s.skill)WeaponLine(a,head,12,new Color(.4f,1,.85f,.45f));
                    Arrow(head,d,s.skill);
                }
            }
        }
    }
}

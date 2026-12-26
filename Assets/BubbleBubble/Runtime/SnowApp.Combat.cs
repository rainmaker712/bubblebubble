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
            int power=Stats.Attack(quest.Level)+(R.FieldTrait==2?4:0)+Stats.WeaponAttack+(h.boost>0?6:0);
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
            bool critical=id>=0 && h.RecordHit();
            if(id>=0)h.charge=Mathf.Min(5,h.charge+1);
            if(critical){
                sound.Play("crystal");hits.Add((aim+Vector2.up*48,"★ 치명타!",Time.time,Gold));
                if(Stats.CharmPower==2)h.mp=Mathf.Min(60,h.mp+7);
                if(Stats.CharmPower==3)h.hp=Mathf.Min(Stats.Health(quest.Level),h.hp+9);
            }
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
                if(m.boss && h.Area==11 && m.telegraph>0)scale*=k==h.mirrorRole?.7f:1.5f;
                if(k==1 && (Stats.seals&8)!=0)scale*=1.2f;
                if(critical && (Stats.seals&1024)!=0 && !m.boss)m.stun=1;
                if(critical && (Stats.seals&32)!=0)h.hp=Mathf.Min(Stats.Health(quest.Level),h.hp+6);
                if(m.boss && h.Area==1)scale*=m.recovery>0?1.5f:.8f;
                if(combo)scale*=1.25f;
                if(critical)scale*=1.5f;
                if(Stats.weaponCard==m.kind+1)scale*=1.25f;
                if(m.recovery>0)scale*=1.2f;
                hitPause=Mathf.Max(hitPause,cast || combo?.095f:.034f);
                if(cast && m.boss)shake=.16f;
                DamageField(m,Mathf.Max(1,Mathf.RoundToInt((power+rank)*scale)+(cast?rank*3+12:0)),critical);
            }
        }
        static Vector2 Turn(Vector2 d,float angle)=>new(d.x*Mathf.Cos(angle)-d.y*Mathf.Sin(angle),d.x*Mathf.Sin(angle)+d.y*Mathf.Cos(angle));
        // Compose in the 960x540 design space before applying screen scale and letterboxing.
        static Matrix4x4 Around(Vector2 pivot,float degrees){
            return Matrix4x4.TRS(pivot,Quaternion.Euler(0,0,degrees),Vector3.one)*Matrix4x4.Translate(-pivot);
        }
        void WeaponLine(Vector2 a,Vector2 b,float width,Color c){
            var matrix=GUI.matrix;
            GUI.matrix=matrix*Around(a,Vector2.SignedAngle(Vector2.right,b-a));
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
            // Heart already carries a hand-drawn wand. Keep its silhouette at rest.
            if(heart && role==CombatRole.Mage && !active)return;
            if(heart && !active)dir.x=-dir.x;
            if(role==CombatRole.Archer && !active)dir=heart?Vector2.left:Vector2.right;
            var hand=center+(active?dir*24:new Vector2(heart?-20:20,12));
            if(role==CombatRole.Archer){
                if(!active)hand+=dir*12;
                var normal=new Vector2(-dir.y,dir.x);
                var notch=hand-dir*(17+10*draw);
                for(int sign=-1;sign<=1;sign+=2)
                    WeaponLine(hand-dir*17+normal*(31*sign),notch,1.6f,Ink);
                if(draw>0)Arrow(notch+dir*47,dir,false);
            }
            if(Stats.Tier>0){
                Color glow=Stats.Tier switch{1=>new(.45f,1,.55f),2=>Ice,3=>new(.8f,.48f,1),_=>Gold};
                for(int j=0;j<Stats.Tier;j++)Dot(hand.x+dir.x*(7+j*9),hand.y+dir.y*(7+j*9),9,glow);
            }
            WeaponArt((int)role,hand,dir);
        }
        static readonly string[] WeaponNames={"iceblade","starwand","leafbow","feather"};
        readonly Texture2D[] weaponArt=new Texture2D[4];
        void WeaponArt(int id,Vector2 grip,Vector2 direction){
            if(!weaponArt[id])weaponArt[id]=Resources.Load<Texture2D>("Snow/"+WeaponNames[id]);
            var matrix=GUI.matrix;
            GUI.matrix=matrix*Around(grip,Vector2.SignedAngle(Vector2.right,direction));
            GUI.DrawTexture(new Rect(grip.x-32,grip.y-48,96,96),weaponArt[id]);
            GUI.matrix=matrix;
        }
        void Arrow(Vector2 head,Vector2 d,bool skill){
            WeaponArt(3,head-d*24,d);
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
                    if(s.skill){
                        var bolt=b+new Vector2(20,-128);
                        for(int j=1;j<=6;j++){
                            var next=b+new Vector2(j==6?0:12*(j%2==0?1:-1),-128+j*21);
                            WeaponLine(bolt,next,6,Gold);bolt=next;
                        }
                    }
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
                    if(s.skill)foreach(int side in new[]{-1,1}){
                        var ray=Turn(d,side*.12f);
                        Arrow(a+ray*(head-a).magnitude,ray,true);
                    }
                }
            }
        }
    }
}

using UnityEngine;
using System.Collections.Generic;
using Ch=BubbleBubble.RainbowQuest.Chapter;
using H=BubbleBubble.RainbowHunt;
using Step=BubbleBubble.BirthdayQuest.Step;

namespace BubbleBubble
{
    public partial class SnowApp
    {
        bool hunting,growthOpen,atlas;
        float stepA,stepB;
        RainbowHunt Hunt=>quest.hunt;
        HeroGrowth Stats=>quest.growth;
        Vector2 view;
        readonly List<(Vector2 point,string text,float start,Color color)> hits=new();
        string AreaName(int wave)=>wave<25?story.places[wave/5]:RainbowQuest.Places[wave/5-5];
        void OpenHunt(bool training=false,bool restart=false,int destinationWave=-1)
        {
            bool sequel=quest.step==Step.Done;
            int wave=sequel?25+R.cleared:quest.wave;
            if(training){
                wave=R.chapter==Ch.Home?practiceWave:0;
                if(destinationWave>=0)wave=destinationWave;
                if(restart && quest.hasHunt)wave=Hunt.wave;
            }
            selectedArea=-1;
            quest.SwitchField(wave,training,restart);
            atlas=skills=false;stepA=stepB=0;
            if(!training && !sequel && quest.fieldWins<=quest.Meals)quest.OpenPath();
            if(duo)leadHeart=false;
            hunting=true;field=growthOpen=navigating=false;desk=Desk.Town;hits.Clear();tipTime=0;
            sound.Play("gate");SaveBirthday();
        }
        void LeaveHunt()
        {
            hunting=growthOpen=false;
            if(quest.step==Step.Done)desk=Desk.Story;
            SaveBirthday();
        }
        void FinishHunt()
        {
            if(!Hunt.Victory || Hunt.hp<=0)return;
            Hunt.Loot(quest,Hunt.hero,3000);
            quest.hasHunt=hunting=false;
            if(Hunt.practice){LeaveHunt();Hint("자유 사냥 완료! 경험치와 재료를 챙겼어요.");return;}
            if(Hunt.wave<25){
                // Both the field route and the platform route claim the same quest once.
                round=quest.Enter(duo,leadHeart);
                int wave=Hunt.wave;
                if(wave%5==4){BirthdayWin();return;}
                if(quest.Clear(wave,false))OpenHunt();
            }else{
                if(!R.Win(Hunt.wave)){LeaveHunt();return;}
                quest.experience+=40;quest.practice+=20;
                if(Hunt.Boss){
                    quest.breadUsed=false;
                    OpenDesk(Desk.Story);Hint(AreaName(Hunt.wave)+" 완료!   "+RainbowQuest.Spells[R.Colors-1]+" 물약 획득");
                }else OpenHunt();
            }
        }
        void DamageField(H.Mob m,int damage)
        {
            int before=quest.Level,job=quest.Job;
            if(m.hp<=0)return;
            hits.Add((m.pos,"−"+damage,Time.time,Gold));
            if(!Hunt.Strike(quest,m,damage))return;
            if(quest.Job>=16 && job<16) {sound.Play("promote");Hint("두 번째 전직! 서리 기사와 별빛 마법사가 됐어요.");}
            if(before!=quest.Level || job!=quest.Job){
                Hunt.hp=Stats.Health(quest.Level);Hunt.mp=60;
                if(job>=16 || quest.Job<16)Hint($"레벨 업!   BASE {quest.Level}   JOB {quest.Job}    K로 성장하기");
                sound.Play("promote");
            }else sound.Play(m.boss?"win":"coin");
            hits.Add((m.pos+Vector2.up*24,m.boss?"+80 EXP   +45 JOB":"+18 EXP   +9 JOB",Time.time,Ice));
            SaveBirthday();
        }
        void FieldAction(Vector2 pos,bool heart,bool right,bool basic,bool special)
        {
            var h=Hunt;
            float reach=heart?232:152;
            int id=!right && h.focus>=0?h.focus:h.Nearest(pos,reach);
            if(special && h.mp>=12 && (right?h.ability2:h.ability1)<=0){
                if(right)h.ability2=3;else h.ability1=3;
                h.mp-=12;
                if(heart)h.hp=Mathf.Min(Stats.Health(quest.Level),h.hp+18+Stats.mage*3);
                else h.shield=1.6f;
                foreach(var m in h.enemies)if(m.hp>0 && (m.pos-pos).magnitude<248){
                    m.stun=(heart?1.4f:.7f)+(quest.Job>=16?1:0);
                    DamageField(m,Stats.Attack(quest.Level)+(heart?Stats.mage:Stats.knight)*4+14);
                }
                sound.Play("magic");
                hits.Add((pos,heart?"하트 치유":"눈꽃 베기",Time.time,heart?Pink:Ice));
                return;
            }
            if(!basic || id<0 || (right?h.attack2:h.attack1)>0)return;
            var target=h.enemies[id];
            if(target.hp<=0 || (target.pos-pos).magnitude>reach)return;
            if(right)h.attack2=Stats.Interval;else h.attack1=Stats.Interval;
            sound.Play(heart?"heart":"shot");
            DamageField(target,Stats.Attack(quest.Level)+(heart?Stats.mage:Stats.knight)+(h.boost>0?6:0));
        }
        void HuntPotion()
        {
            var h=Hunt;
            if(h.wave<25 && R.chapter<Ch.Journey)return;
            if(Input.GetKeyDown(KeyCode.Q)){
                do{R.spell=(R.spell+1)%10;}while(!R.Knows(R.spell));
            }
            if(!Input.GetKeyDown(KeyCode.E)||h.spellDelay>0||!R.Knows(R.spell))return;
            int id=R.spell;
            h.spellDelay=10;sound.Play("magic");
            if(id==0||id==7||id==9)h.hp=Mathf.Min(Stats.Health(quest.Level),h.hp+(id==0?45:85));
            if(id==3||id==6||id==9)h.shield=6;
            if(id==6)h.disguise=6;
            if(id==4)h.flight=9;
            if(id==8){h.shield=2;h.mp=60;}
            foreach(var m in h.enemies){
                if(id==1||id==5||id==9)m.stun=id==1?3:5;
                if(id==8){m.telegraph=0;m.reload=1.6f;}
                if(id==2||id==9)DamageField(m,id==2?48:110);
            }
            Hint(RainbowQuest.Spells[id]+" 물약 발사!");
        }
        void HuntUpdate()
        {
            var h=Hunt;
            bool Key(KeyCode k)=>Input.GetKeyDown(k);
            if(Key(KeyCode.L)){growthOpen=atlas=!(growthOpen && atlas);atlasTab=0;return;}
            if(Key(KeyCode.K)){growthOpen=atlas || !growthOpen;atlas=false;return;}
            if(Key(KeyCode.Escape)){if(growthOpen)growthOpen=false;else LeaveHunt();return;}
            if(growthOpen)return;
            if(h.hp<=0){if(Key(KeyCode.R))OpenHunt(h.practice,true);return;}
            if(!duo && Key(KeyCode.Tab)){leadHeart=!leadHeart;h.focus=-1;}
            if(Key(KeyCode.X) && R.Has(5) && h.boost<=0){
                h.hp=Mathf.Min(Stats.Health(quest.Level),h.hp+35);
                h.boost=12;sound.Play("pop");Hint("젤리 회복! 12초 동안 공격력 +6");
            }
            float dt=Mathf.Min(.06f,Time.deltaTime);
            h.attack1-=dt;h.attack2-=dt;h.ability1-=dt;h.ability2-=dt;h.shield-=dt;h.flight-=dt;
            h.disguise-=dt;h.spellDelay-=dt;h.regen+=dt;h.boost-=dt;
            if(h.regen>=1){h.mp=Mathf.Min(60,h.mp+(R.Has(4)?6:3));h.regen=0;}
            Vector2 d=Walk(false)+(duo?Vector2.zero:Walk(true));
            var oldA=h.hero;var oldB=h.ally;
            float stride=dt*(Stats.Speed+(R.Has(7)?22:0))*(h.flight>0?1.7f:1);
            if(d.sqrMagnitude>0){h.walking=false;h.focus=-1;h.hero=H.Clamp(h.hero+d.normalized*stride);}
            if(h.focus>=0){
                var m=h.enemies[h.focus];
                if(m.hp<=0)h.focus=-1;
                else if((m.pos-h.hero).magnitude>(leadHeart?209:135))h.hero=Vector2.MoveTowards(h.hero,m.pos,stride);
            }else if(h.walking)h.hero=Vector2.MoveTowards(h.hero,h.end,stride);
            if(duo){
                h.ally=H.Clamp(h.ally+Walk(true).normalized*stride);
                var gap=h.ally-h.hero;
                if(Mathf.Abs(gap.x)>780 || Mathf.Abs(gap.y)>340){
                    var mid=(h.hero+h.ally)/2;
                    gap.x=Mathf.Clamp(gap.x,-780,780);gap.y=Mathf.Clamp(gap.y,-340,340);
                    h.hero=mid-gap*.5f;h.ally=mid+gap*.5f;
                }
            }
            else if((h.ally-h.hero).magnitude>72)h.ally=Vector2.MoveTowards(h.ally,h.hero,stride*1.1f);
            stepA=AdvanceStride(stepA,oldA,h.hero);
            stepB=AdvanceStride(stepB,oldB,h.ally);
            HuntPotion();
            FieldAction(h.hero,leadHeart,false,h.focus>=0||Input.GetKey(KeyCode.F)||Input.GetKey(KeyCode.Space),Key(KeyCode.G));
            if(duo)FieldAction(h.ally,true,true,Input.GetKey(KeyCode.Period),Key(KeyCode.Slash));
            foreach(var m in h.enemies){
                m.flash-=dt;m.stun-=dt;
                if(m.hp<=0 || m.stun>0)continue;
                Vector2 prey=duo&&(m.pos-h.ally).sqrMagnitude<(m.pos-h.hero).sqrMagnitude?h.ally:h.hero;
                float dist=(prey-m.pos).magnitude;

                if(m.telegraph>0){
                    m.telegraph-=dt;
                    if(m.telegraph<=0 && h.shield<=0 && (m.Hits(h.hero) || duo&&m.Hits(h.ally))){
                        int hit=Stats.Incoming(h.Area,m.boss);
                        h.hp=Mathf.Max(0,h.hp-hit);h.shield=.57f;sound.Play("hurt");
                        hits.Add((m.Hits(h.hero)?h.hero:h.ally,"−"+hit,Time.time,Pink));
                    }
                    continue;
                }
                m.reload-=dt;
                if(dist>(m.boss?505:305))continue;
                if(dist>(m.boss?188:m.kind%2==1?151:68))m.pos=Vector2.MoveTowards(m.pos,prey,dt*(48+m.kind*6));
                else if(m.reload<=0){
                    m.WindUp(prey,h.Area,Stats);
                    if(m.boss)sound.Play(m.pattern==3?"danger":"warn");
                }
            }
            if(h.Loot(quest,h.hero,R.following && R.hunger<3?175:80) | (duo && h.Loot(quest,h.ally,80))){
                sound.Play("drop"+(Stats.shards%3));SaveBirthday();
            }
            if(h.hp>0 && h.Victory && (Key(KeyCode.Return)||(h.hero-H.Exit).magnitude<65))FinishHunt();
        }
    }
}

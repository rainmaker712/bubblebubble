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
        bool basicQueued,secondBasic;
        float stepA,stepB,hitPause,shake,skillQueue,secondQueue,potionQueue,fade;
        static readonly string[] Elements={"불꽃","숲","물결"};
        bool ShakeOn=>PlayerPrefs.GetInt("Rainbow.Shake",0)==1;
        RainbowHunt Hunt=>quest.hunt;
        HeroGrowth Stats=>quest.growth;
        Vector2 view;
        readonly List<(Vector2 point,string text,float start,Color color)> hits=new();
        string AreaName(int wave)=>wave<25?story.places[wave/5]:RainbowQuest.Places[wave/5-5];
        bool WeaponLesson=>Hunt.practice && quest.step==Step.Trial;
        void OpenStoryHunt()=>EnterField(true,false,quest.StoryWave,true);
        void OpenHunt(bool training=false,bool restart=false,int destinationWave=-1)
            =>EnterField(training,restart,destinationWave,false);
        void EnterField(bool training,bool restart,int destinationWave,bool mission)
        {
            if(restart && quest.hasHunt)mission=Hunt.storyId!=0;
            if(mission)destinationWave=quest.StoryWave;
            bool sequel=quest.step==Step.Done;
            int wave=sequel?25+R.cleared:quest.wave;
            if(training){
                wave=R.chapter==Ch.Home?practiceWave:0;
                if(destinationWave>=0)wave=destinationWave;
                if(restart && quest.hasHunt)wave=Hunt.wave;
            }
            photoOpen=false;selectedArea=-1;basicQueued=secondBasic=false;hitPause=shake=skillQueue=secondQueue=potionQueue=0;fade=.24f;
            bool lesson=training && quest.step==Step.Trial;
            if(lesson)wave=0;
            quest.SwitchField(wave,training,restart || lesson && (!quest.hasHunt || !Hunt.lesson),mission?quest.StoryId:0);
            if(lesson && !Hunt.lesson)Hunt.SetupLesson();
            Hunt.camp=false;atlas=skills=false;stepA=stepB=0;
            if(!training && !sequel && quest.fieldWins<=quest.Meals)quest.OpenPath();
            if(duo)leadHeart=false;
            hunting=true;field=growthOpen=navigating=false;desk=Desk.Town;hits.Clear();strokes.Clear();tipTime=0;
            if(lesson)Hint("구름 분신을 클릭해요!   1 검   2 지팡이   3 활   G 기술");
            else if(!restart && !Hunt.Complete){
                string goal=mission?quest.StoryGoal:training?"자유 사냥":wave<25?story.foods[wave/5]+" 찾기":RainbowQuest.Spells[wave/5-5]+" 빛 되찾기";
                string task=Hunt.Floor switch{
                    1=>"★ 정예 몬스터를 잡아 카드를 모아요",
                    2 or 3=>"발판 → 열쇠 → 출구 순서로 길을 열어요",
                    4=>"보스전! 하트 샘에서 한 번 회복할 수 있어요",
                    _=>Tactics[(int)Stats.Role(leadHeart)]
                };
                Hint(goal+"   ·   "+task);
            }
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
            if(!Hunt.Complete || Hunt.hp<=0)return;
            Hunt.Loot(quest,Hunt.hero,3000);
            if(!Hunt.lesson){
                if(Hunt.storyId!=0 || !Hunt.practice)Stats.bond=Mathf.Min(83,Stats.bond+1);
                if(Hunt.Boss)Stats.seals|=1<<(Hunt.Strawberry?5:Hunt.Area);
            }
            if(Hunt.storyId!=0){
                if(!quest.CompleteStory()){LeaveHunt();return;}
                hunting=growthOpen=false;
                if(quest.step==Step.Done)NextPage();
                else if(quest.step==Step.Gather){Hint("봉인을 풀었어요! 세 방울을 찾아요.");SaveBirthday();}
                else Pass(quest.step);
                return;
            }
            quest.hasHunt=hunting=false;
            if(WeaponLesson){
                Pass(Step.Trial);LeaveHunt();Hint("훈련 성공! 쥬공록에게 돌아가서 첫 전직을 해요.");return;
            }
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
        void DamageField(H.Mob m,int damage,bool critical=false)
        {
            int before=quest.Level,job=quest.Job;
            if(m.hp<=0)return;
            hits.Add((m.pos,(critical?"★ −":"−")+damage,Time.time,Gold));
            int oldCards=Stats.cards;
            if(!Hunt.Strike(quest,m,damage))return;
            if(m.boss){
                Hunt.slow=.55f;Hunt.chest=m.pos;Hunt.chestOpen=false;
                Stats.seals|=1<<Hunt.Area;
                if(Stats.EarnWeapon(Hunt.Area))hits.Add((m.pos+Vector2.up*85,HeroGrowth.Grades[Stats.Tier]+" 무기!",Time.time,Gold));
            }
            if(oldCards!=Stats.cards)hits.Add((m.pos+Vector2.up*53,Traits[m.kind]+" 카드 획득!",Time.time,Gold));
            if(quest.Job>=16 && job<16) {sound.Play("promote");Hint("직업 숙련! 세 직업 모두 기술로 적을 더 오래 붙잡아요.");}
            if(before!=quest.Level || job!=quest.Job){
                Hunt.hp=Stats.Health(quest.Level);Hunt.mp=60;
                if(job>=16 || quest.Job<16)Hint($"레벨 업!   BASE {quest.Level}   JOB {quest.Job}    K로 성장하기");
                sound.Play("promote");
            }else sound.Play(m.boss?"win":"coin");
            hits.Add((m.pos+Vector2.up*24,m.boss?"+80 EXP   +45 JOB":"+18 EXP   +9 JOB",Time.time,Ice));
            SaveBirthday();
        }
        void HuntPotion()
        {
            var h=Hunt;
            if(h.wave<25 && R.chapter<Ch.Journey)return;
            if(Input.GetKeyDown(KeyCode.Q)){
                do{R.spell=(R.spell+1)%10;}while(!R.Knows(R.spell));
            }
            if(potionQueue<=0||h.spellDelay>0||!R.Knows(R.spell))return;
            potionQueue=0;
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
                float mult=CombatRules.Match(id,h.Area);
                if((id==2||id==9||h.Area>=5 && id<6) && m.hp>0){
                    if(mult>1){hitPause=.12f;hits.Add((m.pos+Vector2.up*26,"★ 약점!",Time.time,Gold));}
                    DamageField(m,Mathf.RoundToInt((id==9?110:id==2?48:32)*mult));
                }
            }
            Hint(RainbowQuest.Spells[id]+" 물약 발사!");
        }
        void HuntUpdate()
        {
            var h=Hunt;
            bool Key(KeyCode k)=>Input.GetKeyDown(k);
            if(huntPaused){if(Key(KeyCode.Escape)||Key(KeyCode.Return)||Key(KeyCode.Space))huntPaused=false;return;}
            if(h.camp){
                if(Key(KeyCode.C)||Key(KeyCode.Escape))h.camp=false;
                return;
            }
            if(photoOpen){
                if(Key(KeyCode.Escape)||Key(KeyCode.P))photoOpen=false;
                return;
            }
            if(Key(KeyCode.L)){growthOpen=atlas=!(growthOpen && atlas);atlasTab=0;return;}
            if(Key(KeyCode.K)){growthOpen=atlas || !growthOpen;atlas=false;return;}
            if(Key(KeyCode.Escape)){if(growthOpen)growthOpen=false;else LeaveHunt();return;}
            if(growthOpen)return;
            if(h.hp<=0){if(Key(KeyCode.R))OpenHunt(h.practice,true);return;}
            if(!h.lesson && Key(KeyCode.C)){h.camp=true;return;}
            if(Key(KeyCode.Z))Ultimate();
            if(Key(KeyCode.LeftControl) && h.mp>=4){h.mp-=4;h.sprint=1.8f;}
            if(!h.lesson && h.Complete && Key(KeyCode.P)){photoOpen=true;photoMessage="";return;}
            if(Key(KeyCode.LeftShift) && h.Evade(Stats.Role(leadHeart),Walk(false))){
                sound.Play("gate");hits.Add((h.hero,Dodges[(int)Stats.Role(leadHeart)],Time.time,Ice));
            }
            if(!duo && Key(KeyCode.Tab)){leadHeart=!leadHeart;Hint(Roles[(int)Stats.Role(leadHeart)]+"  ·  "+Tactics[(int)Stats.Role(leadHeart)]);}
            for(int i=0;i<3;i++){
                if(Key((KeyCode)((int)KeyCode.Alpha1+i)))ChooseRole(leadHeart,i);
                if(duo && Key((KeyCode)((int)KeyCode.Alpha7+i)))ChooseRole(true,i);
            }
            if(Key(KeyCode.X) && R.Has(5) && h.boost<=0){
                h.hp=Mathf.Min(Stats.Health(quest.Level),h.hp+35);
                h.boost=12;sound.Play("pop");Hint("젤리 회복! 12초 동안 공격력 +6");
            }
            TickCombat(Mathf.Min(.06f,Time.deltaTime),Walk(false)+(duo?Vector2.zero:Walk(true)),
                Input.GetKey(KeyCode.F)||Input.GetKey(KeyCode.Space),Key(KeyCode.G));
            if(h.hp>0 && h.Complete && (Key(KeyCode.Return)||(h.hero-H.Exit).magnitude<65))FinishHunt();
        }
        void TickCombat(float dt,Vector2 d,bool attack,bool skill)
        {
            var h=Hunt;
            if(h.webTime>0){
                h.webTime-=dt;
                if((h.hero-h.web).magnitude<96)h.snared=.3f;
                if(attack && h.Area==10 && (h.hero-h.web).magnitude<155){
                    h.webTime=0;h.snared=0;hits.Add((h.web,"거미줄 제거!",Time.time,Gold));
                }
            }
            if(h.slow>0){h.slow-=dt;dt*=.36f;}
            h.sprint-=dt;
            if(h.OpenChest(Stats)){sound.Play("crystal");h.jump=1;Hint("보물상자! 별 조각 +2");SaveBirthday();}
            h.dayTime+=dt;h.flourish-=dt;h.flinch-=dt;h.jump-=dt;
            if(h.Roaming && h.Complete){
                h.restock+=dt;
                if(h.restock>=18){
                    foreach(var mob in h.enemies){
                        mob.hp=mob.max;mob.pos=mob.home;mob.telegraph=mob.stun=0;mob.reload=1;
                    }
                    h.drops.RemoveAll(drop=>drop.collected);h.restock=0;
                    Hint("숲에 몬스터들이 다시 나타났어요!");
                }
            }
            fade=Mathf.Max(0,fade-dt);shake=Mathf.Max(0,shake-dt);
            if(skill)skillQueue=.15f;
            if(duo && Input.GetKeyDown(KeyCode.Slash))secondQueue=.15f;
            if(Input.GetKeyDown(KeyCode.E))potionQueue=.15f;
            if(hitPause>0){
                basicQueued|=attack;secondBasic|=duo && Input.GetKey(KeyCode.Period);
                hitPause-=dt;return;
            }
            h.attack1-=dt;h.attack2-=dt;h.ability1-=dt;h.ability2-=dt;h.shield-=dt;h.flight-=dt;
            h.disguise-=dt;h.spellDelay-=dt;h.regen+=dt;h.boost-=dt;
            if(h.regen>=1){if(R.FieldTrait==0)h.hp=Mathf.Min(Stats.Health(quest.Level),h.hp+2);h.mp=Mathf.Min(60,h.mp+((R.Has(4)?6:3)+(CloudSet?1:0)));h.regen=0;}

            var oldA=h.hero;var oldB=h.ally;
            float stride=dt*(Stats.Speed+(R.FieldTrait==1?24:0)+(Stats.CardSet?24:0)+(R.Has(7)?22:0))*(h.flight>0?1.7f:h.sprint>0?1.42f:1);
            h.snared-=dt;
            float allyStride=stride*h.Terrain(h.ally)*(h.snared>0?.68f:1);
            stride*=h.Terrain(h.hero)*(h.snared>0?.68f:1);
            if(d.sqrMagnitude>0){h.walking=false;h.focus=-1;h.hero=H.Clamp(h.hero+d.normalized*stride);}
            if(h.focus>=0){
                var m=h.enemies[h.focus];
                if(m.hp<=0)h.focus=-1;
                else if((m.pos-h.hero).magnitude>CombatRules.Reach(Stats.Role(leadHeart))-9)h.hero=Vector2.MoveTowards(h.hero,m.pos,stride);
            }else if(h.walking)h.hero=Vector2.MoveTowards(h.hero,h.end,stride);
            if(duo){
                h.ally=H.Clamp(h.ally+Walk(true).normalized*allyStride);
                var gap=h.ally-h.hero;
                if(Mathf.Abs(gap.x)>780 || Mathf.Abs(gap.y)>340){
                    var mid=(h.hero+h.ally)/2;
                    gap.x=Mathf.Clamp(gap.x,-780,780);gap.y=Mathf.Clamp(gap.y,-340,340);
                    h.hero=mid-gap*.5f;h.ally=mid+gap*.5f;
                }
            }
            else if((h.ally-h.hero).magnitude>72)h.ally=Vector2.MoveTowards(h.ally,h.hero,stride*1.1f);
            if(h.hero!=oldA)h.facing=(h.hero-oldA).normalized;
            if(!h.lesson && h.Gather(Stats)){
                if(h.Fish)R.fish++;
                h.jump=1;Hint("수집 성공! C로 캠프에서 건네주세요.");sound.Play("coin");SaveBirthday();
            }
            stepA=AdvanceStride(stepA,oldA,h.hero);
            stepB=AdvanceStride(stepB,oldB,h.ally);
            ExpeditionStep(dt);
            DungeonStep(duo);
            HuntPotion();
            FieldAction(h.hero,leadHeart,false,h.focus>=0||attack||basicQueued,skillQueue>0);
            if(duo)FieldAction(h.ally,true,true,secondBasic||Input.GetKey(KeyCode.Period),secondQueue>0);
            basicQueued=secondBasic=false;
            skillQueue=h.ability1>2.9f?0:skillQueue-dt;
            secondQueue=h.ability2>2.9f?0:secondQueue-dt;
            potionQueue-=dt;
            int Tile(Vector2 p)=>Mathf.Clamp((int)(p.x/256),0,5)+6*Mathf.Clamp((int)(p.y/216),0,3);
            h.explored|=1<<Tile(h.hero);
            if(duo)h.explored|=1<<Tile(h.ally);
            foreach(var m in h.enemies){
                m.flash-=dt;m.stun-=dt;m.combo-=dt;m.recovery-=dt;
                if(m.hp<=0 || m.stun>0 || WeaponLesson)continue;
                MonsterSupport(m,dt);
                Vector2 prey=duo&&(m.pos-h.ally).sqrMagnitude<(m.pos-h.hero).sqrMagnitude?h.ally:h.hero;
                float dist=(prey-m.pos).magnitude;

                if(m.telegraph>0){
                    m.telegraph-=dt;
                    bool connects=m.telegraph<=0 && h.shield<=0 && (m.Hits(h.hero) || duo && m.Hits(h.ally));
                    if(m.telegraph<=0){
                        m.recovery=.6f;m.reload=Mathf.Max(.6f,m.reload);
                        if(m.boss){
                            shake=.13f;
                            if(h.Area==3 || h.Area==10){h.web=m.aim;h.webTime=3.5f;}
                            BossImpact(m);
                        }
                        else if(m.kind==6)m.pos=m.aim;
                        if(!connects && h.shield<=0 && (h.hero-m.aim).magnitude<270){
                            hits.Add((h.hero,"쏙!",Time.time,Ice));h.shield=Mathf.Max(.18f,h.shield);
                        }
                    }
                    if(connects){
                        h.flinch=.25f;h.chainTime=0;
                        int hit=Stats.Incoming(h.Area,m.boss);
                        if(m.elite)hit=Mathf.RoundToInt(hit*1.25f);
                        if(h.storyId!=0)hit=Mathf.Min(hit,Stats.Health(quest.Level)/(m.boss?9:16));
                        if(Stats.ribbonCard==m.kind+1)hit=Mathf.Max(1,Mathf.RoundToInt(hit*.75f));
                        if(!m.boss && m.kind==4)m.hp=Mathf.Min(m.max,m.hp+hit/2);
                        if(!m.boss && m.kind==5){h.snared=1.8f;Hint("거미줄! 잠시 이동이 느려져요.");}
                        h.hp=Mathf.Max(0,h.hp-hit);h.shield=.57f;sound.Play("hurt");
                        hits.Add((m.Hits(h.hero)?h.hero:h.ally,"−"+hit,Time.time,Pink));
                    }
                    continue;
                }
                m.reload-=dt;
                if(dist>(m.boss?505:Stats.difficulty==2?425:335) && m.hp==m.max){
                    if(!m.boss)m.pos=H.Clamp(Vector2.MoveTowards(m.pos,m.home+Turn(Vector2.right,h.dayTime*.65f+m.kind)*55,dt*42));
                    continue;
                }
                if(dist>(m.boss?345:m.kind==1?300:m.kind==2 || m.kind==6?245:m.kind%2==1?168:68))m.pos=Vector2.MoveTowards(m.pos,prey,dt*(m.kind==0?105:54+m.kind*6)*(Stats.difficulty==2?1.18f:1));
                else if(m.reload<=0){
                    m.WindUp(prey,h.Area,Stats);
                    if(m.boss && h.Area==11){
                        h.mirrorRole=(int)Stats.Role(leadHeart);Hint("거울 귀신이 따라 해요! 다른 무기로 바꾸면 피해 1.5배");
                    }
                    if(m.boss)sound.Play(m.pattern==3?"danger":"warn");
                }
            }
            if((!h.lesson && h.Loot(quest,h.turtle,70)) | h.Loot(quest,h.hero,R.following && R.hunger<3?195:90+Mathf.Min(60,Stats.bond*3)) | (duo && h.Loot(quest,h.ally,80))){
                sound.Play("drop"+(Stats.shards%3));SaveBirthday();
            }
        }
    }
}

using UnityEngine;
using H=BubbleBubble.RainbowHunt;

namespace BubbleBubble
{
    public partial class SnowApp
    {
        void GrowthGUI()
        {
            if(atlas){AtlasGUI();return;}
            Paint(new(0,0,960,540),new(.09f,.06f,.22f,.69f));
            Panel(66,40,828,465,Plum);Panel(66,34,828,465,Paper);
            if(Button(678,42,196,"L 지도 · 의뢰 · 장비",Gold)){atlas=true;return;}
            Caption(80,46,575,44,$"모험 수첩    ·    BASE {quest.Level}     JOB {quest.Job}     처치 {Stats.hunts}마리",22,Ink);
            Panel(89,100,326,246,new(1,.89f,.77f));
            Friend(4,176,173,119);Friend(0,328,173,113);
            Caption(94,225,316,42,quest.Job>=16?"서리 기사        별빛 마법사":quest.step>=BirthdayQuest.Step.Travel?"눈꽃 기사        하트 마법사":"견습 모험가     견습 마법사",19,Ink);
            Caption(91,268,322,76,$"공격 {Stats.Attack(quest.Level)}   체력 {Stats.Health(quest.Level)}   이동 {Stats.Speed}\n마법 무기 +{Stats.gear}     별 조각 {Stats.shards}개\n{Stats.GiftName}",17,Plum);
            if(Button(92,363,319,Stats.gear>=10?"무기 강화 완료":$"무기 강화   ·   조각 {Stats.gear+3}개",Gold)){
                if(Stats.Forge()){sound.Play("promote");SaveBirthday();}
                else Hint("몬스터가 떨어뜨린 별 조각을 주워요.");
            }
            Caption(430,90,435,36,$"능력치 {Stats.Points(quest.Level)}점    ·    직업 별 {Stats.Stars(quest.Job)}개",18,Plum);
            string[] rows={ $"힘   {Stats.power}   ·   공격 +2",$"민첩   {Stats.agility}   ·   공격 속도 증가",$"체력   {Stats.vitality}   ·   최대 HP +14",$"눈꽃 베기   {Stats.knight}   ·   범위 공격",$"하트 치유   {Stats.mage}   ·   회복과 공격" };
            for(int i=0;i<5;i++){
                int y=135+55*i;
                Caption(427,y,325,42,rows[i],17,Ink);
                if(Button(758,y,94,i<3?"+ 1":"+ 별",i<3?Ice:Pink)){
                    if(Stats.Spend(i,quest.Level,quest.Job)){if(i==2 && quest.hasHunt && Hunt.hp>0)Hunt.hp+=14;sound.Play("select");SaveBirthday();}
                    else Hint(i<3?"BASE 레벨을 올려 주세요.":"JOB 레벨을 올려 주세요.");
                }
            }
            if(Button(101,433,223,"무료 재분배",Pink)){
                Stats.power=Stats.agility=Stats.vitality=Stats.knight=Stats.mage=0;
                if(quest.hasHunt)Hunt.hp=Mathf.Min(Hunt.hp,Stats.Health(quest.Level));SaveBirthday();
            }
            if(Button(340,433,237,"저장 · 불러오기",Ice))OpenFiles(false);
            if(Button(594,433,254,hunting?"K    사냥으로":"K    마을로",Gold))growthOpen=skills=false;
            ModeButton(432,365,418);
        }
        void ModeButton(int x,int y,int width){
            if(Button(x,y,width,"난이도  ·  "+Stats.Mode+"   ›",Ice)){
                Stats.difficulty=(Stats.difficulty+1)%3;SaveBirthday();
            }
        }
        void Meter(float x,float y,float w,float ratio,Color c){
            Pill(x,y,w,8,Ink);
            if(ratio>0)Pill(x,y,Mathf.Max(5,w*Mathf.Clamp01(ratio)),8,c);
        }
        void HuntGUI()
        {
            var h=Hunt;
            var center=duo?(h.hero+h.ally)/2:h.hero;
            view=new(Mathf.Clamp(center.x-480,0,576),Mathf.Clamp(center.y-270,0,324));
            Paint(new(-view.x,-view.y,1536,864),Color.white,meadow);
            Color tint=Spectrum[(h.Area+2)%7];tint.a=.21f;Paint(new(0,0,960,540),tint);
            {
                var decor=Landmarks[h.Area];
                for(int i=0;i<8;i++){
                    float x=136+i*178-view.x,y=(i%2==0?126:796)-view.y;
                    Sticker(decor,x,y,125,171);
                }
            }
            var door=H.Exit-view;
            Dot(door.x,door.y,88,h.Victory?Gold:Plum);
            Sticker("key",door.x,door.y,58,75);
            foreach(var d in h.drops)if(!d.collected){
                var pos=d.pos-view;
                Dot(pos.x,pos.y,33,Gold);Caption(pos.x-21,pos.y-20,42,40,"★",21,Plum);
            }
            foreach(var m in h.enemies)if(m.hp>0 && m.telegraph>0){
                for(int j=0;j<m.Spots;j++){
                var spot=m.Spot(j)-view;
                float radius=m.Radius;
                Dot(spot.x,spot.y,radius*2,new(1,.08f,.18f,.28f));
                Dot(spot.x,spot.y,radius*2*Mathf.Clamp01(1-m.telegraph/Mathf.Max(.01f,m.duration>0?m.duration:1f)),new(1,.18f,.22f,.37f));
                Caption(spot.x-20,spot.y-22,40,44,"!",29,Color.white);
                }
            }
            if(h.Boss && !growthOpen){
                var boss=h.enemies[h.enemies.Count-1];
                if(boss.hp>0){
                    Pill(335,433,350,35,Plum);
                    string action=boss.telegraph>0?boss.pattern switch{
                        1=>"가로 공격  ·  위아래로 피하세요",
                        2=>"세로 공격  ·  옆으로 피하세요",
                        3=>"십자 공격  ·  대각선으로 피하세요",
                        _=>"큰 원 밖으로 이동하세요"
                    }:boss.hp*2<=boss.max?"보스가 화났어요!":"보스 체력";
                    Caption(337,431,346,29,action,15,Paper);
                    Meter(351,456,318,(float)boss.hp/boss.max,Gold);
                }
            }
            for(int i=0;i<h.enemies.Count;i++){
                var m=h.enemies[i];if(m.hp<=0)continue;
                var p=m.pos-view;
                float size=m.boss?108:64;
                if(i==h.focus)Dot(p.x,p.y,size+18,Gold);
                Dot(p.x,p.y+size*.4f,size*.52f,new(.12f,.07f,.23f,.28f));
                if(m.flash>0)Dot(p.x,p.y,size+7,Pink);
                if(m.stun>0)Dot(p.x,p.y,size+16,Ice);
                if(h.Area<5 && m.boss)GUI.DrawTextureWithTexCoords(new(p.x-size/2,p.y-size/2,size,size),bosses,Cell(h.Area));
                else Sticker(RainbowQuest.Monsters[m.kind],p.x,p.y+3*Mathf.Sin(Time.time*4+i),size,size);
                Meter(p.x-size/2,p.y-size*.6f-5,size,(float)m.hp/m.max,m.boss?Gold:Pink);
                if(i==h.focus || m.boss){
                    Pill(p.x-59,p.y-size*.6f-34,118,25,Plum);
                    Caption(p.x-59,p.y-size*.6f-34,118,25,$"Lv.{1+h.Area*3}  HP {m.hp}",14,Paper);
                }
            }
            void Avatar(Vector2 pos,bool heart,float timer,float phase,float cooldown){
                var p=pos-view;
                if(h.shield>0)Dot(p.x,p.y,88,new(.6f,.96f,1,.52f));
                if(h.disguise>0)Sticker("baby",p.x,p.y,76,76);
                else {
                    float swing=Mathf.Clamp01((timer-Stats.Interval+.2f)*5);
                    TownHero(p+Vector2.up*(h.flight>0?5:30),heart,phase,swing);
                    if(Stats.accessory>0)Sticker(RelicArt[Stats.accessory],p.x+29,p.y+18,25,25);
                    if(cooldown>2.55f){
                        float t=(3-cooldown)/.45f;
                        for(int n=0;n<14;n++){
                            float a=n*2*Mathf.PI/14+t;
                            Dot(p.x+Mathf.Cos(a)*248*t,p.y+Mathf.Sin(a)*248*t,15-10*t,heart?Pink:Ice);
                        }
                    }
                }
                if(timer>Stats.Interval-.18f){
                    int id=h.Nearest(pos,244);
                    if(id>=0){
                        var orb=Vector2.Lerp(p,h.enemies[id].pos-view,(Stats.Interval-timer)/.18f);
                        Dot(orb.x,orb.y,19,heart?Pink:Ice);Dot(orb.x-3,orb.y-3,7,Color.white);
                    }
                }
            }
            Avatar(h.hero,leadHeart,h.attack1,stepA,h.ability1);Avatar(h.ally,!leadHeart,h.attack2,stepB,h.ability2);
            if(R.following)Sticker("kitty",h.hero.x-view.x+47,h.hero.y-view.y+32,56,42);
            if(h.walking && (h.hero-h.end).magnitude>6)Dot(h.end.x-view.x,h.end.y-view.y,15,Gold);
            hits.RemoveAll(a=>Time.time-a.start>1);
            foreach(var fx in hits){
                var p=fx.point-view-Vector2.up*(42+46*(Time.time-fx.start));
                Caption(p.x-125,p.y+2,250,34,fx.text,18,Ink);Caption(p.x-125,p.y,250,34,fx.text,18,fx.color);
            }
            Panel(9,9,312,87,Plum);
            Caption(12,12,304,31,$"HP {h.hp} / {Stats.Health(quest.Level)}      MP {h.mp} / 60",16,Paper);
            Meter(24,46,170,(float)h.hp/Stats.Health(quest.Level),Pink);Meter(201,46,103,h.mp/60f,Ice);
            Caption(13,57,300,29,$"BASE {quest.Level}   {quest.experience%100}%       JOB {quest.Job}   {quest.practice%60}/60",15,Gold);
            Panel(332,9,359,72,Plum);
            Caption(333,11,357,33,(h.practice?"자유 사냥":AreaName(h.wave))+"    "+(h.wave%5+1)+" / 5",18,Paper);
            Caption(333,43,357,31,h.Victory?"사냥 완료!":(h.Boss?(h.Area>=5?RainbowQuest.Bosses[h.Area-5]:BossNames[h.Area]):"귀신 퇴치")+"   ·   "+h.Left+"마리 남음",16,Gold);
            Panel(703,9,149,88,new(.10f,.07f,.22f,.85f));
            void Pin(Vector2 p,Color c)=>Dot(710+p.x*.088f,15+p.y*.087f,8,c);
            foreach(var m in h.enemies)if(m.hp>0)Pin(m.pos,Pink);
            Pin(H.Exit,Gold);Pin(h.hero,Color.white);if(duo)Pin(h.ally,Ice);
            if(!growthOpen){
                if(Button(861,10,90,"K 성장",Gold)){atlas=false;growthOpen=true;return;}
                if(Button(861,110,90,"L 지도",Ice)){atlas=growthOpen=true;atlasTab=0;return;}
                if(Button(861,60,90,"귀환",Paper)){LeaveHunt();return;}
                if(h.ability1>0 || h.mp<12){
                    Pill(11,174,155,28,Plum);
                    Caption(11,174,155,28,h.ability1>0?$"G   {h.ability1:F1}초":"G   MP 12 필요",15,Ice);
                }
                if(R.Has(5)){Pill(9,142,164,27,Plum);Caption(9,142,164,27,h.boost>0?$"젤리 {Mathf.CeilToInt(h.boost)}초":"X   젤리 회복",15,Gold);}
                if(h.hp<=0){
                    Panel(255,184,450,164,Plum);Caption(269,202,420,47,"잠시 쉬고 다시 도전해요!",23,Paper);
                    if(Button(326,271,308,"R   다시 도전",Gold))OpenHunt(h.practice,true);
                }else if(h.Victory && Button(331,399,298,h.practice?"사냥 마치기":h.Boss?"보상 받기":"Enter    다음 구역",Gold)){FinishHunt();return;}
                if(h.wave>=25 || R.chapter>=RainbowQuest.Chapter.Journey){
                    Pill(9,102,312,32,Plum);
                    Caption(9,102,312,32,$"Q  {RainbowQuest.Spells[R.spell]}    E  "+(h.spellDelay>0?$"{Mathf.CeilToInt(h.spellDelay)}초":"대포 발사"),16,Paper);
                }
                Panel(10,480,940,50,Plum);
                Caption(13,482,934,46,duo?"포치코  WASD · F · G       하트링  방향키 · 마침표 · /       F5 저장   F9 불러오기":
                    "클릭 이동 · 자동 공격     WASD 이동    F 공격    G 직업 기술    Tab 교대    F5 저장    F9 불러오기",16,Paper);
                var e=Event.current;
                if(e.type==EventType.MouseDown && e.button==0 && e.mousePosition.y<480 && h.hp>0){
                    Vector2 click=e.mousePosition;
                    if(click.x>=703 && click.x<853 && click.y<98)click=new((click.x-710)/.088f,(click.y-15)/.087f);
                    else click+=view;
                    h.end=H.Clamp(click);h.focus=h.Nearest(click,54);h.walking=h.focus<0;e.Use();
                }
            }else GrowthGUI();
            if(tipTime>Time.time){Pill(184,99,592,39,Plum);Caption(184,99,592,39,tip,17,Gold);}
        }
    }
}

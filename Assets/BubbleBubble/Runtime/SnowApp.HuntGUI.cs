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
            Panel(66,40,828,490,Plum);Panel(66,34,828,490,Paper);
            if(Button(678,42,196,"L 지도 · 의뢰 · 장비",Gold)){atlas=true;return;}
            Caption(80,46,575,44,$"모험 수첩    ·    BASE {quest.Level}     JOB {quest.Job}     처치 {Stats.hunts}마리",22,Ink);
            Panel(89,100,326,246,new(1,.89f,.77f));
            for(int i=0;i<2;i++){
                int x=95+158*i;
                int role=(int)Stats.Role(i==1);
                Friend(i==1?0:4,x+64,145,78);
                HeldWeapon(new(x+64,145),i==1,false);
                Caption(x,181,150,30,i==0?"포치코":"하트링",16,Ink);
                if(Button(x,214,150,Roles[role]+"  ›",i==0?Ice:Pink))ChooseRole(i==1,(role+1)%3);
            }
            Caption(91,268,322,76,$"공격 {Stats.Attack(quest.Level)+Stats.WeaponAttack}   체력 {Stats.Health(quest.Level)}   이동 {Stats.Speed}\n{HeroGrowth.Grades[Stats.Tier]} +{Stats.gear}     별 조각 {Stats.shards}개\n{Stats.GiftName}",17,Plum);
            if(Button(92,363,319,Stats.gear>=10?"무기 강화 완료":$"무기 강화   ·   조각 {Stats.gear+3}개",Gold)){
                if(Stats.Forge()){sound.Play("promote");SaveBirthday();}
                else Hint("몬스터가 떨어뜨린 별 조각을 주워요.");
            }
            Caption(430,90,435,36,$"능력치 {Stats.Points(quest.Level)}점    ·    직업 별 {Stats.Stars(quest.Job)}개",18,Plum);
            string[] rows={ $"힘   {Stats.power}   ·   공격 +2",$"민첩   {Stats.agility}   ·   공격 속도 증가",$"체력   {Stats.vitality}   ·   최대 HP +14",$"회전베기   {Stats.knight}   ·   방어와 공격",$"별빛 폭발   {Stats.mage}   ·   회복과 공격",$"관통 사격   {Stats.archer}   ·   직선 공격" };
            for(int i=0;i<rows.Length;i++){
                int y=124+48*i;
                Caption(427,y,325,42,rows[i],17,Ink);
                if(Button(758,y,94,i<3?"+ 1":"+ 별",i<3?Ice:Pink)){
                    if(Stats.Spend(i,quest.Level,quest.Job)){if(i==2 && quest.hasHunt && Hunt.hp>0)Hunt.hp+=14;sound.Play("select");SaveBirthday();}
                    else Hint(i<3?"BASE 레벨을 올려 주세요.":"JOB 레벨을 올려 주세요.");
                }
            }
            ModeButton(432,414,418);
            if(Button(101,465,223,"무료 재분배",Pink)){
                Stats.power=Stats.agility=Stats.vitality=Stats.knight=Stats.mage=Stats.archer=0;
                if(quest.hasHunt)Hunt.hp=Mathf.Min(Hunt.hp,Stats.Health(quest.Level));SaveBirthday();
            }
            if(Button(340,465,237,"저장 · 불러오기",Ice))OpenFiles(false);
            if(Button(594,465,254,hunting?"K    사냥으로":"K    마을로",Gold))growthOpen=skills=false;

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
            var desired=new Vector2(Mathf.Clamp(center.x-480,0,576),Mathf.Clamp(center.y-270,0,324));
            if(fade>.17f || (view-desired).sqrMagnitude>300*300)view=desired;
            else if(Event.current.type==EventType.Repaint)view=Vector2.Lerp(view,desired,1-Mathf.Exp(-12*Time.deltaTime));
            var smoothView=view;
            if(shake>0 && ShakeOn && !growthOpen)view+=new Vector2(Mathf.Sin(Time.time*127),Mathf.Cos(Time.time*91))*20*shake;
            GUI.BeginGroup(new Rect(0,0,960,540));
            Paint(new(-view.x,-view.y,1536,864),Color.white,meadow);
            Color tint=Spectrum[(h.Area+2)%7];tint.a=.21f;Paint(new(0,0,960,540),tint);
            // Landmarks in front of the party fade as the party passes behind.
            void Scenery(bool foreground){
                for(int i=0;i<5;i++){
                    var anchor=new Vector2(225+i*251,240+(h.Area*79+i*177)%460);
                    if((anchor.y>h.hero.y)!=foreground)continue;
                    var p=anchor-view;
                    var saved=GUI.color;
                    GUI.color=new Color(1,1,1,(anchor-h.hero).magnitude<145 || (anchor-h.ally).magnitude<145?.24f:.74f);
                    Sticker(i==2?"house":"tree",p.x,p.y-39,83,90);
                    GUI.color=saved;
                }
            }
            for(int i=0;i<4;i++){
                float x=140+i*414-view.x,y=(i%2==0?146:750)-view.y;
                if(y>138 && y<426)Sticker(Landmarks[h.Area],x,y,64,68);
            }
            DungeonGround();Landscape();Scenery(false);
            ExpeditionArt();
            var door=H.Exit-view;
            Dot(door.x,door.y,88,h.Complete?Gold:Plum);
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
                        4=>"대각선 공격  ·  옆으로 피하세요",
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
                float size=(m.boss?108:m.elite?84:64)*(m.telegraph>0?.87f:m.recovery>.48f?1.11f:1);
                if(m.recovery>0)Caption(p.x-38,p.y+size*.48f,76,27,"빈틈!",16,Ink);
                if(m.boss && h.Area==1 && m.recovery<=0)Dot(p.x,p.y,size+15,new(.42f,.91f,.41f,.68f));
                if(m.elite)Dot(p.x,p.y,size+10,Gold);
                if(i==h.focus)Dot(p.x,p.y,size+18,Gold);
                Dot(p.x,p.y+size*.4f,size*.52f,new(.12f,.07f,.23f,.28f));
                if(m.flash>0)Dot(p.x,p.y,size+7,Pink);
                if(m.stun>0)Dot(p.x,p.y,size+16,Ice);
                if(WeaponLesson)RivalArt(new SnowRound.Cloud(),p.x,p.y,60);
                else if(h.Strawberry && m.boss){
                    var color=GUI.color;
                    if(m.telegraph>0){
                        GUI.color=new Color(1,1,1,.6f);
                        foreach(int side in new[]{-1,1})GUI.DrawTexture(new(p.x+side*112-54,p.y-54,108,108),ghost,ScaleMode.ScaleToFit);
                    }
                    GUI.DrawTexture(new(p.x-54,p.y-54,108,108),ghost,ScaleMode.ScaleToFit);
                    GUI.color=color;
                }
                else if(m.boss && h.Area==11 && m.telegraph>0)Friend(leadHeart?0:4,p.x,p.y,size);
                else if(h.Area<5 && m.boss)GUI.DrawTextureWithTexCoords(new(p.x-size/2,p.y-size/2,size,size),bosses,Cell(h.Area));
                else Sticker(RainbowQuest.Monsters[m.kind],p.x,p.y+3*Mathf.Sin(Time.time*4+i),size,size);
                if(m.flash>.135f)Dot(p.x,p.y,size*.91f,new(1,1,1,.48f));
                Meter(p.x-size/2,p.y-size*.6f-5,size,(float)m.hp/m.max,m.boss?Gold:Pink);
                if(i==h.focus || m.boss || m.elite){
                    Pill(p.x-59,p.y-size*.6f-34,118,25,Plum);
                    Caption(p.x-59,p.y-size*.6f-34,118,25,m.boss?$"Lv.{1+h.Area*3}  HP {m.hp}":(m.elite?"★ ":"")+Traits[m.kind]+" "+m.hp,14,Paper);
                }
            }
            void Avatar(Vector2 pos,bool heart,float timer,float phase){
                var p=pos-view;
                if(h.shield>0)Dot(p.x,p.y,88,new(.6f,.96f,1,.52f));
                if(h.disguise>0)Sticker("baby",p.x,p.y,76,76);
                else {
                    float swing=Mathf.Clamp01((timer-Stats.Interval*CombatRules.Pace(Stats.Role(heart))+.2f)*5);
                    var transformBefore=GUI.matrix;
                    if(h.blink>0 && heart==leadHeart){
                        float t=1-h.blink/.32f;
                        if(Stats.Role(heart)==CombatRole.Archer)GUI.matrix*=Around(p,t*360);
                        else Dot(p.x,p.y,92+36*t,new(.65f,.9f,1,.5f*(1-t)));
                    }
                    if(heart==leadHeart){
                        var dir=h.facing;
                        if(h.focus>=0 && h.focus<h.enemies.Count)dir=(h.enemies[h.focus].pos-pos).normalized;
                        float angle=Mathf.Round(Mathf.Atan2(dir.y,dir.x)*4/Mathf.PI)*Mathf.PI/4;
                        dir=new Vector2(Mathf.Cos(angle),Mathf.Sin(angle));
                        p+=dir*4;
                        float lean=h.hp<=0?80:h.flinch>0?-14:dir.x*(4+swing*13);
                        GUI.matrix*=Around(p,lean);
                        p+=dir*(swing*11);
                    }
                    if(h.sprint>0 && heart==leadHeart)for(int j=0;j<3;j++)Dot(p.x-h.facing.x*(24+12*j),p.y+28-h.facing.y*12*j,8-j*2,Paper);
                    TownHero(p+Vector2.up*(h.flight>0?5:30),heart,phase,swing);
                    GUI.matrix=transformBefore;
                    if(Stats.accessory>0)Sticker(RelicArt[Stats.accessory],p.x-29,p.y+18,25,25);
                }
            }
            Avatar(h.hero,leadHeart,h.attack1,stepA);Avatar(h.ally,!leadHeart,h.attack2,stepB);
            Scenery(true);CombatEffects();JourneyEffects();
            void Ring(Vector2 p,float left){
                if(left<=0)return;
                for(int j=0;j<12;j++){
                    float a=j*Mathf.PI/6;
                    Dot(p.x-view.x+35*Mathf.Sin(a),p.y-view.y+31-9*Mathf.Cos(a),5,j<12-left*4?Ice:Plum);
                }
            }
            Ring(h.hero,h.ability1);if(duo)Ring(h.ally,h.ability2);
            if(R.following)Sticker("kitty",h.hero.x-view.x+47,h.hero.y-view.y+32,56,42);
            if(h.walking && (h.hero-h.end).magnitude>6)Dot(h.end.x-view.x,h.end.y-view.y,15,Gold);
            hits.RemoveAll(a=>Time.time-a.start>1);
            foreach(var fx in hits){
                var p=fx.point-view-Vector2.up*(42+46*(Time.time-fx.start));
                Caption(p.x-125,p.y+2,250,34,fx.text,18,Ink);Caption(p.x-125,p.y,250,34,fx.text,fx.text.StartsWith("★ −")?29:18,fx.color);
            }
            GUI.EndGroup();view=smoothView;
            Panel(9,9,312,87,Plum);
            Caption(12,12,304,31,$"HP {h.hp} / {Stats.Health(quest.Level)}      MP {h.mp} / 60",16,Paper);
            Meter(24,46,170,(float)h.hp/Stats.Health(quest.Level),Pink);Meter(201,46,103,h.mp/60f,Ice);
            Caption(13,57,300,29,$"BASE {quest.Level}   {quest.experience%100}%       JOB {quest.Job}   {quest.practice%60}/60",15,Gold);
            Panel(332,9,359,72,Plum);
            Caption(333,11,357,33,h.Strawberry && h.rescued?"딸기 유령의 비밀":h.storyId!=0?quest.StoryGoal:WeaponLesson?"구름 친구의 무기 수업":(h.practice?"자유 사냥":AreaName(h.wave))+"    "+(h.wave%5+1)+" / 5",18,Paper);
            Caption(333,43,357,31,h.Puzzle && !h.hasKey?(h.pressed?"열쇠를 찾아요":"발판을 밟아 지름길 열기")+$"  ·  적 {h.Left}":h.Complete?h.storyId!=0?"이야기로 돌아가요":h.practice?"자유 사냥 완료":h.Boss?"보상을 받고 이야기로 돌아가요":"길이 열렸어요!":(h.Boss?(h.Area>=5?RainbowQuest.Bosses[h.Area-5]:BossNames[h.Area]):h.storyId!=0?"이야기 사냥":h.practice?"연습":h.wave<25?story.foods[h.Area]+" 찾기":RainbowQuest.Spells[h.Area-5]+" 빛 되찾기")+"   ·   "+h.Left+"마리 남음",16,Gold);
            Panel(703,9,149,88,new(.10f,.07f,.22f,.85f));
            for(int i=0;i<24;i++)Paint(new(710+i%6*22.5f,15+i/6*18.8f,21,17),
                (h.explored&(1<<i))==0?new(.14f,.12f,.25f):new(.3f,.44f,.49f));
            foreach(var drop in h.drops)if(!drop.collected)Caption(702+drop.pos.x*.088f,6+drop.pos.y*.087f,16,18,"★",12,Gold);
            for(int i=0;i<h.Streams;i++){
                float stream=710+h.Channel(i)*.088f;
                Paint(new(stream-3,15,6,75),new(.55f,.82f,1,.55f));
                Paint(new(stream-5,10+h.Bridge(i)*.087f,10,10),Gold);
                if(h.pressed)Paint(new(stream-5,50,10,10),Gold);
            }
            if(h.Boss && !h.springUsed)Sticker("heart",710+h.Spring.x*.088f,15+h.Spring.y*.087f,16,16);
            if(h.Puzzle && !h.hasKey)Sticker(h.pressed?"key":"switch",710+h.GoalPoint.x*.088f,15+h.GoalPoint.y*.087f,20,20);
            Vector2 toward=h.GoalPoint-h.hero;
            var arrow=h.hero-view+toward.normalized*94;
            if(toward.magnitude>170){
                for(int j=-1;j<=1;j+=2)WeaponLine(arrow,arrow-Turn(toward.normalized,j*.62f)*13,6,Gold);
            }
            void Pin(Vector2 p,Color c)=>Dot(710+p.x*.088f,15+p.y*.087f,8,c);
            foreach(var m in h.enemies)if(m.hp>0)Pin(m.pos,Pink);
            Caption(818,21,20,22,"◆",16,Gold);Pin(h.hero,Color.white);if(duo)Pin(h.ally,Ice);
            if(h.camp){CampGUI();return;}
            if(photoOpen){PostcardGUI();return;}
            if(!growthOpen){
                FieldHud();
                if(h.camp)return;
                if(Button(861,10,90,"K 성장",Gold)){atlas=false;growthOpen=true;return;}
                if(Button(861,110,90,"L 지도",Ice)){atlas=growthOpen=true;atlasTab=0;return;}
                if(Button(861,60,90,"귀환 깃털",Paper)){LeaveHunt();if(desk!=Desk.Town)OpenDesk(Desk.Town);return;}
                if(h.ability1>0 || h.mp<12){
                    Pill(11,174,155,28,Plum);
                    Caption(11,174,155,28,h.ability1>0?$"G   {h.ability1:F1}초":"G   MP 12 필요",15,Ice);
                }
                if(R.Has(5)){Pill(9,142,164,27,Plum);Caption(9,142,164,27,h.boost>0?$"젤리 {Mathf.CeilToInt(h.boost)}초":"X   젤리 회복",15,Gold);}
                if(h.hp>0 && h.Victory && !h.Complete && Button(331,399,298,h.Strawberry?"발자국 따라 고양이 구출":h.pressed?"열쇠로 이동":"발판으로 이동",Gold)){
                    h.end=h.GoalPoint;h.focus=-1;h.walking=true;return;
                }
                if(h.Boss && h.hp>0 && !h.Complete && h.hero.x<440 && h.shield<=0){
                    Pill(326,375,308,32,Plum);
                    Caption(326,375,308,32,"보스 앞 저장 지점  ·  R로 패배 후 재도전",15,Gold);
                }
                if(h.hp<=0){
                    Panel(255,184,450,164,Plum);Caption(269,202,420,47,"잠시 쉬고 다시 도전해요!",23,Paper);
                    if(Button(326,271,308,"R   다시 도전",Gold))OpenHunt(h.practice,true);
                }else if(h.Complete && Button(331,399,298,h.storyId!=0?"Enter    이야기 계속":WeaponLesson?"Enter    전직하러 가기":h.practice?"사냥 마치기":h.Boss?"보상 받기":"Enter    다음 구역",Gold)){FinishHunt();return;}
                if(h.wave>=25 || R.chapter>=RainbowQuest.Chapter.Journey){
                    if(h.Area>=5){
                        int weak=(h.Area-5)%3;
                        float rate=CombatRules.Match(R.spell,h.Area);
                        Pill(334,84,354,30,Plum);
                        Dot(353,99,14,Spectrum[weak*2]);
                        Caption(366,84,312,30,$"약점 {Elements[weak]}   ·   대포 피해 ×{rate:0.0}",15,rate>1?Gold:Paper);
                    }
                    Pill(9,102,312,32,Plum);
                    Caption(9,102,312,32,$"Q  {RainbowQuest.Spells[R.spell]}    E  "+(h.spellDelay>0?$"{Mathf.CeilToInt(h.spellDelay)}초":"대포 발사"),16,Paper);
                }
                Panel(10,480,940,54,Plum);
                int first=(int)Stats.Role(leadHeart),second=(int)Stats.Role(true);
                Caption(12,481,936,25,duo?
                    $"1P {Roles[first]}   F 공격 · G {Moves[first]}       2P {Roles[second]}   마침표 공격 · / {Moves[second]}":
                    $"{Roles[first]}   ·   {Tactics[first]}      클릭 자동 공격    F 공격    G {Moves[first]}    Tab 교대",16,Paper);
                Caption(12,506,936,25,duo?"전사 · 마법사 · 궁수 순서로 선택     1P  1 / 2 / 3      2P  7 / 8 / 9":"1 전사      2 마법사      3 궁수        WASD 이동   Ctrl 달리기   F5 저장   F9 불러오기",15,Gold);
                var e=Event.current;
                if(e.type==EventType.MouseDown && e.button==0 && e.mousePosition.y<480 && h.hp>0){
                    Vector2 click=e.mousePosition;
                    if(click.x>=703 && click.x<853 && click.y<98)click=new((click.x-710)/.088f,(click.y-15)/.087f);
                    else click+=view;
                    h.end=H.Clamp(click);h.focus=h.Nearest(click,54);h.walking=h.focus<0;e.Use();
                }
                if(fade>0)Paint(new(0,0,960,540),new(.15f,.08f,.3f,fade*3));
            }else GrowthGUI();
            if(tipTime>Time.time){Pill(184,99,592,39,Plum);Caption(184,99,592,39,tip,17,Gold);}
        }
    }
}

using UnityEngine;

namespace BubbleBubble
{
    public partial class SnowApp
    {
        RainbowShowdown duel;
        bool duelMenu, hitTap, teamTap, blockTap, showDuelReward;
        float celebrationStart, defeatStart;
        static readonly string[] guests={"딸기 유령","거꾸로 거미 귀신","쿠키 유령","구름 친구","고추 요정","토끼 요정","부엉이 요정","갑옷 기사"};
        static readonly string[] arenas={"생일잔치 대장들","사라진 다섯 빛","이상한 귀신들의 밤","구름 수비대"};
        string Guest(int id)=>id<5?(id==1?"양배추 개굴왕":BossNames[id]):id<12?RainbowQuest.Bosses[id-5]:guests[id-12];
        void StartDuel(bool demo){
            duel=new RainbowShowdown(demo);showDuelReward=hitTap=teamTap=blockTap=false;
            duelMenu=true;sound.Play("gate");
        }
        void DuelUpdate(){
            if(Input.GetKeyDown(KeyCode.Escape)){duelMenu=showDuelReward=false;duel=null;return;}
            if(showDuelReward){
                if(Input.GetKeyDown(KeyCode.Return)||Input.GetKeyDown(KeyCode.KeypadEnter))showDuelReward=false;
                return;
            }
            if(duel==null || duel.over || (!duel.demo && !Application.isFocused))return;
            AdvanceDuel();
        }
        void AdvanceDuel(){
            var d=duel;
            int stage=d.stage;
            float before=d.reload;
            d.Tick(Time.deltaTime,hitTap||Input.GetKey(KeyCode.F),teamTap||Input.GetKeyDown(KeyCode.G),
                blockTap||Input.GetKeyDown(KeyCode.Space),R);
            hitTap=teamTap=blockTap=false;
            showDuelReward=!d.demo && (stage!=d.stage || d.win);
            if(showDuelReward)celebrationStart=Time.unscaledTime;
            if(d.over){
                if(!d.win)defeatStart=Time.unscaledTime;
                sound.Play(d.win?"party":"lose");
                if(!d.demo)SaveBirthday();
            }else if(stage!=d.stage){sound.Play("promote");if(!d.demo)SaveBirthday();}
            else if(d.reload>before)sound.Play(d.burst>0?"magic":"kick");
        }
        void GuestArt(int id,Vector2 p,float size){
            var rect=new Rect(p.x-size/2,p.y-size/2,size,size);
            if(id<5)GUI.DrawTextureWithTexCoords(rect,bosses,Cell(id));
            else if(id<12)Sticker(RainbowQuest.Monsters[id-5],p.x,p.y,size,size);
            else if(id==12)GUI.DrawTexture(rect,ghost,ScaleMode.ScaleToFit);
            else if(id==13){
                var old=GUI.matrix;GUI.matrix=old*Around(p,180);Sticker("spider",p.x,p.y,size,size);GUI.matrix=old;
            }else if(id==14){
                Sticker("sweet",p.x,p.y,size,size);
                foreach(int side in new[]{-1,1})Dot(p.x+side*9,p.y-6,7,Ink);
            }else if(id==15)Friend(3,p.x,p.y,size);
            else GUI.DrawTextureWithTexCoords(rect,rivals,new Rect((id-16)%2*.5f+.002f,id<18?.502f:.002f,.496f,.496f));
        }
        void Drip(Vector2 p,float r){
            for(int j=0;j<9;j++)Dot(p.x,p.y-r*1.25f+j*r/6,r*(.28f+j*.18f),Ice);
            Dot(p.x,p.y+r*.22f,1.8f*r,new(.15f,.62f,1));Dot(p.x-r*.3f,p.y,r*.53f,Paper);
        }
        void DrawCelebratingKkobui(){
            // Alternate high and low hops, keeping the feet anchored during landing.
            float cycle=Mathf.Repeat(Time.unscaledTime-celebrationStart,1.4f);
            float phase=Mathf.Repeat(cycle,.7f);
            float flight=Mathf.Clamp01((phase-.2f)/.5f);
            float lift=4*flight*(1-flight);
            float squash=.095f*Mathf.Sin(Mathf.PI*Mathf.Clamp01(phase/.2f));
            float height=lift*(cycle<.7f?24:17);
            float width=106-32*lift;
            Pill(311-width/2,291,width,10,new Color(.23f,.15f,.32f,.23f-.1f*lift));
            var previous=GUI.matrix;
            var feet=new Vector3(311,296,0);
            GUI.matrix=previous*Matrix4x4.TRS(feet+Vector3.up*(-height),
                Quaternion.Euler(0,0,(cycle<.7f?1:-1)*3*lift),
                new Vector3(1+squash*.6f,1-squash,1))*Matrix4x4.Translate(-feet);
            DrawKkobui(true);
            GUI.matrix=previous;
        }
        void DrawDefeatedKkobui(){
            float elapsed=Time.unscaledTime-defeatStart;
            float bow=Mathf.SmoothStep(0,1,(elapsed-.15f)/.65f);
            DrawKkobui(false,bow);
            // A single bead forms on the cheek, slides to the edge and falls.
            if(elapsed<.55f || elapsed>=1.75f)return;
            float slide=Mathf.SmoothStep(0,1,(elapsed-.7f)/.6f);
            float fall=Mathf.Clamp01((elapsed-1.3f)/.45f);
            float size=9*Mathf.SmoothStep(0,1,(elapsed-.55f)/.25f)
                        *(1-Mathf.SmoothStep(0,1,(fall-.85f)/.15f));
            Drip(new(255-9*slide-3*fall,217+30*slide+49*fall*fall),size);
        }
        void DrawKkobui(bool happy,float bow=0){
            Color mint=new(.55f,.87f,.64f), scarf=new(.91f,.22f,.23f);
            int outfit=quest.growth.outfit;
            if(outfit!=0)scarf=outfit==1?Plum:new Color(.05f,.44f,.6f);
            Color ribbon=outfit==1?Gold:outfit==2?Ice:Pink;
            void Round(float x,float y,float w,float h,Color fill){
                Pill(x-3,y-3,w+6,h+6,Ink);Pill(x,y,w,h,fill);
            }
            Round(264,222,99,73,new(.2f,.55f,.39f));
            Round(283,234,62,57,Gold);
            Round(260,278,37,18,mint);Round(327,278,37,18,mint);
            var previous=GUI.matrix;
            var neck=new Vector3(308,245,0);
            GUI.matrix=previous*Matrix4x4.TRS(neck+new Vector3(-4,17,0)*bow,
                Quaternion.Euler(0,0,-8*bow),new Vector3(1,1-.08f*bow,1))*Matrix4x4.Translate(-neck);
            Round(247,163,123,90,mint);
            GUI.matrix*=Matrix4x4.Translate(new Vector3(-5,10,0)*bow);
            foreach(int side in new[]{-1,1}){
                float x=307+side*27;
                if(happy){
                    for(int i=-9;i<=9;i++)Dot(x+i,196+i*i*.09f,4.5f,Ink);
                }else{
                    WeaponLine(new(x-7,193-side*4),new(x+7,193+side*4),4,Ink);
                    if(bow<.5f){
                        Dot(x,207,10,Ink);Dot(x-1,205,3,Paper);
                    }else{
                        for(int i=-7;i<=7;i++)Dot(x+i,208-i*i*.06f,3.5f,Ink);
                    }
                }
                Pill(x-10,217,20,7,Pink);
            }
            if(happy){
                Dot(307,208,33,Ink);
                Dot(307,216,12,Pink);
                Paint(new(290,190,34,18),mint);
                Pill(290,206,34,4,Ink);
            }else{
                WeaponLine(new(299,226),new(307,222),3,Ink);
                WeaponLine(new(307,222),new(315,226),3,Ink);
            }
            GUI.matrix=previous*Matrix4x4.Translate(new Vector3(-2,17,0)*bow);
            Round(265,239,88,17,scarf);
            WeaponLine(new(342,247),new(368,269),21,Ink);
            WeaponLine(new(342,247),new(368,269),15,scarf);
            // A pink bow pinned to the scarf knot.
            foreach(int side in new[]{-1,1}){
                for(int border=1;border>=0;border--){
                    for(int i=0;i<=12;i++)
                        Dot(342+side*i,248,9+i*1.15f+border*5,border==1?Ink:ribbon);
                }
                WeaponLine(new(342+side*4,248),new(342+side*13,247),2,scarf);
                Dot(342+side*14,242,4,Paper);
            }
            Dot(342,248,17,Ink);Dot(342,248,12,Gold);Dot(340,246,4,Paper);
            GUI.matrix=previous;
            if(happy){
                foreach(int side in new[]{-1,1})
                    Caption(291+side*66,158+3*Mathf.Sin(Time.time*4+side),34,38,"★",25,Gold);
            }
        }
        void DefeatCard(int paid){
            Panel(205,135,550,225,Plum);Panel(205,129,550,224,Paper);
            DrawDefeatedKkobui();
            Caption(236,302,150,34,"꼬부이",17,Ink);
            Caption(390,158,340,48,"실패했습니다",28,Ink);
            Caption(390,210,340,45,paid==0?"뺄 돈이 없어요":$"{paid:N0}원을 뺐어요",22,Plum);
            Caption(390,270,340,38,$"남은 돈    {R.money:N0}원",18,Ink);
        }
        void DuelGUI(){
            Paint(new(0,0,960,540),Color.white,meadow);
            Paint(new(0,0,960,540),new(.12f,.08f,.24f,.24f));
            var d=duel;
            if(showDuelReward && d!=null){
                Panel(205,135,550,225,Plum);Panel(205,129,550,224,Paper);
                DrawCelebratingKkobui();
                Caption(236,302,150,34,"꼬부이",17,Ink);
                Caption(390,152,340,48,d.win?"마지막 판도 이겼어요!":$"{d.stage}판 승리!",26,Ink);
                Pill(407,210,306,52,Gold);
                Caption(407,210,306,52,$"{RainbowShowdown.Reward:N0}원을 받았어요",23,Plum);
                Caption(390,273,340,38,$"가진 돈    {R.money:N0}원",18,Ink);
                if(Button(330,393,300,d.win?"Enter   전체 결과 보기":"Enter   다음 판으로",Ice))showDuelReward=false;
                return;
            }
            if(d!=null && !d.over && !d.demo){
                Pill(362,84,236,28,Plum);
                Caption(362,84,236,28,$"가진 돈   {R.money:N0}원",16,Paper);
            }
            if(d==null || d.over){
                if(d!=null && !d.win)DefeatCard(d.paid);
                else{
                    Panel(55,52,850,310,Paper);
                    Caption(70,72,820,54,d==null?"무지개 대장전":"우리가 해냈어!   스무 친구와 함께 생일잔치!",28,Ink);
                    for(int i=0;i<5;i++){
                        GuestArt(i,new(149+i*165,186),108);
                        Caption(76+i*165,240,146,35,Guest(i),17,Plum);
                    }
                    Caption(70,282,820,60,d==null?$"한 판에 60초씩 네 판!  승리 +{RainbowShowdown.Reward:N0}원, 실패 -{RainbowShowdown.Penalty:N0}원\n구경할 때는 돈이 그대로예요.":d.demo?"“포치코, 우리 둘이 힘을 합치면 무지개가 되는구나!”":$"네 판 모두 성공!  총 {4*RainbowShowdown.Reward:N0}원을 받았어요.",18,Ink);
                }
                if(d==null || d.win){Pill(310,344,340,36,Plum);Caption(310,344,340,36,$"가진 돈   {R.money:N0}원",17,Paper);}
                if(Button(113,397,232,"직접 싸우기",Gold))StartDuel(false);
                if(Button(361,397,232,"구경하기",Ice))StartDuel(true);
                if(Button(609,397,232,"처음으로",Pink)){duelMenu=false;duel=null;}
                return;
            }
            Panel(18,12,924,68,Plum);
            Caption(23,17,214,30,$"우리 팀    HP {d.hp}",17,Paper);
            Meter(44,54,172,d.hp/100f,Ice);
            Caption(249,19,465,50,$"{d.stage+1} / 4     {arenas[d.stage]}",23,Gold);
            Caption(719,19,210,50,$"{(d.demo?"시범":"남은 시간")}   {Mathf.CeilToInt(d.clock)}초",20,Paper);
            for(int i=0;i<5;i++){
                int id=d.stage*5+i;
                float x=128+i*176,y=177+Mathf.Sin(d.age*4+i)*6;
                if(d.life[i]<=0 && d.burst<=0){Caption(x-70,145,140,64,"★",40,Gold);continue;}
                Dot(x,y,121,d.target==i?Gold:Paper);
                GuestArt(id,new(x,y),103);
                if(d.life[i]>0 && !d.demo && GUI.Button(new(x-80,101,160,190),GUIContent.none,GUIStyle.none)){d.target=i;hitTap=true;}
            }
            var target=new Vector2(128+d.target*176,180);
            if(d.strikeIn<.85f && d.burst<=0){
                Pill(307,298,346,34,Plum);
                Caption(307,298,346,34,d.guard>0?"방어 성공!":"적이 공격해요!  방어 준비",17,Gold);
                Meter(364,336,232,1-d.strikeIn/.85f,Pink);
            }
            if(d.guard>0 && d.burst<=0)Pill(349,332,262,14,Ice);
            if(d.burst>0){
                for(int j=0;j<7;j++){
                    Vector2 prev=new(480,390);
                    for(int i=1;i<=22;i++){
                        float t=i/22f;
                        var point=new Vector2(Mathf.Lerp(480,75+j*135,t),390-240*t-72*Mathf.Sin(t*Mathf.PI));
                        WeaponLine(prev,point,9,Spectrum[j]);prev=point;
                    }
                    Dot(prev.x,prev.y,17,Spectrum[j]);Dot(prev.x,prev.y,10,Paper);
                }
                Pill(286,295,388,46,Plum);Caption(286,295,388,46,"★  둘이 함께! 무지개 번개  ★",22,Gold);
            }else if(d.reload>.18f){
                var origin=new Vector2(422,375);
                var dir=(target-origin).normalized;
                WeaponLine(origin,target,6,Ice);WeaponArt(0,origin+dir*28,dir);
            }
            for(int i=0;i<5;i++){
                if(d.life[i]<=0 && d.burst<=0)continue;
                int id=d.stage*5+i;
                float x=128+i*176;
                Pill(x-80,239,160,31,Plum);
                Caption(x-80,239,160,31,Guest(id),16,Paper);
                Meter(x-57,279,114,(float)d.life[i]/d.MaxLife,Gold);
            }
            Friend(4,411,389,96);Friend(0,535,389,94);
            for(int i=0;i<5;i++)Dot(424+i*28,449,18,i<d.power?Gold:Plum);
            if(!d.demo){
                if(Button(35,472,218,"F   검 공격",Ice))hitTap=true;
                if(Button(267,472,224,"Space   방어",Paper))blockTap=true;
                if(Button(505,472,246,d.power==5?"G   합동 필살기!":$"합동 준비   {d.power} / 5",Gold))teamTap=true;
            }else {Pill(35,472,710,42,Plum);Caption(30,470,720,44,"포치코와 하트링의 무지개 합동 공격!",21,Paper);}
            if(Button(766,472,160,"Esc   나가기",Pink)){duel=null;duelMenu=false;}
        }
    }
}

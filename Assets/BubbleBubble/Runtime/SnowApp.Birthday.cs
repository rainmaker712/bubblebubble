using UnityEngine;
using Theme = BubbleBubble.SnowMusic.Theme;
using Step = BubbleBubble.BirthdayQuest.Step;

namespace BubbleBubble
{
    public partial class SnowApp
    {
        [SerializeField] bool birthdayMode=false;
        string saveKey="BirthdayRPG.1",mainKey;
        BirthdayQuest quest;
        Texture2D meadow, village, comic, bunny, cat, ghost, berry;
        bool title=true, duo, leadHeart, skills, navigating;
        Vector2 lead=new(470,411), partner=new(534,410), destination;
        int approach=-1, picture=-1;
        string speaker,line,tip;
        float tipTime, bubbleUntil;
        System.Action after;

        readonly Vector2[] spots={new(319,310),new(647,331),new(488,197),new(817,184),
            new(171,191),new(770,399),new(144,365),new(505,310),new(738,410)};
        readonly string[] names={"소원아","낙콩과 무닝","쥬공록","모험의 문","쇼핑카페","딸기 유령","별방울","하트이슬","무지갯빛"};
        readonly string[] journals={
            "소원아의 초대장을 열어요","낙콩과 무닝에게 사냥을 배워요","딸기 유령을 눌러 공격해요",
            "딸기를 주워요","소원아에게 딸기를 건네요","쥬공록의 연구실에 가요",
            "빛나는 세 방울을 모아요","연구실에 세 방울을 가져가요","구름 친구에게 무기를 보여 줘요",
            "연구실에서 함께 전직해요","","어두운 그림자를 지워요","소원아와 파티를 열어요","생일 축하해!  자유 시간"
        };
        float audioUntil;
        void BirthdayMusic()
        {
            bool Key(KeyCode k)=>Input.GetKeyDown(k);
            bool toggle=Key(KeyCode.M);
            int bgm=(Key(KeyCode.RightBracket)?1:0)-(Key(KeyCode.LeftBracket)?1:0);
            int fx=(Key(KeyCode.Equals)?1:0)-(Key(KeyCode.Minus)?1:0);
            if(toggle) sound.Toggle();
            if(bgm!=0 || fx!=0) sound.Levels(bgm,fx);
            if(toggle || bgm!=0 || fx!=0) audioUntil=Time.unscaledTime+2;
            Theme theme=duelMenu?Theme.Boss:leaf>=0?(leaf<2?Theme.Title:Theme.Village):cafe?Theme.Cafe:pantry.fresh || picture==8 || receipt!=null?Theme.Party:
                title?Theme.Title:hunting?(Hunt.Boss?Theme.Boss:Theme.Meadow):field?Theme.Meadow:Playing?(round.Arena || round.HoneyBee?Theme.Boss:Theme.Dungeon):
                quest.step==Step.Done?Theme.Party:Theme.Village;
            sound.Track(theme,!cafe && (paused || huntPaused || settingsOpen || growthOpen || skills || picture>=0 && picture!=8));
        }
        void AudioToast()
        {
            if(!birthdayMode || audioUntil<=Time.unscaledTime) return;
            Pill(205,86,550,38,Plum);
            Caption(205,86,550,38,$"M  {(sound.Muted?"음소거":"소리 켜짐")}     [  ]  음악 {sound.MusicPercent}%     -  =  효과음 {sound.EffectsPercent}%",17,Paper);
        }
        void LoadBirthday()
        {
            var args=System.Environment.GetCommandLineArgs();
            if(System.Array.IndexOf(args,"--new-game")>=0)
            {
                saveKey="BirthdayRPG.slot."+System.Guid.NewGuid().ToString("N");
                PlayerPrefs.SetString("BirthdayRPG.latest",saveKey);
            }
            else if(System.Array.IndexOf(args,"--original-save")<0)
                saveKey=PlayerPrefs.GetString("BirthdayRPG.latest",saveKey);
            mainKey=saveKey;
            quest=Decode(PlayerPrefs.GetString(saveKey,"{}"));
            pantry=quest.bag??=new SnowPantry();
            meadow=Resources.Load<Texture2D>("Snow/meadow");
            village=Resources.Load<Texture2D>("Snow/village");
            comic=Resources.Load<Texture2D>("Snow/birthday");
            bunny=Resources.Load<Texture2D>("Art/nakkong");
            cat=Resources.Load<Texture2D>("Art/muning");
            ghost=Resources.Load<Texture2D>("Art/ghost_enemy-v0");
            berry=Resources.Load<Texture2D>("Art/strawberry");
            story.ending="친구 30명에게 생일 햄버거를 나눠 줬어요!\n포치코와 하트링의 몫으로 남은 한 개는 어떻게 할까요?";
            if(System.Array.IndexOf(args,"--rainbow")>=0)StartRainbow(1);
            else if(System.Array.IndexOf(args,"--storybook")>=0) leaf=0;
            else if(System.Array.IndexOf(args,"--item-shop")>=0) OpenCafe();
            else if(System.Array.IndexOf(args,"--burger-cafe")>=0) OpenCafe(4);
            else if(System.Array.IndexOf(args,"--heartling")>=0) Begin(2);
            Debug.Log($"Birthday ready {quest.step} • {village.width} • {comic.width} • {bunny.width} • {cat.width} • {ghost.width} • {berry.width}");
        }
        void SaveBirthday()
        {
            PlayerPrefs.SetString(saveKey,JsonUtility.ToJson(quest));
            PlayerPrefs.Save();
        }
        void Begin(int mode)
        {
            duo=mode==3;
            leadHeart=mode==2;
            title=false;
            sound.Play("return");

        }
        void Talk(int frame,string who,string words,System.Action next=null)
        {
            sound.Play(frame==8?"party":frame==5?"hat":"speak");
            picture=frame; speaker=who; line=words; after=next;
            navigating=false;
        }
        void ReadNext()
        {
            var done=after;
            picture=-1;
            after=null;
            done?.Invoke();
        }
        void Hint(string value)
        {
            tip=value; tipTime=Time.time+2.6f;
        }
        void Pass(Step step)
        {
            if(step!=quest.step)return;
            if(quest.NeedsStory){OpenStoryHunt();return;}
            if(!quest.Advance(step)) return;
            switch(step){
                case Step.Ghost:bubbleUntil=Time.time+3;
                    Talk(1,"딸기 유령","길 잃은 고양이한테 줄 딸기를 찾고 있었어.\n이제 같이 나눠 먹자! 남은 딸기를 주워 줘.");break;
                case Step.Berry:Hint("딸기 획득! 소원아에게 가져가요.");break;
                case Step.Delivery:TurnBook(0);break;
                case Step.Badge:atlas=false;skills=true;break;
                default:Hint(Goal);break;
            }
            SaveBirthday();
            if(step!=Step.Party) sound.Play(step==Step.Badge?"promote":step==Step.Delivery?"coin":step==Step.Ghost?"bubble":"return");
        }
        void EnterGate()
        {
            quest.hasHunt=false;
            field=false;
            round=R.chapter==RainbowQuest.Chapter.Home?new SnowRound(practiceWave,duo,leadHeart){inventory=pantry,lives=7,startingLives=7,bubbleTime=4}:quest.Enter(duo,leadHeart);
            page=story.intro.Length;
            paused=navigating=false;
            SaveBirthday();
        }
        void ReturnTown()
        {
            bool colors=round.Rainbow;
            leadHeart=round.heart;
            paused=false;
            Home();
            if(colors) OpenDesk(Desk.Story);
            lead=new(755,250); partner=new(688,250);
        }
        void BirthdayWin()
        {
            if(round.Rainbow){ColorWin();return;}
            if(!quest.Clear(round.wave,round.skipped)) return;
            leadHeart=round.heart;
            SaveBirthday();
            if(!round.Arena) { EnterGate(); return; }
            int stage=round.Stage;
            ReturnTown();
            string[] notes={"첫 재료를 찾았어!  L로 사냥 의뢰를 확인해 봐.\n어? 모자 끝에 검은 점이 생겼네.",
                "모자가 길을 찾아 줬어! 그런데 그림자가 점점 커져.",
                "그림자가 먼저 움직였어! 쥬공록이 해독제를 만들고 있어.",
                "하트링의 마법 모자에서 그림자가 튀어나왔어!\n북극으로 쫓아가자!",
                "다섯 재료를 전부 찾았어!\n쥬공록에게 가서 모자의 그림자를 없애자."};
            Talk(stage>=3?7:6,story.foods[stage]+" 획득  ·  "+(stage+1)+" / 5",notes[stage]);
        }
        int Target()
        {
            switch(quest.step)
            {
                case Step.Teachers:return 1;
                case Step.Lab:case Step.Potion:case Step.Badge:case Step.Shadow:return 2;
                case Step.Travel:return 3;
                case Step.Ghost:case Step.Berry:case Step.Trial:return 5;
                case Step.Gather:for(int i=0;i<3;i++) if((quest.drops & 1<<i)==0) return i+6; break;
                case Step.Done:return 3;
            }
            return 0;
        }
        bool Shown(int i) => i<5 || (i==5 ? Target()==5 :
            quest.step==Step.Gather && (quest.drops & 1<<(i-6))==0);
        string Goal => quest.step==Step.Done?"2부   ·   "+ChapterName:quest.step==Step.Travel ?
            $"{story.places[quest.Meals]}  ·  {story.foods[quest.Meals]} 찾기  {quest.wave%5+1}/5" :
            journals[(int)quest.step];
        void Visit(int i)
        {
            if(!Shown(i)) return;
            if(i==3 && quest.step==Step.Done){ OpenDesk(Desk.Story);return; }
            if(i==4) { OpenCafe(4); return; }
            var s=quest.step;
            if(i>=6)
            {
                if(s==Step.Gather && quest.NeedsStory){OpenStoryHunt();return;}
                if(quest.Collect(i-6)) { SaveBirthday(); sound.Play("drop"+(i-6)); Hint(names[i]+" 획득!"); }
                return;
            }
            if(i!=Target() || s==Step.Done) { Hint(Goal); return; }
            switch(s)
            {
                case Step.Invite:
                    Talk(0,"소원아","친구 30명이 오는데 딸기가 사라졌어!\n저기 낙콩과 무닝이 뭔가 봤대.",()=>Pass(s)); break;
                case Step.Teachers:
                    Talk(1,"낙콩과 무닝","우리도 마지막 쿠키를 반씩 나눠 먹었어.\n딸기 유령을 누르면 다가가서 공격해!",()=>Pass(s)); break;
                case Step.Ghost:
                    Pass(s); break;
                case Step.Berry: Pass(s); break;
                case Step.Delivery:
                    Talk(1,"소원아  ·  50코인","딸기로 우유를 만들었어. 고마워!\n오늘은 푹 쉬어. 잘 자, 포치코!",()=>Pass(s)); break;
                case Step.Lab:
                    Talk(2,"쥬공록","낙콩과 무닝의 해독제를 만들자!\n별방울, 하트이슬, 무지갯빛을 찾아 줄래?",()=>Pass(s)); break;
                case Step.Potion:
                    Talk(3,"포치코와 하트링","세 방울로 해독제를 만들었어!\n낙콩과 무닝이 다시 움직여!",()=>
                        Talk(4,"아기 요정","나도 만들어 볼래. 앗, 다른 물약이야!",()=>
                        Talk(5,"엄마 요정과 마법 모자","하트링, 미안해. 이 마법 모자를 선물할게.\n“검, 별 지팡이, 활이 들어 있어. 구름에게 보여 줘!”",()=>Pass(s)))); break;
                case Step.Trial:
                    Talk(5,"구름 친구의 무기 수업","내 구름 분신 셋을 맞혀 봐! 반격하지 않을게.\n1 검 · 2 지팡이 · 3 활로 바꾸고 적을 눌러 봐.",()=>OpenHunt(true));
                    break;
                case Step.Badge:
                    Talk(5,"첫 전직  ·  마법 모자의 세 가지 무기","수첩에서 이름 아래 버튼을 눌러 무기를 골라 봐.\n검은 앞줄, 지팡이는 무리, 활은 먼 적을 노려!",()=>Pass(s)); break;
                case Step.Travel:
                    Talk(6,Goal,"재료를 숨긴 부하들을 따라가면 보스가 나와요.\n적을 눌러 공격해요. 1 검 · 2 지팡이 · 3 활 · G 기술",()=>OpenHunt()); break;
                case Step.Shadow:
                    Talk(7,"쥬공록과 엄마 요정","엄마 요정의 보호막 안으로!\n하트링이 병을 열고 포치코가 해독제를 뿌렸어요!",()=>Pass(s)); break;
                case Step.Party:
                    Talk(8,"친구 30명과 함께 생일 축하해!","하트링이 마법 모자를 살짝 기울였어요.\n“봐! 이제 모자도 눈을 깜빡이며 인사해!”",()=>Pass(s)); break;
            }
        }
        static Vector2 Walk(bool arrows)
        {
            int K(KeyCode key)=>Input.GetKey(key)?1:0;
            return arrows?new Vector2(K(KeyCode.RightArrow)-K(KeyCode.LeftArrow),K(KeyCode.DownArrow)-K(KeyCode.UpArrow)):
                new Vector2(K(KeyCode.D)-K(KeyCode.A),K(KeyCode.S)-K(KeyCode.W));
        }
        static Vector2 Bound(Vector2 p)=>new(Mathf.Clamp(p.x,78,882),Mathf.Clamp(p.y,161,443));
        int Nearest(Vector2 p,float radius)
        {
            int best=-1;
            for(int i=0;i<spots.Length;i++)
            {
                float d=(p-spots[i]).magnitude;
                if(Shown(i) && d<radius) { radius=d; best=i; }
            }
            return best;
        }
        void Go(int index,Vector2 point)
        {
            approach=index;
            destination=Bound(index<0?point:spots[index]);
            navigating=true;
        }
        static readonly Vector2 WarpPoint=new(860,292);
        bool warpInside;
        void VillageUpdate()
        {

            bool Key(KeyCode k)=>Input.GetKeyDown(k);
            bool ok=Key(KeyCode.Return)||Key(KeyCode.Space);

            if(hunting){HuntUpdate();return;}
            if(desk!=Desk.Town){ RainbowUpdate();return; }
            if(leaf>=0){
                if(Key(KeyCode.Escape)) TurnBook(-1);
                else if(Key(KeyCode.LeftArrow)) TurnBook(leaf-1);
                else if(ok||Key(KeyCode.KeypadEnter)||Key(KeyCode.RightArrow)) TurnBook(leaf+1);
                return;
            }
            if(Key(KeyCode.V) && picture<0 && !skills && !field){ TurnBook(0); return; }
            if(title) {
                if(Key(KeyCode.Alpha5)){duelMenu=true;duel=null;return;}
                else if(Key(KeyCode.Alpha4))StartRainbow(1);
                else if(ok||Key(KeyCode.Alpha1)) Begin(1);
                else if(Key(KeyCode.Alpha2)) Begin(2);
                else if(Key(KeyCode.Alpha3)) Begin(3);
                return;
            }
            if(picture>=0) { if(ok) ReadNext(); return; }
            if(field) { FieldUpdate(); return; }
            if(!skills && Key(KeyCode.F6) && quest.step==Step.Done){OpenDesk(Desk.Story);return;}
            if(!skills && Key(KeyCode.J)){ OpenHunt(quest.step!=Step.Travel && R.chapter!=RainbowQuest.Chapter.Journey);return;}
            if(Key(KeyCode.L)){skills=atlas=!(skills && atlas);atlasTab=0;navigating=false;return;}
            if(Key(KeyCode.K)) { skills=atlas || !skills;atlas=false; navigating=false; }
            if(skills) { if(Key(KeyCode.Escape)) skills=false; return; }
            if(Key(KeyCode.Escape)) {
                SaveBirthday();
                if(saveKey!=mainKey){
                    saveKey=mainKey;quest=Decode(PlayerPrefs.GetString(saveKey,"{}"));pantry=quest.bag;
                }
                title=true; navigating=false;return;
            }
            if(Key(KeyCode.T)) { OpenCafe(); return; }
            if(Key(KeyCode.C)) { fridge=true; return; }
            if(!duo && Key(KeyCode.Tab)) leadHeart=!leadHeart;
            var previousLead=lead;var previousPartner=partner;
            var delta=Walk(false)+(duo?Vector2.zero:Walk(true));
            float stride=Time.deltaTime*215;
            if(delta.sqrMagnitude>0) { navigating=false; lead=Bound(lead+delta.normalized*stride); }
            if(duo) partner=Bound(partner+Walk(true).normalized*stride);
            else if((partner-lead).magnitude>65) partner=Vector2.MoveTowards(partner,lead,stride*1.1f);
            stepA=AdvanceStride(stepA,previousLead,lead);
            stepB=AdvanceStride(stepB,previousPartner,partner);
            bool portal=(lead-WarpPoint).magnitude<33;
            if(portal && !warpInside){
                warpInside=true;skills=atlas=true;atlasTab=0;selectedArea=-1;navigating=false;
                sound.Play("gate");return;
            }
            warpInside=portal;
            if(ok || Key(KeyCode.F) || Key(KeyCode.Period))
            {
                navigating=false;
                var pos=duo && Key(KeyCode.Period)?partner:lead;
                int n=Nearest(pos,86);
                if(n>=0) Visit(n); else Go(Target(),default);
                return;
            }
            if(navigating)
            {
                lead=Vector2.MoveTowards(lead,destination,stride);stepA=AdvanceStride(stepA,previousLead,lead);
                if((lead-destination).magnitude<(approach<0?1:55))
                {
                    navigating=false;
                    if(approach>=0) Visit(approach);
                }
            }
        }
        static readonly Color Paper=new(1,.97f,.89f), Plum=new(.17f,.13f,.29f);
        void Panel(float x,float y,float w,float h,Color fill)
        {
            GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,fill,0,16);
        }
        void Comic(int n,float x,float y,float w,float h)
        {
            if(n==2||n==7){ StoryArt(n,x,y,w,h); return; }
            int[] top={139,547,931};
            GUI.DrawTextureWithTexCoords(new(x,y,w,h),comic,new Rect((13+n%3*375)/1122f,
                1-(top[n/3]+300)/1402f,345/1122f,300/1402f));
        }
        void Cover()
        {
            Paint(new(0,0,960,540),new(.15f,.08f,.24f,.40f));
            Panel(46,32,868,496,Plum);Panel(46,25,868,496,Paper);
            Caption(66,33,828,57,"포치코와 하트링의 모험",31,Plum);
            if(Button(790,34,98,"O  설정",Ice))ToggleSettings();
            Panel(73,98,398,253,new(1,.87f,.87f));Panel(489,98,398,253,new(.82f,.91f,1));
            Caption(75,106,394,40,"1부    생일 대모험",21,Plum);
            Caption(489,106,398,40,"2부    사라진 무지개와 두 명의 소원아",20,Plum);
            Comic(1,94,155,172,145);Comic(5,277,155,172,145);
            for(int i=0;i<7;i++)Dot(586+34*i,178-11*Mathf.Sin(i*.52f),24,Spectrum[i]);
            Sticker("kitty",594,249,143,103);Sticker("cannon",786,249,143,103);
            Caption(78,305,387,40,quest.step==Step.Invite?"사랑 마을에서 시작하기":quest.step==Step.Done?"생일잔치 완료   ·   마을로 돌아가기":"이어하기   ·   "+Goal,15,Plum);
            Caption(493,305,389,40,"독립 저장    ·    첫 모험을 끝내기 전에도 가능해요",15,Plum);
            if(Button(74,363,188,"1  포치코",Pink))Begin(1);
            if(Button(279,363,191,"2  하트링",Ice))Begin(2);
            if(Button(489,363,398,PlayerPrefs.HasKey(QuickKey)?"4   2부 이어하기":"4   2부 바로 시작",Gold))StartRainbow(1);
            if(Button(74,417,188,"3  함께하기",Gold))Begin(3);
            if(Button(279,417,191,"V  그림책",Ice))TurnBook(0);
            if(Button(489,417,192,"2부 함께하기",Pink))StartRainbow(3);
            if(Button(693,417,194,"F9  불러오기",Ice))OpenFiles(true);
            if(Button(74,470,813,"5   무지개 대장전   ·   직접 싸우기 / 구경하기",Gold)){duelMenu=true;duel=null;}
        }
        void TownSpot(int i)
        {
            var p=spots[i]; float x=p.x,y=p.y-24+Mathf.Sin(Time.time*3+i)*3;
            bool hot=i==Target() || i>=6;
            var gold=hot?Gold:Paper;
            string name=names[i];
            void Icon(Texture2D t,float offset,float size)=>Paint(new(x+offset-size/2,y-size/2,size,size),Color.white,t);
            if(i==0) Friend(2,x,y,72);
            if(i==1) { Icon(bunny,-27,57); Icon(cat,27,57); }
            if(i==2) FairyArms(x,y,80,false);
            if(i==5)
            {
                bool trialCloud=quest.step==Step.Trial;
                name=trialCloud?"구름 친구":quest.step==Step.Berry?"딸기 줍기":"딸기 유령";
                if(bubbleUntil>Time.time)
                {
                    Dot(x,y,72,Color.white); Dot(x,y,67,Ice); Dot(x-17,y-19,11,Color.white);
                }
                if(trialCloud) RivalArt(new SnowRound.Cloud(),x,y,52);
                else Icon(quest.step==Step.Berry?berry:ghost,0,50);
            }
            if(i>=6)
            {
                Dot(x,y,51,Paper); Dot(x,y,44,i==6?Gold:i==7?Pink:Ice);
                Caption(x-24,y-24,48,48,i==6?"★":i==7?"♥":"◆",24,Ink);
            }
            float baseY=i==3||i==4?p.y-26:p.y-88;
            Pill(x-61,baseY+2,122,27,Plum);
            Pill(x-61,baseY,122,27,gold);
            Caption(x-61,baseY,122,27,(hot?"!  ":"")+name,15,Plum);
        }
        void TownHero(Vector2 pos,bool heart,float phase=0,float swing=0)
        {
            Pill(pos.x-19,pos.y-7,38,10,new(.24f,.16f,.36f,.24f));
            float sway=Mathf.Sin(phase);
            var pivot=pos+new Vector2(0,-30-7*Mathf.Abs(sway)+Mathf.Sin(Time.time*5+(heart?2:0))*2);
            var saved=GUI.matrix;
            GUI.matrix=saved*Around(pivot,7*sway+(heart?-1:1)*18*Mathf.Sin(swing*Mathf.PI));
            Friend(heart?0:4,pivot.x,pivot.y,76+6*swing);
            HeldWeapon(pivot,heart,hunting);
            GUI.matrix=saved;
            if(Stats.CardSet)Sticker("bow",pivot.x+12,pivot.y-31,26,24);
            if(CloudSet)Sticker("spark",pivot.x-14,pivot.y-32,22,22);
        }
        void VillageGUI()
        {
            if(hunting){HuntGUI();return;}
            if(desk!=Desk.Town){RainbowGUI();return;}
            if(leaf>=0) { BookGUI(); return; }
            if(field) { FieldGUI(); return; }
            Paint(new(0,0,960,540),Color.white,village);
            if(title) { Cover(); return; }
            int target=Target();
            var end=navigating?destination:spots[target];
            for(int j=1;j<11;j++)
            {
                var dot=Vector2.Lerp(lead,end,(j+Time.time*2%1)/11);
                Dot(dot.x,dot.y,6,Color.white);Dot(dot.x,dot.y,4,Gold);
            }
            Dot(WarpPoint.x,WarpPoint.y,68+6*Mathf.Sin(Time.time*4),Ice);
            Sticker("rainbow",WarpPoint.x,WarpPoint.y,55,52);
            Pill(803,321,114,25,Plum);Caption(803,321,114,25,"여행 포탈",15,Gold);
            for(int i=0;i<spots.Length;i++) if(Shown(i)) TownSpot(i);
            if(R.following) Sticker("kitty",lead.x-46,lead.y-14+3*Mathf.Sin(Time.time*6),48,40);
            TownHero(partner,!leadHeart,stepB); TownHero(lead,leadHeart,stepA);
            Panel(12,10,258,64,Plum);
            Caption(15,12,251,30,$"BASE {quest.Level}    JOB {quest.Job}    ·    {pantry.coins} 코인",16,Paper);
            Pill(29,45,221,6,new(.35f,.32f,.46f));
            Pill(29,57,221,6,new(.35f,.32f,.46f));
            Pill(29,45,6+215*(quest.experience%100)/100,6,Pink);
            Pill(29,57,6+215*(quest.practice%60)/60,6,Ice);
            Panel(283,10,387,64,Plum);
            Caption(285,11,383,24,"사랑 마을    ·    생일 재료 "+quest.Meals+" / 5",14,Gold);
            Caption(285,33,383,36,Goal,18,Paper);
            if(picture>=0)
            {
                Paint(new(0,0,960,540),new(.12f,.09f,.24f,.48f));
                Panel(77,106,806,335,Plum); Panel(77,100,806,335,Paper);
                Comic(picture,96,127,315,279);
                Caption(420,147,445,48,speaker,21,Plum);
                Caption(423,210,439,88,line,17,Ink);
                if(Button(536,338,215,after==null?"Enter   좋아!":quest.NeedsStory && (quest.step!=Step.Potion || picture==5)?"Enter   사냥 시작":"Enter   다음",Gold)) ReadNext();
                return;
            }
            if(skills) { GrowthGUI(); return; }
            if(Button(12,87,211,quest.step==Step.Travel || R.chapter==RainbowQuest.Chapter.Journey?"J   다음 사냥터":"J   자유 사냥",Gold)){OpenHunt(quest.step!=Step.Travel && R.chapter!=RainbowQuest.Chapter.Journey);return;}
            if(Button(232,87,180,"덧셈 뺄셈 하기",Pink)){StartQuiz();return;}
            if(Button(686,79,122,"기록",Paper)){OpenFiles(false);return;}
            if(quest.step==Step.Done && Button(817,79,131,"F6   2부",Gold)){OpenDesk(Desk.Story);return;}
            if(Button(685,18,122,"K   수첩",Ice)){atlas=false;skills=true;return;}
            if(Button(420,87,210,"L   지도 · 의뢰 · 장비",Ice)){skills=atlas=true;atlasTab=0;return;}
            if(Button(817,18,131,"T   가게",Pink)) OpenCafe();
            if(tipTime>Time.time)
            {
                Pill(246,405,468,39,Plum);
                Caption(246,405,468,39,tip,17,Gold);
            }
            Panel(10,470,940,61,Plum);
            Caption(19,477,572,45,duo?"포치코 WASD·F   하트링 방향키·.   C 냉장고   Esc 메뉴":
                "클릭·방향키 이동   Space 대화   Tab 교대   C 냉장고",15,Paper);
            if(Button(600,478,114,"O  설정",Paper))ToggleSettings();
            if(Button(725,478,211,"목표로 걸어가기",Gold)) Go(target,default);
            var ev=Event.current;
            if(ev.type==EventType.MouseDown && ev.button==0 && ev.mousePosition.y>78 && ev.mousePosition.y<466)
            {
                var p=ev.mousePosition;
                int i=Nearest(p+new Vector2(0,36),66);
                Go(i,p); ev.Use();
            }
        }

        bool field;
        readonly Vector2[] spirits=new Vector2[3];
        readonly float[] trapped=new float[3];
        int chasing,hearts;
        float safe,castAt;
        Vector2 from,to;
        void StartField()
        {
            sound.Play("gate");
            field=true; navigating=false; chasing=-1; hearts=3+quest.Level/5;
            safe=Time.time+2; castAt=-1;
            lead=new(460,413); partner=new(536,413);
            for(int i=0;i<3;i++) { spirits[i]=new(235+230*i,188+60*(i%2)); trapped[i]=0; }
        }
        int Closest(Vector2 pos,float distance)
        {
            int selected=-1;
            for(int i=0;i<3;i++)
            {
                if(trapped[i]<0) continue;
                float d=(spirits[i]-pos).magnitude;
                if(d<distance) { distance=d; selected=i; }
            }
            return selected;
        }
        void Cast(Vector2 pos,int enemy)
        {
            if(enemy<0 || trapped[enemy]<0 || Time.time<castAt+.24f) return;
            from=pos; to=spirits[enemy]; castAt=Time.time;
            if(trapped[enemy]>Time.time)
            {
                trapped[enemy]=-1;
                sound.Play("ice");
                if(quest.heal) safe=Time.time+1.6f;
                if(Closest(pos,2000)<0)
                {
                    quest.OpenPath(); SaveBirthday();
                    field=false; navigating=false;
                    Talk(6,Goal,"들판 길이 열렸어!  +30코인\nB로 가두고 눈을 쏴요. 얼린 적 가까이서 한 번 더!",EnterGate);
                }
            }
            else
            {
                trapped[enemy]=Time.time+quest.Duration;
                if(!quest.heal)
                    for(int i=0;i<3;i++) if(i!=enemy && trapped[i]>=0 && (spirits[i]-to).magnitude<135)
                    { trapped[i]=trapped[enemy]; break; }
                sound.Play("bounce");
            }
        }
        void FieldUpdate()
        {
            if(Input.GetKeyDown(KeyCode.Escape)) { field=navigating=false; return; }
            if(!duo && Input.GetKeyDown(KeyCode.Tab)) leadHeart=!leadHeart;
            float dt=Mathf.Min(Time.deltaTime,.05f);
            var move=Walk(false)+(duo?Vector2.zero:Walk(true));
            if(move.sqrMagnitude>0) { navigating=false; chasing=-1; lead=Bound(lead+move.normalized*(215*dt)); }
            if(duo) partner=Bound(partner+Walk(true).normalized*(215*dt));
            else if((partner-lead).magnitude>65) partner=Vector2.MoveTowards(partner,lead,230*dt);
            if(chasing>=0)
            {
                if(trapped[chasing]<0) chasing=-1;
                else if((lead-spirits[chasing]).magnitude<162) Cast(lead,chasing);
                else lead=Vector2.MoveTowards(lead,spirits[chasing],dt*215);
            }
            else if(navigating) lead=Vector2.MoveTowards(lead,destination,dt*215);
            if(Input.GetKey(KeyCode.F)||Input.GetKey(KeyCode.Space)||(!duo && Input.GetKey(KeyCode.Period)))
                Cast(lead,Closest(lead,180));
            if(duo && Input.GetKey(KeyCode.Period)) Cast(partner,Closest(partner,180));
            if(!field) return;
            for(int i=0;i<3;i++)
            {
                if(trapped[i]<0 || trapped[i]>Time.time) continue;
                var prey=duo && (partner-spirits[i]).magnitude<(lead-spirits[i]).magnitude ? partner:lead;
                spirits[i]=Vector2.MoveTowards(spirits[i],prey,dt*(32+quest.Meals*8));
                if(Time.time>safe && (prey-spirits[i]).magnitude<33)
                {
                    safe=Time.time+1.6f; sound.Play("hurt");
                    spirits[i]=new(235+230*i,178);
                    if(--hearts==0) { StartField(); break; }
                }
            }
        }
        void FieldGUI()
        {
            Paint(new(0,0,960,540),Color.white,meadow);
            Panel(14,12,932,49,Plum);
            Caption(20,12,920,49,$"{story.places[quest.Meals]} 앞뜰      ♥ {hearts}      유령을 눌러 거품에 가두고 얼려요!",20,Paper);
            for(int i=0;i<3;i++)
            {
                if(trapped[i]<0) continue;
                var p=spirits[i]-new Vector2(0,24);
                if(chasing==i) Dot(p.x,p.y,80,Gold);
                if(trapped[i]>Time.time)
                {
                    Dot(p.x,p.y,74,Color.white); Dot(p.x,p.y,68,Ice);
                    Dot(p.x-21,p.y-20,9,Color.white);
                }
                Paint(new(p.x-27,p.y-27,54,54),Color.white,ghost);
            }
            if(safe>Time.time) Dot(lead.x,lead.y-29,86,new(.5f,.9f,1,.5f));
            TownHero(lead,leadHeart); if(R.following) Sticker("kitty",lead.x-46,lead.y-14+3*Mathf.Sin(Time.time*6),48,40);
            TownHero(partner,!leadHeart);
            float t=(Time.time-castAt)/.23f;
            if(t<1)
            {
                var p=Vector2.Lerp(from,to,t);
                Dot(p.x,p.y-24,29,Ice); Dot(p.x-4,p.y-28,12,Color.white);
            }
            Panel(12,473,936,53,Plum);
            Caption(20,473,920,53,"유령 클릭  ·  자동 공격      이동 후 F 또는 마침표 길게  ·  가까운 적 공격      Esc  마을",17,Paper);
            var e=Event.current;
            if(e.type==EventType.MouseDown && e.button==0)
            {
                chasing=Closest(e.mousePosition+new Vector2(0,24),56);
                navigating=chasing<0; destination=Bound(e.mousePosition); e.Use();
            }
        }
    }
}

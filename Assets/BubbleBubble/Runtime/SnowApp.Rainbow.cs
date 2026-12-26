using UnityEngine;
using System.Collections.Generic;
using Ch=BubbleBubble.RainbowQuest.Chapter;
using RQ=BubbleBubble.RainbowQuest;

namespace BubbleBubble
{
    public partial class SnowApp
    {
        enum Desk { Town, Story, Shop, Room, Diner, Maze, Lab, Art, Sketch, Quiz, Pets }
        Desk desk;
        RQ R=>quest.rainbow;
        int drag=-1,gallery;
        float ghostGrace;
        static readonly Color[] Spectrum={new(1,.49f,.54f),new(1,.66f,.37f),Gold,new(.52f,.86f,.62f),Ice,new(.43f,.64f,1),new(.78f,.64f,1)};
        static readonly (string name,string art,string text,string action)[] pages={
            ("디리리빙!  우리 집이 생겼어","house","생일잔치 다음 날, 하트 문에 초인종이 달렸어요.\n소원아가 웃으며 봉투를 내밀었어요.\n“집들이 선물이야. 너희만의 집을 꾸며 봐!”\n\n하트링은 벌써 마음을 정했대요.\n“난 고양이랑 살고 싶어!”","선물 15,000원 받기"),
            ("하트 방석의 주인","kitty","“저 아이 좀 봐. 꼬리 끝이 물음표 같아!”\n하트링이 손을 내밀자 고양이가 다가왔어요.\n\n쇼핑 가게에서 고양이와 빨간 하트 방석을\n하나씩 골라 집으로 데려오세요.","쇼핑하러 가기"),
            ("첫 손님은 낙콩과 무닝","sofa","“야옹~ 배고파!” 방석에서 목소리가 났어요.\n“어? 너 말을 할 줄 알아?”\n\n고양이 밥값을 벌려고 햄버거 가게를 열었어요.\n텃밭에 씨를 심고 자고 일어나면 수확할 수 있어요.\n첫 주문을 완성해 주세요.","가게 열기"),
            ("오후 세 시에 온 편지","mail","째깍, 째깍. 시곗바늘이 세 시를 가리켰어요.\n디리리빙! 우체통에 급한 편지가 있어요.\n\n“포치코, 하트링! 큰일 났어.\n지금 마법학교로 와 줘!”\n                                쥬공록이","마법학교로"),
            ("무지개 물약 수업","teacher","“오늘은 전설의 무지개 물약을 배워 볼게요.\n아주 찾기 힘들어서 사진으로 보여 줄게요.”\n\n선생님이 안경을 고쳐 쓰셨어요.\n“귀신들이 일곱 색을 훔쳐 갔단다!”\n쥬공록이 해독제 한 병을 꼭 쥐었어요.","광장으로 달려가기"),
            ("소원아가 두 명이야!","kitty","“내가 진짜 소원아야!”  “아니야, 내가 진짜야!”\n두 친구 모두 생일에 먹은 햄버거까지 기억해요.\n고양이가 갑자기 등을 세웠어요. “하악!”\n\n말하는 모자가 속삭였어요.\n“산 너머 귀신의 집에서 마법 거울을 찾아!”","산길 따라가기"),
            ("귀신의 집","tower","구름의 빨간 버튼을 밟으면 열쇠가 나타나요.\n열쇠를 챙겨 문을 여세요. 세 방을 지나면 돼요.\n친구와 버튼과 열쇠를 나눠 맡아도 좋아요.\n\n하루 한 번만 도전할 수 있어요.\n실패하면 집에서 자고 다음 날 돌아오세요.","귀신의 집으로"),
            ("쥬공록의 비밀 연구실","cannon","거울 속에서 모래 귀신이 웃었어요.\n“일곱 색을 섞어 온 세상을 내 것으로 만들 거야!”\n\n“거울에 색을 돌려주면 정체를 볼 수 있어.”\n쥬공록이 하트 날개를 활짝 펼쳤어요.\n“해독제를 넣었어. 이제 대포를 쏴 봐!”","대포 받기"),
            ("사라진 일곱 빛깔","map","","모험 시작"),
            ("거울 속 비밀","baby","일곱 빛이 모이자 거울에 작은 귀가 비쳤어요.\n“미안해. 나도 생일잔치에 가고 싶었어.”\n\n소원아로 변신했던 건 작은 아기 귀신이었어요.\n“모래 귀신이 색을 가져다주면\n친구를 만들어 주겠다고 했어.”","손 내밀기"),
            ("네 모습 그대로 와","friends","하트링이 아기 귀신의 손을 잡았어요.\n“다음엔 네 모습 그대로 놀러 와!”\n“우리 햄버거 가게에도 와 줄래?”\n\n아기 귀신이 고개를 끄덕이자\n마지막 한 방울이 반짝이기 시작했어요.","무지개 대포 쏘기"),
            ("무지개 햄버거 파티","rainbow","펑! 사랑 마을 지붕마다 일곱 빛이 내려앉았어요.\n선생님과 요정들, 소원아와 아기 귀신이\n한 식탁에 둘러앉아 햄버거를 나눠 먹었어요.\n\n고양이는 빨간 하트 방석에서 새근새근…\n그때, 또다시 디리리빙!","우체통 열기"),
            ("마지막 색깔","letter","전설의 무지개 물약을 완성한 친구들에게.\n\n여러분이 아직 발견하지 못한\n마지막 색깔이 있답니다.\n\n                           비밀의 마법사가","그림책 덮기"),
            ("우리들의 사랑 마을","friends","일곱 색을 모두 찾았어요!\n이제 무지개 햄버거 주문이 들어와요.\n\n비밀의 방에서 원화를 다시 보거나\n연구실에서 좋아하는 지역을 골라\n무지개 대포를 시험해 보세요.","연구실로")
        };
        string ChapterName=>pages[(int)R.chapter].name;
        readonly Dictionary<string,Texture2D> prints=new();
        void Sticker(string name,float x,float y,float w,float h)
        {
            if(!prints.TryGetValue(name,out var t))prints[name]=t=Resources.Load<Texture2D>("Snow/Rainbow/"+name);
            if(t)GUI.DrawTexture(new(x-w/2,y-h/2,w,h),t,ScaleMode.ScaleToFit);
        }
        void StartRainbow(int mode)
        {
            saveKey=QuickKey;
            quest=PlayerPrefs.HasKey(saveKey)?Decode(PlayerPrefs.GetString(saveKey)):
                new BirthdayQuest{step=BirthdayQuest.Step.Done,wave=25,card=1,experience=1400,practice=740};
            pantry=quest.bag;
            Home();Begin(mode);OpenDesk(Desk.Story);
        }
        void OpenDesk(Desk next)
        {
            choosingGift=warn=false;drag=-1;desk=next;navigating=false;tipTime=0;
            SaveBirthday();
        }
        void NextPage()
        {
            switch(R.chapter){
                case Ch.Adopt:OpenDesk(Desk.Shop);return;
                case Ch.Cook:OpenDesk(Desk.Diner);return;
                case Ch.Manor:
                    if(R.failed){OpenDesk(Desk.Room);Hint("하룻밤 자고 다시 도전해요.");return;}
                    R.entered=R.day;ghostGrace=1;OpenDesk(Desk.Maze);return;
                case Ch.Journey:OpenHunt();return;
                case Ch.Home:OpenDesk(Desk.Lab);return;
                case Ch.Cannon:R.spell=8;break;
            }
            R.chapter++;
            if(R.chapter==Ch.Adopt && R.Has(0) && R.Has(1))R.chapter=Ch.Cook;
            sound.Play(R.chapter==Ch.Party?"party":"speak");
            OpenDesk(Desk.Story);
        }
        void StartColor()
        {
            desk=Desk.Town;EnterGate();
        }
        void ColorWin()
        {
            int region=round.Region;
            leadHeart=round.heart;
            if(R.chapter==Ch.Home){
                ReturnTown();OpenDesk(Desk.Lab);Hint("연습 성공! 다른 지역에도 도전해 보세요.");return;
            }
            if(!R.Win(round.wave))return;
            quest.experience+=40;quest.practice+=20;
            if(!round.Arena){EnterGate();return;}
            quest.breadUsed=false;
            ReturnTown();OpenDesk(Desk.Story);
            Hint(RQ.Places[region]+" 완료!   "+RQ.Spells[region]+" 물약을 배웠어요.");
        }
        void RainbowUpdate()
        {
            if(R.timeout>0 && desk!=Desk.Maze){desk=Desk.Maze;}
            if(desk==Desk.Quiz){QuizUpdate();return;}
            if(Input.GetKeyDown(KeyCode.J) && R.timeout<=0){OpenHunt(R.chapter!=Ch.Journey);return;}
            if(Input.GetKeyDown(KeyCode.Escape) && R.timeout<=0){OpenDesk(desk==Desk.Pets?Desk.Room:desk==Desk.Story?Desk.Town:Desk.Story);return;}
            if(desk==Desk.Story && Input.GetKeyDown(KeyCode.Return)){NextPage();return;}
            if(desk!=Desk.Maze)return;
            if(R.timeout>0){
                R.timeout-=Time.deltaTime;
                if(R.timeout<=0){R.timeout=0;OpenDesk(Desk.Room);Hint("집에 돌아왔어요. 한숨 자고 다시 도전해요.");}
                return;
            }
            R.patrol+=Time.deltaTime*1.25f;
            ghostGrace-=Time.deltaTime;
            void StepKey(KeyCode k,int d,bool two){
                if(Input.GetKeyDown(k)){R.Move((two?R.other:R.cursor)+d,two);SaveBirthday();}
            }
            StepKey(KeyCode.A,-1,false);StepKey(KeyCode.D,1,false);StepKey(KeyCode.W,-3,false);StepKey(KeyCode.S,3,false);
            StepKey(KeyCode.LeftArrow,-1,duo);StepKey(KeyCode.RightArrow,1,duo);StepKey(KeyCode.UpArrow,-3,duo);StepKey(KeyCode.DownArrow,3,duo);
            if(Input.GetKeyDown(KeyCode.Space))Ribbon();
            if(R.chapter!=Ch.Manor){OpenDesk(Desk.Story);return;}
            if(ghostGrace<=0 && (R.cursor==R.Guard || duo && R.other==R.Guard)){
                ghostGrace=1.8f;R.lives--;sound.Play("hit");
                if(R.lives<=0){R.failed=true;R.timeout=5;}
                SaveBirthday();
            }
        }
        void Ribbon(){if(R.ribbons>0 && R.timeout<=0){R.ribbons--;ghostGrace=4;SaveBirthday();}}
        void RainbowGUI()
        {
            Paint(new(0,0,960,540),Color.white,village);
            Paint(new(0,0,960,540),new(.11f,.08f,.24f,.64f));
            Panel(16,12,928,60,Plum);
            Caption(25,16,331,50,$"두 번째 이야기    /    {R.day}일째    ·    {R.money:N0}원",17,Paper);
            for(int i=0;i<7;i++)Dot(380+28*i,42,18,i<R.Colors?Spectrum[i]:new(.34f,.29f,.46f));
            if(R.timeout>0){Panel(105,148,750,220,Paper);Caption(120,190,720,124,$"귀신에게 들켰어요!   {Mathf.CeilToInt(R.timeout)}초 뒤 집으로 돌아가요.",24,Plum);return;}
            if(Button(590,19,106,"기록",Ice))OpenFiles(false);
            if(Button(706,19,108,duo?"2인 협동":"혼자",Pink)){duo=!duo;leadHeart=false;SaveBirthday();}
            if(Button(823,19,109,"마을",Gold)){OpenDesk(Desk.Town);return;}
            Panel(16,89,928,373,Plum);Panel(16,83,928,373,Paper);
            if(warn)WarningGUI();else switch(desk){
                case Desk.Story:StoryPage();break;
                case Desk.Maze:MazeGUI();break;
                case Desk.Pets:PetGUI();break;
                case Desk.Shop:ShopGUI();break;
                case Desk.Room:RoomGUI();break;
                case Desk.Diner:DinerGUI();break;
                case Desk.Lab:LabGUI();break;
                case Desk.Art:GalleryGUI();break;
                case Desk.Sketch:SketchGUI();break;
                case Desk.Quiz:QuizGUI();break;
            }
            if(quest.step!=BirthdayQuest.Step.Done && desk==Desk.Quiz){
                Caption(50,470,860,52,"여기서 번 돈은 2부 쇼핑 가게에서 쓸 수 있어요.",18,Paper);
                return;
            }
            string[] labels={"이야기","쇼핑 가게","우리 집","햄버거 가게","연구실","작가의 그림책"};
            for(int i=0;i<6;i++){
                var dest=(Desk)(i<4?i+1:i+2);
                if(Button(12+129*i,478,122,labels[i],desk==dest?Gold:Paper))OpenDesk(dest);
            }
            if(Button(787,478,161,"덧셈 뺄셈 하기",desk==Desk.Quiz?Gold:Pink) && desk!=Desk.Quiz)StartQuiz();
            if(tipTime>Time.time){Pill(134,75,692,39,Plum);Caption(134,75,692,39,tip,17,Gold);}
        }
        void StoryPage()
        {
            var p=pages[(int)R.chapter];
            bool journey=R.chapter==Ch.Journey;
            Panel(32,99,377,341,new(1,.89f,.78f));
            Dot(221,263,302,new(1,.97f,.88f));
            float bob=5*Mathf.Sin(Time.time*2);
            Sticker(p.art,220,239+bob,316,221);
            if(R.chapter==Ch.Manor)Sticker("hills",224,317,337,105);
            if(R.chapter==Ch.Class) Sticker("bottles",221,356,237,45);
            if(R.chapter==Ch.Twins){Friend(2,91,335,87);Friend(2,350,335,87);}
            if(R.chapter==Ch.Party)for(int i=0;i<52;i++)Dot(47+i*37%349,112+(i*43+Time.time*55)%309,8,Spectrum[i%7]);
            Caption(424,103,494,55,p.name,28,Plum);
            string body=p.text;
            if(journey)body=$"제{6+R.Colors}지역   ·   {RQ.Places[R.Colors]}    {R.cleared%5+1} / 5\n\n{RQ.Bosses[R.Colors]}에게서 색을 되찾아요.\n적을 클릭해 사냥하고 K로 능력치를 올려요.\nG 직업 기술     Q 물약 선택     E 대포 발사\nK에서 난이도를 바꿔도 보상은 같아요.";
            Caption(420,162,500,193,body,18,Ink);
            if(journey){
                if(Button(435,371,227,"필드 사냥",Gold))OpenHunt();
                ModeButton(675,371,227);
            }else if(Button(526,371,285,p.action+"   ›",Gold))NextPage();
            if(!journey && Button(73,388,295,"J    자유 사냥  ·  성장",Ice))OpenHunt(true);
        }
    }
}

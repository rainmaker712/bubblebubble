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
        static RainbowData.PageEntry[] pages => RainbowData.Load().pages;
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
            if(quest.NeedsStory){OpenStoryHunt();return;}
            switch(R.chapter){
                case Ch.Adopt:if(R.Has(0) && R.Has(1))break;OpenDesk(Desk.Shop);return;
                case Ch.Cook:OpenDesk(Desk.Diner);return;
                case Ch.Manor:
                    if(R.failed){OpenDesk(Desk.Room);Hint("하룻밤 자고 다시 도전해요.");return;}
                    R.entered=R.day;ghostGrace=1;OpenDesk(Desk.Maze);return;
                case Ch.Journey:OpenHunt();return;
                case Ch.Home:OpenDesk(Desk.Lab);return;
                case Ch.Cannon:R.spell=8;break;
            }
            R.chapter++;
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
            }else if(Button(526,371,285,quest.NeedsStory?"사냥  ·  "+quest.StoryGoal:p.action+"   ›",Gold))NextPage();
            if(!journey && Button(73,388,295,"J    자유 사냥  ·  성장",Ice))OpenHunt(true);
        }
    }
}

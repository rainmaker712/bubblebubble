using System;
using UnityEngine;

namespace BubbleBubble
{
    public partial class SnowApp
    {
        const string QuickKey="BirthdayRPG.rainbow.1";
        const string ManualKey="BirthdayRPG.manual.";
        [Serializable]
        public class Bookmark
        {
            public int version=1;
            public string date, location, battle;
            public BirthdayQuest progress;
            public int wave=-1, screen;
            public bool duo, heart, hunting;
            public Vector2 lead, partner;
            public SnowRound Restore()
            {
                var r=new SnowRound(wave,duo,heart);
                JsonUtility.FromJsonOverwrite(battle,r);
                r.inventory=progress.bag;
                return r;
            }
        }
        bool files, loading;
        int confirm;
        string fileNote="";
        readonly Bookmark[] slots=new Bookmark[3];
        static BirthdayQuest Decode(string data)
        {
            var q=new BirthdayQuest();
            try { JsonUtility.FromJsonOverwrite(data,q); }
            catch(ArgumentException){ Debug.LogWarning("저장 기록을 읽지 못했어요."); }
            q.growth??=new HeroGrowth();
            q.rainbow??=new RainbowQuest();q.rainbow.Prepare();
            q.bag??=new SnowPantry();
            if(q.rainbow.decor?.Length!=12)q.rainbow.decor=new Vector2[12];
            if(q.hunt?.enemies==null)q.hasHunt=false;
            return q;
        }
        void OpenFiles(bool read)
        {
            files=true; loading=read;confirm=-1;fileNote="";
            for(int i=0;i<3;i++){
                slots[i]=null;
                string raw=PlayerPrefs.GetString(ManualKey+i);
                if(raw.Length==0) continue;
                try {
                    var b=JsonUtility.FromJson<Bookmark>(raw);
                    if(b.version!=1 || b.progress?.bag==null || b.progress.rainbow==null || b.progress.growth==null || b.hunting && b.progress.hunt?.enemies==null ||
                       b.wave < -1 || b.wave>=60 || b.screen<0 || b.screen>(int)Desk.Pets ||
                       b.wave>=0 && (string.IsNullOrEmpty(b.battle) || b.Restore().clouds==null))
                        throw new FormatException();
                    b.progress.rainbow.Prepare();slots[i]=b;
                } catch(Exception){ fileNote="읽을 수 없는 기록이 있어요. 다른 칸을 골라 주세요."; }
            }
        }
        bool HandleFiles()
        {
            if(files){
                if(Input.GetKeyDown(KeyCode.Escape))files=false;
                return true;
            }
            if(Input.GetKeyDown(KeyCode.F9)){OpenFiles(true);return true;}
            if(!title && Input.GetKeyDown(KeyCode.F5)){OpenFiles(false);return true;}
            return false;
        }
        void UseSlot(int i)
        {
            if(loading){
                var b=slots[i];
                if(b==null)return;
                var restored=b.wave>=0?b.Restore():new SnowRound();
                // A loaded copy has its own autosave. The manual bookmark stays immutable.
                saveKey=ManualKey+i+".auto";
                PlayerPrefs.SetString("BirthdayRPG.recent",saveKey);
                photoOpen=photoPending=false;selectedArea=-1;atlas=growthOpen=false;hunting=b.hunting;hits.Clear();strokes.Clear();practiceWave=b.wave>=25?b.wave:25;
                quest=b.progress;pantry=quest.bag;duo=b.duo;leadHeart=b.heart;
                lead=b.lead;partner=b.partner;approach=leaf=picture=-1;after=null;
                field=cafe=skills=title=navigating=trial=fridge=false;receipt=null;
                choosingGift=warn=false;tipTime=bubbleUntil=0;drag=-1;gallery=0;ghostGrace=1;
                round=restored;paused=b.wave>=0;page=paused?story.intro.Length:-1;
                desk=(Desk)b.screen;
                SaveBirthday();files=false;return;
            }
            if(Playing && round.Dying){fileNote="다시 일어나면 저장할 수 있어요.";return;}
            var mark=new Bookmark{
                date=DateTime.Now.ToString("yyyy.MM.dd   HH:mm"),progress=quest,
                hunting=hunting,location=hunting?$"필드   {AreaName(Hunt.wave)}   ·   HP {Hunt.hp}":Playing?$"전투   {round.wave/5+1} 지역 · {round.wave%5+1} 구간  /  목숨 {round.lives}":
                    desk==Desk.Quiz?"덧셈 뺄셈 하기":desk!=Desk.Town?"2부   "+ChapterName:"마을   "+Goal,
                wave=Playing?round.wave:-1,battle=Playing?JsonUtility.ToJson(round):null,
                duo=duo,heart=Playing?round.heart:leadHeart,lead=lead,partner=partner,screen=(int)desk
            };
            PlayerPrefs.SetString(ManualKey+i,JsonUtility.ToJson(mark));
            PlayerPrefs.Save();
            OpenFiles(false);fileNote=$"{i+1}번 칸에 저장했어요.";
        }
        void FileGUI()
        {
            Paint(new(0,0,960,540),Color.white,village);
            Paint(new(0,0,960,540),new(.07f,.05f,.17f,.6f));
            Panel(83,44,794,452,Plum);
            Caption(115,59,370,52,loading?"기록 불러오기":"모험 저장하기",28,Paper);
            if(!title && Button(510,63,155,loading?"저장하기":"불러오기",Ice))OpenFiles(!loading);
            if(Button(677,63,163,"Esc   닫기",Pink))files=false;
            for(int i=0;i<3;i++){
                int y=129+i*94;var b=slots[i];
                Panel(113,y,734,82,Paper);
                Sticker(new[]{"kitty","heart","rainbow"}[i],159,y+41,52,55);
                Caption(197,y+4,414,31,$"{i+1}   ·   "+(b==null?"빈 저장칸":b.date+(b.duo?"    2인":"    1인")),16,Plum);
                Caption(183,y+34,452,39,b?.location??"새로운 이야기를 담아 보세요",17,Ink);
                if(loading && b==null)continue;
                if(Button(649,y+18,176,confirm==i?(loading?"정말 불러오기":"덮어쓰기 확인"):loading?"불러오기":"여기에 저장",confirm==i?Pink:Gold)){
                    if(confirm!=i && (loading || PlayerPrefs.HasKey(ManualKey+i)))confirm=i;
                    else {UseSlot(i);return;}
                }
            }
            if(loading && PlayerPrefs.HasKey("BirthdayRPG.recent") && confirm<0 && fileNote==""){
                if(Button(254,418,446,"불러온 모험의 최근 자동 저장으로",Ice)){
                    saveKey=PlayerPrefs.GetString("BirthdayRPG.recent");
                    quest=Decode(PlayerPrefs.GetString(saveKey,"{}"));pantry=quest.bag;
                    files=title=skills=field=trial=cafe=growthOpen=hunting=paused=navigating=false;
                    leaf=picture=-1;after=null;Home();Begin(1);
                    desk=quest.step==BirthdayQuest.Step.Done?Desk.Story:Desk.Town;
                }
            }else Caption(90,412,780,65,fileNote!=""?fileNote:loading?"현재 진행을 바꿔요. 수동 기록은 그대로 남아요.":
                "전투는 그 자리에서, 대화 · 앞뜰 · 카페는 마을에서 다시 시작해요.",16,Paper);
        }
    }
}

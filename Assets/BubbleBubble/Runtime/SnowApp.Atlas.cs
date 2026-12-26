using UnityEngine;

namespace BubbleBubble
{
    public partial class SnowApp
    {
        int atlasTab,selectedArea=-1;
        static readonly string[] Relics={"없음","별빛 연필","하트 리본","구름 신발"};
        static readonly string[] RelicArt={"","pen","bow","shoes"};
        static readonly string[] Landmarks={"garden","bun","sweet","house","hills","tree","tower","spark","sand","switch","spider","rainbow"};
        float AdvanceStride(float phase,Vector2 before,Vector2 after)
        {
            float distance=(after-before).magnitude;
            return distance<.01f?0:(phase+distance*.085f)%(2*Mathf.PI);
        }
        void AtlasGUI()
        {
            Paint(new(0,0,960,540),new(.08f,.04f,.19f,.77f));
            Panel(36,24,888,496,Plum);Panel(36,18,888,496,Paper);
            string[] tabs={"여행 지도","퀘스트 일지","장비"};
            for(int i=0;i<3;i++)
                if(Button(60+170*i,35,158,tabs[i],i==atlasTab?Gold:Ice)){
                    atlasTab=i;sound.Play("select");
                }
            if(Button(589,35,145,"K   성장",Pink))atlas=false;
            if(Button(747,35,150,"닫기",Ice))atlas=skills=growthOpen=false;
            Panel(60,97,837,47,Plum);
            string objective=quest.step==BirthdayQuest.Step.Done && R.chapter==RainbowQuest.Chapter.Journey?
                AreaName(25+R.cleared)+"   ·   빛깔 되찾기   "+(R.cleared%5+1)+" / 5":Goal;
            Caption(65,99,827,42,"오늘의 모험     /     "+objective,18,Paper);
            if(atlasTab==0)RouteGUI();
            else if(atlasTab==1)TasksGUI();
            else RelicsGUI();
        }
        void RouteGUI()
        {
            int progress=quest.Completed;
            bool journey=quest.step==BirthdayQuest.Step.Travel || R.chapter==RainbowQuest.Chapter.Journey;
            Vector2 Node(int i)=>new(164+210*(i/4%2==0?i%4:3-i%4),196+95*(i/4));
            for(int i=1;i<12;i++){
                var p=Node(i-1);var q=Node(i);
                Paint(new(Mathf.Min(p.x,q.x),Mathf.Min(p.y,q.y),Mathf.Abs(p.x-q.x)+6,Mathf.Abs(p.y-q.y)+6),progress>=i*5?Gold:new Color(.8f,.75f,.82f));
            }
            for(int i=0;i<12;i++){
                var p=Node(i);
                bool current=journey && progress/5==i;
                bool cleared=progress>=(i+1)*5;
                Panel(p.x-96,p.y-36,192,77,current?Gold:cleared?Ice:new Color(.88f,.85f,.91f));
                Sticker(Landmarks[i],p.x-64,p.y,45,50);
                Caption(p.x-41,p.y-32,135,30,AreaName(i*5),15,Ink);
                Caption(p.x-41,p.y,135,29,current?"진행 중  "+(progress%5+1)+"/5":cleared?"완료  ·  재방문":"잠김",14,Plum);
                if(GUI.Button(new(p.x-96,p.y-36,192,77),GUIContent.none,GUIStyle.none)){
                    if(current || cleared){selectedArea=i;sound.Play("select");return;}
                    sound.Play("retry");
                }
            }
            if(selectedArea>=0 && (quest.CanVisit(selectedArea) || journey && selectedArea==progress/5)){
                Caption(61,443,202,42,AreaName(selectedArea*5),17,Ink);
                for(int i=0;i<5;i++){
                    int wave=selectedArea*5+i;
                    bool next=journey && wave==progress;
                    if(wave>=progress && !next)break;
                    if(Button(265+i*126,441,116,next?"이어하기":i==4?"보스":$"{i+1}구역",next?Gold:Ice)){
                        OpenHunt(!next,false,wave);return;
                    }
                }
                return;
            }
            Caption(60,442,836,43,"노란 곳은 이야기 계속하기    ·    파란 곳은 자유 사냥    ·    회색은 이야기를 진행하면 열려요",16,Plum);
        }
        void TasksGUI()
        {
            Caption(65,149,830,38,$"마을의 사냥 의뢰    ·    누적 {Stats.hunts}마리    /    별 조각 {Stats.shards}개",18,Ink);
            for(int i=0;i<HeroGrowth.Goals.Length;i++){
                int target=HeroGrowth.Goals[i],x=65+420*(i%2),y=194+99*(i/2);
                bool done=(Stats.awards&(1<<i))!=0;
                Panel(x,y,407,87,new(1,.91f,.8f));
                Caption(x+7,y+6,244,31,$"퇴치 {Mathf.Min(target,Stats.hunts)} / {target}   ·   조각 +{3+i}",16,Ink);
                Meter(x+25,y+40,205,(float)Stats.hunts/target,Ice);
                Caption(x+6,y+49,244,30,i<3?Relics[i+1]+" 해금":"별 조각으로 무기를 강화해요",15,Plum);
                if(done || Stats.hunts<target)Caption(x+250,y+20,145,45,done?"받았어요":"진행 중",17,Plum);
                else if(Button(x+254,y+20,135,"보상 받기",Gold) && Stats.Claim(i)){SaveBirthday();sound.Play("hat");}
            }
        }
        bool CloudSet=>quest.card==1 && Stats.accessory==1;
        void RelicsGUI()
        {
            Caption(65,154,830,42,$"장착 중    {Relics[Stats.accessory]}    ·    장비 등급 {Stats.Rank}    ·    무기 강화 3단계마다 등급 상승",17,Ink);
            Caption(60,473,840,36,CloudSet?"★ 둥실 별빛 모자   ·   구름 카드 + 별빛 연필   ·   매초 MP +1":"구름 카드와 별빛 연필을 함께 착용하면 매초 MP +1",15,Plum);
            string[] effects={"","공격 +"+Stats.Rank*3,"받는 피해 −"+Stats.Rank*2,"이동 +"+Stats.Rank*15};
            for(int i=1;i<=3;i++){
                int x=68+(i-1)*280;
                bool equipped=Stats.accessory==i;
                Panel(x,209,260,265,equipped?new(1,.88f,.62f):new(.88f,.92f,1));
                Sticker(RelicArt[i],x+130,276,120,108);
                Caption(x,335,260,55,Relics[i]+"\n"+effects[i],18,Plum);
                if((Stats.awards&(1<<(i-1)))==0)Caption(x,398,260,50,HeroGrowth.Goals[i-1]+"마리 의뢰 보상",17,Ink);
                else if(Button(x+29,403,202,equipped?"해제":"장착",equipped?Pink:Ice) && Stats.Equip(equipped?0:i)){
                    SaveBirthday();sound.Play("crystal");
                }
            }
        }
    }
}

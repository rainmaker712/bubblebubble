using UnityEngine;
namespace BubbleBubble
{
    public partial class RainbowHunt
    {
        public bool pressed,hasKey,springUsed;
        public float snared;
        public int Floor=>wave%5;
        public bool Puzzle=>!lesson && (Floor==2 || Floor==3);
        public bool Strawberry=>storyId==1+(int)BirthdayQuest.Step.Ghost;
        public bool rescued;
        public static readonly Vector2 Cave=new(1180,650);
        public bool RescueCat(){
            if(!Strawberry || rescued || !Victory || (hero-Cave).magnitude>62)return false;
            rescued=true;
            enemies.Add(new Mob{boss=true,kind=0,hp=125,max=125,pos=new(900,500),home=new(900,500)});
            return true;
        }
        public bool Complete=>(!Strawberry || rescued) && Victory && (!Puzzle || hasKey);
        public int Streams=>lesson || wave==0?0:Boss?1:1+(wave+Area)%2;
        public float Channel(int i)=>i==0?608:1024;
        public float Bridge(int i)=>250+((wave*2+Area+i*3)%5)*100;
        public Vector2 Plate=>new(Floor==3?810:478,Mathf.Clamp(Bridge(0),307,586));
        public Vector2 DungeonKey=>new(Floor==3?335:1140,900-Bridge(0));
        public Vector2 Spring=>new(770,Bridge(0));
        public Vector2 GoalPoint{
            get{
                if(Strawberry && Victory && !rescued)return Cave;
                if(Puzzle && !hasKey)return pressed?DungeonKey:Plate;
                int target=Nearest(hero,3000);
                return target<0?Exit:enemies[target].pos;
            }
        }
        public float Terrain(Vector2 p){
            if(flight>0)return 1;
            for(int i=0;i<Streams;i++){
                if(Mathf.Abs(p.x-Channel(i))>52)continue;
                if(Mathf.Abs(p.y-Bridge(i))<61 || pressed && Mathf.Abs(p.y-460)<56)return 1.32f;
                return .54f;
            }
            return 1;
        }
        public bool Touch(Vector2 p){
            if(!Puzzle || hasKey)return false;
            if(!pressed && Vector2.Distance(p,Plate)<54){pressed=true;return true;}
            if(pressed && Vector2.Distance(p,DungeonKey)<54){hasKey=true;return true;}
            return false;
        }
    }

    public partial class SnowApp
    {
        static readonly string[] Traits={"추격","모래 포격","번개","치유","흡혈","거미줄","돌진"};
        static readonly Color[] Water={new(.25f,.75f,.84f),new(.95f,.63f,.17f),new(.38f,.61f,.91f),new(.62f,.45f,.84f)};
        void DungeonStep(bool duo){
            var h=Hunt;
            bool Near(Vector2 p)=>Vector2.Distance(h.hero,p)<54 || duo && Vector2.Distance(h.ally,p)<54;
            if(h.RescueCat()){
                Hint("고양이 구출! 그림자가 있는 진짜 딸기 유령을 찾아요.");
                sound.Play("gate");SaveBirthday();
            }
            if(h.Touch(h.hero) || duo && h.Touch(h.ally)){
                sound.Play("gate");Hint(h.hasKey?"열쇠 획득! 남은 적을 물리쳐요.":"지름길이 열렸어요! 금빛 화살표를 따라가요.");
                SaveBirthday();
            }
            if(h.Boss && !h.springUsed && Near(h.Spring)){
                h.springUsed=true;h.hp=Stats.Health(quest.Level);h.mp=60;h.shield=2;
                sound.Play("magic");Hint("회복 샘  ·  HP와 MP가 가득 찼어요.");SaveBirthday();
            }
        }
        void DungeonGround(){
            var h=Hunt;
            for(int i=0;i<h.Streams;i++){
                float x=h.Channel(i)-view.x;
                Color river=Water[h.Area%4];river.a=.82f;
                Paint(new(x-50,0,100,540),river);
                for(int j=0;j<44;j++){
                    float y=j*21-view.y;
                    if(y< -30 || y>570)continue;
                    for(int side=-1;side<=1;side+=2){
                        float bank=x+side*(40+Mathf.Sin(j*.72f)*4);
                        Dot(bank,y,39,new(.27f,.36f,.36f,.52f));
                        Dot(bank,y,34,Paper);
                        Dot(bank-side*2,y,33,river);
                    }
                }
                for(int j=0;j<24;j++){
                    float y=(j*39+Time.time*22)%900-view.y;
                    Pill(x-42+(j*27)%64,y,17,3,new(1,1,1,.6f));
                }
                void Crossing(float y){
                    y-=view.y;
                    Panel(x-68,y-59,136,118,new(.35f,.22f,.26f));
                    for(int j=-3;j<=3;j++){
                        float u=x+j*18;
                        Paint(new(u-8,y-55,16,110),j%2==0?new(1,.81f,.55f):new(.93f,.68f,.43f));
                        Dot(u,y-44,4,Plum);Dot(u,y+44,4,Plum);
                    }
                }
                Crossing(h.Bridge(i));
                if(h.pressed && Mathf.Abs(h.Bridge(i)-460)>20)Crossing(460);
            }
            void Mark(Vector2 pos,string art,string text){
                var p=pos-view;Dot(p.x,p.y,72+4*Mathf.Sin(Time.time*5),Gold);
                Sticker(art,p.x,p.y,56,56);
                Pill(p.x-46,p.y+32,92,24,Plum);Caption(p.x-46,p.y+32,92,24,text,14,Paper);
            }
            if(h.Strawberry && !h.rescued){
                for(int j=0;j<13;j++){
                    var track=Vector2.Lerp(new(370,460),RainbowHunt.Cave,j/13f)-view;
                    Dot(track.x,track.y+j%2*11,10,Plum);
                }
                if(h.Victory)Mark(RainbowHunt.Cave,"kitty","동굴 입구");
            }
            if(h.Puzzle && !h.hasKey){
                if(!h.pressed)Mark(h.Plate,"switch","발판 밟기");
                else Mark(h.DungeonKey,"key","열쇠 줍기");
            }
            if(h.Boss && !h.springUsed)Mark(h.Spring,"heart","회복 샘");
        }
        void MonsterSupport(RainbowHunt.Mob m,float dt){
            if(m.boss || m.kind!=3 || (m.support-=dt)>0)return;
            foreach(var ally in Hunt.enemies){
                if(ally==m || ally.hp<=0 || ally.hp>=ally.max || Vector2.Distance(ally.pos,m.pos)>330)continue;
                int amount=Mathf.Min(ally.max-ally.hp,Mathf.Max(5,m.max/6));
                ally.hp+=amount;m.support=4;
                hits.Add((ally.pos,"+"+amount,Time.time,Ice));return;
            }
        }
    }
}

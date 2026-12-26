using UnityEngine;
using System.IO;

namespace BubbleBubble
{
    public partial class HeroGrowth
    {
        public int errands,weaponTier,fishCaught,herbs,outfit;
        public static readonly string[] Grades={"나무","딸기","얼음 수정","하트 수호자","무지개 기사"};
        public int WeaponAttack=>Tier*2+(CharmPower==1?3:0);
        public int Tier=>Mathf.Clamp(Mathf.Max(weaponTier,gear/3),0,4);
        public bool EarnWeapon(int area){
            int next=Mathf.Min(4,1+area/3);
            if(next<=weaponTier)return false;
            weaponTier=next;return true;
        }
    }
    public partial class RainbowHunt
    {
        public Vector2 web;
        public float sprint;
        public Vector2 chest;
        public bool chestOpen;
        public bool OpenChest(HeroGrowth g){
            if(chestOpen || chest==Vector2.zero || (hero-chest).magnitude>66)return false;
            chestOpen=true;g.shards+=2;return true;
        }
        public float webTime;
        public int mirrorRole;
        public float dayTime,restock,slow,flourish,jump,flinch;
        public Vector2 facing=Vector2.right,aimPoint,origin;
        public int finishRole,charge;
        [System.NonSerialized] public bool camp;
        public bool harvested;
        public bool Roaming=>practice && !lesson && storyId==0;
        public Vector2 Resource=>new(Area%2==0?560:1110,Area%3==0?320:595);
        public bool Fish=>Area%2==0;
        public bool Gather(HeroGrowth g){
            if(harvested || (g.errands & 1<<Area)!=0 || Vector2.Distance(hero,Resource)>70)return false;
            harvested=true;
            if(Fish)g.fishCaught++;else g.herbs++;
            return true;
        }
        public bool Deliver(HeroGrowth g){
            if(!harvested || (g.errands & 1<<Area)!=0)return false;
            g.errands|=1<<Area;g.shards+=5;return true;
        }
    }
    public partial class SnowApp
    {
        static readonly string[] Visitors={"pochacco","keroppi","pekkle","kuromi","tuxedosam","hellokitty","pompompurin","gudetama","mymelody","cinnamon","hangyodon","badtzmaru"};
        static readonly string[] VisitorNames={"포차코","케로케로케로피","페클","쿠로미","턱시도샘","헬로키티","폼폼푸린","구데타마","마이멜로디","시나모롤","한교동","배드바츠마루"};
        readonly Texture2D[] portraits=new Texture2D[12];
        readonly bool[] lookedUp=new bool[12];
        // Optional local gallery. Never copy these files into Resources or exported postcards.
        Texture2D LocalPortrait(int area){
            if(lookedUp[area])return portraits[area];
            lookedUp[area]=true;
#if UNITY_EDITOR_OSX || UNITY_STANDALONE_OSX
            string root=Path.GetFullPath(Path.Combine(Application.dataPath,Application.isEditor?"..":"../../../.."));
            string folder=Path.Combine(root,"imgs","sanrio",Visitors[area],"character");
            try{
                if(!Directory.Exists(folder))return null;
                foreach(string file in Directory.GetFiles(folder,"list-*.png")){
                    if(new FileInfo(file).Length>4000000)continue;
                    var texture=new Texture2D(2,2);
                    if(texture.LoadImage(File.ReadAllBytes(file),true))return portraits[area]=texture;
                    Destroy(texture);
                }
            }catch(IOException){return null;}catch(System.UnauthorizedAccessException){return null;}
#endif
            return null;
        }
        static readonly string[] FinishNames={"대지 가르기","무지개 메테오","화살비"};
        void Ultimate(){
            var h=Hunt;
            int target=h.Nearest(h.hero,510);
            if(target<0 || h.charge<5)return;
            int role=(int)Stats.Role(leadHeart);
            h.charge=0;h.flourish=.65f;h.finishRole=role;h.origin=h.hero;h.aimPoint=h.enemies[target].pos;
            h.shield=Mathf.Max(h.shield,.7f);
            sound.Play(role==0?"crystal":"magic");Hint(FinishNames[role]+"!");
            var dir=(h.aimPoint-h.origin).normalized;
            foreach(var m in h.enemies){
                if(m.hp<=0)continue;
                var delta=m.pos-h.origin;
                float along=Vector2.Dot(delta,dir);
                bool hit=role==0?along>=0 && along<550 && (delta-dir*along).magnitude<100:
                    role==1?(m.pos-h.aimPoint).magnitude<190:delta.magnitude<510;
                if(hit)DamageField(m,(Stats.Attack(quest.Level)+Stats.WeaponAttack)*(role==2?3:5));
            }
            SaveBirthday();
        }
        void JourneyEffects(){
            var h=Hunt;
            if(h.flourish<=0)return;
            float t=1-h.flourish/.65f;
            var dir=(h.aimPoint-h.origin).normalized;
            for(int i=0;i<12;i++){
                var d=Turn(Vector2.right,i*2.4f);
                if(h.finishRole==0){
                    var a=h.origin-view+dir*i*44;
                    WeaponLine(a,a+dir*44+d*25,10*(1-t),Gold);
                }else if(h.finishRole==1){
                    var p=h.aimPoint-view+d*i*14;
                    WeaponLine(p+new Vector2(-110,-310)*(1-t),p+new Vector2(-110,-310)*(.8f-t),10,Spectrum[i%7]);
                }else Arrow(h.origin-view+d*190+Vector2.up*(t*400-300),Vector2.up,true);
            }
        }
        void CampGUI(){
            var h=Hunt;int area=h.Area;
            Paint(new(0,0,960,540),new(.08f,.06f,.22f,.65f));
            Panel(102,39,756,458,Paper);
            var guest=LocalPortrait(area);
            if(guest)GUI.DrawTexture(new Rect(133,100,151,148),guest,ScaleMode.ScaleToFit);
            else Friend(area%5,206,170,120);
            Caption(115,244,185,32,guest?VisitorNames[area]:"마을 친구",16,Plum);
            Caption(143,48,674,44,AreaName(h.wave)+"   ·   모험 캠프",24,Ink);
            bool done=(Stats.errands & 1<<area)!=0;
            string task=h.Fish?"물고기":"약초";
            Caption(301,100,518,57,done?"고마워! 이 지역 의뢰를 마쳤어.":$"{task} 하나만 가져다줄래? 별 조각 5개를 줄게!",17,Ink);
            if(!done && Button(352,161,414,h.harvested?task+" 건네기":h.Fish?"낚시터로 이동":"약초밭으로 이동",Gold)){
                if(h.Deliver(Stats)){sound.Play("coin");SaveBirthday();}
                else{h.focus=-1;h.walking=true;h.end=h.Resource;h.camp=false;}
                return;
            }
            int explored=0;
            for(int i=0;i<24;i++)if((h.explored & 1<<i)!=0)explored++;
            Caption(290,212,539,36,$"탐험 {explored*100/24}%   ·   낚시 {Stats.fishCaught}   ·   약초 {Stats.herbs}   ·   친밀도 {Stats.bond}",16,Ink);
            Caption(290,250,539,36,$"무기   {HeroGrowth.Grades[Stats.Tier]} +{Stats.gear}     /     보스 카드 {CountSeals()}개",16,Ink);
            if(Button(147,303,310,"꼬부이 리본과 목도리 변경",Pink)){
                Stats.outfit=(Stats.outfit+1)%3;SaveBirthday();sound.Play("select");
            }
            bool found=(Stats.treasures & 1<<area)!=0;
            if(Button(475,303,335,found?"보물 획득 완료   ·   입구로":"별빛 통로   ·   보물 위치로",Ice)){
                h.hero=found?new Vector2(310,460):h.Cache;h.ally=h.hero+Vector2.right*48;h.walking=false;h.focus=-1;h.camp=false;
            }
            if(!h.Roaming)Caption(147,355,660,52,"지역 포털은 자유 사냥에서 열려요.   ·   L 지도에서 이미 다녀온 곳으로 이동",16,Plum);
            for(int i=0;i<2;i++){
                int wave=(area+(i==0?-1:1))*5;
                if(wave>=0 && wave<quest.Completed && wave<60 && h.Roaming){
                    if(Button(147+328*i,361,310,"포털   "+AreaName(wave),Gold)){
                        h.camp=false;OpenHunt(true,false,wave);return;
                    }
                }
            }
            if(Button(320,425,320,"C   필드로 돌아가기",Ice))h.camp=false;
        }
        int CountSeals(){
            int count=0;
            for(int i=0;i<12;i++)if((Stats.seals & 1<<i)!=0)count++;
            return count;
        }
        void Landscape(){
            var h=Hunt;
            float night=.5f-.5f*Mathf.Cos(h.dayTime*.07f);
            Paint(new(0,0,960,540),new(.08f,.09f,.3f,.32f*night));
            for(int i=0;i<24;i++){
                float x=(i*173+Time.time*14)%980;
                float y=(i*79+Time.time*(h.Area%3==1?132:28))%560;
                if(night>.65f)Dot(x,y,4+2*Mathf.Sin(i+Time.time*3),Gold);
                else if(h.Area%3==1)WeaponLine(new(x,y),new(x+2,y+9),2,Ice);
                else Dot(x,y,5,h.Area%3==0?Pink:Paper);
            }
            if(h.webTime>0){
                var center=h.web-view;
                Dot(center.x,center.y,192,h.Area==10?new(.55f,.83f,1,.7f):new(1,.74f,.1f,.72f));
                if(h.Area==10)for(int i=0;i<8;i++)WeaponLine(center,center+Turn(Vector2.right,i*Mathf.PI/4)*94,3,Paper);
                Pill(center.x-63,center.y-12,126,24,Plum);
                Caption(center.x-63,center.y-12,126,24,h.Area==10?"F  거미줄 제거":"치즈 늪",14,Paper);
            }
            if(!h.chestOpen && h.chest!=Vector2.zero){
                var c=h.chest-view;
                Panel(c.x-28,c.y-23,56,46,Plum);Panel(c.x-24,c.y-19,48,38,Gold);
                Pill(c.x-25,c.y-5,50,6,Plum);Dot(c.x,c.y,13,Paper);
                Pill(c.x-65,c.y+26,130,23,Plum);Caption(c.x-65,c.y+26,130,23,"보너스 조각 +2",14,Paper);
            }
            if(!h.harvested && !h.lesson && (Stats.errands & 1<<h.Area)==0){
                var p=h.Resource-view;
                Pill(p.x-37,p.y-14,74,28,Plum);
                Caption(p.x-37,p.y-14,74,28,h.Fish?"낚시터":"약초밭",15,Ice);
            }
        }
    }
}

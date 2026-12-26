using UnityEngine;
using Ch=BubbleBubble.RainbowQuest.Chapter;
using RQ=BubbleBubble.RainbowQuest;

namespace BubbleBubble
{
    public partial class SnowApp
    {
        bool warn, choosingGift;
        void GiftGUI(){
            Sticker("kitty",480,177,144,110);
            Caption(92,235,776,85,"“매일 놀아 줘서 고마워! 여행에 가져갈 부적을 하나 골라 봐.”\n한 번 고른 부적은 계속 함께해요.",19,Plum);
            if(Button(136,340,259,"발톱 부적 · 공격 +3",Pink)&&Stats.AcceptGift(R,1))SaveBirthday();
            if(Button(410,340,259,"발바닥 부적 · 이동 +20",Gold)&&Stats.AcceptGift(R,2))SaveBirthday();
            if(Button(684,340,140,"나중에",Ice)||Stats.catGift!=0)choosingGift=false;
        }
        void Sleep(){
            if(R.Risk>=0){warn=true;return;}
            Morning();
        }
        void Morning(){
            warn=false;int old=R.stars;R.Rest();SaveBirthday();
            Hint(old<R.stars?"하늘나라에서 편히 쉬어요.":"아침이에요!   수확한 채소 "+R.harvest+"개");
        }
        void WarningGUI(){
            Sticker("kitty",480,172,124,100);
            Caption(60,226,840,90,"오래 아프고 배고픈 고양이가 있어요. 그냥 자면 하늘나라로 떠나요.\n오늘 같이 놀거나 밥을 주면 곁에 머물러요.",20,Plum);
            if(Button(218,343,250,"돌보러 가기",Gold)){R.chosen=R.Risk;OpenDesk(Desk.Pets);}
            if(Button(490,343,250,"그대로 자기",Ice))Morning();
        }
        void PetGUI(){
            var c=R.Current;
            if(c==null){OpenDesk(Desk.Room);return;}
            if(choosingGift){GiftGUI();return;}
            Panel(48,123,344,282,Color.white);
            Caption(52,132,336,42,$"{c.Personality} {c.id}   ·   {R.chosen+1} / {R.cats.Count}",21,Plum);
            Sticker("kitty",219,249,185,c.asleep?91:142);
            if(c.asleep)Caption(286,180,78,36,"Zzz",21,Plum);
            if(Button(70,339,136,"이전",Ice))R.chosen=(R.chosen+R.cats.Count-1)%R.cats.Count;
            if(Button(229,339,136,"다음",Ice))R.chosen=(R.chosen+1)%R.cats.Count;
            Caption(401,119,509,44,c.Mood+"    ·    친밀도 "+c.bond,24,Plum);
            Caption(400,165,510,41,$"밥 {R.feed}   생선 {R.fish}   치유 도구 {R.stock[12]}   "+(c.hungry>=3?"배고픔":"든든함"),17,Ink);
            string[] actions={"쓰다듬고 놀기","먹이 주기",c.asleep?"깨우기":"낮잠 자기",R.companion==c.id?"집에 두기":"데려가기","치유 도구 쓰기","우리 집"};
            for(int i=0;i<6;i++)if(Button(423+i%2*240,215+56*(i/2),223,actions[i],i==4?Pink:i%2==0?Ice:Gold)){
                if(i==5){OpenDesk(Desk.Room);return;}
                string note=R.Care(i);if(note!="")Hint(note);SaveBirthday();return;
            }
            if(R.love>=3&&Stats.catGift==0){
                if(Button(423,384,463,"고양이의 선물   ·   이야기 듣기",Pink))choosingGift=true;
            }else if(Button(423,384,463,R.cozyPets?"안심 모드: 켜짐  (굶어도 떠나지 않아요)":c.sick>0?"치유 전까지 매일 돌봐 주세요  ·  안심 모드 켜기":"안심 모드: 꺼짐  (클릭해서 안심 모드 켜기)",R.cozyPets?new(.72f,.95f,.78f):Paper)){
                R.cozyPets=!R.cozyPets;if(R.cozyPets)c.sick=0;SaveBirthday();sound.Play("select");
            }
        }
        void ShopGUI()
        {
            Caption(25,88,910,38,R.chapter==Ch.Adopt?"고양이와 하트 방석을 모두 골라 주세요.":"물건은 우리 집에서 옮길 수 있어요. 밥은 여섯 끼 분량이에요.",17,Plum);
            for(int i=0;i<RQ.Goods.Length;i++){
                int x=29+i%5*182,y=126+i/5*108;
                bool needed=R.chapter==Ch.Adopt && (i==0 || i==1)&&!R.Has(i);
                Panel(x,y,172,100,needed?new(1,.88f,.75f):Color.white);
                Sticker(RQ.Icons[i],x+31,y+26,52,44);
                Caption(x+57,y+5,113,40,RQ.Goods[i],16,Ink);
                if(Button(x+8,y+48,156,RQ.Prices[i].ToString("N0")+"원",Gold)){
                    if(needed && quest.NeedsStory){OpenStoryHunt();return;}
                    if(!R.Buy(i)){Hint("햄버거를 팔거나 집에서 나무를 돌봐 주세요.");return;}
                    sound.Play("coin");SaveBirthday();
                    if(needed && R.chapter==Ch.Cook)OpenDesk(Desk.Story);
                    else Hint(RQ.Goods[i]+" 구입 완료!");
                    return;
                }
            }
        }
        void RoomGUI()
        {
            Panel(32,100,539,331,new(1,.87f,.77f));
            Panel(38,106,527,197,new(1,.94f,.85f));
            for(int i=0;i<5;i++)Pill(55,316+i*22,492,3,new(.94f,.76f,.65f));
            Sticker("sofa",215,300,176,188); Sticker("fridge",472,235,147,202);Sticker("mail",74,188,52,76);
            Caption(50,108,504,30,"물건을 끌어서 집을 꾸며 보세요",16,Plum);
            var ev=Event.current;
            for(int i=11+R.copies.Count;i>=0;i--){
                int kind=i<12?i:R.copies[i-12].kind;
                if(!R.Has(kind) || i==1 || i==8 || i==9)continue;
                var v=i<12?R.decor[i]:R.copies[i-12].pos;
                Sticker(RQ.Icons[kind],v.x,v.y,100,69);
                if(ev.type==EventType.MouseDown && new Rect(v.x-50,v.y-35,100,70).Contains(ev.mousePosition)){drag=i;ev.Use();}
            }
            if(drag>=0){
                if(ev.type==EventType.MouseDrag){var point=new Vector2(Mathf.Clamp(ev.mousePosition.x,84,518),Mathf.Clamp(ev.mousePosition.y,149,393));if(drag<12)R.decor[drag]=point;else R.copies[drag-12].pos=point;}
                if(ev.type==EventType.MouseUp){drag=-1;SaveBirthday();}
            }
            if(R.Has(1)){
                var bed=R.Has(0)&&!R.following?R.decor[0]:new Vector2(335,367);
                Sticker("kitty",bed.x,bed.y-24+3*Mathf.Sin(Time.time*3),81,67);
                for(int k=1;k<Mathf.Min(6,R.cats.Count);k++)Sticker("kitty",56+80*k,326,68,55);
            }
            Caption(585,96,344,40,$"고양이 {R.cats.Count}마리    ·    하늘나라 {R.stars}마리",17,Plum);
            if(Button(587,142,333,R.Has(1)?"고양이 돌보기":"고양이 만나기",Pink))OpenDesk(R.Has(1)?Desk.Pets:Desk.Shop);
            Caption(587,195,159,42,R.Current?.Mood??"우리 집",16,Plum);
            if(Button(755,195,165,"나무 돌보기",Gold)){if(R.treeDay==R.day)Hint("열매는 내일 다시 열려요.");
                else{R.treeDay=R.day;R.money+=2000;Hint("나무가 열매를 맺었어요!   +2,000원");SaveBirthday();}}
            if(Button(587,248,159,"1,000원 기부",Pink)){
                if(R.money<1000)Hint("1,000원이 필요해요.");
                else{R.money-=1000;R.donations++;R.letter=true;Hint("우체부가 편지를 가져갔어요.");SaveBirthday();}
            }
            if(Button(755,248,165,"우체통 열기",Ice)){
                if(R.thanks){R.thanks=false;Hint("덕분에 따뜻한 밥을 먹었어! 고마워.  — 숲속 친구");SaveBirthday();}
                else if(R.chapter==Ch.Mail || R.chapter==Ch.Letter)OpenDesk(Desk.Story);
                else Hint("아직 새 편지가 없어요.");
            }
            if(Button(587,301,159,"비밀의 방",Pink))OpenDesk(Desk.Art);
            if(R.Has(11) && Button(61,384,208,"컴퓨터 · 주문 게임",Ice)){OpenDesk(Desk.Town);OpenCafe(4);return;}
            if(Button(755,301,165,"하룻밤 자기",Gold))Sleep();
            if(Button(587,355,159,"냉장고",Ice)){OpenDesk(Desk.Town);fridge=true;}
            if(Button(755,355,165,"그림 노트",Gold)){
                if(R.Has(2)&&(R.Has(3)||R.Has(13)||R.Has(14)))OpenDesk(Desk.Sketch);
                else Hint("쇼핑 가게에서 노트와 그림 도구를 구입해요.");
            }
            Caption(580,401,346,39,R.failed?"자고 일어나면 다시 도전할 수 있어요.":"친밀도 3이면 사랑 물약을 배워요.",15,Ink);
        }
        static readonly string[] Ingredients={"빵","고기","토마토","채소","치즈","마법"};
        static readonly string[] KitchenIcons={"bun","steak","garden","garden","sauce","rainbow"};
        void DinerGUI()
        {
            Panel(33,99,285,338,new(.86f,.94f,.87f));
            Caption(37,110,277,38,$"우리 텃밭   ·   채소 {R.harvest}개",20,Plum);
            Sticker("garden",176,195,252,87);
            if(Button(51,259,250,R.planted>0?"새싹이 자라고 있어요":"씨앗 심기",Ice)){R.planted=1;SaveBirthday();}
            if(Button(51,317,250,"자고 일어나기",Gold))Sleep();
            Caption(37,371,277,55,"하룻밤 후 채소 3개 수확\n주문당 한 개씩 사용해요.",16,Ink);
            int recipe=R.Recipe;
            string list="";
            for(int i=0;i<6;i++)if((RQ.Masks[recipe]&(1<<i))!=0)list+=(list==""?"":" + ")+Ingredients[i];
            Caption(320,98,605,45,$"{RQ.Recipes[recipe]} 햄버거   ·   {3500+1500*recipe:N0}원",23,Plum);
            Caption(320,143,605,40,list,19,Ink);
            for(int i=0;i<6;i++){
                int x=336+i%3*194,y=193+i/3*80;
                Panel(x,y,182,73,(R.selected&(1<<i))!=0?Gold:Color.white);
                Sticker(KitchenIcons[i],x+49,y+36,76,60);
                Caption(x+90,y,88,73,Ingredients[i],18,Plum);
                if(GUI.Button(new(x,y,182,73),"",GUIStyle.none)){R.selected^=1<<i;sound.Play("select");SaveBirthday();}
            }
            if(Button(405,371,434,"손님에게 건네기",Pink)){
                bool first=R.chapter==Ch.Cook;
                if(first && quest.NeedsStory){OpenStoryHunt();return;}
                if(!R.Serve()){Hint(R.harvest==0?"먼저 씨앗을 심고 하룻밤 자세요.":"주문에 적힌 재료만 골라 주세요.");return;}
                sound.Play("coin");SaveBirthday();
                if(first)OpenDesk(Desk.Story);
                Hint("맛있게 잘 먹었어!    "+(3500+1500*recipe).ToString("N0")+"원");
            }
        }
        void MazeGUI()
        {
            if(R.chapter!=Ch.Manor){OpenDesk(Desk.Story);return;}
            Caption(36,95,410,46,$"귀신의 집   {R.room+1} / 3     목숨 {R.lives}",22,Plum);
            Sticker("tower",146,227,183,167);Sticker("spider",319,217,108,125);
            Caption(37,295,422,72,R.timeout>0?$"{Mathf.CeilToInt(R.timeout)}초 뒤 집으로 돌아가요.":
                (R.key?"문으로!":R.unlocked?"열쇠를 주워요.":"빨간 버튼을 밟아요.")+"  움직이는 귀신을 피해요.\nWASD · 방향키 또는 이웃 칸 클릭",17,Ink);
            if(Button(72,378,350,$"Space   리본 {R.ribbons}회   ·   4초 보호",Pink))Ribbon();
            for(int i=0;i<9;i++){
                int x=470+148*(i%3),y=103+112*(i/3);
                Panel(x,y,138,102,i==R.Guard?Pink:Ice);
                if(i==R.ButtonCell)Sticker("switch",x+67,y+47,113,73);
                if(i==R.KeyCell&&R.unlocked&&!R.key)Sticker("key",x+69,y+49,53,81);
                if(i==R.Door)Caption(x,y,138,102,R.key?"열린 문":"잠긴 문",17,Plum);
                if(i==R.Guard)Sticker("fang",x+86,y+53,72,76);
                if(i==R.cursor || duo && i==R.other){
                    if(ghostGrace>0)Dot(x+45,y+50,79,Gold);
                    if(i==R.cursor)Friend(0,x+42,y+52,58);
                    if(duo && i==R.other)Friend(4,x+97,y+52,58);
                }
                if(GUI.Button(new(x,y,138,102),"",GUIStyle.none)){
                    R.Move(i,false);SaveBirthday();
                    if(R.chapter!=Ch.Manor){OpenDesk(Desk.Story);return;}
                }
            }
        }
        static readonly string[] ArtPages={"house","mail","tree","bed","kitty","notebook","pen","book","sweet","doll","shoes","food","fish","clock","pc","bow","sofa","fridge","garden","steak","bun","sauce","map","spider","fang","boot","spark","puff","baby","sand","friends","hills","ribbon","tower","key","switch","teacher","bottles","rainbow","cannon","heart","letter"};
        int crayon=1;
        void SketchGUI()
        {
            string[] names={"연필","색연필","크레파스"};
            for(int j=0;j<3;j++)if(Button(557+j*119,131,111,names[j],j==R.tool?Gold:Ice)){R.tool=j;crayon=1;}
            Caption(554,180,361,38,$"{names[R.tool]}   ·   {R.stock[RQ.Tools[R.tool]]}칸 남음",18,Plum);
            if(R.drawing?.Length!=260)R.drawing=new int[260];
            for(int i=0;i<8;i++){
                int x=585+i%4*76,y=230+i/4*53;
                if((R.tool!=0||i<2)&&Button(x,y,66,i==0?"지우개":crayon==i?"★":"",i==0?Color.white:R.tool==0?Ice:Spectrum[i-1]))crayon=i;
            }
            if(Button(581,361,301,"저장하고 집으로",Gold)){OpenDesk(Desk.Room);return;}
            var e=Event.current;
            for(int i=0;i<260;i++){
                Rect cell=new(59+24*(i%20),111+24*(i/20),24,24);
                if((e.type==EventType.MouseDown||e.type==EventType.MouseDrag)&&cell.Contains(e.mousePosition ) && !R.Draw(i,crayon))Hint("다 썼어요. 다른 도구를 고르거나 새로 사 주세요.");
                cell.width=cell.height=23;
                int v=R.drawing[i];
                Paint(cell,v==0?Color.white:v==8?Ink:v>8?Color.Lerp(Spectrum[v-9],Color.white,.32f):Spectrum[v-1]);
            }
            if(e.type==EventType.MouseUp)SaveBirthday();
        }
        void GalleryGUI()
        {
            Panel(42,100,876,338,Color.white);
            Sticker(ArtPages[gallery],480,250,585,271);
            Caption(220,391,520,37,$"작가의 그림책    /    {gallery+1}  ·  {ArtPages.Length}",18,Plum);
            if(Button(60,245,102,"이전",Ice))gallery=(gallery+ArtPages.Length-1)%ArtPages.Length;
            if(Button(798,245,102,"다음",Gold))gallery=(gallery+1)%ArtPages.Length;
        }
    }
}

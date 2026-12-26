using UnityEngine;

namespace BubbleBubble
{
    public sealed class BurgerTicket
    {
        public enum Result { Served, Next, Retry }
        public int Number { get; private set; }
        public const int Meat=3;
        const int All=15;
        public int Recipe { get; private set; } = All;
        public int Gifts { get; private set; }
        public int GiftValue => 15*((Gifts&1)+((Gifts>>1)&1)+((Gifts>>2)&1)+((Gifts>>Meat)&1));
        public bool Mandatory => Number%3==1;
        public int Ingredient => (Number%8) switch { 2 or 4 or 7 => Meat, _ => Number%3 };
        public bool Exclude => Number%4==0;
        public bool CoffeeSet => Ingredient==Meat && !Exclude;
        public bool Coffee {get;private set;}
        public void ToggleCoffee() { if(CoffeeSet) Coffee=!Coffee; }
        public int Total => 50+GiftValue+(Coffee?50:0);
        public void Prepare()
        {
            Recipe=Exclude?All^(1<<Ingredient):All;
            if(Exclude) Gifts &= ~(1<<Ingredient);
        }
        public bool Present(int index) => ((Recipe|Gifts)&(1<<index))!=0;
        public void Toggle(int index,bool gift)
        {
            if(gift) Gifts^=1<<index;
            else Recipe^=1<<index;
        }
        public Result Serve(out int pay)
        {
            pay=0;
            bool correct=Present(Ingredient)!=Exclude;
            if(!correct && Mandatory) return Result.Retry;
            if(correct) pay=Total;
            Number++;
            Coffee=false;
            Recipe=Exclude?All:All^(1<<Ingredient);
            Gifts=0;
            return correct?Result.Served:Result.Next;
        }
    }

    public partial class SnowApp
    {
        Texture2D cafeArt,furniture,tools;
        bool cafe,trial;
        int tab,orders;
        string notice="";
        static readonly string[] Tabs={"아이템샵","가구점","내 집","가방","카페 일하기","기부"};
        static readonly string[] GoodsNames={"딸기 가방","민트 조개 의자","별빛 조명","얼음 장갑","하트 보호막","건너뛰기","초능력","반짝 고리"};
        static readonly string[] Info={"모험할 때 자동 착용","내 집에 자동 배치","내 집에 자동 배치","접촉한 적 얼리기 · 2회","피해를 자동 차단 · 10회","목숨을 잃은 뒤 7키 · 7회","X 전체 얼리기 · 보스 3초","한 판 · 공격 3회"};
        static readonly Color Gold=new(1,.83f,.42f),Pink=new(1,.69f,.78f);

        void OpenCafe(int index=0)
        {
            if(birthdayMode) sound.Play(cafe?"select":"speak");
            cafe=true;
            tab=index;
            if(index==4) drinksOnly=false;
            notice="";
        }
        void Trial()
        {
            trial=true;
            pantry=new SnowPantry{coins=6500,stored=1};
            Home();
            OpenCafe();
        }
        void ExitTrial()
        {
            trial=false;
            pantry=JsonUtility.FromJson<SnowPantry>(PlayerPrefs.GetString(PantryKey,"{}")) ?? new SnowPantry();
            cafe=false;
            Home();
        }
        void TakeOut()
        {
            if(!pantry.Transfer(true)) return;
            SaveMeal();
            Home();
            OpenCafe(3);
            notice="냉장고에서 햄버거 한 개를 꺼냈어요!";
        }
        void Caption(float x,float y,float w,float h,string text,int size,Color color)
        {
            GUI.Label(new(x,y,w,h),text,new GUIStyle(GUI.skin.label){
                font=font,fontSize=size,alignment=TextAnchor.MiddleCenter,normal={textColor=color}});
        }
        void Goods(int id,float x,float y,float size)
        {
            GUI.DrawTextureWithTexCoords(new(x-size/2,y-size/2,size,size),id<3?furniture:tools,
                new Rect(id%3/3f+.003f,0,1f/3-.006f,1));
        }
        void Record(string text)
        {
            notice=text;
            SaveMeal();
            sound.Play(birthdayMode?(tab==4?"serve":tab==3?"select":"coin"):"pop");
        }
        void Shop()
        {
            int number=tab==0?5:3;
            float stride=912f/number, width=stride-12;
            for(int i=0;i<number;i++)
            {
                int id=tab==0?i+3:i;
                bool power=id==SnowPantry.SuperId;
                float x=30+stride*i, center=x+width/2;
                Paint(new(x,148,width,264),power?new(.84f,.95f,1,.98f):new(1,.97f,.92f,.97f));
                if(id==SnowPantry.RingId) SparkRing(center,210,42,3);
                else if(power)
                {
                    Dot(center,210,102,new(.41f,.71f,.98f));
                    Friend(1,center,210,109);
                }
                else Goods(id,center,210,110);
                Caption(x,263,width,38,GoodsNames[id],23,Ink);
                Caption(x,303,width,30,Info[id],tab==0?14:16,Ink);
                if(id==SnowPantry.RingId && Playing && round.UsedRing && !round.Finished)
                    Caption(x,348,width,42,round.RingCharges>0?$"착용 중  {round.RingCharges} / 3":"이번 판 사용 완료",17,Ink);
                else if(pantry.Has(id))
                {
                    int count=id==3?pantry.gloves:id==4?pantry.guards:pantry.skips;
                    Caption(x,348,width,42,id==SnowPantry.RingId?"전투 시 자동 착용":power?"영구 보유 · X":id<3?"보유 중":$"남은 횟수   {count}회",19,Ink);
                }
                else if(Button(x+10,348,width-20,$"{SnowPantry.Prices[id]:N0}코인 구매",power?Pink:Gold))
                {
                    if(pantry.Buy(id)) Record(id==SnowPantry.RingId?"반짝 고리 구매 완료! 눈싸움 한 판 동안 자동으로 착용해요.":GoodsNames[id]+" 구매 완료!");
                    else notice="코인이 부족해요. 카페에서 일해 보세요!";
                }
            }
        }
        readonly BurgerTicket ticket=new BurgerTicket();
        static readonly string[] Fillings={"치즈","토마토","양상추","고기 패티"};
        static readonly string[] Drinks={"커피","딸기 우유","사과 주스","별빛 차","물"};
        bool drinksOnly;
        void PreviewBurger(float x,float y)
        {
            Color bread=new(1,.70f,.29f);
            Pill(x-45,y,90,13,bread);
            void Layer(int id,float width,float height,Color color){
                if((ticket.Recipe & (1<<id))==0) return;
                y-=height-1;
                Pill(x-width/2,y,width,height,color);
            }
            Layer(2,99,9,new(.5f,.85f,.25f));
            Layer(BurgerTicket.Meat,96,17,new(.59f,.27f,.14f));
            Layer(0,94,7,Gold);
            Layer(1,88,9,new(1,.35f,.32f));
            Pill(x-45,y-23,90,24,bread);
            for(int i=0;i<6;i++) Dot(x-30+12*i,y-15+4*(i%2),3,Paper);
        }
        void BurgerGuest()
        {
            // A little bear in a sesame bun cap.
            foreach(int sign in new[]{-1,1}){
                Dot(151+sign*31,208,30,Ink);
                Dot(151+sign*31,208,23,Gold);
            }
            Pill(108,204,86,65,Ink);
            Pill(112,208,78,57,new(.91f,.66f,.43f));
            Pill(109,195,84,23,Gold);
            for(int i=0;i<5;i++) Dot(126+12*i,204+4*(i%2),4,Paper);
            foreach(int sign in new[]{-1,1}){
                Dot(151+sign*15,232,8,Ink);
                Dot(151+sign*26,242,10,Pink);
            }
            Pill(136,237,30,19,Paper);
            Dot(151,241,8,Ink);
            Caption(88,268,126,26,"키키",16,Gold);
        }
        void TicketPanel()
        {
            Paint(new(70,137,820,287),new(.10f,.13f,.26f,.97f));
            if(Button(724,150,142,"음료 주문",Ice)) { drinksOnly=true; notice=""; return; }
            string name=Fillings[ticket.Ingredient];
            string request=ticket.Exclude?" 빼 주세요!":" 넣어 주세요!";
            if(ticket.Ingredient==BurgerTicket.Meat && ticket.Exclude) name="채식 버거로, 고기";
            Caption(88,147,180,42,$"주문서  {ticket.Number+1}",19,Gold);
            Caption(251,142,460,48,name+request+(ticket.Mandatory?"  꼭 해주세요!":""),22,Color.white);
            if(ticket.CoffeeSet) BurgerGuest();
            else Friend(ticket.Number%2==0?4:0,151,244,101);
            PreviewBurger(151,371);
            bool cutter=pantry.Has(SnowPantry.CutterId);
            if(Button(715,365,152,cutter?"한 번에 손질":"조각기 6,000",cutter?Ice:Gold)){
                if(cutter){ ticket.Prepare(); sound.Play("magic"); notice="주문대로 손질했어요!"; }
                else if(pantry.Buy(SnowPantry.CutterId)) Record("반짝 조각기 구매 완료! 이제 한 번에 손질할 수 있어요.");
                else notice="조각기는 6,000코인이 필요해요. 주문을 받아 코인을 모아 보세요!";
            }
            float glint=6+2*Mathf.Sin(Time.time*4);
            Paint(new(855-glint,365,glint*2,3),Paper);
            Paint(new(854,366-glint,3,glint*2),Paper);
            for(int i=0;i<Fillings.Length;i++)
            {
                float x=235+i*117;
                Caption(x,194,110,32,Fillings[i],18,Color.white);
                bool inside=(ticket.Recipe&(1<<i))!=0;
                bool gift=(ticket.Gifts&(1<<i))!=0;
                if(Button(x,229,110,inside?"넣음":"뺌",inside?Ice:Color.white)) ticket.Toggle(i,false);
                if(Button(x,285,110,gift?"선물 담음":"선물 추가",gift?Pink:Color.white)) ticket.Toggle(i,true);
            }
            if(ticket.CoffeeSet){
                if(Button(249,354,430,ticket.Coffee?"고기버거 세트  ·  커피 빼기":"추천  ·  고기버거에 커피 추가  +50코인",Pink))
                    ticket.ToggleCoffee();
            }
            else Caption(242,349,455,48,"선물로 담은 재료도 넣은 것으로 계산해요.",17,Color.white);
            Caption(702,212,174,40,$"선물 {ticket.GiftValue}코인",17,Pink);
            Caption(706,318,171,40,$"합계 {ticket.Total}코인",17,Gold);
            if(Button(717,264,149,"주문 내기",Gold))
            {
                var result=ticket.Serve(out int pay);
                if(result==BurgerTicket.Result.Served)
                {
                    pantry.coins+=pay;
                    Record($"주문 성공!   +{pay}코인");
                }
                else
                {
                    if(birthdayMode) sound.Play("retry");
                    notice=result==BurgerTicket.Result.Next?"다음 손님이 왔어요!":
                        ticket.Exclude?name+" 재료를 햄버거와 선물에서 모두 빼 주세요.":name+" 재료를 넣고 다시 내 주세요.";
                }
            }
        }
        void CafePanel()
        {
            Paint(new(0,0,960,540),Color.white,cafeArt);
            Paint(new(0,0,960,66),Ink);
            Caption(10,0,320,66,trial?"아이템샵 체험 · 저장 안 됨":"포치코의 쇼핑카페",23,Color.white);
            Caption(334,0,246,66,$"{pantry.coins:N0} 코인",23,Gold);
            if(Button(600,10,155,Playing?"돌아가기":trial?"체험 종료":"처음으로",Ice))
            {
                if(trial && !Playing) ExitTrial(); else cafe=false;
                return;
            }
            if(Button(768,10,170,Playing?"계속하기":birthdayMode?"마을로":"햄버거 모험",Pink))
            {
                cafe=false;
                if(birthdayMode && !Playing) title=false;
                if(!Playing && !birthdayMode)
                {
                    page=story.intro.Length;
                    round=new SnowRound();
                }
                paused=false;
                return;
            }
            for(int i=0;i<Tabs.Length;i++)
                if(Button(22+i*154,80,144,Tabs[i],tab==i?Gold:Color.white)) OpenCafe(i);
            if(tab<=1) Shop();
            else if(tab==2)
            {
                if(pantry.Has(1)) Goods(1,632,337,216);
                if(pantry.Has(2)) Goods(2,800,283,262);
                Friend(4,324,341,145);
                Friend(0,465,332,148);
                if(pantry.Has(0)) Goods(0,280,384,70);
            }
            else
            {
                Paint(new(170,140,620,277),new(.08f,.12f,.28f,.94f));
                if(tab==3)
                {
                    Burger(5);
                    Label(255,$"가방  {pantry.carried}개     냉장고  {pantry.stored}개",20);
                    if(Button(180,315,140,"먹기",Pink) && pantry.UseBag(false)) Record("맛있게 먹었어요!");
                    if(Button(330,315,140,"팔기 +100",Gold) && pantry.UseBag(true)) Record("100코인을 벌었어요!");
                    if(Button(480,315,140,"보관하기",Ice) && pantry.Transfer(false)) Record("냉장고에 넣었어요!");
                    if(Button(630,315,145,"꺼내기",Ice) && pantry.Transfer(true)) Record("가방에 넣었어요!");
                    Label(363,"먹기와 팔기는 가방에 있는 햄버거를 사용해요.",16);
                }
                if(tab==4 && !drinksOnly) TicketPanel();
                else if(tab==4)
                {
                    if(Button(600,157,165,"햄버거 주문",Ice)) { drinksOnly=false; notice=""; return; }
                    int order=orders%Drinks.Length;
                    Friend(2,480,200,108);
                    if(Drinks[order]=="커피"){
                        Dot(576,226,32,Paper);
                        Dot(576,226,20,Ink);
                        Panel(524,205,52,47,Paper);
                        Pill(528,209,44,10,new(.38f,.21f,.15f));
                        Pill(518,249,64,6,Ice);
                        for(int j=0;j<3;j++)
                            for(int k=0;k<10;k++)
                                Dot(537+j*13+3*Mathf.Sin(Time.time*3+k*.5f),199-2*k,4,new(1,1,1,.76f-k*.06f));
                    }
                    else if(Drinks[order]=="물")
                    {
                        Panel(524,205,52,47,Paper);
                        Panel(529,220,42,27,Ice);
                        Pill(527,204,46,6,new(.82f,.95f,1));
                        Pill(535,223,5,18,new(1,1,1,.7f));
                    }
                    Label(260,Drinks[order]+" 주세요!   ·   한 잔에 50코인",21);
                    for(int i=0;i<Drinks.Length;i++)
                        if(Button(184+i*120,335,112,Drinks[i],Pink))
                        {
                            if(i==order) { orders++; pantry.coins+=50; Record("주문 성공!   +50 코인"); }
                            else { if(birthdayMode) sound.Play("retry"); notice="주문을 다시 읽어 봐요!"; }
                        }
                }
                if(tab==5)
                {
                    Friend(0,480,208,116);
                    Label(260,$"눈마을 친구들에게 기부한 코인   {pantry.donated:N0}",21);
                    if(Button(345,332,270,"게임 코인 50개 기부",Pink))
                    {
                        if(pantry.Donate()) Record("친구들에게 마음을 전했어요!");
                        else notice="50코인이 필요해요.";
                    }
                }
            }
            Pill(110,437,740,44,Ink);
            Caption(110,437,740,44,notice!=""?notice:tab==4?"햄버거 50코인 · 선물 한 종류당 15코인 · 꼭 해주세요 주문은 다시 도전해요.":tab==0?"반짝 고리로 닿은 귀신을 없애요. 보스 공격은 막지만 불꽃은 뚫고 와요!":"가방과 가구는 구매하면 바로 적용돼요.",17,Color.white);
            if(!birthdayMode && !Playing && page<0)
            {
                if(Button(166,488,294,trial?"체험 코인 · 횟수 초기화":"무료 체험   6,500 코인",Ice)) Trial();
                if(trial && Button(477,488,303,"햄버거 최종 보스 체험",Pink))
                {
                    cafe=false;
                    page=story.intro.Length;
                    round=new SnowRound(24);
                }
            }
            else Caption(240,486,480,45,"T   게임으로 돌아가기",18,Ink);
        }
    }
}

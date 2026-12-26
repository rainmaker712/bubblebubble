using UnityEngine;
using RQ=BubbleBubble.RainbowQuest;

namespace BubbleBubble
{
    public partial class SnowApp
    {
        int practiceWave=25;
        void LabGUI()
        {
            bool done=R.chapter==RQ.Chapter.Home;
            Sticker("cannon",182,216,254,186);
            Caption(31,311,310,54,R.chapter<RQ.Chapter.Journey?"귀신의 집에서 대포를 찾아요.":"장착한 물약   ·   "+RQ.Spells[R.spell],18,Plum);
            Caption(30,354,310,70,RQ.Effects[R.spell],15,Ink);
            for(int i=0;i<10;i++){
                int x=351+i%2*283,y=104+i/2*56;
                if(Button(x,y,272,R.Knows(i)?RQ.Spells[i]+" 물약":"잠김   ·   "+(i==7?"친밀도 3":i==9?"일곱 색":RQ.Places[i]),R.spell==i?Gold:R.Knows(i)?Ice:new(.86f,.84f,.84f)) && R.Knows(i)){R.spell=i;SaveBirthday();}
            }
            if(done){
                if(Button(349,391,282,RQ.Places[practiceWave/5-5]+"   ›",Ice))practiceWave=25+(practiceWave-20)%35;
                if(Button(644,391,120,"필드",Pink))OpenHunt(true);
                ModeButton(772,391,130);
            }else Caption(356,392,546,40,"보스를 이기면 새 물약이 열려요.",17,Plum);
        }
        void SpellInput()
        {
            if(Input.GetKeyDown(KeyCode.Q)){
                do{R.spell=(R.spell+1)%10;}while(!R.Knows(R.spell));
                sound.Play("select");
            }
            if(Input.GetKeyDown(KeyCode.E)&&R.Knows(R.spell))round.Cast(R.spell);
        }
        void SpellHud()
        {
            Caption(8,0,421,51,$"{RQ.Places[round.Region]}   {round.wave%5+1} / 5    ·    목숨 {round.lives}",19,Paper);
            Sticker("cannon",464,25,64,46);
            Caption(496,0,455,51,"Q  "+RQ.Spells[R.spell]+" 물약     "+(round.castDelay>0?Mathf.CeilToInt(round.castDelay)+"초":"E  발사")+"      F5 저장",18,Gold);
            Pill(500,44,418*Mathf.Clamp01(1-round.castDelay/12),4,Spectrum[round.Region]);
            if(round.castDelay>11)for(int i=0;i<32;i++){
                float t=(12-round.castDelay)*400;
                Dot(round.player.x+Mathf.Cos(i*2.4f)*t,round.player.y-37+Mathf.Sin(i*2.4f)*t,14,Spectrum[i%7]);
            }
        }
        static readonly Color32[] Dusk={
            new(141,64,113,255),new(80,44,65,255),new(49,42,103,255),new(27,88,98,255),
            new(65,118,177,255),new(35,64,120,255),new(40,23,75,255)};
        static readonly string[] Skyline={"tree","tower","spark","tree","switch","tower","tower"};
        Texture2D sky;
        int skyIndex=-1;
        void RainbowBackdrop()
        {
            int k=round.Region;
            Color dark=Dusk[k],light=Spectrum[k];
            if(skyIndex!=k){
                skyIndex=k;
                if(!sky)sky=new Texture2D(1,128,TextureFormat.RGBA32,false){wrapMode=TextureWrapMode.Clamp};
                for(int y=0;y<128;y++)sky.SetPixel(0,y,Color.Lerp(light,dark,Mathf.SmoothStep(0,1,y/112f)));
                sky.Apply();
            }
            Paint(new(0,53,960,450),Color.white,sky);
            float phase=round.time;
            float moon=760-round.wave%5*119;
            for(int i=4;i>0;i--)Dot(moon,176,94+i*31,new(1,1,.88f,.05f));
            Dot(moon,176,96,new(1,.95f,.79f,.92f));
            if(k==6 || k==2)Dot(moon-16,161,84,Color.Lerp(dark,light,.17f));
            for(int i=0;i<64;i++){
                float x=i*137%960,y=60+i*71%245;
                float a=2+Mathf.Sin(i+phase*2);
                Dot(x,y,a,Paper);
                if(i%8==0){Pill(x-a,y-1,a*2,2,Paper);Pill(x-1,y-a*2,2,a*4,Paper);}
            }
            for(int i=0;i<6;i++){
                float x=(i*207+phase*6)%1210-120,y=170+i*59%124;
                var mist=new Color(1,1,1,k==4?.32f:.10f);
                Pill(x-71,y,142,23,mist);
                Dot(x-17,y,60,mist);Dot(x+22,y+2,42,mist);
            }
            for(int layer=0;layer<3;layer++){
                Color hill=Color.Lerp(light,dark,.41f+layer*.22f);
                for(int i=0;i<9;i++){
                    float x=i*138-54+layer*45;
                    float y=320+layer*69+42*Mathf.Sin(i*2+k+layer*3);
                    float radius=161+Mathf.Sin(i+layer)*48;
                    Dot(x,y+radius,radius*2,hill);
                    if(layer==1 && i%2==0){
                        GUI.color=new(1,1,1,.48f);
                        Sticker(Skyline[k],x,y-52,142,158);GUI.color=Color.white;
                    }
                }
            }
            if(k==1 || k==6){
                for(int i=0;i<16;i++)Pill(i*66-10,26,46,60+24*Mathf.Sin(i*13),dark);
            }
            if(k==5 || k==0 || k==3)for(int i=0;i<42;i++){
                float x=i*193%960+9*Mathf.Sin(i+phase);
                float y=60+(phase*(18+i%13)+i*127)%431;
                if(k==5)Dot(x,y,5,Paper);else if(i%4==0)Sticker(k==0?"heart":"bow",x,y,14,14);
            }
        }
    }
}

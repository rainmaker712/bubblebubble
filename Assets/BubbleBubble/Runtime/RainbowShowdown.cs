using UnityEngine;

namespace BubbleBubble
{
    public sealed class RainbowShowdown
    {
        public const int Seconds=60, Reward=2004, Penalty=1000;
        public int stage, power, target, hp=100, paid;
        public float clock=Seconds, reload, burst, guard=-2, strikeIn, age;
        public bool demo, over, win;
        public readonly int[] life=new int[5];
        public int MaxLife=>6+stage;
        public RainbowShowdown(bool watch=false){demo=watch;Refill();}
        void Refill(){
            for(int i=0;i<5;i++)life[i]=MaxLife;
            target=0;clock=Seconds;strikeIn=2;guard=-2;power=0;burst=0;reload=.3f;
        }
        public static int Loss(RainbowQuest wallet){
            int cost=Mathf.Min(Penalty,Mathf.Max(0,wallet.money));
            wallet.money-=cost;return cost;
        }
        public void Tick(float dt,bool attack,bool team,bool defend,RainbowQuest wallet){
            if(over)return;
            age+=dt;clock=Mathf.Max(0,clock-dt);reload-=dt;burst-=dt;guard-=dt;strikeIn-=dt;
            if((defend || demo && strikeIn<.28f) && guard<=-1.1f)guard=.64f;
            if(strikeIn<=0){
                if(guard<=0 && burst<=0)hp=Mathf.Max(0,hp-10-stage*2);
                strikeIn=2.4f-stage*.22f;
            }
            if(clock<=0 || hp<=0){
                over=true;if(!demo)paid=Loss(wallet);return;
            }
            if((team || demo) && power>=5){
                burst=.85f;power=0;reload=.65f;
                for(int j=0;j<5;j++)life[j]=Mathf.Max(0,life[j]-5);
            }else if((attack || demo) && reload<=0){
                reload=.38f;power=Mathf.Min(5,power+1);
                life[target]=Mathf.Max(0,life[target]-3);
            }
            for(int j=0;j<5;j++){
                if(life[target]>0)return;
                target=(target+1)%5;
            }
            if(!demo)wallet.money=(int)System.Math.Min(int.MaxValue,(long)wallet.money+Reward);
            if(stage==3){over=win=true;return;}
            stage++;hp=Mathf.Min(100,hp+24);Refill();
        }
    }
}

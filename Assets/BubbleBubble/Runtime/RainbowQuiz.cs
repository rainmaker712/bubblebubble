using System;

namespace BubbleBubble
{
    [Serializable]
    public sealed class RainbowQuiz
    {
        public const int Prize=500, Cost=200;
        public int count, correct, choice, change;
        public enum Operation { Add, Subtract, Divide }
        public Operation op;
        public int left, right, offset;
        public bool Answered => choice!=0;
        public int Answer=>op==Operation.Divide?left/right:op==Operation.Subtract?left-right:left+right;
        public string Symbol=>op==Operation.Divide?"÷":op==Operation.Subtract?"−":"+";
        public int Option(int index)=>Answer-offset+index;

        public void Next(Random rng)
        {
            if(right>0 && !Answered)return;
            if(count<2){
                left=5;
                right=count==0?7:2;
                op=count==0?Operation.Add:Operation.Subtract;
            }else{
                op=(count+1)%5==0?Operation.Divide:(Operation)rng.Next(2);
                right=rng.Next(1,10);
                if(op==Operation.Divide){
                    right=rng.Next(2,6);
                    left=right*rng.Next(1,6);
                }else left=op==Operation.Add?rng.Next(1,11):rng.Next(right,16);
            }
            offset=rng.Next(Math.Min(Answer,2)+1);
            choice=change=0;
        }

        public bool Submit(int index,RainbowQuest wallet)
        {
            if(right<=0 || Answered || index<0 || index>2)return false;
            choice=index+1;
            count++;
            if(index==offset){correct++;change=Prize;}
            else change=-Math.Min(Cost,wallet.money);
            wallet.money+=change;
            return true;
        }
    }
}

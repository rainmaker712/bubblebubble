using System;

namespace BubbleBubble
{
    [Serializable]
    public sealed partial class BirthdayQuest
    {
        public enum Step { Invite, Teachers, Ghost, Berry, Delivery, Lab, Gather, Potion, Trial, Badge, Travel, Shadow, Party, Done }
        public Step step;
        public RainbowQuest rainbow=new();
        public HeroGrowth growth=new();
        public RainbowHunt hunt, suspended;
        public bool hasSuspended;
        public int Completed=>step==Step.Done?25+rainbow.cleared:wave;
        public bool CanVisit(int area)=>area>=0 && area<12 && Completed>area*5;
        public void SwitchField(int index,bool training,bool restart,int storyId=0){
            if(hasHunt && !restart && hunt.practice==training && hunt.wave==index && hunt.storyId==storyId)return;
            if(training && storyId==0 && hasHunt && (!hunt.practice || hunt.storyId!=0)){
                suspended=hunt;hasSuspended=true;
            }
            bool restore=(!training || storyId!=0) && !restart && hasSuspended && suspended!=null && suspended.wave==index && suspended.storyId==storyId;
            hunt=restore?suspended:RainbowHunt.Create(this,index,training);
            hunt.storyId=storyId;
            if(storyId!=0 && !restore){
                if(hunt.Strawberry && hunt.enemies.Count>5)hunt.enemies.RemoveRange(5,hunt.enemies.Count-5);
                if(hunt.Strawberry && hunt.enemies.Count<5){
                    var p=new UnityEngine.Vector2(997,420);
                    hunt.enemies.Add(new RainbowHunt.Mob{kind=2,hp=65,max=65,pos=p,home=p});
                }
                // Short story encounters also need to work with starter gear.
                int attack=growth.Attack(Level);
                int extra=growth.difficulty==1?-1:growth.difficulty==2?1:0;
                foreach(var mob in hunt.enemies){
                    int hits=(mob.boss?13:mob.elite?6:4)+extra;
                    mob.hp=mob.max=Math.Min(mob.max,attack*hits);
                }
            }
            if(!training || storyId!=0){hasSuspended=false;suspended=null;}
            hasHunt=true;
        }
                public int fieldWins, drops, wave, experience, practice, card;
        public bool hasHunt;        public bool ribbon, heal, breadUsed;
        public SnowPantry bag = new();
        public int Level => 1+experience/100;
        public int Job => 1+practice/60;
        public int Meals => wave/5;
        public float Duration => card==1?5:3;
        public bool Advance(Step expected)
        {
            if(step!=expected || step==Step.Done || step==Step.Travel) return false;
            if(step==Step.Gather && drops!=7) return false;
            if(step==Step.Trial) card=1;
            if(step==Step.Delivery) bag.coins+=50;
            if(step==Step.Party) bag.fresh=true;
            experience+=25;
            if(step==Step.Ghost || step==Step.Trial || step==Step.Badge) practice+=30;
            step++;
            return true;
        }
        public bool Collect(int i)
        {
            if(step!=Step.Gather || i<0 || i>2 || (drops & 1<<i)!=0) return false;
            drops |= 1<<i;
            if(drops==7) Advance(Step.Gather);
            return true;
        }
        public bool OpenPath()
        {
            if(step!=Step.Travel || fieldWins>Meals) return false;
            fieldWins=Meals+1;
            experience+=30;
            practice+=30;
            bag.coins+=30;
            return true;
        }
        public bool Clear(int index,bool skipped)
        {
            if(step!=Step.Travel || wave!=index || wave>=25) return false;
            wave++;
            if(!skipped) bag.coins+=wave%5==0?100:25;
            experience+=40;
            practice+=20;
            if(wave%5==0) breadUsed=false;
            if(wave==25) step=Step.Shadow;
            return true;
        }
        public SnowRound Enter(bool coop,bool heart)
        {
            var r=new SnowRound(step==Step.Done ? 25+rainbow.cleared : wave,coop,heart) {
                inventory=bag, bubbleTime=Duration, twin=!heal, heartHeal=heal,
                rebound=!ribbon, ribbonShield=ribbon, lives=3+Level/5,
                magicBoost=Job/3
            };
            if(step==Step.Done){
                r.shoes=rainbow.Has(7);
                if(rainbow.Has(5)) r.lives++;
                if(rainbow.Has(4)) r.magicBoost++;
            }
            r.startingLives=r.lives;
            if(card==2 && !breadUsed) { r.breadShield=true; breadUsed=true; }
            return r;
        }
    }
}

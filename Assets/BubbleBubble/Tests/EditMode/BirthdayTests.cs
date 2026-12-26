using NUnit.Framework;
using Step = BubbleBubble.BirthdayQuest.Step;

namespace BubbleBubble.Tests
{
    public class BirthdayTests
    {
        [Test] public void ThreeDropsAndPromotion()
        {
            var q=new BirthdayQuest();
            while(q.step<Step.Gather) Assert.IsTrue(q.Advance(q.step));
            Assert.AreEqual(50,q.bag.coins);
            Assert.IsFalse(q.Advance(Step.Gather));
            Assert.IsTrue(q.Collect(2));
            Assert.IsFalse(q.Collect(2));
            q.Collect(0); q.Collect(1);
            Assert.AreEqual(Step.Potion,q.step);
            q.Advance(Step.Potion);
            q.Advance(Step.Trial);
            Assert.AreEqual(5,q.Duration);
            q.Advance(Step.Badge);
            Assert.IsFalse(q.Advance(Step.Badge));
            Assert.AreEqual(Step.Travel,q.step);
            Assert.Greater(q.Job,1);
        }
        [Test] public void IngredientsAndParty()
        {
            var q=new BirthdayQuest{step=Step.Travel};
            for(int n=0;n<25;n++)
            {
                if(n%5==0) Assert.IsTrue(q.OpenPath());
                Assert.IsFalse(q.OpenPath());
                Assert.AreEqual(n,q.Enter(true,false).wave);
                Assert.IsTrue(q.Clear(n,n==6));
                Assert.IsFalse(q.Clear(n,false));
            }
            Assert.AreEqual(5,q.Meals);
            Assert.AreEqual(1125,q.bag.coins);
            Assert.IsFalse(q.Clear(25,false));
            Assert.IsTrue(q.Advance(Step.Shadow));
            Assert.IsTrue(q.Advance(Step.Party));
            Assert.IsTrue(q.bag.Choose(SnowPantry.Choice.Store));
            Assert.IsFalse(q.Advance(Step.Party));
            Assert.AreEqual(1,q.bag.stored);
            Assert.IsFalse(q.bag.fresh);
        }
        [Test] public void Combo()
        {
            var r=new BirthdayQuest{card=1,heal=true}.Enter(false,false);
            var c=r.clouds[0]; c.x=180;
            Assert.IsTrue(r.Bubble(r.first));
            Assert.AreEqual(5,c.trap);
            for(int i=0;i<16;i++) r.Tick(.01f,0,false,true);
            Assert.AreEqual(3,c.snow);
            Assert.Greater(r.shield,0);
            Assert.AreEqual(0,c.trap);
        }
        [Test] public void CardCharge()
        {
            var q=new BirthdayQuest{card=2,step=Step.Travel,wave=9};
            Assert.IsTrue(q.Enter(false,true).breadShield);
            Assert.IsFalse(q.Enter(false,true).breadShield);
            q.Clear(9,false);
            Assert.IsTrue(q.Enter(false,true).breadShield);
        }
    }
}

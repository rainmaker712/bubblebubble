using NUnit.Framework;
using UnityEngine;
namespace BubbleBubble.Tests
{
    public class RainbowQuizTests
    {
        [Test] public void ExamplesAndSinglePayout()
        {
            var rng=new System.Random(7);
            var r=new RainbowQuest{money=200};
            r.quiz.Next(rng);
            Assert.AreEqual(12,r.quiz.Answer);
            Assert.IsTrue(r.quiz.Submit(r.quiz.offset,r));
            Assert.AreEqual(700,r.money);
            r=JsonUtility.FromJson<RainbowQuest>(JsonUtility.ToJson(r));
            Assert.IsFalse(r.quiz.Submit(r.quiz.offset,r));
            r.quiz.Next(rng);
            Assert.AreEqual(3,r.quiz.Answer);
            Assert.IsTrue(r.quiz.Submit((r.quiz.offset+1)%3,r));
            Assert.AreEqual(500,r.money);
            Assert.IsFalse(r.quiz.Submit(1,r));
            Assert.AreEqual(500,r.money);
        }
        [Test] public void ExactDivisionAndLimitedPenalty()
        {
            var rng=new System.Random(1);
            var r=new RainbowQuest{money=125};
            for(int i=0;i<100;i++){
                var q=r.quiz;q.Next(rng);
                Assert.AreEqual((i+1)%5==0,q.op==RainbowQuiz.Operation.Divide);
                if(q.op==RainbowQuiz.Operation.Divide)Assert.AreEqual(0,q.left%q.right);
                Assert.GreaterOrEqual(q.Option(0),0);
                Assert.AreEqual(q.Answer,q.Option(q.offset));
                Assert.IsTrue(q.Submit((q.offset+1)%3,r));
                Assert.AreEqual(0,r.money);
            }
        }
    }
}

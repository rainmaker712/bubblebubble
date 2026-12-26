using NUnit.Framework;
using UnityEngine;
using Ch=BubbleBubble.RainbowQuest.Chapter;
namespace BubbleBubble.Tests
{
    public class RainbowTests
    {
        [Test] public void FromPartyToSeventhColor()
        {
            var q=new BirthdayQuest{step=BirthdayQuest.Step.Done,wave=25};
            var r=q.rainbow;r.chapter=Ch.Adopt;
            Assert.IsTrue(r.Buy(1)); Assert.IsFalse(r.Buy(1)); Assert.IsTrue(r.Buy(0));
            Assert.AreEqual(Ch.Cook,r.chapter);
            r.planted=1;r.Rest();Assert.IsFalse(r.Serve());r.selected=3;Assert.IsTrue(r.Serve());
            Assert.AreEqual(Ch.Mail,r.chapter);
            r.chapter=Ch.Manor;
            foreach(int cell in new[]{1,2,5,4,3,6,7,8,3,6,3,0,1,2,1,0,0,3,6,7,8,5,2})r.Move(cell,false);
            Assert.AreEqual(Ch.Cannon,r.chapter);
            r.chapter=Ch.Journey;
            for(int w=25;w<60;w++){
                var round=q.Enter(true,false);
                Assert.AreEqual(w,round.wave); Assert.Less(round.Stage,5);
                for(int j=0;j<300;j++)round.Tick(.01f,0,false,true);
                Assert.IsTrue(r.Win(w));Assert.IsFalse(r.Win(w));
            }
            Assert.AreEqual(Ch.Mirror,r.chapter);Assert.IsTrue(r.Knows(9));
            Assert.AreEqual(25,q.wave);
        }
        [Test] public void AllFieldsAndSaveRestore()
        {
            var q=new BirthdayQuest();
            for(int wave=0;wave<60;wave++){
                var h=q.hunt=RainbowHunt.Create(q,wave,false);
                q.hasHunt=true;
                Assert.IsFalse(h.Victory);
                foreach(var m in h.enemies){
                    Assert.IsTrue(h.Strike(q,m,9999));
                    Assert.IsFalse(h.Strike(q,m,9999));
                }
                Assert.IsTrue(h.Victory);
                Assert.IsTrue(h.Loot(q,h.hero,3000));
                Assert.IsFalse(h.Loot(q,h.hero,3000));
            }
            Assert.Greater(q.Job,16);
            Assert.IsTrue(q.growth.Forge());
            q.hunt=RainbowHunt.Create(q,59,false);
            q.hunt.Strike(q,q.hunt.enemies[0],5);
            q.hunt.hp=56;
            var slot=JsonUtility.FromJson<SnowApp.Bookmark>(JsonUtility.ToJson(new SnowApp.Bookmark{progress=q,hunting=true}));
            Assert.AreEqual(56,slot.progress.hunt.hp);
            Assert.AreEqual(q.hunt.enemies[0].hp,slot.progress.hunt.enemies[0].hp);
            Assert.AreEqual(q.growth.shards,slot.progress.growth.shards);
            Assert.AreEqual(1,slot.progress.growth.gear);
        }
        [Test] public void NoOverspending()
        {
            var g=new HeroGrowth();
            Assert.IsFalse(g.Forge());
            Assert.IsTrue(g.Spend(0,2,2));Assert.IsFalse(g.Spend(1,2,2));
            Assert.IsTrue(g.Spend(4,2,2));Assert.IsFalse(g.Spend(3,2,2));
            Assert.AreEqual(12,g.Attack(2));
        }
        [Test] public void ExistingSaveKeepsItsProgress()
        {
            var q=new BirthdayQuest();
            JsonUtility.FromJsonOverwrite("{\"wave\":25,\"step\":13,\"experience\":1102,\"bag\":{\"coins\":205}}",q);
            Assert.AreEqual(205,q.bag.coins);Assert.AreEqual(15000,q.rainbow.money);
            Assert.AreEqual(12,q.Level);Assert.IsFalse(q.hasHunt);
        }
        [Test] public void CombatBookmark()
        {
            var q=new BirthdayQuest{step=BirthdayQuest.Step.Done,wave=25};
            q.rainbow.cleared=9;
            var r=q.Enter(true,false);
            r.Tick(.01f,1,true,true,false,1,true,true);
            r.hp=7;r.clouds.RemoveAt(0);r.shield=2;r.lives=2;r.hazards.Add(new Vector2(88,177));
            var b=new SnowApp.Bookmark{progress=q,wave=r.wave,duo=true,battle=JsonUtility.ToJson(r)};
            var slot=JsonUtility.FromJson<SnowApp.Bookmark>(JsonUtility.ToJson(b));
            var a=slot.Restore();
            Assert.AreEqual(3,a.clouds.Count);Assert.AreEqual(r.first.pos,a.first.pos);Assert.AreEqual(r.second.pos,a.second.pos);
            Assert.AreEqual(r.shots.Count,a.shots.Count);Assert.AreEqual(r.hazards,a.hazards);
            Assert.AreEqual(2,a.lives);Assert.AreEqual(7,a.hp);Assert.AreSame(slot.progress.bag,a.inventory);
            a.Tick(.01f,1,false,false);r.Tick(.01f,1,false,false);
            Assert.AreEqual(r.boss,a.boss);Assert.AreEqual(r.first.pos,a.first.pos);
        }
        [Test] public void EverySpellCastsAndCoolsDown()
        {
            for(int id=0;id<10;id++){
                var a=new SnowRound(59);
                Assert.IsTrue(a.Cast(id));Assert.IsFalse(a.Cast(id));
                a.Tick(.01f,0,false,false);
            }
        }
    }
}

using NUnit.Framework;
using UnityEngine;
namespace BubbleBubble.Tests
{
    public class RainbowPetTests
    {
        [Test] public void Shopping(){
            var r=new RainbowQuest{money=2000000};
            for(int i=0;i<RainbowQuest.Goods.Length;i++){Assert.True(r.Buy(i));Assert.True(r.Buy(i));}
            Assert.AreEqual(2,r.cats.Count);Assert.AreEqual(100000,RainbowQuest.Prices[12]);
            for(int i=0;i<5;i++)r.Rest();
            r.Care(4);Assert.AreEqual(1,r.stock[12]);Assert.AreEqual(0,r.Current.sick);
            for(int i=0;i<4;i++)r.Rest();
            Assert.AreEqual(0,r.Risk);r.Rest();Assert.AreEqual(1,r.stars);Assert.True(r.Buy(1));
        }
        [Test] public void OldSave(){
            var r=JsonUtility.FromJson<RainbowQuest>("{\"owned\":10,\"love\":7,\"following\":true}");
            r.Prepare();Assert.AreEqual(7,r.Current.bond);Assert.True(r.following);
            for(int i=0;i<260;i++)Assert.True(r.Draw(i,2));
            r.Prepare();Assert.True(r.Draw(1,0));Assert.False(r.Draw(1,2));
        }
        [Test] public void CatQuest(){
            var r=new RainbowQuest();r.Buy(1);
            var g=new HeroGrowth();int attack=g.Attack(3);
            Assert.False(g.AcceptGift(r,1));
            for(int i=0;i<3;i++){r.Care(0);r.Rest();}
            Assert.True(g.AcceptGift(r,1));
            var saved=JsonUtility.FromJson<HeroGrowth>(JsonUtility.ToJson(g));
            Assert.False(saved.AcceptGift(r,2));Assert.AreEqual(attack+3,saved.Attack(3));
            Assert.True(new HeroGrowth().AcceptGift(r,2));
        }
        [Test] public void MapAndResume(){
            var q=new BirthdayQuest{step=BirthdayQuest.Step.Travel,wave=6};
            Assert.True(q.CanVisit(0));Assert.False(q.CanVisit(2));
            q.SwitchField(6,false,false);q.hunt.hp=12;
            q.SwitchField(4,true,false);q.SwitchField(0,true,false);
            q=JsonUtility.FromJson<BirthdayQuest>(JsonUtility.ToJson(q));
            q.SwitchField(6,false,false);
            Assert.AreEqual(12,q.hunt.hp);Assert.False(q.hasSuspended);
        }
        [Test] public void RelicRewards(){
            var g=new HeroGrowth{hunts=5};
            int attack=g.Attack(1);
            Assert.False(g.Equip(1));Assert.True(g.Claim(0));Assert.False(g.Claim(0));
            Assert.False(g.Claim(1));Assert.True(g.Equip(1));
            Assert.AreEqual(attack+3,g.Attack(1));Assert.AreEqual(3,g.shards);
            Assert.True(g.Equip(0));Assert.AreEqual(attack,g.Attack(1));
        }
        [Test] public void BossCross(){
            var m=new RainbowHunt.Mob{boss=true,hp=5,max=10};
            m.WindUp(Vector2.zero,1,new HeroGrowth());
            Assert.AreEqual(5,m.Spots);
            for(int i=0;i<m.Spots;i++)Assert.True(m.Hits(m.Spot(i)));
            Assert.False(m.Hits(new Vector2(140,140)));
            m.WindUp(Vector2.zero,1,new HeroGrowth());Assert.AreEqual(2,m.pattern);
            Assert.False(m.Hits(Vector2.right*140));
        }
        [Test] public void Settings(){
            var s=new HeroGrowth();int damage=s.Incoming(4,true);
            s.difficulty=1;Assert.Less(s.Incoming(4,true),damage);
            s.difficulty=2;Assert.Greater(s.Incoming(4,true),damage);
        }
    }
}

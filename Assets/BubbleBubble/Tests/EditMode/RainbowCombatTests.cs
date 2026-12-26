using NUnit.Framework;
using UnityEngine;
namespace BubbleBubble.Tests
{
    public class RainbowCombatTests
    {
        [Test] public void CampDeliveryAndChestAreSingleUse(){
            var q=new BirthdayQuest();
            var h=RainbowHunt.Create(q,0,true);
            Assert.False(h.Deliver(q.growth));Assert.False(h.Gather(q.growth));
            h.hero=h.Resource;
            Assert.True(h.Gather(q.growth));Assert.False(h.Gather(q.growth));
            Assert.True(h.Deliver(q.growth));Assert.False(h.Deliver(q.growth));
            h.chest=h.hero;
            Assert.True(h.OpenChest(q.growth));Assert.False(h.OpenChest(q.growth));
            Assert.AreEqual(7,q.growth.shards);
            Assert.True(q.growth.EarnWeapon(11));Assert.False(q.growth.EarnWeapon(0));
            Assert.AreEqual(4,q.growth.Tier);
        }
        [Test] public void RescueUnlocksOneGhost(){
            var q=new BirthdayQuest{step=BirthdayQuest.Step.Ghost};
            q.SwitchField(q.StoryWave,true,false,q.StoryId);
            var h=q.hunt;
            Assert.AreEqual(5,h.Left);
            h.hero=RainbowHunt.Cave;
            Assert.False(h.RescueCat());
            foreach(var m in h.enemies)m.hp=0;
            Assert.False(h.Complete);Assert.True(h.RescueCat());Assert.False(h.RescueCat());
            Assert.AreEqual(1,h.Left);
            h.enemies[5].hp=0;
            Assert.True(q.CompleteStory());
        }
        [Test] public void ExpeditionLootSurvivesRevisit(){
            var q=new BirthdayQuest();
            for(int area=0;area<12;area++){
                var h=RainbowHunt.Create(q,area*5,false);
                Assert.False(q.growth.EquipCharm(area+1));
                Assert.True(h.Claim(q.growth,h.Cache));
                Assert.True(q.growth.EquipCharm(area+1));
                q=JsonUtility.FromJson<BirthdayQuest>(JsonUtility.ToJson(q));
                Assert.False(h.Claim(q.growth,h.Cache));
                Assert.AreEqual(area%3+1,q.growth.CharmPower);
            }
            Assert.AreEqual(36,q.growth.shards);
        }
        [Test] public void DodgeAndGuardHaveLimits(){
            foreach(CombatRole role in System.Enum.GetValues(typeof(CombatRole))){
                var h=RainbowHunt.Create(new BirthdayQuest(),0,false);
                var start=h.hero;
                Assert.True(h.Evade(role,Vector2.right));
                Assert.AreEqual(role==CombatRole.Warrior,start==h.hero);
                Assert.False(h.Evade(role,Vector2.right));
                h.hp=30;
                Assert.True(h.Protect(100));Assert.False(h.Protect(100));
                for(int i=1;i<=10;i++)Assert.AreEqual(i%5==0,h.RecordHit());
                h.chainTime=-1;h.RecordHit();
                Assert.AreEqual(1,h.chain);Assert.AreEqual(10,h.bestChain);
            }
        }
        [Test] public void BossThresholds(){
            var m=new RainbowHunt.Mob{boss=true,max=100};
            foreach(int hp in new[]{100,70,40,10}){
                m.hp=hp;
                Assert.AreEqual((100-hp)/30,m.Phase);
            }
        }
        [Test] public void StoryHuntRequiresOwnVictoryAndSurvivesSave(){
            var q=new BirthdayQuest();
            q.SwitchField(0,true,false);
            foreach(var m in q.hunt.enemies)m.hp=0;
            Assert.False(q.CompleteStory());
            q.SwitchField(q.StoryWave,true,false,q.StoryId);
            Assert.False(q.CompleteStory());
            q.hunt.enemies[0].hp=0;
            q.SwitchField(1,true,false);
            Assert.True(q.hasSuspended);
            q=JsonUtility.FromJson<BirthdayQuest>(JsonUtility.ToJson(q));
            q.SwitchField(q.StoryWave,true,false,q.StoryId);
            Assert.AreEqual(0,q.hunt.enemies[0].hp);
            foreach(var m in q.hunt.enemies)m.hp=0;
            Assert.True(q.CompleteStory());
            Assert.False(q.CompleteStory());
            Assert.False(q.NeedsStory);
            Assert.True(q.Advance(q.step));
            Assert.True(q.NeedsStory);
        }
        [TestCase(true)]
        [TestCase(false)]
        public void ShowdownFourRounds(bool demo){
            var q=new RainbowQuest();
            var d=new RainbowShowdown(demo);
            for(int i=0;i<1500 && !d.over;i++){
                int stage=d.stage;
                d.Tick(.05f,!demo,!demo,!demo && d.strikeIn<.2f,q);
                if(stage!=d.stage){
                    Assert.AreEqual(60,d.clock);
                    Assert.AreEqual(demo?15000:15000+2004*d.stage,q.money);
                }
            }
            Assert.True(d.win);
            Assert.AreEqual(3,d.stage);
            Assert.AreEqual(demo?15000:23016,q.money);
        }
        [TestCase(15000,14000)]
        [TestCase(500,0)]
        [TestCase(0,0)]
        public void ShowdownTimeoutOnlyOnce(int start,int end){
            var q=new RainbowQuest{money=start};
            var d=new RainbowShowdown{clock=.01f};
            for(int i=0;i<5;i++)d.Tick(.05f,true,true,false,q);
            Assert.True(d.over && !d.win);
            Assert.AreEqual(end,q.money);
            Assert.AreEqual(start-end,d.paid);
        }
        [Test] public void ShowdownDemoTimeoutIsFree(){
            var q=new RainbowQuest{money=1200};
            var d=new RainbowShowdown(true){clock=.01f};
            d.Tick(.05f,false,false,false,q);
            Assert.AreEqual(1200,q.money);
            Assert.AreEqual(0,d.paid);
        }
        [Test] public void ShowdownShield(){
            var q=new RainbowQuest{money=1200};
            var d=new RainbowShowdown{hp=5,strikeIn=.01f};
            d.Tick(.05f,false,false,true,q);
            Assert.AreEqual(5,d.hp);
            for(int i=0;i<60;i++)d.Tick(.05f,false,false,false,q);
            Assert.AreEqual(0,d.hp);
            Assert.AreEqual(200,q.money);
        }
        [Test] public void ScaledPivotStaysFixed(){
            var rotate=typeof(SnowApp).GetMethod("Around",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Static);
            var pivot=new Vector2(310,460);
            foreach(float scale in new[]{1f,1.5f,2.4f}){
                var viewport=Matrix4x4.TRS(new Vector3(31,45,0),Quaternion.identity,new Vector3(scale,scale,1));
                var local=(Matrix4x4)rotate.Invoke(null,new object[]{pivot,57f});
                Assert.Less(Vector3.Distance(viewport.MultiplyPoint3x4(pivot),(viewport*local).MultiplyPoint3x4(pivot)),.001f);
            }
        }
        [Test] public void DungeonSaveAndShortcut(){
            var q=new BirthdayQuest();
            var h=RainbowHunt.Create(q,7,false);
            Assert.False(h.Touch(h.DungeonKey));
            Assert.True(h.Touch(h.Plate));
            h=JsonUtility.FromJson<RainbowHunt>(JsonUtility.ToJson(h));
            Assert.Greater(h.Terrain(new Vector2(h.Channel(0),460)),1);
            Assert.True(h.Touch(h.DungeonKey));
            Assert.False(h.Complete);
            foreach(var m in h.enemies)m.hp=0;
            Assert.True(h.Complete);
        }
        [Test] public void CardUnlocks(){
            var q=new BirthdayQuest();
            var h=RainbowHunt.Create(q,1,false);
            var elite=h.enemies.Find(m=>m.elite);
            int id=elite.kind+1;
            Assert.False(q.growth.Wear(id,false));
            h.Strike(q,elite,elite.hp);
            Assert.True(q.growth.Wear(id,false));Assert.True(q.growth.Wear(id,true));
            Assert.True(q.growth.CardSet);Assert.True(q.growth.Wear(0,false));Assert.False(q.growth.CardSet);
        }
        [Test] public void ElementCycle(){
            Assert.AreEqual(1.5f,CombatRules.Match(0,5));
            Assert.AreEqual(.7f,CombatRules.Match(1,5));
            Assert.AreEqual(1f,CombatRules.Match(8,5));
            Assert.AreEqual(1f,CombatRules.Match(0,4));
            Assert.AreEqual(1.5f,CombatRules.Match(5,7));
        }
        [Test] public void WeaponGeometry(){
            var a=Vector2.zero;var b=new Vector2(100,0);
            bool Hit(CombatRole role,bool skill,float x,float y)=>CombatRules.Covers(role,skill,a,b,new(x,y));
            Assert.True(Hit(CombatRole.Warrior,false,75,42));
            Assert.False(Hit(CombatRole.Warrior,false,-60,0));
            Assert.True(Hit(CombatRole.Warrior,true,-60,0));
            Assert.True(Hit(CombatRole.Mage,false,150,50));
            Assert.False(Hit(CombatRole.Mage,false,210,0));
            Assert.True(Hit(CombatRole.Mage,true,210,0));
            Assert.True(Hit(CombatRole.Archer,true,390,15));
            Assert.False(Hit(CombatRole.Archer,true,390,60));
            Assert.False(Hit(CombatRole.Archer,true,-90,0));
        }
        [Test] public void DefaultsAndSkillPoints(){
            var g=JsonUtility.FromJson<HeroGrowth>("{\"mage\":2}");
            Assert.AreEqual(CombatRole.Warrior,g.Role(false));
            Assert.AreEqual(CombatRole.Mage,g.Role(true));
            Assert.True(g.Spend(5,1,4));Assert.AreEqual(0,g.Stars(4));
            Assert.False(g.Spend(5,1,4));
        }
    }
}

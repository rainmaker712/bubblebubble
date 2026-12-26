using NUnit.Framework;
using UnityEngine;
namespace BubbleBubble.Tests
{
    public class RainbowCombatTests
    {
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

#if UNITY_EDITOR
using NUnit.Framework;
using System.Collections;
using System.Reflection;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using Step=BubbleBubble.BirthdayQuest.Step;
using Ch=BubbleBubble.RainbowQuest.Chapter;

namespace BubbleBubble.Tests
{
    public class RainbowCampaignTests
    {
        // Drive the same movement, attack, loot and exit methods as the field.
        [UnityTest, Timeout(240000)]
        public IEnumerator AllWeaponsAndDifficulties()
        {
            EditorSceneManager.LoadSceneInPlayMode("Assets/BubbleBubble/Scenes/Birthday.unity",new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;
            var app=Object.FindAnyObjectByType<SnowApp>();
            const BindingFlags f=BindingFlags.Instance|BindingFlags.NonPublic;
            void Set(string name,object value)=>typeof(SnowApp).GetField(name,f).SetValue(app,value);
            void Call(string name,params object[] values)=>typeof(SnowApp).GetMethod(name,f).Invoke(app,values);
            var tick=(System.Action<float,Vector2,bool,bool>)System.Delegate.CreateDelegate(typeof(System.Action<float,Vector2,bool,bool>),app,typeof(SnowApp).GetMethod("TickCombat",f));
            string key="Rainbow.Campaign."+System.Guid.NewGuid();
            Set("saveKey",key);
            var report=new System.Text.StringBuilder("mode,role,zone,seconds,minHPpct,hits,level,gear,bossCasts\n");
            var stories=new System.Text.StringBuilder("mode,role,story,seconds,minHPpct,hits\n");
            try{
                for(int mode=0;mode<3;mode++)
                for(int role=0;role<3;role++){
                    var q=new BirthdayQuest();
                    Set("quest",q);Set("pantry",q.bag);Call("Home");Call("Begin",1);
                    var g=q.growth;g.difficulty=mode;g.heroRole=role+1;
                    void Fight(RainbowHunt h,int zone){
                        float min=1;int damageEvents=0,frames=0;
                        while(!h.Complete && h.hp>0 && frames<3600){
                            if(h.Victory){
                                h.focus=-1;h.walking=true;h.end=h.GoalPoint;
                                tick(1f/30,Vector2.zero,false,false);frames++;continue;
                            }
                            if(h.focus<0 || h.enemies[h.focus].hp<=0)h.focus=h.Nearest(h.hero,2000);
                            var target=h.enemies[h.focus];
                            float dist=(target.pos-h.hero).magnitude;
                            int hp=h.hp;
                            tick(1f/30,Vector2.zero,true,dist<CombatRules.Reach((CombatRole)role) && h.ability1<=0);
                            if(h.hp<hp)damageEvents++;
                            min=Mathf.Min(min,(float)h.hp/g.Health(q.Level));
                            frames++;
                        }
                        if(h.storyId!=0)stories.AppendLine(System.FormattableString.Invariant($"{mode},{role},{h.storyId},{frames/30f:F2},{100*min:F1},{damageEvents}"));
                        if(!h.practice)report.AppendLine(System.FormattableString.Invariant($"{mode},{role},{zone+1},{frames/30f:F2},{100*min:F1},{damageEvents},{q.Level},{g.gear},{(h.Boss?h.enemies[h.enemies.Count-1].casts:0)}"));
                        Assert.True(h.Complete && h.hp>0,$"mode {mode}, role {role}, zone {zone+1}, HP {h.hp}, frames {frames}");
                        Call("FinishHunt");
                    }
                    int hunts=0;
                    void StoryFight(){
                        Assert.AreEqual(q.StoryId,q.hunt.storyId);
                        Fight(q.hunt,q.hunt.wave);
                        hunts++;
                    }
                    void StoryPage(){
                        Call("NextPage");
                        StoryFight();
                    }
                    void BirthdayPage(){
                        var step=q.step;
                        if(step==Step.Gather){
                            Call("Visit",6);StoryFight();
                            for(int i=0;i<3;i++)Assert.True(q.Collect(i));
                        }else if(step==Step.Trial)Assert.True(q.Advance(step));
                        else{Call("Pass",step);StoryFight();}
                        Assert.AreNotEqual(step,q.step);
                    }
                    while(q.step<Step.Travel)BirthdayPage();
                    Set("skills",false);Set("leaf",-1);
                    for(int zone=0;zone<60;zone++){
                        if(zone==25){
                            Assert.AreEqual(Step.Shadow,q.step);
                            BirthdayPage();BirthdayPage();
                            var r=q.rainbow;
                            StoryPage();StoryPage();Assert.True(r.Buy(1));Assert.True(r.Buy(0));
                            StoryPage();r.planted=1;r.Rest();r.selected=RainbowQuest.Masks[r.Recipe];Assert.True(r.Serve());
                            for(int i=0;i<3;i++)StoryPage();
                            Assert.AreEqual(Ch.Manor,r.chapter);
                            StoryPage();foreach(int cell in new[]{1,2,5,4,3,6,7,8,3,6,3,0,1,2,1,0,0,3,6,7,8,5,2})r.Move(cell,false);
                            StoryPage();Assert.AreEqual(Ch.Journey,r.chapter);
                        }
                        if(zone%5==0)Call("OpenHunt",false,false,-1);
                        var h=q.hunt;
                        Assert.AreEqual(zone,h.wave);
                        Assert.False(h.practice);
                        Fight(h,zone);
                        Assert.AreEqual(zone+1,q.Completed);
                        if(h.Boss && zone<25)Call("ReadNext");
                        while(g.Forge()){}
                        while(g.Points(q.Level)>0)Assert.True(g.Spend((g.power+g.agility+g.vitality)%3,q.Level,q.Job));
                        while(g.Stars(q.Job)>0)Assert.True(g.Spend(3+role,q.Level,q.Job));
                        if(h.Boss)yield return null;
                    }
                    Assert.AreEqual(Ch.Mirror,q.rainbow.chapter);
                    for(int i=0;i<4;i++)StoryPage();
                    Assert.AreEqual(Ch.Home,q.rainbow.chapter);
                    Assert.AreEqual(23,hunts);
                }
            }finally{
                PlayerPrefs.DeleteKey(key);PlayerPrefs.Save();
                System.IO.Directory.CreateDirectory("TestResults");
                System.IO.File.WriteAllText("TestResults/RainbowCampaign.csv",report.ToString());
                System.IO.File.WriteAllText("TestResults/RainbowStories.csv",stories.ToString());
            }
        }
    }
}
#endif

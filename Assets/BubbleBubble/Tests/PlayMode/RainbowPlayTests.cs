#if UNITY_EDITOR
using System.Collections;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
namespace BubbleBubble.Tests
{
    public class RainbowPlayTests
    {
        [UnityTest] public IEnumerator SaveAndLoadBothRoutes()
        {
            EditorSceneManager.LoadSceneInPlayMode("Assets/BubbleBubble/Scenes/Birthday.unity",new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;
            var app=Object.FindAnyObjectByType<SnowApp>();
            const BindingFlags f=BindingFlags.NonPublic|BindingFlags.Instance;
            void Set(string k,object v)=>typeof(SnowApp).GetField(k,f).SetValue(app,v);
            object Get(string k)=>typeof(SnowApp).GetField(k,f).GetValue(app);
            void Call(string k,params object[] args)=>typeof(SnowApp).GetMethod(k,f).Invoke(app,args);
            foreach(var art in (string[])typeof(SnowApp).GetField("ArtPages",BindingFlags.Static|BindingFlags.NonPublic).GetValue(null))
                Assert.IsNotNull(Resources.Load<Texture2D>("Snow/Rainbow/"+art),art);
            string[] keys={"BirthdayRPG.manual.2","BirthdayRPG.manual.2.auto","BirthdayRPG.recent","Rainbow.Test"};
            var old=System.Array.ConvertAll(keys,k=>PlayerPrefs.HasKey(k)?PlayerPrefs.GetString(k):null);
            try{
                var q=new BirthdayQuest{step=BirthdayQuest.Step.Done,wave=25};
                q.rainbow.chapter=RainbowQuest.Chapter.Journey;
                q.rainbow.cleared=4;
                Set("saveKey","Rainbow.Test");Set("quest",q);Set("pantry",q.bag);
                Call("Begin",3);Call("OpenHunt",false,false,-1);
                Set("growthOpen",true);Set("atlas",true);
                for(int i=0;i<4;i++){Set("atlasTab",i);yield return null;}
                Set("growthOpen",false);
                for(int role=0;role<3;role++){
                    Call("ChooseRole",false,role);
                    q.hunt.attack1=0;
                    var mob=q.hunt.enemies[0];
                    mob.hp=mob.max=500;
                    mob.pos=q.hunt.hero+Vector2.right*100;
                    Call("FieldAction",q.hunt.hero,false,false,true,false);
                    Assert.Less(mob.hp,500);
                    int before=mob.hp;
                    q.hunt.charge=5;
                    Call("Ultimate");
                    Assert.Less(mob.hp,before);
                    Assert.AreEqual(0,q.hunt.charge);
                    yield return null;
                }
                q.hunt.hp=82;q.hunt.enemies[0].hp=8;
                Call("OpenFiles",false);Call("UseSlot",2);
                q.hunt.hp=1;Call("OpenFiles",true);Call("UseSlot",2);
                var loaded=(BirthdayQuest)Get("quest");
                Assert.AreEqual(CombatRole.Archer,loaded.growth.Role(false));
                Assert.AreEqual(82,loaded.hunt.hp);Assert.AreEqual(8,loaded.hunt.enemies[0].hp);
                Call("OpenHunt",true,false,14);
                loaded.hunt.hp=0;Call("OpenHunt",true,true,-1);
                Assert.AreEqual(14,loaded.hunt.wave);
                Call("OpenHunt",false,false,-1);
                Assert.AreEqual(82,loaded.hunt.hp);
                Call("LeaveHunt");Call("StartColor");
                var round=(SnowRound)Get("round");
                round.hp=5;round.first.pos.x=460;
                Call("OpenFiles",false);Call("UseSlot",2);
                round.hp=0;Call("OpenFiles",true);Call("UseSlot",2);
                var copy=(SnowRound)Get("round");
                Assert.IsTrue(copy.coop);Assert.AreEqual(5,copy.hp);
                Assert.AreEqual(460,copy.first.pos.x);Assert.IsTrue((bool)Get("paused"));
                Call("Home");Set("paused",false);
                var student=(BirthdayQuest)Get("quest");
                student.step=BirthdayQuest.Step.Trial;
                Call("OpenHunt",true,false,-1);
                Assert.IsTrue(student.hunt.lesson);
                Assert.AreEqual(3,student.hunt.Left);
                yield return null;
                foreach(var mob in student.hunt.enemies)mob.hp=0;
                Call("FinishHunt");
                Assert.AreEqual(BirthdayQuest.Step.Badge,student.step);
            }finally{
                for(int i=0;i<keys.Length;i++)if(old[i]==null)PlayerPrefs.DeleteKey(keys[i]);else PlayerPrefs.SetString(keys[i],old[i]);
                PlayerPrefs.Save();
            }
        }
    }
}
#endif

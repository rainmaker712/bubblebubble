using NUnit.Framework;
using UnityEngine;

namespace BubbleBubble.Tests
{
    public class RainbowCommercialTests
    {
        [Test]
        public void CozyPetsNeverSickOrLeave()
        {
            var r = new RainbowQuest { cozyPets = true };
            Assert.True(r.Buy(1));
            for (int i = 0; i < 12; i++) r.Rest();
            Assert.AreEqual(1, r.cats.Count);
            Assert.AreEqual(0, r.stars);
            Assert.AreEqual(0, r.Current.sick);
            Assert.AreEqual(-1, r.Risk);
            Assert.AreEqual(4, r.Current.hungry);
            Assert.AreEqual("배고파요", r.Current.Mood);
        }

        [Test]
        public void CozyPetsPersistsAcrossSave()
        {
            var r = new RainbowQuest { cozyPets = true };
            r.Buy(1);
            var json = JsonUtility.ToJson(r);
            var restored = JsonUtility.FromJson<RainbowQuest>(json);
            restored.Prepare();
            Assert.True(restored.cozyPets);
            for (int i = 0; i < 12; i++) restored.Rest();
            Assert.AreEqual(1, restored.cats.Count);
            Assert.AreEqual(0, restored.stars);
        }

        [Test]
        public void DefaultPetModeStillTriggersRisk()
        {
            var r = new RainbowQuest();
            Assert.False(r.cozyPets);
            r.Buy(1);
            for (int i = 0; i < 5; i++) r.Rest();
            Assert.Greater(r.Current.sick, 0);
            for (int i = 0; i < 4; i++) r.Rest();
            Assert.AreEqual(0, r.Risk);
        }

        [Test]
        public void RainbowDataLoadsJsonAndFallsBackSafely()
        {
            var data = RainbowData.Load();
            Assert.NotNull(data);
            Assert.AreEqual(14, data.pages.Length);
            Assert.AreEqual(7, data.places.Length);
            Assert.AreEqual(7, data.bosses.Length);
            Assert.AreEqual(15, data.goods.Length);
            Assert.AreEqual(6, data.recipes.Length);
            Assert.AreEqual(10, data.spells.Length);
            Assert.AreEqual(10, data.effects.Length);
            Assert.AreEqual(data.places[0], RainbowQuest.Places[0]);
            Assert.AreEqual(data.goods[0], RainbowQuest.Goods[0]);

            var fallback = RainbowData.Parse("{bad json");
            Assert.AreEqual(14, fallback.pages.Length);
            Assert.AreEqual(7, fallback.places.Length);
            Assert.AreEqual(15, fallback.goods.Length);
        }

        [Test]
        public void RainbowDataParsesCustomOverride()
        {
            var data = RainbowData.Load();
            data.places[0] = "테스트 숲";
            data.pages[0].name = "테스트 챕터";
            var parsed = RainbowData.Parse(JsonUtility.ToJson(data));
            Assert.AreEqual("테스트 숲", parsed.places[0]);
            Assert.AreEqual("테스트 챕터", parsed.pages[0].name);
            Assert.AreEqual(14, parsed.pages.Length);
        }
    }
}

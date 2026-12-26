using NUnit.Framework;
using UnityEngine;

namespace BubbleBubble.Tests
{
    public class SnowTests
    {
        [Test]
        public void RingShopAndContact()
        {
            var p=new SnowPantry {coins=999,gloves=2};
            Assert.IsFalse(p.Buy(SnowPantry.RingId));
            p.coins=2000;
            Assert.IsTrue(p.Buy(SnowPantry.RingId));
            Assert.IsFalse(p.Buy(SnowPantry.RingId));
            Assert.AreEqual(1000,p.coins);
            var g=new SnowRound(0,true){inventory=p};
            g.clouds[0].x=g.second.pos.x;
            g.Tick(.01f,0,false,false);
            Assert.AreEqual(3,g.clouds.Count);
            Assert.AreEqual(3,g.RingCharges);
            Assert.AreEqual(2,p.gloves);
            Assert.IsFalse(p.Has(SnowPantry.RingId));
            foreach(var c in g.clouds){c.x=g.player.x;c.floor=0;}
            g.Tick(.01f,0,false,false);
            Assert.IsTrue(g.Finished);
            Assert.AreEqual(0,g.RingCharges);
            Assert.AreEqual(0,g.Next().RingCharges);
            Assert.IsTrue(p.Buy(SnowPantry.RingId));
        }

        [Test]
        public void RingBossAndFire()
        {
            var p=new SnowPantry {coins=3000};
            Assert.IsTrue(p.Buy(SnowPantry.RingId));
            var g=new SnowRound(4){inventory=p};
            for(int i=1;i<=4;i++){
                g.hazards.Add(g.player-Vector2.up*26);
                g.Tick(.01f,0,false,false);
                Assert.AreEqual(i<4?3:2,g.lives);
                Assert.AreEqual(i<3?3-i:0,g.RingCharges);
                Assert.AreEqual(0,g.hazards.Count);
            }
            foreach(bool vent in new[]{true,false}){
                Assert.IsTrue(p.Buy(SnowPantry.RingId));
                g=new SnowRound(10){inventory=p};
                if(vent){ g.time=3; g.player=new Vector2(g.VentX,490); }
                else g.bolts.Add(new SnowRound.Bolt{pos=g.player-Vector2.up*25});
                g.Tick(.01f,0,false,false);
                Assert.AreEqual(2,g.lives);
                Assert.AreEqual(vent?3:2,g.RingCharges);
            }
        }

        [Test]
        public void BeeSpikes()
        {
            for(int mode=0;mode<3;mode++)
            {
                var g=new SnowRound(2);
                g.clouds.Clear();
                if(mode==2){
                    g.inventory=new SnowPantry{coins=1000};
                    g.inventory.Buy(SnowPantry.RingId);
                }
                void Run(int ticks){
                    for(int i=0;i<ticks;i++){
                        g.Tick(.01f,0,false,false);
                        Assert.AreEqual(0,g.hazards.Count+g.targets.Count);
                    }
                }
                g.player=new Vector2(480,490);
                Run(300);
                Assert.IsTrue(g.SpikeWarning);
                Assert.AreEqual(480,g.SpikeX);
                if(mode==1) g.player=new Vector2(480,g.floors[1].y);
                Run(110);
                Assert.AreEqual(mode==1,g.SpikesUp);
                Assert.AreEqual(mode==0?2:3,g.lives);
                Run(1000);
                Assert.IsFalse(g.SpikesUp);
                Assert.AreEqual(mode==0?2:3,g.lives);
                if(mode==2) Assert.AreEqual(2,g.RingCharges);
            }
        }

        [Test]
        public void Specials()
        {
            foreach(var kind in new[]{SnowRound.Rival.Pepper,SnowRound.Rival.Bunny,SnowRound.Rival.Owl})
            {
                var g=new SnowRound();
                var c=g.clouds[0];
                c.kind=kind;
                c.x=520;
                c.timer=0;
                g.Tick(.01f,0,false,false);
                Assert.Greater(c.windup,0);
                Assert.AreEqual(0,g.bolts.Count);
                for(int i=0;i<95;i++) g.Tick(.01f,0,false,false);
                if(kind==SnowRound.Rival.Pepper) Assert.Less(c.x,460);
                if(kind==SnowRound.Rival.Bunny) Assert.Less(g.Y(c),445);
                if(kind==SnowRound.Rival.Owl) Assert.AreEqual(1,g.bolts.Count);
            }
        }

        [Test]
        public void Armor()
        {
            var g=new SnowRound(12);
            var c=g.clouds.Find(a=>a.kind==SnowRound.Rival.Knight);
            c.floor=0;
            c.x=220;
            g.Tick(.01f,0,false,false,true);
            Assert.AreEqual(0,c.armor);
            Assert.AreEqual(0,c.snow);
            c.armor=2;
            for(int i=0;i<47;i++) g.Tick(.01f,0,false,i==0 || i==22);
            Assert.AreEqual(0,c.armor);
            Assert.AreEqual(0,c.snow);
        }

        [Test]
        public void Vents()
        {
            var g=new SnowRound(10);
            g.player=new Vector2(g.VentX,490);
            g.time=2;
            g.Tick(.01f,0,false,false);
            Assert.IsTrue(g.VentWarning);
            Assert.AreEqual(3,g.lives);
            g.time=3;
            g.Tick(.01f,0,false,false);
            Assert.IsTrue(g.VentActive);
            Assert.AreEqual(2,g.lives);
        }

        [Test]
        public void SuperFreeze()
        {
            var p=new SnowPantry{coins=3499};
            Assert.IsFalse(p.Buy(SnowPantry.SuperId));
            p.coins++;
            Assert.IsTrue(p.Buy(SnowPantry.SuperId));
            var g=new SnowRound(24){inventory=p};
            g.Tick(.01f,0,false,false,true);
            Assert.IsTrue(g.clouds.TrueForAll(c=>c.snow==3 && c.armor==0));
            var start=g.boss;
            for(int i=0;i<250;i++) g.Tick(.01f,0,false,false);
            Assert.AreEqual(start,g.boss);
            for(int i=0;i<100;i++) g.Tick(.01f,0,false,false,true);
            Assert.AreNotEqual(start,g.boss);
            Assert.AreEqual(0,g.freeze);
            Assert.Greater(g.magic,0);
        }

        [Test]
        public void CafeSet()
        {
            var p=new SnowPantry{coins=6000};
            Assert.IsTrue(p.Buy(SnowPantry.CutterId));
            Assert.AreEqual(0,p.coins);
            var order=new BurgerTicket();
            for(int i=0;i<6;i++)
            {
                if(i==4) order.Toggle(BurgerTicket.Meat,true);
                order.Prepare();
                Assert.IsFalse(order.Coffee);
                order.ToggleCoffee();
                Assert.AreEqual(i==2,order.Coffee);
                Assert.AreEqual(BurgerTicket.Result.Served,order.Serve(out int pay));
                Assert.AreEqual(i==2?100:50,pay);
            }
        }

        [Test]
        public void PattyOrders()
        {
            var order=new BurgerTicket();
            int adds=0,removes=0;
            for(int i=0;i<24;i++)
            {
                int item=order.Ingredient;
                bool meat=item==BurgerTicket.Meat;
                Assert.AreEqual(!meat || order.Exclude,order.Present(BurgerTicket.Meat));
                if(meat && order.Exclude) removes++;
                if(meat && !order.Exclude) adds++;
                bool gift=meat && !order.Exclude;
                order.Toggle(item,gift);
                Assert.AreEqual(BurgerTicket.Result.Served,order.Serve(out int pay));
                Assert.AreEqual(gift?65:50,pay);
            }
            Assert.Greater(adds,0);
            Assert.Greater(removes,0);
        }

        [Test]
        public void Tickets()
        {
            var order=new BurgerTicket();
            order.Toggle(0,false);
            order.Toggle(0,true);
            Assert.AreEqual(BurgerTicket.Result.Next,order.Serve(out int pay));
            Assert.AreEqual(0,pay);
            Assert.AreEqual(0,order.Gifts);
            Assert.AreEqual(BurgerTicket.Result.Retry,order.Serve(out pay));
            Assert.AreEqual(1,order.Number);
            order.Toggle(1,true);
            order.Toggle(2,true);
            Assert.AreEqual(30,order.GiftValue);
            Assert.AreEqual(BurgerTicket.Result.Served,order.Serve(out pay));
            Assert.AreEqual(80,pay);
            Assert.AreEqual(0,order.Gifts);
            order.Serve(out pay);
            order.Serve(out pay);
            Assert.IsTrue(order.Exclude && order.Mandatory);
            order.Toggle(order.Ingredient,false);
            order.Toggle(order.Ingredient,true);
            Assert.AreEqual(BurgerTicket.Result.Retry,order.Serve(out pay));
            order.Toggle(order.Ingredient,true);
            Assert.AreEqual(BurgerTicket.Result.Served,order.Serve(out pay));
            Assert.AreEqual(50,pay);
        }

        [Test]
        public void Cafe()
        {
            var p=new SnowPantry{stored=1};
            Assert.IsFalse(p.Buy(0));
            Assert.IsTrue(p.Transfer(true));
            Assert.IsFalse(p.Transfer(true));
            Assert.IsTrue(p.Transfer(false));
            Assert.IsTrue(p.Transfer(true));
            Assert.IsTrue(p.UseBag(true));
            Assert.IsFalse(p.UseBag(true));
            Assert.IsTrue(p.Donate());
            Assert.AreEqual(50,p.coins);
            Assert.AreEqual(50,p.donated);
        }

        [Test]
        public void Items()
        {
            var p=new SnowPantry{coins=3000};
            for(int i=3;i<6;i++) Assert.IsTrue(p.Buy(i));
            Assert.AreEqual(0,p.coins);
            for(int i=0;i<13;i++)
            {
                var g=new SnowRound{inventory=p};
                g.clouds[0].x=100;
                g.Tick(.01f,0,false,false);
                if(i<2) Assert.AreEqual(3,g.clouds[0].snow);
                else if(i<12) Assert.Greater(g.shield,0);
                else Assert.IsTrue(g.Dying);
            }
            for(int i=0;i<8;i++)
            {
                var g=new SnowRound(24){inventory=p};
                Assert.IsFalse(g.Skip());
                g.lives=2;
                Assert.AreEqual(i<7,g.Skip());
                Assert.AreEqual(i<7,g.Complete);
            }
            p.coins=3000;
            Assert.IsFalse(p.Buy(5));
        }

        [Test]
        public void Range()
        {
            foreach(bool heart in new[]{false,true})
            {
                var game=new SnowRound(0,false,heart);
                game.clouds[0].x=340;
                game.Tick(.01f,0,false,true);
                for(int i=0;i<40;i++)
                {
                    if(game.shots.Count>0) Assert.LessOrEqual(game.shots[0].pos.x,260.01f);
                    game.Tick(.01f,1,false,false);
                }
                Assert.AreEqual(0,game.shots.Count);
                Assert.AreEqual(0,game.clouds[0].snow);
            }
        }

        [Test]
        public void Death()
        {
            var game=new SnowRound(0,true);
            game.clouds[0].x=176;
            game.Tick(.01f,0,false,false);
            Assert.AreSame(game.second,game.fallen);
            for(int i=0;i<80;i++) game.Tick(.01f,1,true,true);
            Assert.AreEqual(0,game.shots.Count);
            Assert.AreEqual(2,game.lives);
            for(int i=0;i<35;i++) game.Tick(.01f,0,false,false);
            Assert.IsFalse(game.Dying);
            Assert.Greater(game.shield,0);
            game.shield=0;
            game.lives=1;
            game.clouds[0].x=100;
            game.Tick(.01f,0,false,false);
            Assert.IsFalse(game.Finished);
            for(int i=0;i<110;i++) game.Tick(.01f,0,false,false);
            Assert.IsTrue(game.Finished);
            Assert.IsFalse(game.Complete);
        }

        [Test]
        public void Meals()
        {
            var p=new SnowPantry { fresh=true };
            Assert.IsTrue(p.Choose(SnowPantry.Choice.Store));
            Assert.AreEqual(1,p.stored);
            Assert.IsFalse(p.Choose(SnowPantry.Choice.Store));
            Assert.IsTrue(p.Choose(SnowPantry.Choice.Sell));
            Assert.AreEqual(0,p.stored);
            Assert.IsFalse(p.Choose(SnowPantry.Choice.Sell));
            Assert.AreEqual(100,p.coins);
            p.fresh=true;
            Assert.IsTrue(p.Choose(SnowPantry.Choice.Eat));
            Assert.IsFalse(p.Choose(SnowPantry.Choice.Eat));
            Assert.AreEqual(100,p.coins);
            p.fresh=true;
            Assert.IsTrue(p.Choose(SnowPantry.Choice.Sell));
            Assert.AreEqual(200,p.coins);
        }

        [Test]
        public void GiftBalloon()
        {
            foreach(bool coop in new[]{false,true})
            {
                var g=new SnowRound(coop?1:0,coop);
                for(int i=0;i<210;i++) g.Tick(.01f,0,false,!coop,false,0,false,coop);
                Assert.AreEqual(3,g.balloonHits);
                Assert.IsFalse(g.GiftTaken);
                var hero=coop?g.second:g.first;
                hero.pos=new UnityEngine.Vector2(g.BalloonX,490);
                g.Tick(.01f,0,false,false);
                Assert.IsTrue(g.GiftReady);
                g.clouds[0].x=g.BalloonX;
                g.Tick(.01f,0,false,false);
                Assert.IsTrue(g.GiftGlove ? g.clouds[0].snow==3 : g.shield>0);
                Assert.AreEqual(3,g.lives);
                g.Tick(.01f,0,false,false);
                Assert.IsTrue(g.GiftTaken);
                Assert.IsFalse(g.GiftReady);
            }
        }

        [Test]
        public void OnlyFirstWaveHasTrainingPace()
        {
            var first = new SnowRound();
            Assert.AreEqual(4, first.clouds.Count);
            Assert.IsTrue(first.clouds.TrueForAll(c => c.kind == SnowRound.Rival.Cloud));
            Assert.AreEqual(3f, first.clouds[1].wait);
            var second = new SnowRound(1);
            Assert.AreEqual(SnowRound.Rival.Pepper, second.clouds[0].kind);
            Assert.AreEqual(1.25f, second.clouds[1].wait);
            foreach (var game in new[] { first, second, new SnowRound(5) })
            {
                var enemy = game.clouds[0];
                float start = enemy.x;
                game.Tick(.01f, 0, false, false);
                float speed = game.wave == 0 ? 60 : game.wave == 1 ? 89 : 100;
                Assert.AreEqual(speed * .01f, System.Math.Abs(enemy.x - start), .001f);
            }
        }

        [Test]
        public void Descend()
        {
            for(int wave=0;wave<25;wave++)
            {
                var game=new SnowRound(wave);
                game.shield=60;
                for(int i=0;i<3200;i++) game.Tick(.01f,0,false,false);
                Assert.IsTrue(game.clouds.TrueForAll(c=>c.floor==0 && !c.falling));
            }
        }

        [Test]
        public void Boss()
        {
            var game=new SnowRound(4);
            var ball=game.clouds[0];
            ball.x=480;
            ball.rolling=true;
            ball.snow=3;
            game.Tick(.01f,0,false,false);
            Assert.AreEqual(game.MaxHP-8,game.hp);
            game.clouds.Clear();
            Assert.IsFalse(game.Finished);
        }

        [Test]
        public void Warning()
        {
            var game=new SnowRound(24);
            game.clouds.Clear();
            for(int i=0;i<220;i++) game.Tick(.01f,0,false,false);
            Assert.AreEqual(5,game.targets.Count);
            Assert.AreEqual(0,game.hazards.Count);
            for(int i=0;i<215;i++) game.Tick(.01f,0,false,false);
            Assert.AreEqual(2,game.lives);
        }

        [Test]
        public void JumpLandsOnFirstLedge()
        {
            var game = new SnowRound();
            for (int i=0;i<100;i++) game.Tick(.01f,0,i==0,false);
            Assert.AreEqual(365,game.player.y);
        }

        [Test]
        public void FreezeKickAndClear()
        {
            var game = new SnowRound();
            game.clouds.RemoveRange(1,3);
            game.clouds[0].x = 170;
            game.clouds[0].direction = -1;
            for (int i=0;i<55;i++) game.Tick(.01f,0,false,true);
            Assert.AreEqual(3,game.clouds[0].snow);
            for (int i=0;i<220;i++) game.Tick(.01f,0,false,true);
            Assert.IsTrue(game.Finished);
            Assert.AreEqual(3,game.lives);
        }

        [Test]
        public void PotionFreezesAndRetryKeepsWave()
        {
            var game = new SnowRound(13);
            game.clouds[1].x=game.player.x;
            game.clouds[1].floor=0;
            game.Tick(.01f,0,false,false,true);
            Assert.AreEqual(3,game.clouds[1].snow);
            Assert.AreEqual(0,game.clouds[0].snow);
            Assert.IsTrue(game.shield>0);
            game.lives=0;
            Assert.AreEqual(52,game.Next().Cleared);
            Assert.AreEqual(3,game.Next().lives);
        }

        [Test]
        public void AllFiveIngredientsReachOneHundred()
        {
            var game = new SnowRound();
            for(int wave=0;wave<25;wave++)
            {
                Assert.AreEqual(wave/5,game.Stage);
                foreach(var enemy in game.clouds) enemy.snow=3;
                game.shield=100;
                for(int i=0;i<4 && game.clouds.Count>0;i++)
                {
                    var c=game.clouds[0];
                    game.player=new Vector2(c.x-20,game.floors[c.floor].y);
                    game.Tick(.01f,0,false,true);
                    for(int j=0;j<400;j++) game.Tick(.01f,0,false,false);
                }
                Assert.AreEqual(0,game.clouds.Count);
                for(int i=0;i<900 && game.hp>0;i++)
                {
                    game.player=new Vector2(game.boss.x-5,game.boss.y+46);
                    game.Tick(.01f,0,false,true);
                }
                Assert.IsTrue(game.Finished);
                Assert.AreEqual((wave+1)*4,game.Cleared);
                game=game.Next();
            }
            Assert.IsTrue(game.Complete);
        }

        [Test]
        public void SoloSwitchKeepsPositionAndHero()
        {
            var game = new SnowRound();
            game.Swap();
            game.Tick(.01f,0,false,true);
            Assert.IsTrue(game.HeartShot(0));
            Assert.AreEqual(100,game.player.x);
            game.clouds.Clear();
            Assert.IsTrue(game.Next().heart);
        }

        [Test]
        public void TwoHeroesJumpShootAndMoveIndependently()
        {
            var game = new SnowRound(0,true);
            game.Tick(.01f,-1,false,true,false,1,true,true);
            Assert.Less(game.player.x,100);
            Assert.Greater(game.second.pos.x,176);
            Assert.Less(game.second.pos.y,game.player.y);
            Assert.IsFalse(game.HeartShot(0));
            Assert.IsTrue(game.HeartShot(1));
            game.clouds.Clear();
            Assert.IsTrue(game.Next().coop);
        }

        [Test]
        public void ContactEndsRoundAfterThreeHits()
        {
            var game = new SnowRound();
            for (int i=0;i<900;i++)
            {
                game.clouds[0].x=100;
                game.Tick(.01f,0,false,false);
            }
            Assert.IsTrue(game.Finished);
            Assert.AreEqual(0,game.lives);
        }
    }
}

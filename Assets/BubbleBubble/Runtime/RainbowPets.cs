using System;
using System.Collections.Generic;
using UnityEngine;
namespace BubbleBubble
{
    public partial class RainbowQuest
    {
        [Serializable] public class Cat
        {
            public int id, hungry, bored, sick, pet, bond;
            public bool asleep;
            public int Trait=>id%3;
            public string Personality=>Trait==1?"날쌘 탐험가":Trait==2?"용감한 사냥꾼":"다정한 치유사";
            public bool Danger=>sick>=5 && hungry>=5;
            public string Mood=>sick>0?"아파요":asleep?"새근새근":hungry>=3?"배고파요":bored>=3?"답답해요":"기분 좋아요";
        }
        [Serializable] public class Copy {public int kind; public Vector2 pos;}
        public List<Cat> cats=new();
        public List<Copy> copies=new();
        public int[] stock=new int[15];
        public bool migrated, cozyPets;
        public int chosen, companion, stars, serial, tool;
        public static readonly int[] Tools={3,13,14};
        public int FieldTrait=>following && hunger<3 && cats!=null?cats.Find(c=>c.id==companion)?.Trait??-1:-1;
        public Cat Current=>cats.Count==0?null:cats[chosen];
        public int Risk=>cozyPets?-1:cats.FindIndex(c=>c.Danger && c.pet!=day);
        public void Prepare()
        {
            cats??=new();copies??=new();
            if(drawing?.Length!=260)drawing=new int[260];
            if(decor?.Length!=12)decor=new Vector2[12];
            if(stock?.Length!=15)stock=new int[15];
            if(!migrated)for(int i=0;i<12;i++)if(Has(i)&&stock[i]==0)stock[i]=i==3?260:1;
            migrated=true;
            if(Has(1)&&cats.Count==0){
                cats.Add(new Cat{id=++serial,hungry=hunger,bond=love,pet=petDay});
                if(following)companion=serial;
            }
            Refresh();
        }
        void Refresh()
        {
            chosen=Mathf.Clamp(chosen,0,Math.Max(0,cats.Count-1));
            var friend=cats.Find(c=>c.id==companion);
            following=friend!=null&&!friend.asleep&&friend.sick==0;
            hunger=friend?.hungry??2;
            stock[1]=cats.Count;
            if(cats.Count==0)owned&=~2;
        }
        void Collect(int i)
        {
            if(i==1){
                chosen=cats.Count;cats.Add(new Cat{id=++serial});
                if(cats.Count==1)companion=serial;
                Refresh();return;
            }
            if(Array.IndexOf(Tools,i)>=0){
                stock[i]+=260;
                if(stock[Tools[tool]]==0)tool=Array.IndexOf(Tools,i);
            }else stock[i]++;
            if(i>=12||i==8||i==9)return;
            var pos=new Vector2(130+i%4*123,157+i/4*104);
            if(stock[i]==1 || i==3 && stock[i]==260 && decor[i]==Vector2.zero)decor[i]=pos;
            else copies.Add(new Copy{kind=i,pos=new Vector2(95+copies.Count%5*102,185+copies.Count/5%4*63)});
        }
        public string Care(int action)
        {
            var c=Current;
            if(c==null)return "";
            switch(action){
                case 0:
                    if(c.pet!=day){c.pet=day;c.bond++;}
                    c.bored=0;c.asleep=false;break;
                case 1:
                    if(c.hungry==0)return "아직 배가 불러요.";
                    if(feed>0)feed--;else if(fish>0)fish--;else return "밥이나 생선을 사 주세요.";
                    c.hungry=0;c.bond+=2;break;
                case 2:c.asleep=!c.asleep;break;
                case 3:
                    if(c.sick>0)return "아픈 동안은 집에서 쉬어요.";
                    companion=companion==c.id?0:c.id;c.asleep=false;c.bored=0;break;
                case 4:
                    if(c.sick==0)return "건강해요!";
                    if(stock[12]==0)return "쇼핑 가게에서 치유 도구를 살 수 있어요.";
                    if(--stock[12]==0)owned&=~(1<<12);
                    c.sick=c.hungry=c.bored=0;c.asleep=false;break;
            }
            love=Math.Max(love,c.bond);Refresh();
            return action==4?"다 나았어요!":action==0?"가르릉…":"";
        }
        void NextMorning()
        {
            foreach(var c in cats.ToArray()){
                if(cozyPets){
                    c.hungry=Math.Min(4,c.hungry+1);
                    c.bored=c.id==companion&&following?0:Math.Min(4,c.bored+1);
                    c.sick=0;
                    c.asleep=c.id!=companion&&(day+c.id)%4==0;
                    continue;
                }
                if(c.Danger&&c.pet!=day){cats.Remove(c);stars++;if(companion==c.id)companion=0;continue;}
                c.hungry=Math.Min(6,c.hungry+1);
                c.bored=c.id==companion&&following?0:Math.Min(4,c.bored+1);
                if(c.sick>0)c.sick++;else if(c.hungry>=5)c.sick=1;
                c.asleep=c.id!=companion&&(day+c.id)%4==0;
            }
            Refresh();
        }
        public bool Draw(int index,int color)
        {
            int kind=Tools[tool], value=color==0?0:tool==0?8:tool==1?color:8+color;
            if(drawing[index]==value)return true;
            if(value!=0){if(stock[kind]<=0)return false;stock[kind]--;}
            drawing[index]=value;return true;
        }
    }
}

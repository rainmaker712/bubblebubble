using System;
using System.Collections.Generic;
using UnityEngine;
using Theme = BubbleBubble.SnowMusic.Theme;

namespace BubbleBubble
{
    // Original loops rendered once into mono PCM. All tracks use an eighth-note grid.
    public sealed class SnowSound
    {
        const int Rate=22050;
        AudioSource music, outgoing;
        readonly AudioSource fx;
        readonly AudioClip[] themes;
        float musicLevel, fxLevel, duck=1;
        const string Prefix="BirthdayRPG.Audio.";
        public int MusicPercent=>Mathf.RoundToInt(musicLevel*100);
        public int EffectsPercent=>Mathf.RoundToInt(fxLevel*100);
        readonly Dictionary<string,AudioClip> clips=new();
        public bool Muted => music.mute;
        public void Toggle()
        {
            music.mute=fx.mute=!music.mute;
            if(outgoing!=null)
            {
                outgoing.mute=music.mute;
                PlayerPrefs.SetInt(Prefix+"Mute",Muted?1:0);
                PlayerPrefs.Save();
            }
        }
        public void Levels(int musicChange,int effectsChange)
        {
            musicLevel=Mathf.Clamp01(musicLevel+.1f*musicChange);
            fxLevel=Mathf.Clamp01(fxLevel+.1f*effectsChange);
            fx.volume=.66f*fxLevel;
            PlayerPrefs.SetFloat(Prefix+"Music",musicLevel);
            PlayerPrefs.SetFloat(Prefix+"Effects",fxLevel);
            PlayerPrefs.Save();
            if(effectsChange!=0) Play("select");
        }

        public SnowSound(GameObject owner,bool birthday=false)
        {
            owner.AddComponent<AudioListener>();
            music=owner.AddComponent<AudioSource>();
            fx=owner.AddComponent<AudioSource>();
            music.loop=true;
            music.volume=.48f;
            fx.volume=.55f;
            if(birthday)
            {
                outgoing=owner.AddComponent<AudioSource>();
                outgoing.loop=true;
                music.volume=outgoing.volume=0;
                musicLevel=PlayerPrefs.GetFloat(Prefix+"Music",.7f);
                fxLevel=PlayerPrefs.GetFloat(Prefix+"Effects",.8f);
                fx.volume=.66f*fxLevel;
                outgoing.mute=music.mute=fx.mute=PlayerPrefs.GetInt(Prefix+"Mute",0)!=0;
                themes=new AudioClip[Enum.GetValues(typeof(Theme)).Length];
                foreach(Theme theme in Enum.GetValues(typeof(Theme)))
                {
                    Store(theme.ToString(),SnowMusic.Render(theme));
                    themes[(int)theme]=clips[theme.ToString()];
                }
                Chime("select",.026,72,79);
                Chime("speak",.055,67,72);
                Chime("drop0",.075,72,76);
                Chime("drop1",.075,76,79);
                Chime("drop2",.075,79,84);
                Chime("hat",.09,72,79,83,86,91);
                Chime("promote",.12,60,67,72,76,79,84);
                Chime("coin",.07,83,88);
                Chime("serve",.085,72,76,79,84);
                Chime("retry",.09,65,60);
                Chime("gate",.08,62,69,74,77);
                Chime("party",.12,65,69,72,77,81,84,89);
                Chime("bubble",.04,69,76,81);
                Chime("crystal",.055,86,81,89);
                Debug.Log($"Birthday audio ready: {themes.Length} loops, music={MusicPercent}, effects={EffectsPercent}, muted={Muted}");
            }
            else
            {
                Score("walk",false);
                Score("battle",true);
            }
            Effect("jump",330,850,.19);
            Effect("shot",790,390,.075);
            Effect("heart",600,990,.09);
            Effect("ice",980,1550,.24);
            Effect("kick",300,75,.23);
            Effect("hurt",630,68,.72);
            Effect("return",330,990,.38);
            Effect("pop",490,1250,.15);
            Effect("bounce",240,970,.17);
            Effect("danger",440,85,.48);
            Effect("warn",220,330,.36);
            Effect("magic",420,1580,.55);
            Effect("hit",175,70,.12);
            Effect("win",523,1568,.85);
            Effect("lose",415,105,.85);
        }
        public void Play(string name)
        {
            if(themes!=null)
            {
                if(name=="bounce") name="bubble";
                if(name=="ice") name="crystal";
            }
            float gain=name=="heart"||name=="shot"?.42f:name=="hit"?.6f:1;
            fx.PlayOneShot(clips[name],themes==null?1:gain);
        }
        internal void Track(Theme theme,bool quiet)
        {
            var next=themes[(int)theme];
            if(music.clip!=next)
            {
                var old=music;
                music=outgoing;
                outgoing=old;
                if(music.clip!=next || !music.isPlaying)
                {
                    music.clip=next;
                    music.volume=0;
                    music.Play();
                }
            }
            float dt=Time.unscaledDeltaTime;
            duck=Mathf.MoveTowards(duck,quiet?.45f:1,dt*2);
            music.volume=Mathf.MoveTowards(music.volume,.62f*musicLevel*duck,dt*.68f);
            if(outgoing.isPlaying)
            {
                outgoing.volume=Mathf.MoveTowards(outgoing.volume,0,dt*.68f);
                if(outgoing.volume<=0) outgoing.Stop();
            }
        }
        void Chime(string name,double spacing,params int[] keys)
        {
            int step=(int)(spacing*Rate);
            int length=Rate/5+step;
            var samples=new float[(keys.Length-1)*step+length];
            for(int i=0;i<keys.Length;i++) Note(samples,i*step,length,keys[i],.235);
            Store(name,samples);
        }
        public void Track(bool battle,bool pause,int stage)
        {
            var clip=clips[battle?"battle":"walk"];
            if(music.clip!=clip) { music.clip=clip; music.Play(); }
            music.pitch=1+stage*.025f;
            if(pause) music.Pause();
            else if(!music.isPlaying) music.UnPause();
        }
        public void Dispose()
        {
            foreach(var clip in clips.Values) UnityEngine.Object.Destroy(clip);
        }
        void Store(string name,float[] data)
        {
            var clip=AudioClip.Create(name,data.Length,1,Rate,false);
            clip.SetData(data,0);
            clips.Add(name,clip);
        }
        void Effect(string name,double from,double to,double seconds)
        {
            var data=new float[(int)(Rate*seconds)];
            for(int i=0;i<data.Length;i++)
            {
                double t=(double)i/Rate, u=t/seconds;
                data[i]=(float)(.32*Math.Min(1,t*250)*(1-u)*Math.Sin(2*Math.PI*t*(from+(to-from)*u*.5)));
            }
            Store(name,data);
        }
        static void Note(float[] data,int start,int length,int key,double gain)
        {
            double step=2*Math.PI*440*Math.Pow(2,(key-69)/12.0)/Rate;
            for(int i=0;i<length;i++)
            {
                double phase=step*i;
                double envelope=Math.Min(1,i/110.0)*(1-(double)i/length);
                data[(start+i)%data.Length]+=(float)(gain*envelope*envelope*
                    (Math.Sin(phase)+.24*Math.Sin(phase*2)+.09*Math.Sin(phase*3)));
            }
        }
        void Score(string name,bool battle)
        {
            int[] roots=battle?new[]{45,41,43,40,45,38,41,40}:new[]{48,43,45,41,48,41,43,48};
            int[] tune=battle?new[]{69,72,76,0,74,72,71,67,69,0,72,76,77,76,72,71}:
                new[]{76,0,79,81,79,0,72,0,74,76,79,0,74,0,71,0,72,76,81,0,79,76,0,72,77,0,76,74,72,0,0,0};
            int beat=(int)(Rate*(battle?.205:.27));
            var data=new float[beat*64];
            for(int i=0;i<64;i++)
            {
                int root=roots[i/8], key=tune[i%tune.Length];
                if(i%2==0) Note(data,i*beat,beat*2,root+(i%4==2?7:0),.26);
                if(i%2==1) Note(data,i*beat,beat,root+19,.1);
                if(key!=0) Note(data,i*beat,beat*2,key+(i>=32 && i<56?5:0),.22);
                if(i%4==0 || battle && i%2==0) Note(data,i*beat,Rate/9,35,.22);
            }
            Store(name,data);
        }
    }
}

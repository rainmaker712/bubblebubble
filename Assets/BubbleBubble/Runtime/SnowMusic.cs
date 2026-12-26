using System;

namespace BubbleBubble
{
    // Original 16-bar loops. Scale degrees 1..7 plus 8..9 above the octave.
    internal static class SnowMusic
    {
        public const int Rate=22050;
        static readonly int[] Major={0,2,4,5,7,9,11}, Minor={0,2,3,5,7,8,10};
        static readonly float[] sine=new float[8192];
        static SnowMusic()
        {
            for(int i=0;i<sine.Length;i++) sine[i]=(float)Math.Sin(i*2*Math.PI/sine.Length);
        }
        public enum Theme { Title, Village, Meadow, Cafe, Dungeon, Boss, Party }
        enum Tone { Bell, Reed, Pluck, Bass, Pad }
        struct Song
        {
            public int bpm,key;
            public bool minor;
            public string chords,notes;
            public Tone lead;
            public Song(int tempo,int root,bool dark,Tone instrument,string harmony,string melody)
            {
                bpm=tempo; key=root; minor=dark; lead=instrument;
                chords=harmony; notes=melody.Replace(" ","");
            }
            public int Pitch(int degree)
            {
                int k=degree-1;
                return key+(minor?Minor:Major)[k%7]+12*(k/7);
            }
        }
        static readonly Song[] songs={
            new Song(88,60,false,Tone.Bell,"1645255116434251",
                "3.5.8..7 6..53... 4.6.8.6. 5...2... 2.4.6..5 7.5.2... 3..42.7. 1....... "+
                "8..759.. 8.6.3... 6..45.6. 7.5.3... 4.6.8.9. 6..54.2. 5.7.9.7. 8......."),
            new Song(102,62,false,Tone.Reed,"1514642515364251",
                "3..5123. 2.57..5. 8.7.5.3. 4..6.54. 3.6.8.76 4..3.2.. 2.46..4. 5....2.. "+
                "3.5.8.9. 7..5.2.. 3.57..8. 6..53... 4.6.8.6. 4..32.4. 5.2.7.9. 8......."),
            new Song(126,65,false,Tone.Pluck,"1465254516452365",
                "1.35.8.5 6.4.1.46 8.63.5.6 7..52... 2.46.9.6 5.72.5.. 4.68.6.4 5...7... "+
                "8.53.1.3 6.83.6.. 4.6.8.9. 7.5.2... 2.46.4.2 3.57.5.3 6..83.6. 5....2.."),
            new Song(96,60,false,Tone.Bell,"1425362516254365",
                "3..5..8. .6..4.3. 2..4..6. .7.52... 5..7..9. .8..6.3. 4..6..4. 2....... "+
                "8..5..3. .6..3.1. 4..2..6. .5.72... 6..8..4. 5..7..3. 6.53..6. 5......."),
            new Song(122,62,true,Tone.Reed,"1673457116734265",
                "1.35.3.1 6..8.6.. 7.2.4.7. 5..3..5. 4.6.8.6. 5.7.9.5. 7..42.7. 8....... "+
                "8.5.31.3 6.8.63.. 7.4.27.4 3..57... 8.64.8.6 9.6.42.. 6.8.6.3. 5...2..."),
            new Song(152,57,true,Tone.Pluck,"1176164514676415",
                "1.15.318 1.15.315 7.74.247 6.63.136 1.35.8.5 6.46.8.6 4.68.6.4 5..72... "+
                "8.85.318 4.46.814 6.68.316 7.79.427 8.6.3.6. 4.6.8.9. 8.53.1.3 5..52.5."),
            new Song(116,65,false,Tone.Bell,"1156142515364251",
                "5.58..35 8.5.3... 7.79..57 8.6.3... 3.58..75 6..48.6. 4.26..4. 5....... "+
                "8.85..38 9.7.5... 5.57..35 6..83.6. 4.68..64 2..46.4. 5.79..75 8.......")
        };
        static float Sin(int phase)=>sine[(phase>>16)&8191];
        static void Add(float[] data,int at,int length,int key,Tone tone,float gain)
        {
            int step=(int)(440*Math.Pow(2,(key-69)/12.0)*536870912/Rate);
            int phase=0, index=at%data.Length;
            float attack=1f/(tone==Tone.Pad?2700:tone==Tone.Reed?480:95);
            for(int i=0;i<length;i++)
            {
                float t=(float)i/length, tail=1-t;
                float env=Math.Min(1,i*attack)*tail;
                float a=Sin(phase), b=Sin(phase*2);
                float wave=tone switch {
                    Tone.Bell => (a+.42f*tail*Sin(phase*3+step*i/128)+.18f*b)*tail,
                    Tone.Reed => a+.29f*Sin(phase*3)+.13f*b,
                    Tone.Pluck => (a+tail*(.48f*b+.25f*Sin(phase*4)))*tail*tail,
                    Tone.Pad => .62f*a+.38f*Sin(phase+i*16000),
                    _ => a+.24f*b
                };
                data[index]+=wave*env*gain;
                if(++index==data.Length) index=0;
                phase=unchecked(phase+step);
            }
        }
        static void Drum(float[] data,int at,int instrument,float gain)
        {
            int size=instrument==0?3500:instrument==1?1900:850;
            int phase=0; uint seed=7919; float prev=0;
            for(int i=0;i<size;i++)
            {
                float tail=1-i/(float)size;
                seed=unchecked(1664525*seed+1013904223);
                float noise=(int)seed/2147483648f;
                phase+= (int)(1250000+2400000*tail*tail);
                float wave=instrument==0?Sin(phase):instrument==1?.5f*noise+.35f*Sin(phase*2):noise-prev;
                data[(at+i)%data.Length]+=gain*tail*tail*wave;
                prev=noise;
            }
        }
        public static float[] Render(Theme theme)
        {
            var song=songs[(int)theme];
            int tick=(int)Math.Round(Rate*30.0/song.bpm);
            if(song.notes.Length!=128 || song.chords.Length!=16) throw new InvalidOperationException(theme.ToString());
            var data=new float[tick*128];
            bool fast=theme==Theme.Boss||theme==Theme.Dungeon||theme==Theme.Meadow;
            for(int i=0;i<128;i++)
            {
                int beat=i%8, chord=song.chords[i/8]-'0', root=song.Pitch(chord);
                int at=i*tick+(theme==Theme.Cafe && i%2==1?tick/3:0);
                if(i%8==0)
                    for(int k=0;k<3;k++) Add(data,at,9*tick,song.Pitch(chord+2*k)-12,Tone.Pad,.047f);
                if(beat==0||beat==4||fast&&beat==6)
                    Add(data,at,tick*3,root-24+(beat==4?7:0),Tone.Bass,.21f);
                if(i%2==1)
                    Add(data,at,tick*2,song.Pitch(chord+(beat==3?4:beat==7?0:2))-12,Tone.Pluck,.105f);
                if(song.notes[i]!='.')
                {
                    int duration=i<127 && song.notes[i+1]=='.'?3:1;
                    int key=song.Pitch(song.notes[i]-'0')+(theme==Theme.Title?12:0);
                    Add(data,at,tick*duration,key,song.lead,.189f);
                    Add(data,at+tick*3,tick*2,key,Tone.Bell,.038f);
                }
                if(theme==Theme.Title) continue;
                if(beat==0 || beat==4 || fast&&beat==3) Drum(data,at,0,fast?.19f:.095f);
                if(beat==2 || beat==6) Drum(data,at,1,fast?.106f:.042f);
                if(i%2==1) Drum(data,at,2,fast?.046f:.022f);
            }
            return data;
        }
    }
}

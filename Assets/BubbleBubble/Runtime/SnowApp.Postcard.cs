using UnityEngine;
using System.IO;

namespace BubbleBubble
{
    public partial class SnowApp
    {
        bool photoOpen, photoPending;
        string photoMessage="";
        void PostcardGUI(){
            Paint(new(0,0,960,540),new(.08f,.06f,.22f,.76f));
            Paint(new(96,34,768,384),Paper);
            Paint(new(108,46,744,360),Color.white,meadow);
            Paint(new(108,46,744,360),new(.13f,.06f,.22f,.22f));
            Panel(170,66,620,88,Plum);
            Caption(175,69,610,38,"포치코와 하트링의 모험   /   "+AreaName(Hunt.wave),18,Ice);
            Caption(175,103,610,44,(Hunt.storyId!=0?quest.StoryGoal:AreaName(Hunt.wave)+" "+(Hunt.Floor+1)+"구역")+" 성공!",26,Paper);
            Friend(4,309,247,148);Friend(0,651,247,148);
            var before=GUI.matrix;
            GUI.matrix=before*Matrix4x4.Translate(new Vector3(172,13,0));
            DrawKkobui(true);
            GUI.matrix=before;
            for(int i=0;i<7;i++)Dot(387+i*31,181-Mathf.Sin(i*Mathf.PI/6)*18,14,Spectrum[i]);
            Pill(195,338,570,48,Plum);
            Caption(195,338,570,48,$"{(duo?"둘이 함께":"꼬부이와 함께")}    ★    최고 {Hunt.bestChain}연타    ★    {Stats.Mode} 난이도",20,Gold);
            if(Button(200,437,260,"내 기기에 사진 저장",Gold))photoPending=true;
            if(Button(497,437,260,"P   닫기",Ice))photoOpen=false;
            Caption(70,490,820,38,photoMessage==""?"사진은 이 기기에만 저장돼요.":photoMessage,15,Paper);
            if(photoPending && Event.current.type==EventType.Repaint){
                photoPending=false;
                StartCoroutine(SavePostcard(GUI.matrix));
            }
        }
        System.Collections.IEnumerator SavePostcard(Matrix4x4 viewport){
                yield return new WaitForEndOfFrame();
                if(!photoOpen || !hunting || settingsOpen || files || huntPaused || !Application.isFocused)yield break;
                Texture2D image=null;
                try{
                    var a=viewport.MultiplyPoint3x4(new(96,34,0));
                    var b=viewport.MultiplyPoint3x4(new(864,418,0));
                    int w=Mathf.RoundToInt(b.x-a.x),height=Mathf.RoundToInt(b.y-a.y);
                    image=new Texture2D(w,height,TextureFormat.RGB24,false);
                    image.ReadPixels(new Rect(Mathf.Round(a.x),Screen.height-Mathf.Round(b.y),w,height),0,0);
                    image.Apply();
                    string folder=Path.Combine(Application.persistentDataPath,"Postcards");
                    Directory.CreateDirectory(folder);
                    string path=Path.Combine(folder,"Rainbow-"+System.DateTime.Now.ToString("yyyyMMdd-HHmmss-fff")+".png");
                    File.WriteAllBytes(path,image.EncodeToPNG());
                    photoMessage="저장했어요!   "+Path.GetFileName(path);
                    Application.OpenURL(new System.Uri(folder).AbsoluteUri);
                }catch(System.Exception e){
                    Debug.LogWarning(e.Message);photoMessage="사진을 저장하지 못했어요. 저장 공간을 확인해 주세요.";
                }finally{if(image)Destroy(image);}
        }
    }
}

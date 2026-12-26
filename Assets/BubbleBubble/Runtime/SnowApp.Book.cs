using UnityEngine;

namespace BubbleBubble
{
    public partial class SnowApp
    {
        int leaf=-1;
        static readonly (string heading,string text)[] dreamBook={
            ("포치코의 꿈","딸기우유 한 잔을 마시고\n포치코는 이불 속에 쏙 들어갔어요.\n\n창밖에 별이 하나, 둘…\n어느새 잠이 솔솔 왔어요."),
            ("꿈속 연구실","“쥬공록, 두 팔이 왜 그래?”\n\n쥬공록의 두 팔에는\n하얀 붕대가 돌돌 감겨 있었어요.\n포치코가 깜짝 놀라 눈을 떴어요."),
            ("두 팔을 번쩍!","“포치코, 잘 잤어?”\n쥬공록이 두 팔을 흔들었어요.\n\n“휴, 네가 팔을 다친 건 꿈이었구나.\n그럼 어제 일도 다 꿈이야?”"),
            ("어제, 구름 위에서","“아니, 그건 진짜 있었던 일이야.”\n\n어제 낙콩과 무닝은\n독 마법에 몸이 굳어 버렸어요.\n둘은 구름 아래로 떨어졌지요."),
            ("마지막 마법 한 방울","쥬공록은 남은 힘을 다해\n두 친구를 거품으로 감쌌어요.\n\n그러자 쥬공록도 힘이 빠져\n꽃밭으로 퐁당 떨어졌어요."),
            ("세 방울을 찾아서","“내 팔은 멀쩡해. 그런데 아직\n낙콩과 무닝이 움직일 수 없어.”\n\n“하트링, 우리 빨리 해독제를 만들자!\n별방울, 하트이슬, 무지갯빛이 필요해.”"),
            ("우리끼리의 비밀","“그럼 내 꿈 얘기는 우리만 알자.”\n“응, 약속!”\n\n포치코와 하트링은 손을 잡고\n반짝이는 첫 방울을 찾아 나섰어요.")
        };

        void TurnBook(int next)
        {
            leaf=next>=dreamBook.Length?-1:next;
            navigating=false;
            sound.Play(leaf==2?"drop1":"speak");
        }

        void FairyArms(float x,float y,float size,bool wrapped)
        {
            Friend(1,x,y,size);
            for(int side=-1;side<=1;side+=2)
            {
                float a=wrapped?1.1f:-.58f+.34f*Mathf.Sin(Time.time*5+side);
                for(int layer=0;layer<2;layer++)
                for(int j=0;j<=12;j++)
                {
                    float u=j/12f;
                    float px=x+side*size*(.14f+.22f*u*Mathf.Cos(a));
                    float py=y+size*(.15f+.22f*u*Mathf.Sin(a)-.045f*u*u);
                    Dot(px,py,size*(layer==0?.125f:.092f),layer==0?Ink:wrapped?Color.white:Ice);
                    if(wrapped && layer==1 && j%4==2)
                        Paint(new(px-size*.043f,py,size*.086f,size*.011f),new(.61f,.61f,.76f));
                }
            }
        }

        void StoryArt(int n,float x,float y,float w,float h)
        {
            var mat=GUI.matrix;
            GUI.matrix=mat*Matrix4x4.TRS(new(x,y,0),Quaternion.identity,new(w/400,h/400,1));
            bool night=n<2;
            Color sky=night?new(.23f,.21f,.46f):new(.62f,.85f,.98f);
            Panel(0,0,400,400,sky);
            Dot(77,75,73,Gold);
            if(night) Dot(94,61,67,sky);
            for(int j=0;j<31;j++){
                float px=16+j*79%368,py=16+(j*53+j*j*7)%265;
                if(px<119 && py<119) continue;
                float r=4+2*Mathf.Sin(Time.time*2+j);
                Paint(new(px-r,py-1,2*r,2),Paper);
                Paint(new(px-1,py-r,2,2*r),Paper);
            }
            for(int j=0;j<8;j++)
                Dot(53+j*42,305+18*Mathf.Sin(j*2),106,night?new(.61f,.57f,.84f):Color.white);
            Panel(0,310,400,90,night?new(.61f,.57f,.84f):Color.white);
            float bob=5*Mathf.Sin(Time.time*3);
            void Pal(Texture2D tex,float cx,float cy){
                Dot(cx,cy,130,new(1,1,1,.88f)); Dot(cx,cy,122,Ice);
                Paint(new(cx-53,cy-53,106,106),Color.white,tex);
                Dot(cx-38,cy-39,14,Color.white);
            }
            switch(n){
                case 0:
                    Panel(54,150,292,205,Paper);
                    Friend(4,200,252+bob*.35f,267);
                    foreach(int eye in new[]{181,212}){
                        Dot(eye,225+bob*.35f,27,Color.white);
                        for(int k=-7;k<=7;k++) Dot(eye+k,228+bob*.35f-k*k*.07f,4,Ink);
                    }
                    Panel(29,270,342,107,Pink);
                    for(int j=0;j<6;j++) Dot(62+j*55,315,15,Paper);
                    Caption(269,56-bob,85,67,"z Z",31,Paper);
                    break;
                case 1: case 2:
                    Friend(4,92,287,155); FairyArms(245,164+bob,266,n==1); break;
                case 3: case 4:
                    Pal(bunny,92,121+bob); Pal(cat,258,102-bob);
                    FairyArms(n==3?300:198,n==3?265:302+bob,178,false);
                    if(n==4) for(int j=0;j<12;j++) Dot(28+j*31,359+10*Mathf.Sin(j),21,j%2==0?Gold:Pink);
                    break;
                case 7:
                    Pal(bunny,98,128); Pal(cat,294,128); FairyArms(200,273+bob,190,false); break;
                default:
                    Friend(4,108,260,190); Friend(0,283,247+bob,194);
                    for(int j=0;j<3;j++){
                        float cy=103+18*Mathf.Cos(j*3)+bob;
                        Dot(155+j*78,cy,54,Paper); Dot(155+j*78,cy,44,j==0?Gold:j==1?Pink:Color.cyan);
                        Dot(149+j*78,cy-7,12,Color.white);
                    }
                    break;
            }
            GUI.matrix=mat;
        }

        void BookGUI()
        {
            Paint(new(0,0,960,540),Color.white,village);
            Paint(new(0,0,960,540),new(.12f,.07f,.25f,.63f));
            Panel(30,30,900,486,Plum);
            Panel(40,32,880,471,Gold);
            Panel(42,26,437,466,Paper); Panel(481,26,437,466,Paper);
            StoryArt(leaf,60,55,400,400);
            var entry=dreamBook[leaf];
            Caption(492,58,414,35,leaf<2?"꿈 이야기":leaf<3?"오늘 아침":leaf<5?"어제 있었던 일":"다시 오늘",17,Plum);
            Caption(492,94,414,58,entry.heading,30,Ink);
            Pill(658,161,82,5,Pink);
            Caption(492,175,414,198,entry.text,20,Ink);
            Caption(492,363,414,35,$"{leaf+1}   /   {dreamBook.Length}",16,Plum);
            if(Button(517,412,136,leaf==0?"닫기":"이전 장",Ice)) TurnBook(leaf-1);
            else if(Button(668,412,213,leaf==dreamBook.Length-1?"Enter   책 덮기":"Enter   다음 장",Gold)) TurnBook(leaf+1);
        }
    }
}

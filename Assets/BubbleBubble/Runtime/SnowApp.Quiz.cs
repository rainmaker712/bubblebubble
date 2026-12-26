using UnityEngine;

namespace BubbleBubble
{
    public partial class SnowApp
    {
        readonly System.Random quizRandom=new();
        RainbowQuiz Quiz=>R.quiz??=new RainbowQuiz();
        void StartQuiz()
        {
            if(Quiz.right==0 || Quiz.Answered)Quiz.Next(quizRandom);
            OpenDesk(Desk.Quiz);
        }
        void QuizAnswer(int index)
        {
            if(!Quiz.Submit(index,R))return;
            SaveBirthday();
            sound.Play(Quiz.change>0?"coin":"retry");
        }
        void QuizUpdate()
        {
            if(Input.GetKeyDown(KeyCode.Escape)){OpenDesk(quest.step==BirthdayQuest.Step.Done?Desk.Story:Desk.Town);return;}
            if(Quiz.Answered){
                if(Input.GetKeyDown(KeyCode.Return)||Input.GetKeyDown(KeyCode.Space))Quiz.Next(quizRandom);
                return;
            }
            for(int i=0;i<3;i++)
                if(Input.GetKeyDown(KeyCode.Alpha1+i)||Input.GetKeyDown(KeyCode.Keypad1+i)){QuizAnswer(i);return;}
        }
        void QuizGUI()
        {
            var q=Quiz;
            if(q.right==0)q.Next(quizRandom);
            Panel(35,102,263,334,new(1,.89f,.77f));
            Caption(42,116,249,43,"덧셈 뺄셈 하기",24,Plum);
            Sticker("kitty",165,239+4*Mathf.Sin(Time.time*3),161,129);
            Caption(40,313,253,40,$"{q.count}문제 중 {q.correct}개 정답",18,Plum);
            if(Button(56,368,220,"그만하기",Paper))OpenDesk(quest.step==BirthdayQuest.Step.Done?Desk.Story:Desk.Town);
            Panel(325,108,280,48,new(.77f,.94f,.84f));
            Panel(617,108,280,48,new(1,.8f,.83f));
            Caption(325,108,280,48,$"맞히면 +{RainbowQuiz.Prize}원",22,Ink);
            Caption(617,108,280,48,$"틀리면 −{RainbowQuiz.Cost}원",22,Ink);
            Caption(316,167,590,97,$"{q.left}   {q.Symbol}   {q.right}   =   "+(q.Answered?q.Answer.ToString():"?"),52,Plum);
            if(q.Answered){
                string msg=q.change>0?$"정답이야!  +{q.change}원":$"아쉬워!  {Mathf.Abs(q.change)}원이 빠졌어.";
                Caption(315,266,590,52,msg,24,Plum);
                Caption(315,314,590,40,$"남은 돈   {R.money:N0}원",19,Ink);
                if(Button(466,371,291,"다음 문제   ·   Enter",Gold))q.Next(quizRandom);
                return;
            }
            Caption(314,268,592,40,"정답을 눌러 봐!   가끔 나눗셈도 나와.",18,Ink);
            for(int i=0;i<3;i++){
                int x=332+i*190;
                if(Button(x,331,174,q.Option(i).ToString(),Gold)){QuizAnswer(i);return;}
                Caption(x,381,174,34,$"숫자 키 {i+1}",15,Plum);
            }
        }
    }
}

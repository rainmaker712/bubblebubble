namespace BubbleBubble
{
    public sealed partial class BirthdayQuest
    {
        // Zero is reserved for free hunts and saves from before story hunts.
        public int finishedStory;
        public int StoryId=>step==Step.Done?16+(int)rainbow.chapter:1+(int)step;
        public bool NeedsStory=>StoryWave>=0 && finishedStory!=StoryId;
        public int StoryWave=>step==Step.Done?sequelWaves[(int)rainbow.chapter]:birthdayWaves[(int)step];
        public string StoryGoal=>step==Step.Done?sequelGoals[(int)rainbow.chapter]:birthdayGoals[(int)step];
        // Trial, Travel and Journey already have their own combat routes.
        static readonly int[] birthdayWaves={0,1,5,2,6,10,7,11,-1,14,-1,24,20};
        static readonly string[] birthdayGoals={
            "초대장을 지켜라","쿠키 도둑 추적","딸기 유령의 부하들","딸기 창고 열쇠",
            "우유 배달길 지키기","연구실 침입자","세 방울의 봉인 풀기","해독제 호위",
            "무기 수업","전직 시험","재료 찾기","그림자 왕의 습격","잔칫길 밝히기"};
        static readonly int[] sequelWaves={25,26,30,27,31,32,35,34,-1,59,56,55,57,-1};
        static readonly string[] sequelGoals={
            "새집 앞길 지키기","고양이 구출 작전","주방 침입자","편지함 열쇠 찾기",
            "무지개 물약 지키기","가짜 소원아 추적","귀신의 집 입구","대포 발사 시험",
            "무지개 되찾기","거울 속 마지막 귀신","친구들 호위","잔치의 불빛 지키기","마지막 편지의 봉인",""};
        public bool CompleteStory(){
            if(!hasHunt || !NeedsStory || hunt.storyId!=StoryId || !hunt.Complete || hunt.hp<=0)return false;
            finishedStory=StoryId;
            hasHunt=false;
            return true;
        }
    }
}

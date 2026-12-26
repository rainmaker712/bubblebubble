using System;
using UnityEngine;

namespace BubbleBubble
{
    [Serializable]
    public sealed class RainbowData
    {
        [Serializable]
        public sealed class PageEntry
        {
            public string name;
            public string art;
            public string text;
            public string action;
        }

        public PageEntry[] pages;
        public string[] places;
        public string[] bosses;
        public string[] monsters;
        public string[] goods;
        public string[] icons;
        public int[] prices;
        public string[] spells;
        public string[] effects;
        public string[] recipes;
        public int[] masks;

        static RainbowData cached;

        public static RainbowData Load()
        {
            if (cached != null) return cached;
            var asset = Resources.Load<TextAsset>("Snow/rainbow-data");
            cached = asset != null ? Parse(asset.text) : Defaults();
            return cached;
        }

        public static void Reload()
        {
            cached = null;
            Load();
        }

        public static RainbowData Parse(string json)
        {
            var fallback = Defaults();
            if (string.IsNullOrWhiteSpace(json)) return fallback;
            try
            {
                var parsed = JsonUtility.FromJson<RainbowData>(json);
                if (parsed == null) return fallback;
                return FillMissing(parsed, fallback);
            }
            catch (ArgumentException)
            {
                Debug.LogWarning("rainbow-data.json을 읽지 못해 기본값을 사용합니다.");
                return fallback;
            }
        }

        static RainbowData FillMissing(RainbowData target, RainbowData fallback)
        {
            if (target.pages == null || target.pages.Length != fallback.pages.Length) target.pages = fallback.pages;
            else
            {
                for (int i = 0; i < target.pages.Length; i++)
                {
                    var p = target.pages[i];
                    var f = fallback.pages[i];
                    if (p == null) { target.pages[i] = f; continue; }
                    if (string.IsNullOrEmpty(p.name)) p.name = f.name;
                    if (string.IsNullOrEmpty(p.art)) p.art = f.art;
                    if (p.text == null) p.text = f.text;
                    if (string.IsNullOrEmpty(p.action)) p.action = f.action;
                }
            }
            if (target.places == null || target.places.Length != fallback.places.Length) target.places = fallback.places;
            if (target.bosses == null || target.bosses.Length != fallback.bosses.Length) target.bosses = fallback.bosses;
            if (target.monsters == null || target.monsters.Length != fallback.monsters.Length) target.monsters = fallback.monsters;
            if (target.goods == null || target.goods.Length != fallback.goods.Length) target.goods = fallback.goods;
            if (target.icons == null || target.icons.Length != fallback.icons.Length) target.icons = fallback.icons;
            if (target.prices == null || target.prices.Length != fallback.prices.Length) target.prices = fallback.prices;
            if (target.spells == null || target.spells.Length != fallback.spells.Length) target.spells = fallback.spells;
            if (target.effects == null || target.effects.Length != fallback.effects.Length) target.effects = fallback.effects;
            if (target.recipes == null || target.recipes.Length != fallback.recipes.Length) target.recipes = fallback.recipes;
            if (target.masks == null || target.masks.Length != fallback.masks.Length) target.masks = fallback.masks;
            return target;
        }

        public static RainbowData Defaults()
        {
            return new RainbowData
            {
                pages = new[]
                {
                    new PageEntry{name="디리리빙!  우리 집이 생겼어",art="house",text="생일잔치 다음 날, 하트 문에 초인종이 달렸어요.\n소원아가 웃으며 봉투를 내밀었어요.\n“집들이 선물이야. 너희만의 집을 꾸며 봐!”\n\n하트링은 벌써 마음을 정했대요.\n“난 고양이랑 살고 싶어!”",action="선물 15,000원 받기"},
                    new PageEntry{name="하트 방석의 주인",art="kitty",text="“저 아이 좀 봐. 꼬리 끝이 물음표 같아!”\n하트링이 손을 내밀자 고양이가 다가왔어요.\n\n쇼핑 가게에서 고양이와 빨간 하트 방석을\n하나씩 골라 집으로 데려오세요.",action="쇼핑하러 가기"},
                    new PageEntry{name="첫 손님은 낙콩과 무닝",art="sofa",text="“야옹~ 배고파!” 방석에서 목소리가 났어요.\n“어? 너 말을 할 줄 알아?”\n\n고양이 밥값을 벌려고 햄버거 가게를 열었어요.\n텃밭에 씨를 심고 자고 일어나면 수확할 수 있어요.\n첫 주문을 완성해 주세요.",action="가게 열기"},
                    new PageEntry{name="오후 세 시에 온 편지",art="mail",text="째깍, 째깍. 시곗바늘이 세 시를 가리켰어요.\n디리리빙! 우체통에 급한 편지가 있어요.\n\n“포치코, 하트링! 큰일 났어.\n지금 마법학교로 와 줘!”\n                                쥬공록이",action="마법학교로"},
                    new PageEntry{name="무지개 물약 수업",art="teacher",text="“오늘은 전설의 무지개 물약을 배워 볼게요.\n아주 찾기 힘들어서 사진으로 보여 줄게요.”\n\n선생님이 안경을 고쳐 쓰셨어요.\n“귀신들이 일곱 색을 훔쳐 갔단다!”\n쥬공록이 해독제 한 병을 꼭 쥐었어요.",action="광장으로 달려가기"},
                    new PageEntry{name="소원아가 두 명이야!",art="kitty",text="“내가 진짜 소원아야!”  “아니야, 내가 진짜야!”\n두 친구 모두 생일에 먹은 햄버거까지 기억해요.\n고양이가 갑자기 등을 세웠어요. “하악!”\n\n말하는 모자가 속삭였어요.\n“산 너머 귀신의 집에서 마법 거울을 찾아!”",action="산길 따라가기"},
                    new PageEntry{name="귀신의 집",art="tower",text="구름의 빨간 버튼을 밟으면 열쇠가 나타나요.\n열쇠를 챙겨 문을 여세요. 세 방을 지나면 돼요.\n친구와 버튼과 열쇠를 나눠 맡아도 좋아요.\n\n하루 한 번만 도전할 수 있어요.\n실패하면 집에서 자고 다음 날 돌아오세요.",action="귀신의 집으로"},
                    new PageEntry{name="쥬공록의 비밀 연구실",art="cannon",text="거울 속에서 모래 귀신이 웃었어요.\n“일곱 색을 섞어 온 세상을 내 것으로 만들 거야!”\n\n“거울에 색을 돌려주면 정체를 볼 수 있어.”\n쥬공록이 하트 날개를 활짝 펼쳤어요.\n“해독제를 넣었어. 이제 대포를 쏴 봐!”",action="대포 받기"},
                    new PageEntry{name="사라진 일곱 빛깔",art="map",text="",action="모험 시작"},
                    new PageEntry{name="거울 속 비밀",art="baby",text="일곱 빛이 모이자 거울에 작은 귀가 비쳤어요.\n“미안해. 나도 생일잔치에 가고 싶었어.”\n\n소원아로 변신했던 건 작은 아기 귀신이었어요.\n“모래 귀신이 색을 가져다주면\n친구를 만들어 주겠다고 했어.”",action="손 내밀기"},
                    new PageEntry{name="네 모습 그대로 와",art="friends",text="하트링이 아기 귀신의 손을 잡았어요.\n“다음엔 네 모습 그대로 놀러 와!”\n“우리 햄버거 가게에도 와 줄래?”\n\n아기 귀신이 고개를 끄덕이자\n마지막 한 방울이 반짝이기 시작했어요.",action="무지개 대포 쏘기"},
                    new PageEntry{name="무지개 햄버거 파티",art="rainbow",text="펑! 사랑 마을 지붕마다 일곱 빛이 내려앉았어요.\n선생님과 요정들, 소원아와 아기 귀신이\n한 식탁에 둘러앉아 햄버거를 나눠 먹었어요.\n\n고양이는 빨간 하트 방석에서 새근새근…\n그때, 또다시 디리리빙!",action="우체통 열기"},
                    new PageEntry{name="마지막 색깔",art="letter",text="전설의 무지개 물약을 완성한 친구들에게.\n\n여러분이 아직 발견하지 못한\n마지막 색깔이 있답니다.\n\n                           비밀의 마법사가",action="그림책 덮기"},
                    new PageEntry{name="우리들의 사랑 마을",art="friends",text="일곱 색을 모두 찾았어요!\n이제 무지개 햄버거 주문이 들어와요.\n\n비밀의 방에서 원화를 다시 보거나\n연구실에서 좋아하는 지역을 골라\n무지개 대포를 시험해 보세요.",action="연구실로"}
                },
                places = new[] { "빨간 하트 숲", "주황 모래 동굴", "노란 별의 산", "초록 마법 정원", "하늘색 구름 마을", "파란 얼음 성", "보라색 귀신의 집" },
                bosses = new[] { "하트 도깨비", "모래 귀신", "별똥 귀신", "꽃잎 귀신", "구름 귀신", "얼음 거미", "변신 귀신" },
                monsters = new[] { "baby", "sand", "spark", "puff", "fang", "spider", "boot" },
                goods = new[] { "하트 방석", "고양이", "노트", "연필과 지우개", "마법책", "젤리", "인형", "신발", "고양이 밥", "생선", "시계", "컴퓨터", "치유 도구", "색연필", "크레파스" },
                icons = new[] { "bed", "kitty", "notebook", "pen", "book", "sweet", "doll", "shoes", "food", "fish", "clock", "pc", "heart", "pen", "pen" },
                prices = new[] { 3000, 10000, 100, 500, 1000, 200, 750, 1700, 20000, 5000, 3000, 500000, 100000, 700, 900 },
                spells = new[] { "하트", "모래", "번개", "자연", "구름", "얼음", "변신", "사랑", "해독", "무지개" },
                effects = new[] { "목숨 한 칸 회복", "모든 적을 잠시 묶기", "적과 보스에 번개", "6초 보호막", "공중에서 한 번 더 점프", "부하를 눈덩이로", "유령으로 변해 공격 피하기", "친구와 목숨 두 칸 회복", "불꽃과 마법탄 지우기", "모든 적을 얼리고 보스 강타" },
                recipes = new[] { "기본", "채소", "치즈", "고양이", "마법", "무지개" },
                masks = new[] { 3, 13, 19, 9, 35, 63 }
            };
        }
    }
}

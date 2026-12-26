using System.Collections.Generic;
using UnityEngine;

namespace BubbleBubble
{
    public partial class SnowApp
    {
        bool settingsOpen, creditsOpen, huntPaused;
        Font styleFont;
        readonly Dictionary<(int size, int rgba), GUIStyle> cachedLabelStyles = new();

        GUIStyle CachedLabelStyle(int size, Color color)
        {
            if (styleFont != font)
            {
                cachedLabelStyles.Clear();
                styleFont = font;
            }
            var c32 = (Color32)color;
            int rgba = (c32.r << 24) | (c32.g << 16) | (c32.b << 8) | c32.a;
            var key = (size, rgba);
            if (!cachedLabelStyles.TryGetValue(key, out var style))
            {
                style = new GUIStyle(GUI.skin.label)
                {
                    font = font,
                    fontSize = size,
                    alignment = TextAnchor.MiddleCenter
                };
                style.normal.textColor = color;
                cachedLabelStyles[key] = style;
            }
            return style;
        }

        void ToggleSettings()
        {
            settingsOpen = !settingsOpen;
            creditsOpen = false;
            if (settingsOpen && Playing) paused = true;
            if (settingsOpen && hunting) huntPaused = true;
            if (!settingsOpen && huntPaused) huntPaused = false;
            sound?.Play("select");
        }

        bool HandleSettings()
        {
            if (settingsOpen)
            {
                if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.O))
                {
                    if (creditsOpen) creditsOpen = false;
                    else ToggleSettings();
                }
                return true;
            }
            if (Input.GetKeyDown(KeyCode.O))
            {
                ToggleSettings();
                return true;
            }
            return false;
        }

        void OnApplicationFocus(bool hasFocus)
        {
            if (!hasFocus) AutoPauseOnBlur();
        }

        void OnApplicationPause(bool pauseStatus)
        {
            if (pauseStatus) AutoPauseOnBlur();
        }

        void AutoPauseOnBlur()
        {
            if (Playing && !paused) paused = true;
            if (birthdayMode && hunting && !huntPaused) huntPaused = true;
        }

        void SettingsGUI()
        {
            Paint(new(0, 0, 960, 540), new(.07f, .05f, .17f, .68f));
            Panel(130, 54, 700, 440, Plum);
            Panel(130, 48, 700, 440, Paper);
            if (creditsOpen)
            {
                Caption(160, 62, 640, 48, "라이선스 · 크레딧", 28, Plum);
                Panel(162, 118, 636, 286, Color.white);
                Caption(184, 134, 592, 254,
                    "포치코와 하트링의 모험\n\n" +
                    "기획 · 원화 · 코드: 가족 제작 프로젝트\n" +
                    "음악 · 효과음: 자체 절차적 PCM 합성 (SnowMusic / SnowSound)\n" +
                    "한글 글꼴: Google Fonts Noto Sans KR (SIL OFL 1.1)\n" +
                    "라이선스 전문: 앱 내 OFL.txt 포함\n\n" +
                    "상용 배포 전 캐릭터 명칭·외형·원고 공개 범위와\n" +
                    "타사 자산 분리 여부를 최종 확인해 주세요.",
                    16, Ink);
                if (Button(355, 422, 250, "설정으로 돌아가기", Ice)) creditsOpen = false;
                return;
            }

            if(Button(162,66,208,ShakeOn?"화면 흔들림 켜짐":"화면 흔들림 꺼짐",Ice)){
                PlayerPrefs.SetInt("Rainbow.Shake",ShakeOn?0:1);PlayerPrefs.Save();
            }
            Caption(381, 62, 204, 48, "설정", 28, Plum);
            if (Button(650, 66, 150, "Esc  닫기", Pink)) ToggleSettings();

            // Music volume
            Panel(162, 126, 636, 56, Color.white);
            Caption(178, 126, 150, 56, $"음악  {sound.MusicPercent}%", 18, Plum);
            if (Button(340, 133, 62, "−", Ice)) { sound.Levels(-1, 0); audioUntil = Time.unscaledTime + 1.5f; }
            Pill(416, 148, 290, 12, new(.84f, .82f, .90f));
            Pill(416, 148, 290f * sound.MusicPercent / 100f, 12, Pink);
            if (Button(720, 133, 62, "+", Gold)) { sound.Levels(1, 0); audioUntil = Time.unscaledTime + 1.5f; }

            // SFX volume
            Panel(162, 194, 636, 56, Color.white);
            Caption(178, 194, 150, 56, $"효과음  {sound.EffectsPercent}%", 18, Plum);
            if (Button(340, 201, 62, "−", Ice)) { sound.Levels(0, -1); audioUntil = Time.unscaledTime + 1.5f; }
            Pill(416, 216, 290, 12, new(.84f, .82f, .90f));
            Pill(416, 216, 290f * sound.EffectsPercent / 100f, 12, Ice);
            if (Button(720, 201, 62, "+", Gold)) { sound.Levels(0, 1); audioUntil = Time.unscaledTime + 1.5f; }

            // Toggles
            if (Button(162, 266, 308, sound.Muted ? "음소거 해제 (소리 켜기)" : "전체 음소거", sound.Muted ? Pink : Ice))
            {
                sound.Toggle();
                audioUntil = Time.unscaledTime + 1.5f;
            }
            if (Button(490, 266, 308, Screen.fullScreen ? "창 모드로 전환" : "전체화면으로 전환", Gold))
            {
                Screen.fullScreen = !Screen.fullScreen;
            }

            if (birthdayMode && quest?.rainbow != null)
            {
                bool cozy = quest.rainbow.cozyPets;
                if (Button(162, 326, 636, cozy ? "고양이 안심 모드: 켜짐  (굶어도 떠나지 않아요)" : "고양이 안심 모드: 꺼짐  (오래 굶으면 아파요)", cozy ? new(.72f, .95f, .78f) : Color.white))
                {
                    quest.rainbow.cozyPets = !cozy;
                    SaveBirthday();
                    sound?.Play("select");
                }
            }
            else
            {
                Caption(162, 326, 636, 46, "단축키: M 음소거   [ ] 음악   - = 효과음   O 설정", 16, Ink);
            }

            if (Button(162, 396, 308, "라이선스 · 크레딧", Ice)) creditsOpen = true;
            if (Button(490, 396, 308, "게임 종료", Pink)) Application.Quit();
            Caption(162, 448, 636, 30, "다른 창으로 전환하면 진행 중인 전투와 사냥이 자동으로 멈춰요.", 14, Ink);
        }
    }
}

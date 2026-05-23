using System;
using System.IO;
using System.Media;

namespace Puzzle15
{
    public static class SoundManager
    {
        private static SoundPlayer menuMusic;
        private static SoundPlayer moveSound;
        private static SoundPlayer winSound;

        // ЗМІНЕНО: Тепер за замовчуванням музика ВИМКНЕНА
        public static bool IsMusicEnabled = false;

        public static void Init()
        {
            if (File.Exists("bgm.wav") == true)
            {
                menuMusic = new SoundPlayer("bgm.wav");
                menuMusic.LoadAsync();
            }

            if (File.Exists("move.wav") == true)
            {
                moveSound = new SoundPlayer("move.wav");
                moveSound.LoadAsync();
            }

            if (File.Exists("win.wav") == true)
            {
                winSound = new SoundPlayer("win.wav");
                winSound.LoadAsync();
            }
        }

        public static void PlayMenuMusic()
        {
            if (IsMusicEnabled == true)
            {
                if (menuMusic != null)
                {
                    menuMusic.PlayLooping();
                }
            }
            else
            {
                StopMusic();
            }
        }

        public static void StopMusic()
        {
            if (menuMusic != null)
            {
                menuMusic.Stop();
            }
        }

        public static void PlayMove()
        {
            if (moveSound != null)
            {
                moveSound.Play();
            }
        }

        public static void PlayWin()
        {
            if (winSound != null)
            {
                winSound.Play();
            }
        }
    }
}
using System.Collections.Generic;
using UnityEngine;

namespace Abyss
{
    public sealed partial class Game
    {
        AudioSource calm, battle, fx;
        string musicTheme = "";
        readonly Dictionary<string, AudioClip> music = new Dictionary<string, AudioClip>();
        AudioClip[] tones;
        void SetupAudio()
        {
            calm = gameObject.AddComponent<AudioSource>(); battle = gameObject.AddComponent<AudioSource>(); fx = gameObject.AddComponent<AudioSource>();
            calm.loop = battle.loop = true; calm.playOnAwake = battle.playOnAwake = fx.playOnAwake = false;
            foreach (string theme in new[] { "menu", "warehouse", "lobby", "opera", "circus", "attic", "workshop", "ice", "return", "office", "ending" })
            {
                music[theme] = Resources.Load<AudioClip>("Audio/" + theme);
                music[theme + "_fight"] = Resources.Load<AudioClip>("Audio/" + theme + "_fight");
            }
            tones = new AudioClip[7];
            for (int i = 0; i < tones.Length; i++) tones[i] = Resources.Load<AudioClip>("Audio/sfx" + i);
        }
        void Tone(int i) { if (tones != null && tones[i] != null) fx.PlayOneShot(tones[i], volume * .62f); }
        void UpdateAudio(float dt)
        {
            string theme = mode == ScreenMode.Menu ? "menu" : mode == ScreenMode.Ending ? "ending" : room != null ? room.theme : "menu";
            if (theme != musicTheme)
            {
                musicTheme = theme; calm.clip = music[theme]; battle.clip = music[theme + "_fight"];
                if (calm.clip != null) calm.Play(); if (battle.clip != null) battle.Play();
            }
            bool active = mode == ScreenMode.Play && (Combat || cinema > 0 && Boss != null);
            float low = progress != null && hp <= 1 ? .55f : 1;
            calm.volume = Mathf.MoveTowards(calm.volume, volume * low * (active ? .16f : .7f), dt * .6f);
            battle.volume = Mathf.MoveTowards(battle.volume, volume * (active ? .75f : .015f) * (low < 1 ? 1.15f : 1), dt * .6f);
        }
        void SettingsSave()
        {
            PlayerPrefs.SetFloat("volume", volume); PlayerPrefs.SetInt("shake", screenShake ? 1 : 0); PlayerPrefs.SetInt("hints", showHints ? 1 : 0); PlayerPrefs.Save();
        }
    }
}

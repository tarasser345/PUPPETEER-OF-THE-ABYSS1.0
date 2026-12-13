using System;
using System.IO;
using UnityEngine;

namespace Abyss
{
    public static class SaveStore
    {
        public static string PathName => Path.Combine(Application.persistentDataPath, "puppeteer-save.json");
        public static bool Exists => File.Exists(PathName);
        public static string Error { get; private set; }
        public static bool Write(Progress p)
        {
            try
            {
                Directory.CreateDirectory(Application.persistentDataPath);
                File.WriteAllText(PathName + ".tmp", JsonUtility.ToJson(p, true));
                if (File.Exists(PathName)) File.Copy(PathName, PathName + ".bak", true);
                File.Copy(PathName + ".tmp", PathName, true);
                File.Delete(PathName + ".tmp");
                Error = null;
                return true;
            }
            catch (Exception e) { Error = e.Message; return false; }
        }
        public static Progress Read()
        {
            foreach (string path in new[] { PathName, PathName + ".bak" })
            {
                try
                {
                    if (!File.Exists(path)) continue;
                    Progress p = JsonUtility.FromJson<Progress>(File.ReadAllText(path));
                    if (p != null && p.checkpoint >= 0 && p.checkpoint < TheatreData.Rooms.Length && p.upgrades?.Length == 8 && p.skills?.Length == 4 && p.defeated?.Length == 8 && p.relics?.Length == 4 && p.visited?.Length == 23 && p.rested?.Length == 23 && p.lore?.Length == 23 && p.trials?.Length == 23)
                    {
                        p.installed = Mathf.Clamp(p.installed, 0, 4);
                        Error = null;
                        return p;
                    }
                }
                catch (Exception e) { Error = e.Message; }
            }
            Error = "Сохранение отсутствует или повреждено.";
            return null;
        }
    }
}

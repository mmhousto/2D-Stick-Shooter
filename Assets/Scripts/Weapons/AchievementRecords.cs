using System;
using System.Collections.Generic;
using System.Linq;

// How far the player on this machine is with every achievement. Fields that are public, so it can be written to a file.
[Serializable]
public class AchievementRecords
{
    [Serializable]
    public class Entry
    {
        public string id;
        public int count;
    }

    public List<Entry> entries = new List<Entry>();

    public int Of(string id) => entries.Find(entry => entry.id == id)?.count ?? 0;
    public bool IsDone(Achievement one) => Of(one.Id) >= one.Goal;
    public bool IsDone(string id) => AchievementList.Find(id) is Achievement one && IsDone(one);
    public int Done => AchievementList.All.Count(IsDone);

    // True only when this is what completes it
    public bool Add(Achievement one, int times = 1)
    {
        if (times <= 0 || IsDone(one)) return false;
        Entry entry = entries.Find(known => known.id == one.Id);
        if (entry == null) entries.Add(entry = new Entry { id = one.Id });
        // Never more than it needs, whatever it was
        entry.count = times >= one.Goal - entry.count ? one.Goal : entry.count + times;
        return IsDone(one);
    }

    // For what only counts once each, like a level. True the first time.
    public bool Remember(string id)
    {
        if (string.IsNullOrEmpty(id) || Of(id) > 0) return false;
        entries.RemoveAll(known => known.id == id);
        entries.Add(new Entry { id = id, count = 1 });
        return true;
    }

    // After reading it: anything can be in a file. Unknown ones stay, a newer version may have written them.
    public void Repair()
    {
        entries ??= new List<Entry>();
        entries = entries.Where(entry => entry != null && !string.IsNullOrEmpty(entry.id) && entry.count > 0)
            .GroupBy(entry => entry.id).Select(same => same.First()).Take(MOST).ToList();
        foreach (Entry entry in entries)
            if (AchievementList.Find(entry.id) is Achievement one) entry.count = Math.Min(entry.count, one.Goal);
    }

    private const int MOST = 500;
}

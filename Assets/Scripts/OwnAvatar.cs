using System;
using UnityEngine;

// What the player on this machine looks like, in a file
public static class OwnAvatar
{
    private const string FILE = "avatar";

    private static AvatarLook look;

    public static event Action Changed;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetState()
    {
        look = null;
        Changed = null;
    }

    public static AvatarLook Look
    {
        get
        {
            if (look != null) return look;
            look = SaveFiles.Load<AvatarLook>(FILE) ?? new AvatarLook();
            look.Repair();
            look.Keep(Achievements.IsDone);
            return look;
        }
    }

    public static bool Wear(AvatarLook chosen)
    {
        look = chosen.Copy();
        Changed?.Invoke();
        return SaveFiles.Save(FILE, look);
    }
}

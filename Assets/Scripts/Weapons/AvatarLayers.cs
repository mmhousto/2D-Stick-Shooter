// For a moment, over the eyes and the mouth that were chosen
public enum AvatarMood { None, Hit, Low, LevelUp, Cheer, Down }

// Which pictures lie on top of each other for a look, from the back to the front. The same in the level and in the menus.
public static class AvatarLayers
{
    public enum Place { Gear, Ring, Body, Pattern, Shade, Cloth, Outfit, Gloss, Eyes, Lids, Mouth, Face, Sweat, Hat }

    public const int COUNT = (int)Place.Hat + 1;
    // The face moves up a little when there is a collar below it. In tiles.
    public const float FACE_LIFT = 6f / 128f;
    public const int WHITE = 0xffffff;

    public struct Layer
    {
        // In Resources/Avatar, null for nothing
        public string File;
        public int Color;
        public bool IsFace;
    }

    public static Layer[] Of(AvatarLook look, AvatarMood mood = AvatarMood.None)
    {
        Layer[] layers = new Layer[COUNT];
        int body = AvatarParts.Colors[look[AvatarSlot.Color]].Value;
        int second = AvatarParts.Colors[look[AvatarSlot.Second]].Value;
        int cloth = AvatarParts.Colors[look[AvatarSlot.Cloth]].Value;

        Set(Place.Ring, "Ring", WHITE);
        Set(Place.Body, "Body", body);
        Set(Place.Shade, "Shade", WHITE);
        Set(Place.Gloss, "Gloss", WHITE);

        AvatarParts.Part gear = Part(AvatarSlot.Gear), pattern = Part(AvatarSlot.Pattern), outfit = Part(AvatarSlot.Outfit);
        if (gear.IsDrawn) Set(Place.Gear, gear.File, WHITE);
        else if (gear.Paint != AvatarParts.Paint.None) Set(Place.Gear, gear.File + "Tint", cloth);
        if (pattern.Paint != AvatarParts.Paint.None) Set(Place.Pattern, pattern.File + "Tint", second);
        if (outfit.Paint != AvatarParts.Paint.None) Set(Place.Cloth, outfit.File + "Tint", cloth);
        if (outfit.IsDrawn) Set(Place.Outfit, outfit.File, WHITE);

        AvatarParts.Part eyes = Part(AvatarSlot.Eyes), mouth = Part(AvatarSlot.Mouth), face = Part(AvatarSlot.Face), hat = Part(AvatarSlot.Hat);
        (string moodEyes, string moodMouth) = FaceOf(mood);
        Set(Place.Eyes, moodEyes ?? eyes.File, WHITE);
        if (moodEyes == null && eyes.Paint == AvatarParts.Paint.Lids) Set(Place.Lids, eyes.File + "Tint", Darker(body));
        Set(Place.Mouth, moodMouth ?? mouth.File, WHITE);
        if (face.IsDrawn) Set(Place.Face, face.File, WHITE);
        if (mood == AvatarMood.Low) Set(Place.Sweat, "Sweat", WHITE);
        if (hat.IsDrawn) Set(Place.Hat, hat.File, WHITE);

        bool isLifted = look[AvatarSlot.Outfit] != 0;
        foreach (Place place in new[] { Place.Eyes, Place.Lids, Place.Mouth, Place.Face, Place.Sweat }) layers[(int)place].IsFace = isLifted;
        return layers;

        AvatarParts.Part Part(AvatarSlot slot) => AvatarParts.Of(slot, look[slot]);
        void Set(Place place, string file, int color) => layers[(int)place] = new Layer { File = file, Color = color };
    }

    private static (string eyes, string mouth) FaceOf(AvatarMood mood)
    {
        switch (mood)
        {
            case AvatarMood.Hit: return ("EyesHurt", "MouthGritted");
            case AvatarMood.Low: return ("EyesScared", "MouthWorried");
            case AvatarMood.LevelUp: return ("EyesStarry", "MouthLaugh");
            case AvatarMood.Cheer: return ("EyesHappy", "MouthGrin");
            case AvatarMood.Down: return ("EyesDown", "MouthFlat");
            default: return (null, null);
        }
    }

    private static int Darker(int color)
    {
        int result = 0;
        for (int shift = 0; shift <= 16; shift += 8) result |= (color >> shift & 0xff) * 85 / 100 << shift;
        return result;
    }
}

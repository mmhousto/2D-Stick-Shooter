// One page of the story. Its pictures are Assets/Resources/Comics/<name>1, <name>2 and so on, one for each panel.
public class Comic
{
    // Where the panels are, see ComicPage. The pictures are drawn in these shapes.
    public enum Layout { WideOnTop, TallLeft, TallRight, Four }
    // Of the panel, where the picture leaves room for the text
    public enum Corner { TopLeft, TopRight, BottomLeft, BottomRight }

    public class Panel
    {
        public readonly string text;
        public readonly Corner corner;
        // In Resources/Sounds. Without one it sounds like a page.
        public readonly string sound;
        // Part of the panel, for text that has to leave room for the picture. 0 goes by the length of the text.
        public readonly float width;

        public Panel(string text, Corner corner = Corner.TopLeft, string sound = null, float width = 0f)
        {
            this.text = text;
            this.corner = corner;
            this.sound = sound;
            this.width = width;
        }
    }

    public readonly string name;
    public readonly Layout layout;
    public readonly Panel[] panels;

    public Comic(string name, Layout layout, params Panel[] panels)
    {
        this.name = name;
        this.layout = layout;
        this.panels = panels;
    }
}

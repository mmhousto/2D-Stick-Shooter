// Follows the story from the first level to the last, for beating it without anyone going down.
// Not in a file: the story has to be played in one go anyway.
public class StoryRun
{
    // The level that has to come next, or -1 once somebody went down or a level was left out
    private int next = -1;

    // Failing means that everybody was down, so a new try does not count. The first level is a new start in any case.
    public void Enter(int level, bool isNewTry)
    {
        if (level == 0) next = 0;
        else if (level != next || isNewTry) next = -1;
    }

    // True when that was the end of a story in which nobody ever went down
    public bool Complete(int level, int deaths, int levels)
    {
        if (level != next || deaths > 0)
        {
            next = -1;
            return false;
        }
        next++;
        return next == levels;
    }
}

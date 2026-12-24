using NUnit.Framework;

public class ControlPathsTests
{
    [TestCase("<Keyboard>/f", "<Keyboard>/F", true)]
    [TestCase("<Keyboard>/shift", "<Keyboard>/leftShift", true)]
    [TestCase("<Keyboard>/rightCtrl", "<Keyboard>/ctrl", true)]
    [TestCase("<Keyboard>/leftShift", "<Keyboard>/rightShift", false)]
    [TestCase("<Mouse>/leftButton", "<Mouse>/rightButton", false)]
    [TestCase("<Gamepad>/buttonSouth", "<XInputController>/buttonSouth", true)]
    [TestCase("<Gamepad>/dpad/left", "<Gamepad>/dpad/right", false)]
    [TestCase("<Keyboard>/f", "", false)]
    [TestCase(null, null, false)]
    public void KnowsWhichKeysAreTheSame(string first, string second, bool expected)
    {
        Assert.That(ControlPaths.Overlap(first, second), Is.EqualTo(expected));
    }
}

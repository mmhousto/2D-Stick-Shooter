using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;

public class GlyphNamesTests
{
    [TestCase("<Keyboard>/f", "F", "key-f")]
    // On a French keyboard the key at the place of W says Z
    [TestCase("<Keyboard>/w", "Z", "key-z")]
    [TestCase("<Keyboard>/rightShift", "Right Shift", "key-shift")]
    [TestCase("<Keyboard>/tab", "Tab", "key-tab")]
    [TestCase("<Mouse>/leftButton", "LMB", "mouse-left")]
    [TestCase("<Keyboard>/f13", "F13", null)]
    [TestCase("<Keyboard>/semicolon", ";", null)]
    [TestCase("<Mouse>/scroll/up", "Wheel", null)]
    [TestCase("", "", null)]
    [TestCase(null, null, null)]
    public void KeysHaveThePictureOfWhatIsPrintedOnThem(string path, string shown, string picture)
    {
        Assert.That(GlyphNames.Of(path, shown, false), Is.EqualTo(picture));
    }

    [TestCase("<Gamepad>/buttonSouth", "xbox-a", "ps-cross")]
    [TestCase("<Gamepad>/select", "xbox-view", "ps-create")]
    [TestCase("<Gamepad>/dpad/left", "dpad-left", "dpad-left")]
    [TestCase("<Gamepad>/touchpadButton", null, null)]
    public void ButtonsLookLikeTheController(string path, string xbox, string playStation)
    {
        Assert.That(GlyphNames.Of(path, "", false), Is.EqualTo(xbox));
        Assert.That(GlyphNames.Of(path, "", true), Is.EqualTo(playStation));
    }

    // Drawn by Tools/Art/glyphs.js
    [Test]
    public void EveryNameHasAPicture()
    {
        string folder = Directory.GetCurrentDirectory();
        while (!Directory.Exists(Path.Combine(folder, "Assets"))) folder = Directory.GetParent(folder).FullName;
        string asset = File.ReadAllText(Path.Combine(folder, "Assets/TextMesh Pro/Resources/Sprite Assets/Buttons.asset"));
        HashSet<string> drawn = new HashSet<string>(asset.Split('\n').Where(line => line.StartsWith("    m_Name: ")).Select(line => line.Substring(12).Trim()));
        Assert.That(drawn, Is.EquivalentTo(GlyphNames.All.Distinct()));
    }
}

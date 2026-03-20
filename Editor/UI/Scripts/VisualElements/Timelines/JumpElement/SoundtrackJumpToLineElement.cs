using skner.Soundtrack.Editor.Styles;
using skner.Soundtrack.Editor.Utils;
using UnityEngine;

namespace skner.Soundtrack.Editor
{
    public class SoundtrackJumpToLineElement : SoundtrackJumpLineElement
    {

        public SoundtrackJumpToLineElement()
        {
            this.name = "soundtrack-jump-to-line";
            this.AddToClassList("soundtrack-jump-to-line");

            LineCapElement.name = "soundtrack-jump-arrow";
            LineCapElement.AddToClassList("soundtrack-jump-arrow");
            LineCapElement.style.backgroundImage = IconProvider.JumpArrowIcon;
        }

        public override void ApplySoundtrackJumpColor(Color color)
        {
            this.style.backgroundColor = color;
            LineCapElement.style.unityBackgroundImageTintColor = color;
        }
    }
}

using UnityEditor.UIElements;

namespace skner.Soundtrack.Editor
{
    public class ColorTagField : ColorField
    {

        public ColorTagField() : base()
        {
            showAlpha = false;
            showEyeDropper = false;

            this.AddToClassList("color-tag-field");
        }

    }
}

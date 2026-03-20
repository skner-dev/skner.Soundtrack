using skner.Soundtrack.Editor.Extensions;
using UnityEngine;
using UnityEngine.UIElements;

namespace skner.Soundtrack.Editor
{
    public class SoundtrackIconToggle : Toggle
    {

        private readonly Image _iconElement;

        public Texture2D Icon
        {
            get
            {
                return _onIcon;
            }
            set
            {
                _onIcon = value;
                _offIcon = value;
                UpdateIconState();
            }
        }

        private Texture2D _onIcon;
        public Texture2D OnIcon
        {
            get
            {
                return _onIcon;
            }
            set
            {
                _onIcon = value;
                UpdateIconState();
            }
        }

        private Texture2D _offIcon;
        public Texture2D OffIcon
        {
            get
            {
                return _offIcon;
            }
            set
            {
                _offIcon = value;
                UpdateIconState();
            }
        }

        public SoundtrackIconToggle()
        {
            name = "soundtrack-icon-toggle";
            this.AddToClassList("soundtrack-icon-toggle");

            this.Clear();

            _iconElement = this.AddNew<Image>(name: "soundtrack-icon-toggle-image", "soundtrack-icon-toggle-image");
            this.RegisterValueChangedCallback(evt => UpdateIconState());
        }

        private void UpdateIconState()
        {
            if (_iconElement == null)
                return;

            if (value && _onIcon != null)
            {
                _iconElement.image = _onIcon;
            }
            else if (!value && _offIcon != null)
            {
                _iconElement.image = _offIcon;
            }
            else
            {
                _iconElement.image = null;
            }
        }
    }
}

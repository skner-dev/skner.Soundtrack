using skner.Soundtrack.Editor.Extensions;
using skner.Soundtrack.Editor.Styles;
using System;
using System.Linq;
using UnityEditor.Toolbars;
using UnityEngine;
using UnityEngine.UIElements;

namespace skner.Soundtrack.Editor
{
    public class PlayheadSnapDropdownToggle : EditorToolbarDropdownToggle
    {

        public PlayheadSnapMode SelectedPlayheadSnapMode { get; private set; } = PlayheadSnapMode.Second;

        public PlayheadSnapDropdownToggle()
        {
            this.icon = IconProvider.PlayheadSnapIcon;
            var dropdownButton = this.Children().Last() as Button;
            dropdownButton.iconImage = IconProvider.DropdownIcon;

            tooltip = "Enable and configure timeline playhead snapping";
            value = false;

            dropdownClicked += ShowDropdownMenu;
        }

        private void ShowDropdownMenu()
        {
            var menu = new GenericDropdownMenu();

            foreach (PlayheadSnapMode playheadSnapMode in Enum.GetValues(typeof(PlayheadSnapMode)))
            {
                bool isSelected = value && playheadSnapMode == SelectedPlayheadSnapMode;
                string label = playheadSnapMode.GetDescription();

                menu.AddItem(label, isSelected, () => { SelectedPlayheadSnapMode = playheadSnapMode; value = true; });
            }

            var world = this.worldBound;
            menu.DropDown(new Rect(world.x, world.y, 175f, world.height), this, true);
        }

    }
}
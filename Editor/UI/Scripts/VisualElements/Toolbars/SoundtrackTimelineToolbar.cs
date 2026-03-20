using skner.Soundtrack.Editor.Extensions;
using skner.Soundtrack.Editor.Models;
using skner.Soundtrack.Editor.Styles;
using System;
using UnityEditor.Toolbars;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace skner.Soundtrack.Editor
{
    public class SoundtrackTimelineToolbar : Toolbar
    {

        public Action<SoundtrackJumpFilterContext> OnJumpFilterChange;

        public SoundtrackJumpFilterContext CurrentSoundtrackJumpFilterContext => new(_toggleViewFromLine.value, _toggleViewToLine.value);
        public PlayheadSnappingContext CurrentPlayheadSnappingContext => new(_toggleDropdownPlayheadSnap.value, _toggleDropdownPlayheadSnap.SelectedPlayheadSnapMode);

        private readonly EditorToolbarToggle _toggleViewFromLine;
        private readonly EditorToolbarToggle _toggleViewToLine;

        private readonly PlayheadSnapDropdownToggle _toggleDropdownPlayheadSnap;

        public SoundtrackTimelineToolbar()
        {
            name = "soundtrack-timeline-toolbar";
            this.AddManyToClassList("soundtrack-editor-toolbar", "soundtrack-timeline-toolbar");

            _toggleViewFromLine = this.AddNew<EditorToolbarToggle>(name: "toggle-view-from-line", classNames: "soundtrack-timeline-toolbar-toggle");
            _toggleViewFromLine.AddManyToClassList("soundtrack-timeline-toolbar-button", "soundtrack-timeline-toolbar-button--left");
            _toggleViewFromLine.offIcon = IconProvider.JumpFilterFromIcon;
            _toggleViewFromLine.onIcon = IconProvider.JumpFilterFromOnIcon;
            _toggleViewFromLine.RegisterValueChangedCallback(OnViewToggle);

            _toggleViewToLine = this.AddNew<EditorToolbarToggle>(name: "toggle-view-to-line", classNames: "soundtrack-timeline-toolbar-toggle");
            _toggleViewToLine.AddManyToClassList("soundtrack-timeline-toolbar-button", "soundtrack-timeline-toolbar-button--right");
            _toggleViewToLine.offIcon = IconProvider.JumpFilterToIcon;
            _toggleViewToLine.onIcon = IconProvider.JumpFilterToOnIcon;
            _toggleViewToLine.RegisterValueChangedCallback(OnViewToggle);

            this.AddNew<ToolbarSpacer>(name: "toolbar-spacer", classNames: "toolbar-spacer");

            _toggleDropdownPlayheadSnap = this.AddNew<PlayheadSnapDropdownToggle>(name: "toggle-dropdown-playhead-snap", classNames: "soundtrack-timeline-toolbar-dropdown-toggle");
        }

        private void OnViewToggle(ChangeEvent<bool> evt)
        {
            OnJumpFilterChange?.Invoke(CurrentSoundtrackJumpFilterContext);
        }
    }
}

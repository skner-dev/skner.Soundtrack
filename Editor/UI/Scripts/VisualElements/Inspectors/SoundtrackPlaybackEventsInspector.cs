using skner.Soundtrack.Editor.Extensions;
using skner.Soundtrack.Editor.Interfaces;
using skner.Soundtrack.Editor.Styles;
using skner.Soundtrack.Models;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace skner.Soundtrack.Editor
{
    public class SoundtrackPlaybackEventsInspector : SoundtrackEditorInspector, ISoundtrackEditorViewUpdateListener
    {

        record SoundtrackPlaybackEventContext(float Timestamp, ISoundtrackPlaybackEvent SoundtrackPlaybackEvent);


        protected override Texture2D FoldoutIconTexture => IconProvider.SoundtrackEventsIcon;

        private readonly ListView _eventsListView;

        private readonly List<SoundtrackPlaybackEventContext> _playbackEvents;
        private List<SoundtrackPlaybackEventContext> _filteredPlaybackEvents;

        private readonly Button _clearEventListButton;
        private readonly Button _filterEventListButton;

        private bool _isInEditView = true;

        public SoundtrackPlaybackEventsInspector() : base()
        {
            this.AddToClassList("soundtrack-playback-events-inspector");

            Foldout.text = "Soundtrack Playback Events";

            _eventsListView = new ListView()
            {
                name = "soundtrack-playback-events-list-view",
                virtualizationMethod = CollectionVirtualizationMethod.DynamicHeight,
                selectionType = SelectionType.None
            };

            _eventsListView.makeItem = () => CreateSoundtrackPlaybackEventCard();
            _eventsListView.bindItem = (element, index) => BindEntityCard(element as SoundtrackPlaybackEventCard, index);
            _eventsListView.unbindItem = (element, index) => UnbindEntityCard(element as SoundtrackPlaybackEventCard, index);
            _eventsListView.makeNoneElement = () => CreateEmptyListElement();
            _eventsListView.AddToClassList("soundtrack-playback-events-list-view");
            Foldout.Add(_eventsListView);

            _filterEventListButton = FoldoutTitleContainer.AddNew<Button>(name: "soundtrack-playback-events-filter-button", classNames: "soundtrack-playback-events-title-button");
            _filterEventListButton.text = "Filter";
            _filterEventListButton.clicked += ShowFilterMenu;

            _clearEventListButton = FoldoutTitleContainer.AddNew<Button>(name: "soundtrack-playback-events-clear-button", classNames: "soundtrack-playback-events-title-button");
            _clearEventListButton.text = "Clear";
            _clearEventListButton.clicked += ClearEventList;

            _playbackEvents = new List<SoundtrackPlaybackEventContext>();
            _filteredPlaybackEvents = new List<SoundtrackPlaybackEventContext>();
            _eventsListView.itemsSource = _filteredPlaybackEvents;

            OnSoundtrackEditorEditView();
        }

        public void OnSoundtrackEditorEditView()
        {
            _isInEditView = true;
            this.SetDisplayVisibility(false);
        }

        public void OnSoundtrackEditorTestView()
        {
            _isInEditView = false;
            ClearEventList();
            this.SetDisplayVisibility(true);
        }

        private Label CreateEmptyListElement()
        {
            var label = new Label("No Soundtrack Playback Events Captured");
            label.style.unityTextAlign = TextAnchor.MiddleCenter;
            label.style.marginTop = 10;
            label.style.marginBottom = 10;
            return label;
        }

        public void AddEvents(float seconds, params ISoundtrackPlaybackEvent[] events)
        {
            if (_isInEditView) return;

            var eventsContext = events.Select(evt => new SoundtrackPlaybackEventContext(seconds, evt)).ToList();
            if (eventsContext.Count > 0)
                _playbackEvents.InsertRange(0, eventsContext);

            var filteredEvents = eventsContext.Where(evt => EventFilterPopupWindow.IsSelected(evt.SoundtrackPlaybackEvent.GetType())).ToList();
            if (filteredEvents.Count > 0)
                _filteredPlaybackEvents.InsertRange(0, filteredEvents);

            _eventsListView.Rebuild();
        }

        private SoundtrackPlaybackEventCard CreateSoundtrackPlaybackEventCard() => new SoundtrackPlaybackEventCard();

        private void BindEntityCard(SoundtrackPlaybackEventCard soundtrackPlaybackEventCard, int index)
        {
            var playbackEvent = _filteredPlaybackEvents.ElementAtOrDefault(index);
            if (playbackEvent != null)
                soundtrackPlaybackEventCard.BindPlaybackEvent(playbackEvent.Timestamp, playbackEvent.SoundtrackPlaybackEvent);
        }

        private void UnbindEntityCard(SoundtrackPlaybackEventCard soundtrackPlaybackEventCard, int index) { }

        private void ShowFilterMenu()
        {
            var buttonRect = _filterEventListButton.worldBound;
            var screenPos = GUIUtility.GUIToScreenPoint(new Vector2(buttonRect.x, buttonRect.y));
            var screenRect = new Rect(screenPos.x + buttonRect.width - EventFilterPopupWindow.Size.x, screenPos.y + buttonRect.height, buttonRect.width, 0);

            var eventFilterPopupWindow = ScriptableObject.CreateInstance<EventFilterPopupWindow>();
            eventFilterPopupWindow.OnFilterChanged += OnFilterChanged;
            eventFilterPopupWindow.ShowAsDropDown(screenRect, EventFilterPopupWindow.Size);
        }

        private void OnFilterChanged()
        {
            _filteredPlaybackEvents = _playbackEvents.Where(evt => EventFilterPopupWindow.IsSelected(evt.SoundtrackPlaybackEvent.GetType())).ToList();
            _eventsListView.itemsSource = _filteredPlaybackEvents;
            _eventsListView.Rebuild();
        }

        private void ClearEventList()
        {
            _playbackEvents.Clear();
            _filteredPlaybackEvents.Clear();
            _eventsListView.itemsSource = _filteredPlaybackEvents;
            _eventsListView.Rebuild();
        }

    }
}

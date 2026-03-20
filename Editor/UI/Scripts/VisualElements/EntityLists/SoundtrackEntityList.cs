using skner.Soundtrack.Editor.Extensions;
using skner.Soundtrack.Editor.Interfaces;
using skner.Soundtrack.Editor.Models;
using skner.Soundtrack.Models;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace skner.Soundtrack.Editor
{
    /// <summary>
    /// A generic list of <see cref="SoundtrackEntity"/>. Defines the base structure with a title, <see cref="UnityEngine.UIElements.ListView"/> and add / remove buttons.
    /// </summary>
    /// <typeparam name="TEntityCard">The <see cref="VisualElement"/> surrounding the underlying entity.</typeparam>
    /// <typeparam name="TEntityTestCard">The <see cref="VisualElement"/> surrounding the underlying entity when in test view.</typeparam>
    /// <typeparam name="TSerializedPropertyWrapper">The custom <see cref="SerializedProperty"/> wrapper.</typeparam>
    /// <typeparam name="TSoundtrackEntity">The type of the underlying soundtrack entity.</typeparam>
    public abstract class SoundtrackEntityList<TEntityCard, TEntityTestCard, TSerializedPropertyWrapper, TSoundtrackEntity> : BindableElement, ISoundtrackClipLoadListener, ISoundtrackEditorViewUpdateListener
        where TEntityCard : SoundtrackEntityCard<TSerializedPropertyWrapper, TSoundtrackEntity>
        where TEntityTestCard : SoundtrackEntityCard<TSerializedPropertyWrapper, TSoundtrackEntity>
        where TSerializedPropertyWrapper : SerializedSoundtrackEntityWrapper<TSoundtrackEntity>
        where TSoundtrackEntity : SoundtrackEntity
    {

        public event Action<TSerializedPropertyWrapper> OnElementSelected;
        public event Action OnElementUnselected;

        protected SerializedSoundtrackClip SerializedLoadedSoundtrackClip { get; set; }
        protected abstract SerializedProperty ElementListSerializedProperty { get; }
        protected abstract IList ItemsSource { get; }
        protected virtual bool Reorderable => true;

        protected abstract Texture2D TitleIconTexture { get; }

        protected Label TitleLabel { get; private set; }
        protected Image TitleIcon { get; private set; }

        protected ListView ListView { get; private set; }
        protected SoundtrackEntityListNotification EmptyListNotification { get; private set; }
        protected SoundtrackEntityListNotification UnboundListNotification { get; private set; }

        protected Button AddButton { get; private set; }
        protected Button RemoveButton { get; private set; }

        protected bool IsBound { get; private set; } = false;
        protected bool IsEmpty => ElementListSerializedProperty == null || ElementListSerializedProperty.arraySize == 0;
        protected bool IsInTestView { get; private set; } = false;

        private bool _shouldDisplayEmptyListNotification = true;
        protected bool ShouldDisplayEmptyListNotification
        {
            get => _shouldDisplayEmptyListNotification;
            set
            {
                _shouldDisplayEmptyListNotification = value;
                UpdateEmptyNotificationVisibility();
            }
        }

        private bool _shouldDisplayUnboundListNotification = true;
        protected bool ShouldDisplayUnboundListNotification
        {
            get => _shouldDisplayUnboundListNotification;
            set
            {
                _shouldDisplayUnboundListNotification = value;
                UpdateUnboundNotificationVisibility();
            }
        }

        protected SoundtrackEntityList()
        {
            name = "soundtrack-entity-list";
            this.AddToClassList("soundtrack-entity-list");

            var titleContainer = this.AddNew<VisualElement>(name: "soundtrack-entity-list-title-container", classNames: "soundtrack-entity-list-title-container");

            TitleIcon = titleContainer.AddNew<Image>(name: "soundtrack-inspector-list-title-icon", classNames: "soundtrack-inspector-list-title-icon");
            TitleIcon.image = TitleIconTexture;

            TitleLabel = titleContainer.AddNew<Label>(name: "soundtrack-entity-list-title-label", classNames: "soundtrack-entity-list-title-label");
            TitleLabel.text = $"{ObjectNames.NicifyVariableName(typeof(TSoundtrackEntity).Name)}s";

            ListView = new ListView
            {
                name = "soundtrack-entity-list-list-view",
                virtualizationMethod = CollectionVirtualizationMethod.DynamicHeight,
                selectionType = SelectionType.Single,
                reorderable = Reorderable,
                reorderMode = ListViewReorderMode.Animated,
                makeItem = () => IsInTestView ? CreateTestEntityCard() : CreateEntityCard(),
                bindItem = (element, index) => BindEntityCard(element as SoundtrackEntityCard<TSerializedPropertyWrapper, TSoundtrackEntity>, index),
                unbindItem = (element, index) => UnbindEntityCard(element as SoundtrackEntityCard<TSerializedPropertyWrapper, TSoundtrackEntity>, index)
            };
            ListView.selectedIndicesChanged += OnListViewSelectionChanged;
            ListView.itemIndexChanged += OnItemIndexChanged;
            ListView.AddToClassList("soundtrack-entity-list-list-view");
            this.Add(ListView);

            Undo.undoRedoEvent += OnUndoRedoEvent;

            EmptyListNotification = new SoundtrackEntityListNotification();
            EmptyListNotification.SetNotificationMessage("Empty");
            this.Add(EmptyListNotification);

            UnboundListNotification = new SoundtrackEntityListNotification();
            UnboundListNotification.SetNotificationMessage("No Soundtrack Clip loaded");
            this.Add(UnboundListNotification);

            var buttonsContainer = this.AddNew<VisualElement>(name: "soundtrack-entity-list-buttons-container", classNames: "soundtrack-entity-list-buttons-container");

            AddButton = buttonsContainer.AddNew<Button>(name: "soundtrack-entity-add-button", classNames: "soundtrack-entity-list-button");
            AddButton.text = "+";
            AddButton.clicked += OnAddButtonClick;

            RemoveButton = buttonsContainer.AddNew<Button>(name: "soundtrack-entity-remove-button", classNames: "soundtrack-entity-list-button");
            RemoveButton.text = "-";
            RemoveButton.clicked += OnRemoveButtonClick;

            UpdateEntityListElements();
        }

        public void OnSoundtrackClipLoad(SerializedSoundtrackClip loadedSerializedSoundtrackClip)
        {
            SerializedLoadedSoundtrackClip = loadedSerializedSoundtrackClip;
            OnSoundtrackClipBind(SerializedLoadedSoundtrackClip);
        }

        public void OnSoundtrackEditorEditView()
        {
            IsInTestView = false;
            OnSoundtrackEditorModeChange();
        }

        public void OnSoundtrackEditorTestView()
        {
            IsInTestView = true;
            OnSoundtrackEditorModeChange();
        }

        public virtual void OnSoundtrackEditorModeChange()
        {
            ListView.reorderable = !IsInTestView && Reorderable;
            ListView.Rebuild();
            UpdateEntityListElements();
        }

        /// <summary>
        /// Called when a <see cref="SerializedSoundtrackClip"/> is loaded to this entity list.
        /// </summary>
        /// <param name="serializedSoundtrackClip"></param>
        protected virtual void OnSoundtrackClipBind(SerializedSoundtrackClip serializedSoundtrackClip)
        {
            BindListView();
        }

        /// <summary>
        /// Binds the underlying <see cref="ListView"/> to the <see cref="ItemsSource"/>.
        /// </summary>
        /// <remarks>
        /// If the <see cref="ListView"/> is already bound, this method will clean and re-bind it to refresh for potential underlying reference changes.
        /// </remarks>
        protected void BindListView()
        {
            IsBound = true;

            if (ItemsSource == null)
            {
                Debug.LogWarning($"[{name}] Cannot bind a null List to a ListView.");
                return;
            }

            if (ElementListSerializedProperty == null)
            {
                Debug.LogWarning($"[{name}] Cannot bind a null SerializedProperty to a ListView.");
                return;
            }

            if (ElementListSerializedProperty.isArray && ElementListSerializedProperty.arraySize != 0)
            {
                ListView.Unbind();
                ListView.itemsSource = ItemsSource;
                ListView.TrackPropertyValue(ElementListSerializedProperty, (_) =>
                {
                    UpdateEntityListElements();
                });
            }

            UpdateEntityListElements();
        }

        /// <summary>
        /// Unbinds the underlying <see cref="ListView"/>.
        /// </summary>
        /// <remarks>
        /// Can set a <paramref name="reason"/> to display why it's not bounded.
        /// </remarks>
        /// <param name="reason"></param>
        protected void UnbindListView(string reason = null)
        {
            IsBound = false;

            if (reason != null) UnboundListNotification.SetNotificationMessage(reason);

            ListView.ClearSelection();

            // I don't call ListView.Unbind() here because if I do, in certain situations, Unity will throw an exception complaining some serialized references disappear.
            // Yes, they do disappear because the user deletes them, which is why I would like to unbind the ListView so it doesn't stay bound to something that no longer exists.
            // I guess Unity disagrees with me, so it's not unbound for a missing reference. I use the property IsBound to ensure ListView is disabled to avoid other errors.

            UpdateEntityListElements();
        }

        protected void UpdateEntityListElements()
        {
            UpdateListViewVisibility();
            UpdateEmptyNotificationVisibility();
            UpdateUnboundNotificationVisibility();
            UpdateButtonsEnabledState();
        }

        private void UpdateListViewVisibility()
        {
            ListView.SetDisplayVisibility(IsBound && !IsEmpty);

            if (IsBound && !IsEmpty)
            {
                ListView.Rebuild();
            }
        }

        private void UpdateEmptyNotificationVisibility()
        {
            EmptyListNotification.SetDisplayVisibility(ShouldDisplayEmptyListNotification && IsBound && IsEmpty);
        }

        private void UpdateUnboundNotificationVisibility()
        {
            UnboundListNotification.SetDisplayVisibility(ShouldDisplayUnboundListNotification && !IsBound);
        }

        private void UpdateButtonsEnabledState()
        {
            AddButton.SetDisplayVisibility(AddButtonVisible);
            AddButton.SetEnabled(AddButtonEnabled);
            RemoveButton.SetDisplayVisibility(RemoveButtonVisible);
            RemoveButton.SetEnabled(RemoveButtonEnabled);
        }

        /// <summary>
        /// Retrieves the correct <typeparamref name="TSerializedPropertyWrapper"/> by index, typically from the main <see cref="SerializedSoundtrackClip"/>.
        /// </summary>
        /// <remarks>
        /// Used when the <see cref="ListView"/> has to bind the correct property in the <paramref name="index"/> to the created <typeparamref name="TEntityCard"/>.
        /// </remarks>
        /// <param name="index"></param>
        /// <returns></returns>
        protected abstract TSerializedPropertyWrapper GetSerializedPropertyWrapperAtIndex(int index);

        /// <summary>
        /// Creates a new <typeparamref name="TEntityCard"/> that is the template for each 
        /// recycled and re-bound element in the <see cref="ListView"/>.
        /// </summary>
        /// <remarks>
        /// Used everytime the <see cref="ListView"/> has to re-create a visual element template to represent the <typeparamref name="TEntityCard"/>.
        /// </remarks>
        /// <returns></returns>
        protected abstract TEntityCard CreateEntityCard();

        /// <summary>
        /// Creates a new <typeparamref name="TEntityTestCard"/> that is the template for each 
        /// recycled and re-bound element in the <see cref="ListView"/> only used when the List is in Test Mode.
        /// </summary>
        /// <remarks>
        /// Used everytime the <see cref="ListView"/> has to re-create a visual element template to represent the <typeparamref name="TEntityCard"/>.
        /// </remarks>
        /// <returns></returns>
        protected abstract TEntityTestCard CreateTestEntityCard();

        /// <summary>
        /// Binds the <paramref name="entityCard"/> to a <typeparamref name="TSerializedPropertyWrapper"/>, which is obtained using <see cref="GetSerializedPropertyWrapperAtIndex(int)"/>
        /// </summary>
        /// <returns></returns>
        private void BindEntityCard(SoundtrackEntityCard<TSerializedPropertyWrapper, TSoundtrackEntity> entityCard, int index)
        {
            var serializedPropertyWrapper = GetSerializedPropertyWrapperAtIndex(index);
            entityCard.BindSerializedPropertyWrapper(serializedPropertyWrapper);
            entityCard.SetReorderable(ListView.reorderable);

            if (ListView.selectedIndex == -1 && ListView.selectionType != SelectionType.None)
                ListView.SetSelection(index);

            if (entityCard is TEntityTestCard entityTestCard)
                OnEntityTestCardBind(entityTestCard, serializedPropertyWrapper, index);
            else
                OnEntityCardBind(entityCard as TEntityCard, serializedPropertyWrapper, index);
        }

        /// <summary>
        /// Called when a <typeparamref name="TSerializedPropertyWrapper"/> in bound to a <typeparamref name="TEntityCard"/>.
        /// </summary>
        /// <param name="entityCard"></param>
        /// <param name="serializedPropertyWrapper"></param>
        /// <param name="index"></param>
        protected virtual void OnEntityCardBind(TEntityCard entityCard, TSerializedPropertyWrapper serializedPropertyWrapper, int index) { }

        /// <summary>
        /// Called when a <typeparamref name="TSerializedPropertyWrapper"/> in bound to a <typeparamref name="TEntityTestCard"/>.
        /// </summary>
        /// <param name="entityTestCard"></param>
        /// <param name="serializedPropertyWrapper"></param>
        /// <param name="index"></param>
        protected virtual void OnEntityTestCardBind(TEntityTestCard entityTestCard, TSerializedPropertyWrapper serializedPropertyWrapper, int index) { }

        /// <summary>
        /// Unbinds the <paramref name="entityCard"/>.
        /// </summary>
        /// <param name="entityCard"></param>
        /// <param name="index"></param>
        private void UnbindEntityCard(SoundtrackEntityCard<TSerializedPropertyWrapper, TSoundtrackEntity> entityCard, int index)
        {
            entityCard.UnbindSerializedPropertyWrapper();

            if (entityCard is TEntityTestCard entityTestCard)
                OnEntityTestCardUnbind(entityTestCard, entityCard.SerializedPropertyWrapper, index);
            else
                OnEntityCardUnbind(entityCard as TEntityCard, entityCard.SerializedPropertyWrapper, index);
        }

        /// <summary>
        /// Called when a <typeparamref name="TSerializedPropertyWrapper"/> in unbound from a <typeparamref name="TEntityCard"/>.
        /// </summary>
        /// <param name="entityCard"></param>
        /// <param name="serializedPropertyWrapper"></param>
        /// <param name="index"></param>
        protected virtual void OnEntityCardUnbind(TEntityCard entityCard, TSerializedPropertyWrapper serializedPropertyWrapper, int index) { }

        /// <summary>
        /// Called when a <typeparamref name="TSerializedPropertyWrapper"/> in unbound from a <typeparamref name="TEntityTestCard"/>.
        /// </summary>
        /// <param name="entityTestCard"></param>
        /// <param name="serializedPropertyWrapper"></param>
        /// <param name="index"></param>
        protected virtual void OnEntityTestCardUnbind(TEntityTestCard entityTestCard, TSerializedPropertyWrapper serializedPropertyWrapper, int index) { }

        private void OnListViewSelectionChanged(IEnumerable<int> selectedIndexes)
        {
            if (selectedIndexes.Any())
                HandleEntityCardSelect(selectedIndexes.First());
            else
                HandleEntityCardUnselect();
        }

        protected virtual void OnItemIndexChanged(int oldIndex, int newIndex)
        {
            if (ListView.selectedIndex == oldIndex)
            {
                SerializedLoadedSoundtrackClip.Update();
                HandleEntityCardSelect(newIndex);
            }
        }

        private void OnUndoRedoEvent(in UndoRedoInfo undo)
        {
            // Note: Used because if a selected item is removed by an Undo/Redo event, it causes exceptions due to Unbind() on array elements that disappeared.
            SafeSelect(ListView.selectedIndex);
        }

        protected virtual void HandleEntityCardSelect(int selectedEntityIndex)
        {
            OnElementSelected?.Invoke(GetSerializedPropertyWrapperAtIndex(selectedEntityIndex));
        }

        protected virtual void HandleEntityCardUnselect()
        {
            OnElementUnselected?.Invoke();
        }

        /// <summary>
        /// Determines if the add entity button should be enabled or not.
        /// </summary>
        /// <remarks>
        /// Default is <see langword="true"/>.
        /// </remarks>
        protected virtual bool AddButtonVisible => !IsInTestView;

        /// <summary>
        /// Determines if the add entity button should be enabled or not.
        /// </summary>
        /// <remarks>
        /// Default is <see langword="true"/>.
        /// </remarks>
        protected virtual bool AddButtonEnabled => AddButtonVisible && IsBound;

        private void OnAddButtonClick()
        {
            if (!AddButtonEnabled) return;

            bool wasEmpty = IsEmpty;
            HandleEntityInsert();

            // This is a hack.
            // Because if we swap bindings from a non empty list to an empty list, Unity throws an ArgumentOutOfRangeException.
            // So I don't bind to an empty list until it's not empty.
            // Couldn't really find a better workaround to that limitation...
            if (wasEmpty && !IsEmpty)
            {
                BindListView();
            }

            UpdateEntityListElements();
        }

        /// <summary>
        /// Determines if the remove entity button should be enabled or not.
        /// </summary>
        /// <remarks>
        /// Default is <see langword="true"/>.
        /// </remarks>
        protected virtual bool RemoveButtonVisible => !IsInTestView;

        /// <summary>
        /// Determines if the remove entity button should be enabled or not.
        /// </summary>
        /// <remarks>
        /// Default is <see langword="true"/> as long as there are entities in the serialized list.
        /// </remarks>
        protected virtual bool RemoveButtonEnabled => RemoveButtonVisible && IsBound && !IsEmpty;

        private void OnRemoveButtonClick()
        {
            if (!RemoveButtonEnabled) return;

            var indexToRemove = ListView.selectedIndex;

            SafeSelect(indexToRemove - 1);

            HandleEntityRemove(indexToRemove);
            UpdateEntityListElements();
        }

        /// <summary>
        /// Safely selects the <paramref name="index"/> on <see cref="ListView"/> by ensuring it's within bounds.
        /// </summary>
        /// <param name="index"></param>
        private void SafeSelect(int index)
        {
            var maxCount = SerializedLoadedSoundtrackClip != null ? ItemsSource.Count : -1;

            if (index < 0)
            {
                if (IsEmpty) ListView.ClearSelection();
                else ListView.SetSelection(0);
            }
            else if (index >= maxCount)
            {
                SafeSelect(index - 1);
            }
            else
            {
                ListView.SetSelection(index);
            }
        }

        /// <summary>
        /// Called when a new entity is added.
        /// </summary>
        /// <remarks>
        /// This method should trigger the appropriate changes to the main <see cref="SerializedSoundtrackClip"/>.
        /// </remarks>
        protected abstract void HandleEntityInsert();

        /// <summary>
        /// Called when a new entity is removed.
        /// </summary>
        /// <remarks>
        /// This method should trigger the appropriate changes to the main <see cref="SerializedSoundtrackClip"/>.
        /// </remarks>
        /// <param name="index"></param>
        protected abstract void HandleEntityRemove(int index);

    }
}

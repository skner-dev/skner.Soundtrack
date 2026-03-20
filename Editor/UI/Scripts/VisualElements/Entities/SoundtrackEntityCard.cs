using skner.Soundtrack.Editor.Extensions;
using skner.Soundtrack.Editor.Models;
using skner.Soundtrack.Models;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace skner.Soundtrack.Editor
{
    public abstract class SoundtrackEntityCard<TSerializedPropertyWrapper, TSoundtrackEntity> : BindableElement
        where TSerializedPropertyWrapper : SerializedSoundtrackEntityWrapper<TSoundtrackEntity>
        where TSoundtrackEntity : SoundtrackEntity
    {

        public TSerializedPropertyWrapper SerializedPropertyWrapper { get; protected set; }

        protected VisualElement Body { get; private set; }
        protected ColorTagField ColorTagField { get; private set; }

        protected VisualElement LabelContainer { get; private set; }
        protected Label TitleLabel { get; private set; }
        protected Label DescriptionLabel { get; private set; }

        protected VisualElement ReorderableHandle { get; private set; }

        // Sadly, Unity does not provide robust means to unregister a TrackPropertyValue without risking exceptions, such as Unbind.
        // So, I'm forced to keep a state of disposing that prevents any updates originating from TrackPropertyValue from proceeding.
        protected bool IsDisposed = false;

        protected SoundtrackEntityCard()
        {
            this.AddToClassList("soundtrack-entity-card");

            Body = this.AddNew<VisualElement>(name: "soundtrack-entity-card-body", classNames: "soundtrack-entity-card-body");

            ColorTagField = Body.AddNew<ColorTagField>(name: "soundtrack-entity-card-color-tag", classNames: "soundtrack-entity-card-color-tag");
            LabelContainer = Body.AddNew<VisualElement>(name: "soundtrack-entity-card-label-container", classNames: "soundtrack-entity-card-label-container");

            TitleLabel = LabelContainer.AddNew<Label>(name: "soundtrack-entity-card-title", classNames: "soundtrack-entity-card-title");
            DescriptionLabel = LabelContainer.AddNew<Label>(name: "soundtrack-entity-card-description", classNames: "soundtrack-entity-card-description");

            ReorderableHandle = Body.AddNew<VisualElement>(name: "soundtrack-entity-card-reorderable-handle", classNames: "soundtrack-entity-card-reorderable-handle");
            ReorderableHandle.AddNew<VisualElement>(name: "soundtrack-entity-card-reorderable-handle-bar", classNames: "soundtrack-entity-card-reorderable-handle-bar");
            ReorderableHandle.AddNew<VisualElement>(name: "soundtrack-entity-card-reorderable-handle-bar", classNames: "soundtrack-entity-card-reorderable-handle-bar");
            ReorderableHandle.AddNew<VisualElement>(name: "soundtrack-entity-card-reorderable-handle-bar", classNames: "soundtrack-entity-card-reorderable-handle-bar");
        }

        public virtual void BindSerializedPropertyWrapper(TSerializedPropertyWrapper serializedPropertyWrapper)
        {
            SerializedPropertyWrapper = serializedPropertyWrapper;
            IsDisposed = false;

            this.BindProperty(SerializedPropertyWrapper.SerializedProperty);
            this.TrackPropertyValue(SerializedPropertyWrapper.SerializedProperty, (_) =>
            {
                if (IsDisposed) return;
                UpdateEntityCardLabels(SerializedPropertyWrapper);
            });
            UpdateEntityCardLabels(SerializedPropertyWrapper);

            ColorTagField.BindProperty(SerializedPropertyWrapper.ColorTagProperty);
        }

        public virtual void UnbindSerializedPropertyWrapper()
        {
            IsDisposed = true;
        }

        public void SetReorderable(bool reorderable)
        {
            ReorderableHandle.SetDisplayVisibility(reorderable);
        }

        protected virtual void UpdateEntityCardLabels(TSerializedPropertyWrapper serializedPropertyWrapper)
        {
            TitleLabel.text = GetEntityCardTitle(serializedPropertyWrapper);
            DescriptionLabel.text = GetEntityCardDescription(serializedPropertyWrapper);
        }

        protected abstract string GetEntityCardTitle(TSerializedPropertyWrapper serializedPropertyWrapper);

        protected abstract string GetEntityCardDescription(TSerializedPropertyWrapper serializedPropertyWrapper);

    }
}

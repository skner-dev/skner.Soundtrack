using skner.Soundtrack.Editor.Extensions;
using skner.Soundtrack.Editor.Interfaces;
using skner.Soundtrack.Editor.Models;
using skner.Soundtrack.Models;
using System.Linq;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace skner.Soundtrack.Editor
{
    public abstract class SoundtrackEntityInspector<TSerializedPropertyWrapper, TSoundtrackEntity> : SoundtrackEditorInspector, ISoundtrackEditorViewUpdateListener
        where TSerializedPropertyWrapper : SerializedSoundtrackEntityWrapper<TSoundtrackEntity>
        where TSoundtrackEntity : SoundtrackEntity
    {

        protected ColorTagField ColorTagField { get; private set; }
        protected VisualElement PropertyContainer { get; private set; }

        protected virtual string UnselectedEntityTitle => $"No {ObjectNames.NicifyVariableName(typeof(TSoundtrackEntity).Name)} Selected";

        protected bool IsInEditMode { get; private set; }

        public SoundtrackEntityInspector() : base()
        {
            Foldout.text = UnselectedEntityTitle;

            ColorTagField = FoldoutTitleContainer.AddNew<ColorTagField>(name: "soundtrack-inspector-color-tag", classNames: "soundtrack-inspector-color-tag");
            PropertyContainer = Foldout.AddNew<VisualElement>(name: "soundtrack-inspector-property-container", classNames: "soundtrack-inspector-property-container");

            OnEntityUnselected();
        }

        /// <summary>
        /// Creates a new <see cref="SoundtrackPropertyField"/> and adds it to this inspector.
        /// </summary>
        /// <param name="propertyName"></param>
        /// <param name="allowsLocking"></param>
        /// <returns>The created <see cref="PropertyField"/>.</returns>
        protected SoundtrackPropertyField AddNewPropertyField(string propertyName, bool allowsLocking = true)
        {
            var propertyField = new SoundtrackPropertyField();
            propertyField.name = propertyName;
            propertyField.AllowsLocking = allowsLocking;

            PropertyContainer.Add(propertyField);

            OnPropertyFieldAdded(propertyField);

            return propertyField;
        }

        /// <summary>
        /// Called when a <see cref="SoundtrackPropertyField"/> is added to this inspector.
        /// </summary>
        /// <param name="soundtrackPropertyField"></param>
        public virtual void OnPropertyFieldAdded(SoundtrackPropertyField soundtrackPropertyField) { }

        protected virtual void OnEntitySelected(TSerializedPropertyWrapper serializedPropertyWrapper)
        {
            PropertyContainer.SetDisplayVisibility(true);
            ColorTagField.SetDisplayVisibility(true);

            this.BindProperty(serializedPropertyWrapper.SerializedProperty);
            this.TrackPropertyValue(serializedPropertyWrapper.SerializedProperty, (_) =>
            {
                Foldout.text = GetEntityCardTitle(serializedPropertyWrapper);
            });
            Foldout.text = GetEntityCardTitle(serializedPropertyWrapper);

            ColorTagField.BindProperty(serializedPropertyWrapper.ColorTagProperty);
        }

        protected virtual void OnEntityUnselected()
        {
            PropertyContainer.SetDisplayVisibility(false);
            ColorTagField.SetDisplayVisibility(false);

            Foldout.text = UnselectedEntityTitle;

            ColorTagField.Unbind();
            foreach (var property in PropertyContainer.Children())
            {
                property.Unbind();
            }
        }

        protected virtual string GetEntityCardTitle(TSerializedPropertyWrapper serializedPropertyWrapper)
        {
            var entityName = serializedPropertyWrapper.Entity.Name;
            var nameValue = string.IsNullOrEmpty(entityName) ? $"#{serializedPropertyWrapper.EntityIndex + 1}" : entityName;

            return $"{ObjectNames.NicifyVariableName(typeof(TSoundtrackEntity).Name)}: {nameValue}";
        }

        public virtual void OnSoundtrackEditorEditView()
        {
            IsInEditMode = true;
            SetPropertiesEnabled(true);
        }

        public virtual void OnSoundtrackEditorTestView()
        {
            IsInEditMode = false;
            SetPropertiesEnabled(false);
        }

        private void SetPropertiesEnabled(bool enabled)
        {
            foreach (var property in PropertyContainer.Children().Cast<SoundtrackPropertyField>())
            {
                property.SetLockVisibility(!enabled);
                property.SetEnabled(!property.AllowsLocking || enabled);
            }
        }
    }
}

using skner.Soundtrack.Editor.Extensions;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace skner.Soundtrack.Editor
{
    public abstract class SoundtrackEditorInspector : BindableElement
    {

        protected abstract Texture2D FoldoutIconTexture { get; }

        protected Foldout Foldout { get; private set; }
        protected VisualElement FoldoutTitleContainer {  get; private set; }
        protected Image FoldoutIcon { get; private set; }

        protected SoundtrackEditorInspector()
        {
            this.AddToClassList("soundtrack-inspector");

            Foldout = this.AddNew<Foldout>(name: "soundtrack-inspector-foldout", classNames: "soundtrack-inspector-foldout");
            Foldout.text = "Soundtrack Editor Inspector";
            FoldoutTitleContainer = Foldout.Q<Toggle>().Children().First();

            FoldoutIcon = FoldoutTitleContainer.InsertNew<Image>(index: 1, name: "soundtrack-inspector-foldout-icon", classNames: "soundtrack-inspector-foldout-icon");
            FoldoutIcon.image = FoldoutIconTexture;
        }

    }
}

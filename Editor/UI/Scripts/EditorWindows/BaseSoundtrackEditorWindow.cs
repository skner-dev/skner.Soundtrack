using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace skner.Soundtrack.Editor
{
    public abstract class BaseSoundtrackEditorWindow : EditorWindow
    {

        [SerializeField]
        private VisualTreeAsset _styleSheetsUXML;

        [SerializeField]
        private StyleSheet _lightThemeStyleSheet;

        [SerializeField]
        private StyleSheet _darkThemeStyleSheet;

        public virtual void CreateGUI()
        {
            foreach (var styleSheet in _styleSheetsUXML.stylesheets)
            {
                rootVisualElement.styleSheets.Add(styleSheet);
            }

            var sheet = EditorGUIUtility.isProSkin ? _darkThemeStyleSheet : _lightThemeStyleSheet;
            rootVisualElement.styleSheets.Add(sheet);
        }

    }
}

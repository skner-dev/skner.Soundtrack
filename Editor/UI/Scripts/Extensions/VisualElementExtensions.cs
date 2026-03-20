using System;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace skner.Soundtrack.Editor.Extensions
{
    public static class VisualElementExtensions
    {

        /// <summary>
        /// Adds a new <typeparamref name="TElement"/> to the <paramref name="element"/>.
        /// <para></para>
        /// Sets the <paramref name="name"/> and optional <paramref name="classNames"/>.
        /// </summary>
        /// <typeparam name="TElement"></typeparam>
        /// <param name="element"></param>
        /// <param name="name"></param>
        /// <param name="classNames"></param>
        /// <returns>The created <typeparamref name="TElement"/>.</returns>
        public static TElement AddNew<TElement>(this VisualElement element, string name, params string[] classNames) where TElement : VisualElement, new()
        {
            var newElement = new TElement
            {
                name = name
            };
            newElement.AddManyToClassList(classNames);
            element.Add(newElement);

            return newElement;
        }

        /// <summary>
        /// Inserts a new <typeparamref name="TElement"/> into the <paramref name="element"/> at the index <paramref name="index"/>.
        /// <para></para>
        /// Sets the <paramref name="name"/> and optional <paramref name="classNames"/>.
        /// </summary>
        /// <typeparam name="TElement"></typeparam>
        /// <param name="element"></param>
        /// <param name="index"></param>
        /// <param name="name"></param>
        /// <param name="classNames"></param>
        /// <returns>The created <typeparamref name="TElement"/>.</returns>
        public static TElement InsertNew<TElement>(this VisualElement element, int index, string name, params string[] classNames) where TElement : VisualElement, new()
        {
            var newElement = new TElement
            {
                name = name
            };
            newElement.AddManyToClassList(classNames);
            element.Insert(index, newElement);

            return newElement;
        }

        public static void AddManyToClassList(this VisualElement element, params string[] classNames)
        {
            foreach (var className in classNames)
            {
                element.AddToClassList(className);
            }
        }

        /// <summary>
        /// Tracks the given <paramref name="property"/> and executes the <paramref name="callback"/> when the value changes, including during assignment.
        /// </summary>
        /// <remarks>
        /// Is able to detect changes in complex objects by using <see cref="SerializedProperty.boxedValue"/> to extract the value from the serialized property. 
        /// <para></para>
        /// Uncompatible serialization, such as object that contain <see cref="SerializeReference"/>s, won't work.
        /// </remarks>
        /// <typeparam name="T"></typeparam>
        /// <param name="element"></param>
        /// <param name="property"></param>
        /// <param name="callback"></param>
        /// <param name="executeCallbackAfterAssignment"
        public static void TrackCustomProperty<T>(this VisualElement element, SerializedProperty property, Action<T> callback, bool executeCallbackAfterAssignment = true) where T : class
        {
            element.TrackPropertyValue(property, (serializedProperty) =>
            {
                callback(serializedProperty.boxedValue as T);
            });
            if (executeCallbackAfterAssignment) callback(property.boxedValue as T);
        }

        /// <summary>
        /// Tracks the given <paramref name="property"/> and executes the <paramref name="callback"/> when the value changes, including during assignment.
        /// </summary>
        /// <remarks>
        /// Is able to detect changes in complex objects by using <see cref="SerializedProperty.boxedValue"/> to extract the value from the serialized property. 
        /// <para></para>
        /// Uncompatible serialization, such as object that contain <see cref="SerializeReference"/>s, won't work.
        /// </remarks>
        /// <typeparam name="T"></typeparam>
        /// <param name="element"></param>
        /// <param name="property"></param>
        /// <param name="callback"></param>
        /// <param name="executeCallbackAfterAssignment"
        public static void TrackCustomProperty<T>(this VisualElement element, SerializedProperty property, Action<T?> callback, bool executeCallbackAfterAssignment = true) where T : struct
        {
            element.TrackPropertyValue(property, (serializedProperty) =>
            {
                callback(serializedProperty.boxedValue as T?);
            });
            if (executeCallbackAfterAssignment) callback(property.boxedValue as T?);
        }

        /// <summary>
        /// Shows or hides the provided <paramref name="element"/>.
        /// </summary>
        /// <remarks>
        /// Makes use of <see cref="DisplayStyle"/> to completely hide the <paramref name="element"/>'s render and position / size.
        /// </remarks>
        /// <param name="element"></param>
        /// <param name="visible"></param>
        public static void SetDisplayVisibility(this VisualElement element, bool visible)
        {
            element.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
        }

    }
}

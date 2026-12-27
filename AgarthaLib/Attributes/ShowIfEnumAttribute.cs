using System;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;

namespace AgarthaLib.Attributes
{
    /// <summary>
    ///     Shows a field only when an enum's value is equal to 'n'.
    ///     Is useful to avoid writing custom editors for this specific case.
    /// </summary>
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
    public class ShowIfEnumAttribute : PropertyAttribute
    {
        public string EnumFieldName { get; }
        public int ExpectedEnumValue { get; }

        public ShowIfEnumAttribute(string enumFieldName, object expectedEnumValue)
        {
            EnumFieldName = enumFieldName;
            try { ExpectedEnumValue = Convert.ToInt32(expectedEnumValue); }
            catch { ExpectedEnumValue = 0; }
        }
    }

#if UNITY_EDITOR
    [CustomPropertyDrawer(typeof(ShowIfEnumAttribute))]
    public sealed class ShowIfEnumDrawer : PropertyDrawer
    {
        private ShowIfEnumAttribute Attribute => (ShowIfEnumAttribute)attribute;

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
            => ShouldShow(property) ? EditorGUI.GetPropertyHeight(property, label, true) : 0f;

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            if (!ShouldShow(property))
                return;

            EditorGUI.PropertyField(position, property, label, true);
        }

        private bool ShouldShow(SerializedProperty property)
        {
            var ep = FindEnumProperty(property, Attribute.EnumFieldName);
            return ep == null || ep.intValue == Attribute.ExpectedEnumValue;
        }

        // Resolves a sibling field by walking up the property path.
        // Handles top-level fields, nested classes and list elements.
        private SerializedProperty FindEnumProperty(SerializedProperty property, string enumFieldName)
        {
            var path = property.propertyPath;
            var lastDot = path.LastIndexOf('.');

            if (lastDot < 0)
                return property.serializedObject.FindProperty(enumFieldName);

            string parentPath = path[..lastDot];
            return property.serializedObject.FindProperty(parentPath + "." + enumFieldName);
        }
    }
#endif
}

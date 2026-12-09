using UnityEditor;
using UnityEngine;
using Zlipacket.Core.Tools.Attibute;

namespace Zlipacket.Core.Tools.Editor
{
    [CustomPropertyDrawer(typeof(ShowIfAttribute))]
    public class ShowIfDrawer : PropertyDrawer
    {
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            if (ShouldShow(property))
            {
                EditorGUI.PropertyField(position, property, label, true);
            }
        }

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            return ShouldShow(property)
                ? EditorGUI.GetPropertyHeight(property, label, true)
                : -EditorGUIUtility.standardVerticalSpacing;
        }

        private bool ShouldShow(SerializedProperty property)
        {
            ShowIfAttribute showIf = (ShowIfAttribute)attribute;

            // Build path relative to nested class/list element
            string path = property.propertyPath;
            int lastDot = path.LastIndexOf('.');
            string conditionPath = lastDot >= 0
                ? path.Substring(0, lastDot + 1) + showIf.ConditionField
                : showIf.ConditionField;

            SerializedProperty conditionProp = property.serializedObject.FindProperty(conditionPath);
            if (conditionProp == null) return true;

            if (conditionProp.propertyType == SerializedPropertyType.Boolean)
                return conditionProp.boolValue;

            if (conditionProp.propertyType == SerializedPropertyType.Enum && showIf.ExpectedValue != null)
                return conditionProp.intValue == (int)showIf.ExpectedValue;

            return true;
        }
    }
}
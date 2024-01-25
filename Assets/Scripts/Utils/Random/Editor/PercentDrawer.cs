using UnityEditor;
using UnityEngine;

namespace SinexProgs.Utils.Random.Editor
{
    [CustomPropertyDrawer(typeof(Percent))]
    public class PercentDrawer : PropertyDrawer
    {
        private SerializedProperty _valueProperty;
        
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            if (_valueProperty == null)
            {
                property.Next(true);
                _valueProperty = property.Copy();
            }
            _valueProperty.floatValue = EditorGUI.Slider(position, label, _valueProperty.floatValue * 100f, 0f, 100f) / 100f;
;        }
    }
}
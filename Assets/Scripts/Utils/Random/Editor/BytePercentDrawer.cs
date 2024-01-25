using UnityEditor;
using UnityEngine;

namespace SinexProgs.Utils.Random.Editor
{
    [CustomPropertyDrawer(typeof(BytePercent))]
    public class BytePercentDrawer : PropertyDrawer
    {
        private const float PercentToByte = 255.5f / 100.0f;
        private const float ByteToPercent = 100.0f / 255.0f;
        
        private SerializedProperty _valueProperty;
        
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            if (_valueProperty == null)
            {
                property.Next(true);
                _valueProperty = property.Copy();
            }
            _valueProperty.intValue = (byte)(EditorGUI.Slider(position, label, _valueProperty.intValue * ByteToPercent, 0f, 100f) * PercentToByte);
;        }
    }
}
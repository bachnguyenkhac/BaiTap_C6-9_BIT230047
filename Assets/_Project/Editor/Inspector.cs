using System;
using System.Collections;
using UnityEditor;
using UnityEngine;

namespace DungeonAdventure.EditorTools
{
    /// <summary>Gán giá trị cho các trường [SerializeField] giống như kéo thả trong Inspector.</summary>
    internal static class Inspector
    {
        /// <param name="pairs">Xen kẽ tên trường và giá trị.</param>
        public static T Set<T>(T target, params object[] pairs) where T : UnityEngine.Object
        {
            var serialized = new SerializedObject(target);
            for (int i = 0; i < pairs.Length; i += 2)
            {
                var name = (string)pairs[i];
                SerializedProperty property = serialized.FindProperty(name);
                if (property == null)
                {
                    throw new InvalidOperationException($"Không có trường {target.GetType().Name}.{name}.");
                }

                Assign(property, pairs[i + 1], $"{target.GetType().Name}.{name}");
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(target);
            return target;
        }

        private static void Assign(SerializedProperty property, object value, string label)
        {
            switch (value)
            {
                case null:
                    throw new InvalidOperationException($"Giá trị cho {label} đang rỗng.");
                case UnityEngine.Object reference:
                    if (reference == null)
                    {
                        throw new InvalidOperationException($"Tham chiếu cho {label} đang rỗng.");
                    }

                    property.objectReferenceValue = reference;
                    if (property.objectReferenceValue == null)
                    {
                        throw new InvalidOperationException($"{label} không nhận kiểu {reference.GetType().Name}.");
                    }

                    break;
                case string text: property.stringValue = text; break;
                case bool flag: property.boolValue = flag; break;
                case int number when property.propertyType == SerializedPropertyType.Float: property.floatValue = number; break;
                case int number: property.intValue = number; break;
                case float number: property.floatValue = number; break;
                case LayerMask mask: property.intValue = mask.value; break;
                case Enum option: property.intValue = Convert.ToInt32(option); break;
                case Vector2 vector: property.vector2Value = vector; break;
                case Rect rect: property.rectValue = rect; break;
                case Color color: property.colorValue = color; break;
                case IList list:
                    property.arraySize = list.Count;
                    for (int i = 0; i < list.Count; i++)
                    {
                        SerializedProperty element = property.GetArrayElementAtIndex(i);
                        if (list[i] is object[] fields)
                        {
                            for (int f = 0; f < fields.Length; f += 2)
                            {
                                Assign(element.FindPropertyRelative((string)fields[f]), fields[f + 1], $"{label}[{i}].{fields[f]}");
                            }
                        }
                        else
                        {
                            Assign(element, list[i], $"{label}[{i}]");
                        }
                    }

                    break;
                default:
                    throw new NotSupportedException($"{label}: chưa hỗ trợ kiểu {value.GetType().Name}.");
            }
        }
    }
}

using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Project.Simulation
{
    public class InputPanelView : MonoBehaviour
    {
        [SerializeField] private TMP_InputField inputPrefab;
        [SerializeField] private Transform inputRoot;

        private readonly Dictionary<string, TMP_InputField> fields = new Dictionary<string, TMP_InputField>();

        public void Build(InputFieldData[] inputFields)
        {
            foreach (Transform child in inputRoot)
            {
                Destroy(child.gameObject);
            }

            fields.Clear();
            foreach (InputFieldData input in inputFields)
            {
                TMP_InputField field = Instantiate(inputPrefab, inputRoot);
                field.text = input.defaultValue;
                if (field.placeholder != null)
                {
                    field.placeholder.GetComponent<TMP_Text>().text = input.displayName;
                }

                fields[input.variableName] = field;
            }
        }

        public Dictionary<string, string> ReadValues()
        {
            var values = new Dictionary<string, string>();
            foreach (KeyValuePair<string, TMP_InputField> field in fields)
            {
                values[field.Key] = string.IsNullOrWhiteSpace(field.Value.text) ? "0" : field.Value.text;
            }

            return values;
        }
    }
}

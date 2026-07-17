using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;

namespace Project.Simulation
{
    public class VariableTableView : MonoBehaviour
    {
        [SerializeField] private TMP_Text tableText;

        public void Render(IEnumerable<VariableState> variables)
        {
            var builder = new StringBuilder();
            builder.AppendLine("Bien | Gia tri");
            foreach (VariableState variable in variables)
            {
                builder.AppendLine($"{variable.Name} | {variable.Value}");
            }

            tableText.text = builder.ToString();
        }

        public void Clear()
        {
            tableText.text = "Bien | Gia tri";
        }
    }
}

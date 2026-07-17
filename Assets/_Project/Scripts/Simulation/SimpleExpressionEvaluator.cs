using System;
using System.Collections.Generic;
using System.Globalization;

namespace Project.Simulation
{
    public static class SimpleExpressionEvaluator
    {
        public static string Evaluate(string expression, IReadOnlyDictionary<string, string> inputs, IReadOnlyDictionary<string, string> variables)
        {
            if (string.IsNullOrWhiteSpace(expression))
            {
                return string.Empty;
            }

            string trimmed = expression.Trim();
            if (trimmed.StartsWith("input:", StringComparison.Ordinal))
            {
                string inputName = trimmed.Substring("input:".Length).Trim();
                return inputs.TryGetValue(inputName, out string inputValue) ? inputValue : string.Empty;
            }

            string[] operators = { " + ", " - ", " * ", " / " };
            foreach (string op in operators)
            {
                int index = trimmed.IndexOf(op, StringComparison.Ordinal);
                if (index > 0)
                {
                    string leftToken = trimmed.Substring(0, index).Trim();
                    string rightToken = trimmed.Substring(index + op.Length).Trim();
                    decimal left = ResolveNumber(leftToken, inputs, variables);
                    decimal right = ResolveNumber(rightToken, inputs, variables);
                    decimal result = Apply(left, right, op.Trim()[0]);
                    return FormatDecimal(result);
                }
            }

            if (variables.TryGetValue(trimmed, out string variableValue))
            {
                return variableValue;
            }

            if (inputs.TryGetValue(trimmed, out string inputValueDirect))
            {
                return inputValueDirect;
            }

            return trimmed;
        }

        public static string ResolveTemplate(string template, IReadOnlyDictionary<string, string> variables)
        {
            string result = template ?? string.Empty;
            foreach (KeyValuePair<string, string> variable in variables)
            {
                result = result.Replace("{" + variable.Key + "}", variable.Value);
            }

            return result;
        }

        private static decimal ResolveNumber(string token, IReadOnlyDictionary<string, string> inputs, IReadOnlyDictionary<string, string> variables)
        {
            string value = Evaluate(token, inputs, variables);
            return decimal.Parse(value, CultureInfo.InvariantCulture);
        }

        private static decimal Apply(decimal left, decimal right, char op)
        {
            switch (op)
            {
                case '+': return left + right;
                case '-': return left - right;
                case '*': return left * right;
                case '/': return right == 0 ? 0 : left / right;
                default: return left;
            }
        }

        private static string FormatDecimal(decimal value)
        {
            return value % 1 == 0
                ? decimal.ToInt64(value).ToString(CultureInfo.InvariantCulture)
                : value.ToString(CultureInfo.InvariantCulture);
        }
    }
}

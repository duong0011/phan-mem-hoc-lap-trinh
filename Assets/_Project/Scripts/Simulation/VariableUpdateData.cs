using System;

namespace Project.Simulation
{
    [Serializable]
    public class VariableUpdateData
    {
        public string variableName;
        public string valueExpression;
        public RuntimeValueType valueType;
    }
}

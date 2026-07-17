using System;

namespace Project.Simulation
{
    [Serializable]
    public class InputFieldData
    {
        public string variableName;
        public string displayName;
        public RuntimeValueType valueType;
        public string defaultValue;
    }
}

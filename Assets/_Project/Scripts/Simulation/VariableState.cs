namespace Project.Simulation
{
    public class VariableState
    {
        public string Name { get; }
        public RuntimeValueType ValueType { get; }
        public string Value { get; private set; }

        public VariableState(string name, RuntimeValueType valueType, string value)
        {
            Name = name;
            ValueType = valueType;
            Value = value;
        }

        public void SetValue(string value)
        {
            Value = value;
        }
    }
}

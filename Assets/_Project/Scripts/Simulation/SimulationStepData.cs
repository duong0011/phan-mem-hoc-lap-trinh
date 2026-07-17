using System;

namespace Project.Simulation
{
    [Serializable]
    public class SimulationStepData
    {
        public string activeNodeId;
        public VariableUpdateData[] variableUpdates;
        public string outputAppend;
        public string explanation;
    }
}

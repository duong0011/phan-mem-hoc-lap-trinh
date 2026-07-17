using System;
using Project.Simulation;

namespace Project.Flowchart
{
    [Serializable]
    public class FlowchartData
    {
        public string startNodeId;
        public FlowchartNodeData[] nodes;
        public FlowchartConnectionData[] connections;
        public SimulationStepData[] steps;
    }
}

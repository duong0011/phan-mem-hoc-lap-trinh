using System;
using UnityEngine;

namespace Project.Flowchart
{
    [Serializable]
    public class FlowchartNodeData
    {
        public string id;
        public FlowchartNodeType type;
        public string title;
        public string content;
        public Vector2 position;
    }
}

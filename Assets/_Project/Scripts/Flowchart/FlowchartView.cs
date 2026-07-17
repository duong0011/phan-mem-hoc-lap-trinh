using System.Collections.Generic;
using UnityEngine;

namespace Project.Flowchart
{
    public class FlowchartView : MonoBehaviour
    {
        [SerializeField] private FlowchartNodeView nodePrefab;
        [SerializeField] private RectTransform nodeRoot;

        private readonly Dictionary<string, FlowchartNodeView> nodes = new Dictionary<string, FlowchartNodeView>();
        private readonly HashSet<string> completedNodes = new HashSet<string>();

        public void Build(FlowchartData data)
        {
            Clear();
            foreach (FlowchartNodeData nodeData in data.nodes)
            {
                FlowchartNodeView node = Instantiate(nodePrefab, nodeRoot);
                node.Bind(nodeData);
                nodes[nodeData.id] = node;
            }
        }

        public void Highlight(string nodeId)
        {
            foreach (FlowchartNodeView node in nodes.Values)
            {
                node.SetNormal();
            }

            foreach (string completedNodeId in completedNodes)
            {
                if (nodes.TryGetValue(completedNodeId, out FlowchartNodeView completedNode))
                {
                    completedNode.SetCompleted();
                }
            }

            if (nodes.TryGetValue(nodeId, out FlowchartNodeView activeNode))
            {
                activeNode.SetActive();
                completedNodes.Add(nodeId);
            }
        }

        public void ClearHighlight()
        {
            completedNodes.Clear();
            foreach (FlowchartNodeView node in nodes.Values)
            {
                node.SetNormal();
            }
        }

        private void Clear()
        {
            foreach (Transform child in nodeRoot)
            {
                Destroy(child.gameObject);
            }

            nodes.Clear();
            completedNodes.Clear();
        }
    }
}

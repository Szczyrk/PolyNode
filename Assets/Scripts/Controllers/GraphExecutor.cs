using System.Linq;
using PolyNode.Models;
using UnityEngine;

namespace PolyNode.Controllers
{
    public class GraphExecutor
    {
        private const int MaxExecutionSteps = 1000;

        public void Execute(NodeGraph graph)
        {
            if (graph == null || string.IsNullOrEmpty(graph.startNodeId))
            {
                Debug.LogWarning("[PolyNode] Graph is empty or has no defined StartNodeId.");
                return;
            }

            var context = new GraphContext();
            var currentNodeId = graph.startNodeId;
            var safetyCounter = 0;

            while (!string.IsNullOrEmpty(currentNodeId) && safetyCounter < MaxExecutionSteps)
            {
                var node = graph.nodes.FirstOrDefault(n => n.nodeId == currentNodeId);

                if (node == null)
                {
                    Debug.LogError($"[PolyNode] Graph runtime error: Node with ID '{currentNodeId}' not found.");
                    break;
                }

                currentNodeId = node.Execute(context);
                safetyCounter++;
            }

            if (safetyCounter >= MaxExecutionSteps)
                Debug.LogError("[PolyNode] Graph execution halted! Potential infinite loop detected.");
            else
                Debug.Log("[PolyNode] Graph executed successfully.");
        }
    }
}
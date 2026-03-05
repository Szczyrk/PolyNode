using System.Collections.Generic;
using PolyNode.Models;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UIElements;

namespace PolyNode.Editor
{
    public class PolyNodeGraphView : GraphView
    {
        private readonly Dictionary<string, Node> _visualNodes = new();

        public PolyNodeGraphView()
        {
            SetupZoom(ContentZoomer.DefaultMinScale, ContentZoomer.DefaultMaxScale);
            this.AddManipulator(new ContentDragger());
            this.AddManipulator(new SelectionDragger());
            this.AddManipulator(new RectangleSelector());
        }

        public void PopulateView(NodeGraph graphData)
        {
            graphElements.ForEach(RemoveElement);
            _visualNodes.Clear();

            if (graphData == null || graphData.nodes.Count == 0) return;

            foreach (var nodeData in graphData.nodes)
            {
                var visualNode = CreateVisualNode(nodeData);
                AddElement(visualNode);
                _visualNodes[nodeData.nodeId] = visualNode;
            }

            foreach (var nodeData in graphData.nodes) CreateEdges(nodeData);
        }

        private Node CreateVisualNode(BaseNode nodeData)
        {
            var node = new Node
            {
                title = nodeData.GetType().Name,
                viewDataKey = nodeData.nodeId
            };

            node.SetPosition(new Rect(nodeData.visualPosition, new Vector2(200, 150)));

            var outputPort = node.InstantiatePort(Orientation.Horizontal, Direction.Output, Port.Capacity.Single,
                typeof(bool));
            outputPort.portName = "Next";
            node.outputContainer.Add(outputPort);

            if (nodeData is CompareNode logicNode)
            {
                outputPort.portName = "True";

                var falseOutput = node.InstantiatePort(Orientation.Horizontal, Direction.Output, Port.Capacity.Single,
                    typeof(bool));
                falseOutput.portName = "False";
                node.outputContainer.Add(falseOutput);
            }

            var inputPort = node.InstantiatePort(Orientation.Horizontal, Direction.Input, Port.Capacity.Multi,
                typeof(bool));
            inputPort.portName = "Input";
            node.inputContainer.Add(inputPort);

            node.RefreshExpandedState();
            node.RefreshPorts();

            return node;
        }

        private void CreateEdges(BaseNode nodeData)
        {
            if (!_visualNodes.TryGetValue(nodeData.nodeId, out var sourceVisualNode)) return;

            if (!string.IsNullOrEmpty(nodeData.nextNodeId) &&
                _visualNodes.TryGetValue(nodeData.nextNodeId, out var targetVisualNode))
                LinkPorts((Port)sourceVisualNode.outputContainer[0], (Port)targetVisualNode.inputContainer[0]);

            if (nodeData is CompareNode logicData)
                if (!string.IsNullOrEmpty(logicData.FalseNextNodeId) &&
                    _visualNodes.TryGetValue(logicData.FalseNextNodeId, out var targetFalseNode))
                    LinkPorts((Port)sourceVisualNode.outputContainer[1], (Port)targetFalseNode.inputContainer[0]);
        }

        private void LinkPorts(Port output, Port input)
        {
            var edge = output.ConnectTo(input);
            AddElement(edge);
        }
    }
}
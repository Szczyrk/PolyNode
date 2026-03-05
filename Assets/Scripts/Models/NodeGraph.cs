using System;
using System.Collections.Generic;
using UnityEngine;

namespace PolyNode.Models
{
    [Serializable]
    public class NodeGraph
    {
        public string startNodeId;

        [SerializeReference] public List<BaseNode> nodes = new();
    }
}
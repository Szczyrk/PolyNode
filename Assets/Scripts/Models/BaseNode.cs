using System;
using UnityEngine;

namespace PolyNode.Models
{
    [Serializable]
    public abstract class BaseNode
    {
        public string nodeId = Guid.NewGuid().ToString();
        public string nextNodeId;
        public Vector2 visualPosition = Vector2.zero;

        public abstract string Execute(GraphContext context);
    }
}
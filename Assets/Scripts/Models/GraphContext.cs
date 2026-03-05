using System.Collections.Generic;
using UnityEngine;

namespace PolyNode.Models
{
    public class GraphContext
    {
        public Dictionary<string, GameObject> Objects { get; } = new();
        public Dictionary<string, float> Variables { get; } = new();
    }
}
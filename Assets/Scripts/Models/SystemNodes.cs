using System;
using UnityEngine;

namespace PolyNode.Models
{
    [Serializable]
    public class CreateObjectNode : BaseNode
    {
        public string objectKey;
        public PrimitiveType shapeType = PrimitiveType.Cube;
        public Vector3 initialPosition;

        public override string Execute(GraphContext context)
        {
            var newObj = GameObject.CreatePrimitive(shapeType);
            newObj.transform.position = initialPosition;
            context.Objects[objectKey] = newObj;

            Debug.Log($"[PolyNode] Created {shapeType} with key: '{objectKey}'");
            return nextNodeId;
        }
    }

    [Serializable]
    public class TransformObjectNode : BaseNode
    {
        public string targetObjectKey;
        public Vector3 positionOffset;
        public Vector3 rotationOffset;
        public Vector3 scaleMultiplier = Vector3.one;

        public override string Execute(GraphContext context)
        {
            if (context.Objects.TryGetValue(targetObjectKey, out var obj))
            {
                obj.transform.position += positionOffset;
                obj.transform.Rotate(rotationOffset);
                obj.transform.localScale = Vector3.Scale(obj.transform.localScale, scaleMultiplier);
                Debug.Log($"[PolyNode] Transformed object '{targetObjectKey}'");
            }
            else
            {
                Debug.LogWarning($"[PolyNode] Object key '{targetObjectKey}' not found.");
            }

            return nextNodeId;
        }
    }

    [Serializable]
    public class SetVariableNode : BaseNode
    {
        public string VariableName;
        public float Value;
        public bool AddToExisting;

        public override string Execute(GraphContext context)
        {
            if (AddToExisting && context.Variables.ContainsKey(VariableName))
                context.Variables[VariableName] += Value;
            else
                context.Variables[VariableName] = Value;

            Debug.Log($"[PolyNode] Set variable '{VariableName}' to {context.Variables[VariableName]}");
            return nextNodeId;
        }
    }

    [Serializable]
    public class CompareNode : BaseNode
    {
        public string VariableName;
        public float CompareToValue;
        public string TrueNextNodeId;
        public string FalseNextNodeId;

        public override string Execute(GraphContext context)
        {
            var val = context.Variables.ContainsKey(VariableName) ? context.Variables[VariableName] : 0f;

            if (val >= CompareToValue)
            {
                Debug.Log(
                    $"[PolyNode] Logical check: {VariableName} ({val}) >= {CompareToValue}. Proceeding to TRUE branch.");
                return TrueNextNodeId;
            }

            Debug.Log(
                $"[PolyNode] Logical check: {VariableName} ({val}) < {CompareToValue}. Proceeding to FALSE branch.");
            return FalseNextNodeId;
        }
    }
}
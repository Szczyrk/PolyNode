# PolyNode System

A node-based object interaction and manipulation system built for Unity 6000.3.2f1.

## ✨ Features

1.  **Creation Nodes:** `CreateObjectNode` (spawns primitives like Cubes, Spheres, Cylinders).
2.  **Manipulation Nodes:** `TransformObjectNode` (modifies Position, Rotation, Scale using an object key).
3.  **Logic Nodes:** * `SetVariableNode` (stores or modifies float values in the runtime memory).
    * `CompareNode` (evaluates stored variables and branches the execution path based on the result).
4.  **JSON Serialization:** Full graph configuration export/import via Unity Inspector context menus.

## 🚀 How to Use

1.  Open the `SampleScene`.
2.  Select the `GraphViewController` GameObject in the Hierarchy.
3.  In the Inspector, use the **Node Tools** buttons to add specific blocks (Create, Transform, Set Variable, Compare).
4.  Link the nodes by copying a node's `NodeId` and pasting it into the previous node's `NextNodeId` field.
5.  Right-click the `Graph View Controller` component header (or use the 3-dots menu) and select:
    * **PolyNode / Execute Graph** to run the logic.
    * **PolyNode / Save to JSON** to export the configuration.
    * **PolyNode / Load from JSON** to import the configuration.

## 📦 Dependencies
* Unity 6000.3.2f1
* `com.unity.nuget.newtonsoft-json` (Newtonsoft Json for Unity)
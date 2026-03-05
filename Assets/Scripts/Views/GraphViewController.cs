using System;
using System.IO;
using PolyNode.Controllers;
using PolyNode.Models;
using UnityEngine;

namespace PolyNode.Views
{
    public class GraphViewController : MonoBehaviour
    {
        [Header("Graph Data (View in Inspector)")]
        public NodeGraph currentGraph = new();

        private GraphExecutor _executor;
        private string _savePath;
        private IGraphStorage _storage;

        private void Awake()
        {
            _executor = new GraphExecutor();
            _storage = new JsonGraphStorage();
            _savePath = Path.Combine(Application.persistentDataPath, "PolyNodeConfig.json");
        }

        [ContextMenu("PolyNode / Execute Graph")]
        public void RunGraph()
        {
            _executor ??= new GraphExecutor();
            _executor.Execute(currentGraph);
        }

        [ContextMenu("PolyNode / Save to JSON")]
        public void SaveGraph()
        {
            _storage ??= new JsonGraphStorage();
            if (string.IsNullOrEmpty(_savePath))
            {
                _savePath = Path.Combine(Application.persistentDataPath, "PolyNodeConfig.json");
            }

            _storage.Save(currentGraph, _savePath);
            Debug.Log($"[PolyNode] Saved to: {_savePath}");
        }

        [ContextMenu("PolyNode / Load from JSON")]
        public void LoadGraph()
        {
            _storage ??= new JsonGraphStorage();
            if (string.IsNullOrEmpty(_savePath))
            {
                _savePath = Path.Combine(Application.persistentDataPath, "PolyNodeConfig.json");
            }

            try
            {
                currentGraph = _storage.Load(_savePath);
                Debug.Log("[PolyNode] Graph loaded successfully.");
            }
            catch (Exception e)
            {
                Debug.LogError($"[PolyNode] Load error: {e.Message}");
            }
        }
    }
}
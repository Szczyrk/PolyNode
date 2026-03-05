using PolyNode.Views;
using UnityEditor;
using UnityEngine.UIElements;

namespace PolyNode.Editor
{
    public class PolyNodeWindow : EditorWindow
    {
        private GraphViewController _currentView;
        private PolyNodeGraphView _graphView;

        private void OnEnable()
        {
            AddGraphView();
        }

        private void OnDisable()
        {
            rootVisualElement.Remove(_graphView);
        }

        public static void OpenWindow(GraphViewController view)
        {
            var window = GetWindow<PolyNodeWindow>("PolyNode Visualizer");
            window._currentView = view;
            window.GenerateGraph();
        }

        private void AddGraphView()
        {
            _graphView = new PolyNodeGraphView
            {
                name = "PolyNode Graph"
            };
            _graphView.StretchToParentSize();
            rootVisualElement.Add(_graphView);
        }

        private void GenerateGraph()
        {
            if (_currentView != null) _graphView.PopulateView(_currentView.currentGraph);
        }
    }
}
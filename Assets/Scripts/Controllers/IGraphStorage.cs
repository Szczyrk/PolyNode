using PolyNode.Models;

namespace PolyNode.Controllers
{
    public interface IGraphStorage
    {
        void Save(NodeGraph graph, string path);
        NodeGraph Load(string path);
    }
}
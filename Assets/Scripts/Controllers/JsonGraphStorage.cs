using System.IO;
using Newtonsoft.Json;
using PolyNode.Models;
using Formatting = Newtonsoft.Json.Formatting;

namespace PolyNode.Controllers
{
    public class JsonGraphStorage : IGraphStorage
    {
        private readonly JsonSerializerSettings _settings;

        public JsonGraphStorage()
        {
            _settings = new JsonSerializerSettings
            {
                TypeNameHandling = TypeNameHandling.Auto,
                Formatting = Formatting.Indented
            };
        }

        public void Save(NodeGraph graph, string path)
        {
            var json = JsonConvert.SerializeObject(graph, _settings);
            File.WriteAllText(path, json);
        }

        public NodeGraph Load(string path)
        {
            if (!File.Exists(path))
                throw new FileNotFoundException($"JSON configuration file not found at path: {path}");

            var json = File.ReadAllText(path);
            return JsonConvert.DeserializeObject<NodeGraph>(json, _settings);
        }
    }
}
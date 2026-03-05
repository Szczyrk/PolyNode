using System.IO;
using Newtonsoft.Json;
using PolyNode.Models;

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
                Formatting = Formatting.Indented,
                ReferenceLoopHandling = ReferenceLoopHandling.Ignore 
            };
            
            _settings.Converters.Add(new Vector3Converter());
        }

        public void Save(NodeGraph graph, string path)
        {
            string json = JsonConvert.SerializeObject(graph, _settings);
            File.WriteAllText(path, json);
        }

        public NodeGraph Load(string path)
        {
            if (!File.Exists(path))
                throw new FileNotFoundException($"JSON configuration file not found at path: {path}");

            string json = File.ReadAllText(path);
            return JsonConvert.DeserializeObject<NodeGraph>(json, _settings);
        }
    }
}
using System;
using System.Collections.Generic;

using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace Datflow
{
    public static class DialogueParser
    {
        public static DialogueGraph ParseFromYaml(string yamlContent)
        {
            var deserializer = new DeserializerBuilder()
                .WithNamingConvention(CamelCaseNamingConvention.Instance)
                .Build();

            // Десериализуем в Dictionary<string, dynamic>
            var raw = deserializer.Deserialize<Dictionary<string, Dictionary<string, object>>>(yamlContent);

            var graph = new DialogueGraph();

            foreach (var kvp in raw)
            {
                var nodeId = kvp.Key;
                var nodeDict = kvp.Value;

                var node = new DialogueNode
                {
                    Id = nodeId,
                    Type = Enum.Parse<DialogueNodeType>(nodeDict["type"].ToString(), true),
                };

                if (nodeDict.ContainsKey("text"))
                    node.Text = nodeDict["text"].ToString();

                if (nodeDict.ContainsKey("options"))
                {
                    var options = (List<object>)nodeDict["options"];
                    foreach (var optObj in options)
                    {
                        var optDict = (Dictionary<object, object>)optObj;
                        var option = new DialogueOption();

                        if (optDict.ContainsKey("text"))
                            option.Text = optDict["text"].ToString();
                        if (optDict.ContainsKey("next"))
                            option.Next = optDict["next"].ToString();
                        if (optDict.ContainsKey("condition"))
                            option.Condition = optDict["condition"].ToString();

                        node.Options.Add(option);
                    }
                }

                graph.Nodes[nodeId] = node;
            }

            return graph;
        }
    }

}
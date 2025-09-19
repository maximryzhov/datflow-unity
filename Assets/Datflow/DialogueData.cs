using System.Collections.Generic;

namespace Datflow
{
    public enum DialogueNodeType
    {
        Start,
        Dialogue,
        Branch,
        Script
    }
#nullable enable
    public class DialogueOption
    {
        public string? Text { get; set; }
        public string? Next { get; set; }
        public string? Condition { get; set; } 
    }
    public class DialogueNode
    {
        public string Id { get; set; } = "";
        public DialogueNodeType Type { get; set; }
        public string? Text { get; set; }
        public List<DialogueOption> Options { get; set; } = new();
    }
#nullable disable

    public class DialogueGraph
    {
        public Dictionary<string, DialogueNode> Nodes { get; set; } = new();
    }

}
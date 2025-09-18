using System.Linq;
using UnityEngine;

namespace Datflow
{

    public class DatflowRunner
    {
        private readonly DialogueGraph _graph;
#nullable enable
        private DialogueNode? _current;

        public DatflowRunner(DialogueGraph graph)
        {
            _graph = graph;

            _current = _graph.Nodes.Values.FirstOrDefault(n => n.Type == DialogueNodeType.Start);
            if (_current != null)
            {
                if (_current.Options.Count != 1)
                {
                    throw new System.Exception("Start node should have only 1 option");
                }
                string? nextId = _current.Options[0].Next;
                if (nextId != null && _graph.Nodes.ContainsKey(nextId))
                {
                    _current = _graph.Nodes[nextId];
                }
                Run();
            }
        }

        private bool EvaluateCondition(string condition)
        {
            return true;
        }

        private void EvaluateScript(string source)
        {

        }

        private void Run()
        {
            if (_current == null) return;

            string? nextId = null;

            // Process current node
            switch (_current.Type)
            {
                case DialogueNodeType.Branch:
                    // Choose the first option that evaluates to true
                    for (int i = 0; i < _current.Options.Count; i++)
                    {
                        var option = _current.Options[i];
                        if (option.Condition != null && EvaluateCondition(option.Condition))
                        {
                            nextId = _current.Options[i].Next;
                            break;
                        }
                    }
                    break;

                case DialogueNodeType.Script:
                    if (_current.Text != null)
                        EvaluateScript(_current.Text);
                    // Choose default option
                    nextId = _current.Options[0].Next;
                    break;

                case DialogueNodeType.Dialogue:
                    // Filter options based on conditions
                    _current.Options = _current.Options.Where(opt =>
                    {
                        return opt.Condition == null || EvaluateCondition(opt.Condition) == true;
                    }).ToList();
                    break;
            }

            // Run until reach DialogueNode or dialogue end
            int safetyCounter = 0;
            while (_current != null && _current?.Type != DialogueNodeType.Dialogue)
            {
                safetyCounter++;

                if (nextId != null && _graph.Nodes.ContainsKey(nextId))
                {
                    _current = _graph.Nodes[nextId];
                }
                else
                {
                    _current = null;
                }

                if (safetyCounter > 999)
                {
                    throw new System.Exception("Endless loop reached");
                }
            }
        }

        public DialogueNode? GetCurrentNode()
        {
            return _current;
        }


        public DialogueNode? ChooseOption(int index)
        {
            if (_current == null) return null;

            if (index < 0 || index >= _current.Options.Count)
            {
                throw new System.Exception("Option index is out of range");
            }

            var nextId = _current.Options[index].Next;
            if (nextId != null && _graph.Nodes.ContainsKey(nextId))
                _current = _graph.Nodes[nextId];
            else
                _current = null;

            Run();

            return _current;
        }

        public bool IsFinished => _current == null;
    }

}
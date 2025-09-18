using System.Linq;
using System.Collections.Generic;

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
            return true; // TODO: подключить реальный движок
        }

        private void EvaluateScript(string source)
        {
            // TODO: подключить скриптовый движок или DSL
        }

        private void Run()
        {
            if (_current == null) return;

            string? nextId = null;

            switch (_current.Type)
            {
                case DialogueNodeType.Branch:
                    foreach (var option in _current.Options)
                    {
                        if (option.Condition != null && EvaluateCondition(option.Condition))
                        {
                            nextId = option.Next;
                            break;
                        }
                    }
                    break;

                case DialogueNodeType.Script:
                    if (_current.Text != null)
                        EvaluateScript(_current.Text);
                    if (_current.Options.Count > 0)
                        nextId = _current.Options[0].Next;
                    break;

                case DialogueNodeType.Dialogue:
                    // Оставляем обработку условий для DialogueResult
                    break;
            }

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

        public DialogueResult GetResult()
        {
            if (_current == null)
            {
                return new DialogueResult
                {
                    Text = null,
                    Options = new List<DialogueOptionResult>(),
                    IsFinished = true
                };
            }

            var options = _current.Options
                .Select((opt, i) => new DialogueOptionResult
                {
                    Text = opt.Text,
                    Index = i,
                    IsAvailable = opt.Condition == null || EvaluateCondition(opt.Condition)
                })
                .ToList();

            return new DialogueResult
            {
                Text = _current.Text,
                Options = options,
                IsFinished = false
            };
        }

        public DialogueResult ChooseOption(int index)
        {
            if (_current == null)
            {
                return new DialogueResult
                {
                    Text = null,
                    Options = new List<DialogueOptionResult>(),
                    IsFinished = true
                };
            }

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

            return GetResult();
        }
    }

    public class DialogueResult
    {
        public string? Text { get; set; }
        public IReadOnlyList<DialogueOptionResult> Options { get; set; } = new List<DialogueOptionResult>();
        public bool IsFinished { get; set; }
    }

    public class DialogueOptionResult
    {
        public string? Text { get; set; }
        public bool IsAvailable { get; set; }
        public int Index { get; set; }
    }
}

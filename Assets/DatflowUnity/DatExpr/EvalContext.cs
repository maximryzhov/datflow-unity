using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace DatExpr
{
    // EvalContext: stores variables and functions
    [Serializable]
    public class EvalContext
    {
        private readonly Dictionary<string, object> _vars = new(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, Delegate> _methods = new(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, Dictionary<string, Delegate>> _libraries = new(StringComparer.OrdinalIgnoreCase);

        private static readonly Regex ExprNameRegex = new Regex(@"^@?[a-zA-Z_][a-zA-Z0-9_]*$", RegexOptions.Compiled);

        public Dictionary<string, object> Vars => _vars;

        public static void CheckValidName(string name)
        {
            if (!ExprNameRegex.IsMatch(name))
            {
                throw new ContextException("Variable, method and library names can't contain special characters or spaces");
            }
        }

        public bool TryGetVariable(string name, out object value)
        {
            var key = NormalizeVarName(name);
            bool result = Vars.TryGetValue(key, out value);
            if (!result)
            {
                throw new ContextException($"Undefined variable {name}");
            }
            return result;
        }

        public bool TryGetMethod(string name, out Delegate value)
        {
            bool result = _methods.TryGetValue(name, out value);
            if (!result)
            {
                throw new ContextException($"Function '{name}' not found");
            }
            return result;
        }

        public void SetVariable(string name, object value)
        {
            if (string.IsNullOrEmpty(name)) throw new ArgumentException("Variable name can't be empty");
            CheckValidName(name);
            var key = NormalizeVarName(name);
            _vars[key] = value;
        }

        public void UnsetVariable(string key)
        {
            _vars.Remove(key);
        }

        public void RegisterMethod(string name, Delegate meth)
        {
            CheckValidName(name);
            _methods[name] = meth;
        }

        public void RegisterLibrary(string name)
        {
            CheckValidName(name);
            if (!_libraries.ContainsKey(name))
                _libraries[name] = new Dictionary<string, Delegate>(StringComparer.OrdinalIgnoreCase);
        }

        public void RegisterLibraryMethod(string libName, string methodName, Delegate func)
        {
            if (!_libraries.TryGetValue(libName, out var methods))
                throw new ContextException($"Library '{libName}' not registered");
            CheckValidName(methodName);
            methods[methodName] = func;
        }

        public bool TryGetLibraryMethod(string libName, string methodName, out Delegate func)
        {
            func = null;
            bool result = _libraries.TryGetValue(libName, out var methods) && methods.TryGetValue(methodName, out func);
            if (!result)
            {
                throw new ContextException($"Method '{methodName}' not found in library '{libName}'");
            }
            return result;
        }

        private static string NormalizeVarName(string name)
        {
            if (name.Length > 0 && name[0] == '$') return name.Substring(1);
            return name;
        }
    }

}

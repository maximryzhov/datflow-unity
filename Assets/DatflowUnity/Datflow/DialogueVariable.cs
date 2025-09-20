using System;
using System.Collections.Generic;
using UnityEngine;

namespace Datflow
{
    [Serializable]
    public class DialogueVariable : ISerializationCallbackReceiver
    {
        public DialogueVariable(string key, object val, string valSerialized = null)
        {
            Key = key;
            this.val = val;
            this.valSerialized = valSerialized;
        }

        public string Key;

        public object val;

        [SerializeField]
        private string valSerialized;

        public string ValSerialized { get => valSerialized; }

        public object Val { get => val; }

        public static string SerializeField(object val)
        {
            string valSerialized = "";
            if (val == null)
            {
                valSerialized = "n";
            }
            var type = val.GetType();
            if (type == typeof(int))
                valSerialized = "i" + val.ToString();
            else if (type == typeof(float))
                valSerialized = "f" + val.ToString();
            else if (type == typeof(double))
                valSerialized = "d" + val.ToString();
            else if (type == typeof(bool))
            {
                bool v = (bool)val;
                valSerialized = "b" + v;
            }
            else if (type == typeof(string))
            {
                valSerialized = "s" + val.ToString();
            }
            return valSerialized;
        }

        public static object DeserializeField(string valSerialized)
        {
            object val = null;
            if (valSerialized == null || valSerialized.Length == 0)
                return val;
            char type = valSerialized[0];
            if (type == 'n')
                val = null;
            else if (type == 'i')
                val = int.Parse(valSerialized.Substring(1));
            else if (type == 'f')
                val = float.Parse(valSerialized.Substring(1));
            else if (type == 'd')
                val = double.Parse(valSerialized.Substring(1));
            else if (type == 'b')
            {
                val = bool.Parse(valSerialized.Substring(1));
            }
            else if (type == 's')
            {
                val = valSerialized.Substring(1);
            }
            return val;
        }

        public void OnBeforeSerialize()
        {
            valSerialized = SerializeField(val);
        }

        public void OnAfterDeserialize()
        {
            val = DeserializeField(valSerialized);
        }
    }

    [Serializable]
    public class DialogueVariablesList
    {
        public List<DialogueVariable> Items;
    }
}

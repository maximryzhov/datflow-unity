using System.Collections.Generic;
using System;
using UnityEngine;
using DatExpr;
using System.Linq;

namespace Datflow
{
    public class DialogueContext : MonoBehaviour, ISerializationCallbackReceiver
    {
        public List<DialogueCallback> dialogueMethods;
        [SerializeField]
        private DialogueVariablesList _dialogueVariables = new();
        public EvalContext evalContext = new();

        void Start()
        {
            foreach (var dm in dialogueMethods)
            {
                var methodDelegate = CreateDelegateForMethod(dm);
                evalContext.RegisterLibrary(dm.Target.name);
                evalContext.RegisterLibraryMethod(dm.Target.name, dm.MethodName, methodDelegate);
            }
            evalContext.RegisterMethod("Log", new Action<object>(Debug.Log));
            evalContext.SetVariable("test", 100);
            evalContext.SetVariable("testFlag", true);
        }

        public static Delegate CreateDelegateForMethod(DialogueCallback dm)
        {

            Type delegateType;
            if (dm.ReturnType == typeof(void).FullName)
            {
                var typeArgs = new Type[dm.Parameters.Length];
                for (int i = 0; i < dm.Parameters.Length; i++)
                    typeArgs[i] = Type.GetType(dm.Parameters[i]);

                delegateType = dm.Parameters.Length switch
                {
                    0 => typeof(Action),
                    1 => typeof(Action<>).MakeGenericType(typeArgs),
                    2 => typeof(Action<,>).MakeGenericType(typeArgs),
                    3 => typeof(Action<,,>).MakeGenericType(typeArgs),
                    4 => typeof(Action<,,,>).MakeGenericType(typeArgs),
                    _ => throw new NotSupportedException("Methods with more than 4 parameters are not supported."),
                };
            }
            else
            {
                var typeArgs = new Type[dm.Parameters.Length + 1];
                for (int i = 0; i < dm.Parameters.Length; i++)
                    typeArgs[i] = Type.GetType(dm.Parameters[i]);
                typeArgs[dm.Parameters.Length] = Type.GetType(dm.ReturnType);

                delegateType = dm.Parameters.Length switch
                {
                    0 => typeof(Func<>).MakeGenericType(typeArgs),
                    1 => typeof(Func<,>).MakeGenericType(typeArgs),
                    2 => typeof(Func<,,>).MakeGenericType(typeArgs),
                    3 => typeof(Func<,,,>).MakeGenericType(typeArgs),
                    4 => typeof(Func<,,,,>).MakeGenericType(typeArgs),
                    _ => throw new NotSupportedException("Methods with more than 4 parameters are not supported."),
                };
            }

            return Delegate.CreateDelegate(delegateType, dm.Target, dm.MethodName);
        }

        public void OnBeforeSerialize()
        {
            _dialogueVariables.Items.Clear();
            foreach (var kv in evalContext.Vars)
            {
                _dialogueVariables.Items.Add(new DialogueVariable
                (
                    kv.Key,
                    kv.Value
                ));
            }
        }

        public void OnAfterDeserialize()
        {
            var serializedkeys = _dialogueVariables.Items.Select(i => i.Key);
            var keys = evalContext.Vars.Keys.ToArray();
            foreach (var key in keys)
            {
                if (!serializedkeys.Contains(key))
                {
                    evalContext.UnsetVariable(key);
                }
            }
            foreach (var item in _dialogueVariables.Items)
            {
                evalContext.SetVariable(item.Key, item.Val);
            }
        }

        public void AddVar(string key, object value)
        {
            _dialogueVariables.Items.Add(new DialogueVariable(key, value));
        }

    }
}

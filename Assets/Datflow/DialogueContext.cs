using System.Collections.Generic;
using System;
using UnityEngine;
using DatExpr;

namespace Datflow
{
    public class DialogueContext : MonoBehaviour
    {
        public List<SingleListenerUnityEvent> dialogueMethods;
        public EvalContext evalContext;

        void Start()
        {
            evalContext = new();

            foreach (var dm in dialogueMethods)
            {
                var methodDelegate = CreateDelegateForMethod(dm);
                evalContext.RegisterLibrary(dm.GetPersistentTarget(0).name);
                evalContext.RegisterLibraryMethod(dm.GetPersistentTarget(0).name, dm.GetPersistentMethodName(0), methodDelegate);
            }
        }

        public static Delegate CreateDelegateForMethod(SingleListenerUnityEvent dm)
        {

            Type delegateType;
            if (dm.returnType == typeof(void).FullName)
            {
                var typeArgs = new Type[dm.parameters.Length];
                for (int i = 0; i < dm.parameters.Length; i++)
                    typeArgs[i] = Type.GetType(dm.parameters[i]);

                delegateType = dm.parameters.Length switch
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
                var typeArgs = new Type[dm.parameters.Length + 1];
                for (int i = 0; i < dm.parameters.Length; i++)
                    typeArgs[i] = Type.GetType(dm.parameters[i]);
                typeArgs[dm.parameters.Length] = Type.GetType(dm.returnType);

                delegateType = dm.parameters.Length switch
                {
                    0 => typeof(Func<>).MakeGenericType(typeArgs),
                    1 => typeof(Func<,>).MakeGenericType(typeArgs),
                    2 => typeof(Func<,,>).MakeGenericType(typeArgs),
                    3 => typeof(Func<,,,>).MakeGenericType(typeArgs),
                    4 => typeof(Func<,,,,>).MakeGenericType(typeArgs),
                    _ => throw new NotSupportedException("Methods with more than 4 parameters are not supported."),
                };
            }

            var target = dm.GetPersistentTarget(0);
            var methodName = dm.GetPersistentMethodName(0);
            Debug.Log(delegateType);
            return Delegate.CreateDelegate(delegateType, target, methodName);
        }

    }
}

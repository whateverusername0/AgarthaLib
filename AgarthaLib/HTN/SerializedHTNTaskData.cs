using AgarthaLib.Attributes;
using System;

namespace AgarthaLib.HTN
{
    /// <summary>
    ///     Serialized task data for editor use.
    /// </summary>
    [Serializable] public class SerializedHTNTaskData
    {
        public HTNTask Component;

        [EditorReadOnly] public HTNTaskStatus Status = HTNTaskStatus.Waiting;

        public SerializedHTNTaskData(HTNTask task)
            => Component = task;
    }
}

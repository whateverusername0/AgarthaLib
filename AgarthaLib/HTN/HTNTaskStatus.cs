using System;

namespace AgarthaLib.HTN
{
    /// <summary>
    ///     Status that the task is supposed to return each cycle.
    /// </summary>
    [Serializable] public enum HTNTaskStatus
    {
        /// <summary> Waiting for execution. </summary>
        Waiting,

        /// <summary> Continuing execution. </summary>
        Continuing,

        /// <summary> Completed execution and has no more function after. </summary>
        Completed,

        /// <summary> Failed miserably and has no more function after. </summary>
        Failed,
    }
}

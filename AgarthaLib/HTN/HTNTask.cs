using AgarthaLib.MonoBehavior;
using System.Collections.Generic;

namespace AgarthaLib.HTN
{
    public interface IHTNTask
    {
        public IEnumerator<HTNTaskStatus> TaskUpdateEnumerator(HTNAgent agent);

        public void ResetTask();
    }

    /// <summary>
    ///     A task designed to work with <see cref="HTNAgent"/>.
    /// </summary>
    public abstract class HTNTask : AgarthanBehaviour, IHTNTask
    {
        public HTNCondition Condition;

        /// <summary>
        ///     A method which will supposedly be executed each frame.
        /// </summary>
        public abstract IEnumerator<HTNTaskStatus> TaskUpdateEnumerator(HTNAgent agent);

        public virtual void ResetTask() { }
    }

    public static class HTNTaskStatusExtensions
    {
        public static bool IsRunning(this IEnumerator<HTNTaskStatus> ie)
            => ie.Current is HTNTaskStatus.Continuing or HTNTaskStatus.Waiting;

        public static bool IsFinished(this IEnumerator<HTNTaskStatus> ie)
            => ie.Current is HTNTaskStatus.Completed or HTNTaskStatus.Failed;

        public static bool IsRunning(this SerializedHTNTaskData ie)
            => ie.Status is HTNTaskStatus.Continuing or HTNTaskStatus.Waiting;

        public static bool IsFinished(this SerializedHTNTaskData ie)
            => ie.Status is HTNTaskStatus.Completed or HTNTaskStatus.Failed;
    }
}

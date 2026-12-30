using AgarthaLib.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace AgarthaLib.HTN
{
    /// <summary>
    ///     A collection of tasks that can be executed in order or concurrently.
    ///     Inherits <see cref="HTNTask"/> allowing nested plans.
    /// </summary>
    [Serializable] public class HTNPlan : HTNTask
    {
        public List<SerializedHTNTaskData> Tasks = new();
        [EditorReadOnly] public HTNTaskStatus Status = HTNTaskStatus.Waiting;

        [Tooltip("If true, tasks will update simultaneously. If false, tasks will update one after another.")]
        public bool UpdateConcurrently = true;

        [Tooltip("If true, will automatically reset the plan once all tasks are done.")]
        public bool AutoResetPlan = true;

        public override IEnumerator<HTNTaskStatus> TaskUpdateEnumerator(HTNAgent agent)
        {
            if (Tasks == null || Tasks.Count == 0)
                yield return HTNTaskStatus.Completed; // assume it's done

            using var ie = UpdateConcurrently
                ? ConcurrentTaskUpdateEnumerator(agent)
                : OrderedTaskUpdateEnumerator(agent);

            while (ie.MoveNext())
            {
                Status = ie.Current;

                if (!ie.IsRunning())
                    break; // need post processing first

                yield return Status;
            }

            var result = Status;
            if (AutoResetPlan) ResetTask();
            yield return result;
        }

        private IEnumerator<HTNTaskStatus> ConcurrentTaskUpdateEnumerator(HTNAgent agent)
        {
            var runningTasks = new List<IEnumerator<HTNTaskStatus>>();
            foreach (var t in Tasks)
            {
                var ie = t.Component.TaskUpdateEnumerator(agent);
                ie.MoveNext();
                runningTasks.Add(ie);
            }

            // updates all tasks per cycle
            while (runningTasks.Any(q => q.IsRunning()))
            {
                for (int i = 0; i < runningTasks.Count; i++)
                {
                    Tasks[i].Status = runningTasks[i].Current;

                    if (!runningTasks[i].IsRunning())
                        continue; // assume it's done

                    runningTasks[i].MoveNext();
                }

                // returns failed only if all tasks failed
                var failed = Tasks.All(q => q.Status == HTNTaskStatus.Failed);
                yield return failed ? HTNTaskStatus.Failed : HTNTaskStatus.Continuing;
            }

            foreach (var t in runningTasks)
                t?.Dispose();

            yield return HTNTaskStatus.Completed;
        }

        private IEnumerator<HTNTaskStatus> OrderedTaskUpdateEnumerator(HTNAgent agent)
        {
            foreach (var task in Tasks)
            {
                var ie = task.Component.TaskUpdateEnumerator(agent);
                while (ie.MoveNext())
                {
                    task.Status = ie.Current;
                    if (!task.IsRunning())
                        break;

                    yield return HTNTaskStatus.Continuing;
                }

                // assume that if it's not completed, it's failed
                // and if at least one fails, it's over
                if (ie.Current != HTNTaskStatus.Completed)
                {
                    yield return HTNTaskStatus.Failed;
                    yield break;
                }
            }

            yield return HTNTaskStatus.Completed;
        }

        public override void ResetTask()
        {
            Status = HTNTaskStatus.Waiting;
            foreach (var task in Tasks)
            {
                task.Status = HTNTaskStatus.Waiting;
                task.Component.ResetTask();
            }
        }
    }
}

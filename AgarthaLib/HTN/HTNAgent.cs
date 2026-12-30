using AgarthaLib.Attributes;
using AgarthaLib.MonoBehavior;
using System.Collections;
using UnityEngine;

namespace AgarthaLib.HTN
{
    public class HTNAgent : AgarthanBehaviour
    {
        public HTNBlackboard Blackboard;
        [EditorReadOnly] public HTNPlan CurrentPlan;
        [EditorReadOnly] public bool QueueCancelPlan = false;

        public float PlanChangeDelay = 1f;

        private Coroutine _updateCoroutine = null;
        private Coroutine  _updatePlanCoroutine = null;

        protected override void Update()
        {
            base.Update();

            _updateCoroutine ??= StartCoroutine(UpdateCoroutine());
            _updatePlanCoroutine ??= StartCoroutine(UpdatePlanCoroutine());
        }

        protected virtual void OnDisable()
        {
            if (_updateCoroutine != null)
            {
                StopCoroutine(_updateCoroutine);
                _updateCoroutine = null;
            }

            if (_updatePlanCoroutine != null)
            {
                StopCoroutine(_updatePlanCoroutine);
                _updatePlanCoroutine = null;
            }
        }

        protected virtual IEnumerator UpdateCoroutine()
        {
            while (this.isActiveAndEnabled)
            {
                if (CurrentPlan == null)
                {
                    yield return null;
                    continue;
                }

                var plan = CurrentPlan;
                QueueCancelPlan = false;
                using var pte = plan.TaskUpdateEnumerator(this);
                while (!QueueCancelPlan && pte.MoveNext())
                {
                    if (pte.IsFinished())
                        break;

                    yield return null;
                }

                // only reset if it's our current plan
                if (CurrentPlan == plan)
                    CurrentPlan = null;

                yield return null;
            }
        }

        protected virtual IEnumerator UpdatePlanCoroutine()
        {
            while (this.isActiveAndEnabled)
            {
                var bestPlan = Blackboard.GetBestPlan(this);
                if (bestPlan != null && CurrentPlan != bestPlan)
                {
                    if (CurrentPlan != null)
                        CurrentPlan.ResetTask();

                    CurrentPlan = bestPlan;
                    QueueCancelPlan = true;
                }

                yield return new WaitForSeconds(PlanChangeDelay);
            }
        }
    }
}

using AgarthaLib.Attributes;
using AgarthaLib.Extensions;
using AgarthaLib.MonoBehavior;
using UnityEngine;

namespace AgarthaLib.Goodies.Timing
{
    public class TimedDespawn : AgarthanBehaviour
    {
        public GameObject BoundObject;
        public GameObject SpawnOnDespawn;
        public float Lifetime = 1f;
        [EditorReadOnly] public float LifetimeTimer = 0f;

        protected override void Start()
        {
            base.Start();

            BoundObject = BoundObject != null ? BoundObject : this.gameObject;
        }

        protected override void Update()
        {
            base.Update();

            LifetimeTimer += Time.deltaTime;

            if (LifetimeTimer < Lifetime)
                return;

            if (SpawnOnDespawn != null)
                Instantiate(SpawnOnDespawn, BoundObject.transform.position, Quaternion.identity);
            
            this.SafeDestroy(BoundObject);
        }

        public static void Trigger(GameObject boundObject, float lifetime)
        {
            var td = boundObject.AddComponent<TimedDespawn>();
            td.BoundObject = boundObject;
            td.Lifetime = lifetime;
        }
    }
}
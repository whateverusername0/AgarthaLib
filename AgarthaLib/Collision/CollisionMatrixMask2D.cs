using System;
using UnityEngine;

namespace AgarthaLib.Collision
{
    /// <summary>
    ///     Represents a more precise configuration for collisions
    ///     along with a method to apply them to a collider.
    /// </summary>
    [Serializable] public class CollisionMatrixMask2D
    {
        /// <summary>
        ///     Layers that process physics but do not necessarily register contacts.
        /// </summary>
        public LayerMask SolidMask;

        /// <summary>
        ///     Layers that register contacts but do not necessarily process physics.
        /// </summary>
        /// <remarks>
        ///     It automatically inherits everything from <see cref="SolidMask"/>.
        /// </remarks>
        public LayerMask ContactMask;

        public void ApplyMask(Collider2D collider)
        {
            var solids = SolidMask.value;
            var contacts = ContactMask | solids;

            collider.includeLayers = contacts;
            collider.excludeLayers = ~contacts;

            collider.forceSendLayers = solids;
            collider.forceReceiveLayers = solids;

            collider.contactCaptureLayers = contacts;
            collider.callbackLayers = contacts;
        }
    }
}

using System;
using UnityEngine;

namespace AgarthaLib._2D.Tiles
{
    /// <summary>
    ///     Reference tile with an enum inside.
    /// </summary>
    public abstract class LayeredReferenceTile<TLayer> : ReferenceTile where TLayer : Enum
    {
        [Header(nameof(LayeredReferenceTile<TLayer>))]
        public TLayer Layer;

        public int LayerInt => (int)(object)Layer;
    }
}

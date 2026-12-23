using System;
using System.Collections.Generic;
using UnityEngine;

namespace AtomicRealm.WorldBuilder
{
    /// <summary>
    /// Who is carrying an <see cref="IGrabbable"/> (the <c>by</c> of its OnGrabbed and OnReleased): it's held while any
    /// of them still exists, so a carrier destroyed while holding it (and never calling OnReleased) lets go anyway. Each
    /// carrier counts once (a carrier tells every IGrabbable on the object, which may share one Holders).
    /// </summary>
    public sealed class Holders
    {
        static readonly Predicate<Transform> Gone = t => t == null;
        readonly HashSet<Transform> _by = new HashSet<Transform>();

        public void Grabbed(Transform by) { if (by != null) _by.Add(by); }
        public void Released(Transform by) => _by.Remove(by);

        /// <summary>True while something that picked it up still holds it.</summary>
        public bool Any
        {
            get
            {
                _by.RemoveWhere(Gone);
                return _by.Count > 0;
            }
        }

        // moves its carriers into another set (the object's characters and Mortal come to share one)
        internal void MoveTo(Holders other)
        {
            if (other == this) return;
            other._by.UnionWith(_by);
            _by.Clear();
        }
    }
}

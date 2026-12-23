using UnityEngine;

namespace AtomicRealm.WorldBuilder
{
    /// <summary>
    /// One behaviour taking over from another for a while (e.g. an attack from the character's Patrol): <see cref="Take"/>
    /// switches the other off, if it's on; <see cref="GiveBack"/> leaves it as it was before. For behaviours: make one per
    /// behaviour, and give back in its OnDisable too.
    /// </summary>
    public sealed class Takeover
    {
        readonly Behaviour _other;
        bool _wasOn;

        /// <param name="other">The behaviour to take over from (none: nothing to switch).</param>
        public Takeover(Behaviour other) => _other = other;

        /// <summary>True between <see cref="Take"/> and <see cref="GiveBack"/>.</summary>
        public bool Taken { get; private set; }

        public void Take()
        {
            if (Taken) return;
            Taken = true;
            _wasOn = _other != null && _other.enabled;
            if (_wasOn) _other.enabled = false;
        }

        public void GiveBack()
        {
            if (!Taken) return;
            Taken = false;
            if (_wasOn && _other != null) _other.enabled = true;
        }
    }
}

using System.Collections.Generic;
using UnityEngine;

namespace AtomicRealm.WorldBuilder
{
    /// <summary>
    /// Put on a state of an Animator controller (select the state, Add Behaviour): each time the state is entered it sets
    /// an Int parameter to a random value from 0 to <see cref="count"/> - 1, so the state's transitions can pick one of
    /// several alternatives, e.g. idle variations: Idle sets <c>idleStyle</c>, its transitions at its exit time lead to
    /// Idle2 on 1, Jammin on 2 and back into Idle itself on 0 (entering it again rolls again), and each variation returns
    /// to Idle at its own exit time. A value no transition takes keeps the state playing.
    /// Unity gives each Animator its own copy of the behaviour, made from the controller: a change made at runtime through
    /// <c>Animator.GetBehaviours</c> lasts until the Animator is rebound (e.g. a Mortal's revive), then it's the
    /// controller's again; change the controller for good.
    /// </summary>
    public class RandomState : StateMachineBehaviour
    {
        [Tooltip("The controller's Int parameter set when the state is entered.")]
        public string parameter = "idleStyle";

        [Tooltip("How many values it picks from, equally likely: 0 to Count - 1.")]
        [Min(1)] public int count = 2;

        RuntimeAnimatorController _known;    // the controller _has describes
        int _hash;
        string _hashed;
        bool _has;

        // what was warned about, once per controller and name for all Animators (a rebound Animator's behaviours are new
        // copies); cleared when play mode starts
        static readonly HashSet<(int, string)> Warned = new HashSet<(int, string)>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetWarnings() => Warned.Clear();

        public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        {
            if (!Has(animator)) return;
            animator.SetInteger(_hash, Random.Range(0, Mathf.Max(1, count)));
        }

        // whether the controller has the Int parameter (read once per controller and name; one it lacks, or no name: a
        // warning, once for each)
        bool Has(Animator animator)
        {
            if (_known != animator.runtimeAnimatorController || _hashed != parameter)
            {
                _known = animator.runtimeAnimatorController;
                _hashed = parameter;
                _has = false;
                if (!string.IsNullOrEmpty(parameter))
                {
                    _hash = Animator.StringToHash(parameter);
                    foreach (var p in animator.parameters)
                        if (p.nameHash == _hash && p.type == AnimatorControllerParameterType.Int) { _has = true; break; }
                }
            }
            if (!_has && Warned.Add((_known != null ? _known.GetInstanceID() : 0, parameter ?? "")))
            {
                Debug.LogWarning(string.IsNullOrEmpty(parameter)
                    ? $"{animator.name}: a RandomState in its Animator's controller has no Parameter; set it to the int it picks."
                    : $"{animator.name}: its Animator's controller ({(_known != null ? _known.name : "none")}) has no int "
                      + $"parameter '{parameter}' (RandomState uses it); add it, or set the RandomState's Parameter.", animator);
            }
            return _has;
        }
    }
}

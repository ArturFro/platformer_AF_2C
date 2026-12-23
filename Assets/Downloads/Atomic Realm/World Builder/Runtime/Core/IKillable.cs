namespace AtomicRealm.WorldBuilder
{
    /// <summary>
    /// Something that can be finished off, a character or not (e.g. a crate): what a shot, a crusher or a chain
    /// explosion needs to end whatever it hits without knowing what it is. <see cref="Mortal"/> implements it.
    /// </summary>
    public interface IKillable
    {
        /// <summary>False once it's dead.</summary>
        bool IsAlive { get; }

        /// <summary>Ends it (its death plays); ignored when it's dead already.</summary>
        void Kill();
    }
}

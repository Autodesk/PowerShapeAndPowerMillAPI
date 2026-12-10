namespace Autodesk.ProductInterface.PowerMILL
{
    /// <summary>
    /// What holes are created from. The input must be selected first.
    /// </summary>
    public enum HoleCreationSources
    {
        /// <summary>
        /// Selected hole surfaces of the model.
        /// </summary>
        Model,

        /// <summary>
        /// Selected curves of the model.
        /// </summary>
        Curves,

        /// <summary>
        /// Selected circles of the model.
        /// </summary>
        Circles,

        /// <summary>
        /// Selected lines of the model, used as hole axes.
        /// </summary>
        Lines,

        /// <summary>
        /// Selected pattern points.
        /// </summary>
        Points,

        /// <summary>
        /// Pairs of circles of the model.
        /// </summary>
        Pairs
    }
}

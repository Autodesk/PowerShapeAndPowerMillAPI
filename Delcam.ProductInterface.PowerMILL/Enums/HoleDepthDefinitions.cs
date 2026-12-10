namespace Autodesk.ProductInterface.PowerMILL
{
    /// <summary>
    /// How the top or the bottom of holes created from wireframe is defined.
    /// </summary>
    public enum HoleDepthDefinitions
    {
        /// <summary>
        /// An absolute Z value.
        /// </summary>
        Absolute,

        /// <summary>
        /// A height from the bottom (for the top) or a depth from the top (for the bottom).
        /// </summary>
        Incremental,

        /// <summary>
        /// The highest point of the curve.
        /// </summary>
        MaximumCurveZ,

        /// <summary>
        /// The lowest point of the curve.
        /// </summary>
        MinimumCurveZ,

        /// <summary>
        /// The centre of the curve.
        /// </summary>
        CurveCentre,

        /// <summary>
        /// The top or the bottom of the block.
        /// </summary>
        Block,

        /// <summary>
        /// The start (for the top) or the end (for the bottom) of the line.
        /// </summary>
        Line
    }
}

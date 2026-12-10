namespace Autodesk.ProductInterface.PowerMILL
{
    /// <summary>
    /// How the points of rapid link moves are distributed.
    /// </summary>
    public enum PointDistributionFilters
    {
        /// <summary>
        /// Remove points within tolerance, keeping arcs.
        /// </summary>
        Strip,

        /// <summary>
        /// Remove points within tolerance, replacing arcs.
        /// </summary>
        StripSmashArcs,

        /// <summary>
        /// Redistribute the points.
        /// </summary>
        Redistribute,

        /// <summary>
        /// Fit arcs.
        /// </summary>
        Arcfit
    }
}

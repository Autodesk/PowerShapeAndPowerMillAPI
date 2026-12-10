namespace Autodesk.ProductInterface.PowerMILL
{
    /// <summary>
    /// The property of a link move that a link constraint checks.
    /// </summary>
    public enum LinkConstraintTypes
    {
        /// <summary>
        /// No constraint.
        /// </summary>
        Unspecified,

        /// <summary>
        /// The distance spanned by the link.
        /// </summary>
        Distance,

        /// <summary>
        /// The slope of the surface at either end.
        /// </summary>
        SurfaceSlope,

        /// <summary>
        /// The angular change in the tool axis.
        /// </summary>
        AngularChange,

        /// <summary>
        /// The change in the azimuth of the tool axis.
        /// </summary>
        Azimuth,

        /// <summary>
        /// The change in the elevation of the tool axis.
        /// </summary>
        Elevation
    }
}

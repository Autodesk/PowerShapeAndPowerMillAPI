namespace Autodesk.ProductInterface.PowerMILL
{
    /// <summary>
    /// The coordinate system a toolpath's safe area is defined in.
    /// </summary>
    public enum SafeAreaCoordinateSystems
    {
        /// <summary>
        /// The world (global) coordinate system.
        /// </summary>
        World,

        /// <summary>
        /// The toolpath's workplane.
        /// </summary>
        Toolpath,

        /// <summary>
        /// A named workplane.
        /// </summary>
        NamedWorkplane
    }
}

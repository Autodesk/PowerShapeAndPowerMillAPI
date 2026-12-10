namespace Autodesk.ProductInterface.PowerMILL
{
    /// <summary>
    /// The plane skim links move in.
    /// </summary>
    public enum SkimPlaneTypes
    {
        /// <summary>
        /// Chosen by PowerMill.
        /// </summary>
        Automatic,

        /// <summary>
        /// Interpolated between the segment ends.
        /// </summary>
        Interpolated,

        /// <summary>
        /// The safe area.
        /// </summary>
        SafeArea,

        /// <summary>
        /// The workplane.
        /// </summary>
        Workplane
    }
}

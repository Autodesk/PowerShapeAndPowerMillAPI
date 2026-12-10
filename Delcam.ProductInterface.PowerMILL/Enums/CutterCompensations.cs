namespace Autodesk.ProductInterface.PowerMILL
{
    /// <summary>
    /// The cutter radius compensation an NC program outputs for a toolpath.
    /// </summary>
    public enum CutterCompensations
    {
        /// <summary>
        /// No cutter radius compensation.
        /// </summary>
        None,

        /// <summary>
        /// 2D compensation to the left (G41).
        /// </summary>
        Left,

        /// <summary>
        /// 2D compensation to the right (G42).
        /// </summary>
        Right,

        /// <summary>
        /// 2D compensation, side chosen automatically.
        /// </summary>
        Automatic,

        /// <summary>
        /// 3D compensation.
        /// </summary>
        Vector,

        /// <summary>
        /// The compensation set on the toolpath.
        /// </summary>
        FromToolpath
    }
}

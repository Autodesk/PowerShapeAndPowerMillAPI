namespace Autodesk.ProductInterface.PowerMILL
{
    /// <summary>
    /// What a toolpath's safe area dimensions are calculated from.
    /// </summary>
    public enum SafeAreaMeasureFrom
    {
        /// <summary>
        /// The block and the model.
        /// </summary>
        BlockModel,

        /// <summary>
        /// The block.
        /// </summary>
        Block,

        /// <summary>
        /// The model.
        /// </summary>
        Model,

        /// <summary>
        /// The travel limits of the machine tool.
        /// </summary>
        MachineTool
    }
}

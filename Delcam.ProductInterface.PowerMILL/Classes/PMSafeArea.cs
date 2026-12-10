using Autodesk.Geometry;

namespace Autodesk.ProductInterface.PowerMILL
{
    /// <summary>
    /// The safe area of a toolpath: where rapid moves are made.
    /// </summary>
    public class PMSafeArea
    {
        #region Fields

        private readonly PMToolpath _toolpath;

        #endregion

        #region Constructors

        /// <summary>
        /// Initialises the safe area of a toolpath.
        /// </summary>
        /// <param name="toolpath">The toolpath.</param>
        internal PMSafeArea(PMToolpath toolpath)
        {
            _toolpath = toolpath;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets and sets the shape of the safe area.
        /// </summary>
        public SafeAreaTypes Type
        {
            get { return ParameterValues.FromParameter<SafeAreaTypes>(_toolpath.GetParameter("Rapid.SafeArea")); }
            set { _toolpath.SetParameter("Rapid.SafeArea", ParameterValues.ToParameter(value)); }
        }

        /// <summary>
        /// Gets and sets the coordinate system the safe area is defined in.
        /// </summary>
        public SafeAreaCoordinateSystems CoordinateSystem
        {
            get
            {
                return ParameterValues.FromParameter<SafeAreaCoordinateSystems>(_toolpath.GetParameter("Rapid.CoordinateSystem"));
            }
            set { _toolpath.SetParameter("Rapid.CoordinateSystem", ParameterValues.ToParameter(value)); }
        }

        /// <summary>
        /// Gets and sets what the safe area dimensions are calculated from.
        /// </summary>
        public SafeAreaMeasureFrom MeasureFrom
        {
            get
            {
                return ParameterValues.FromParameter<SafeAreaMeasureFrom>(
                    _toolpath.GetParameter("Rapid.CalculateDimensions.MeasureFrom"));
            }
            set { _toolpath.SetParameter("Rapid.CalculateDimensions.MeasureFrom", ParameterValues.ToParameter(value)); }
        }

        /// <summary>
        /// Gets and sets the clearance of the rapid surface from the block and model.
        /// </summary>
        public MM RapidClearance
        {
            get { return _toolpath.GetParameterDoubleValue("Rapid.CalculateDimensions.RapidClearance"); }
            set { _toolpath.SetParameter("Rapid.CalculateDimensions.RapidClearance", value); }
        }

        /// <summary>
        /// Gets and sets the clearance from the block and model at which plunge moves start.
        /// </summary>
        public MM PlungeClearance
        {
            get { return _toolpath.GetParameterDoubleValue("Rapid.CalculateDimensions.PlungeClearance"); }
            set { _toolpath.SetParameter("Rapid.CalculateDimensions.PlungeClearance", value); }
        }

        /// <summary>
        /// Gets and sets the distance of a planar safe area from the origin: the rapid move height.
        /// </summary>
        public MM PlaneDistance
        {
            get { return _toolpath.GetParameterDoubleValue("Rapid.Plane.Distance"); }
            set { _toolpath.SetParameter("Rapid.Plane.Distance", value); }
        }

        /// <summary>
        /// Gets and sets the distance of the plunge plane of a planar safe area from the origin.
        /// </summary>
        public MM PlanePlungeDistance
        {
            get { return _toolpath.GetParameterDoubleValue("Rapid.Plane.PlungeDistance"); }
            set { _toolpath.SetParameter("Rapid.Plane.PlungeDistance", value); }
        }

        #endregion
    }
}

using System;
using System.Globalization;

namespace Autodesk.ProductInterface.PowerMILL
{
    /// <summary>
    /// A constraint on where a link move of a toolpath is used, such as "use this link when the distance is less than 10".
    /// Each of the five link choices has four constraints.
    /// </summary>
    public class PMLinkConstraint
    {
        #region Fields

        private readonly PMToolpath _toolpath;
        private readonly string _path;

        #endregion

        #region Constructors

        /// <summary>
        /// Initialises a link constraint of a toolpath.
        /// </summary>
        /// <param name="toolpath">The toolpath.</param>
        /// <param name="linkIndex">The link choice, 0 to 4.</param>
        /// <param name="constraintIndex">The constraint, 0 to 3.</param>
        internal PMLinkConstraint(PMToolpath toolpath, int linkIndex, int constraintIndex)
        {
            if (linkIndex < 0 || linkIndex > 4)
            {
                throw new ArgumentOutOfRangeException("linkIndex", "A link choice is 0 to 4.");
            }
            if (constraintIndex < 0 || constraintIndex > 3)
            {
                throw new ArgumentOutOfRangeException("constraintIndex", "A constraint is 0 to 3.");
            }
            _toolpath = toolpath;
            _path = string.Format(CultureInfo.InvariantCulture, "Connections.Link[{0}].Constraint[{1}]", linkIndex, constraintIndex);
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets and sets the property the constraint checks.
        /// </summary>
        public LinkConstraintTypes Type
        {
            get { return ParameterValues.FromParameter<LinkConstraintTypes>(_toolpath.GetParameter(_path + ".Type")); }
            set { _toolpath.SetParameter(_path + ".Type", ParameterValues.ToParameter(value)); }
        }

        /// <summary>
        /// Gets and sets how the property is compared with the value. Set the Type first.
        /// </summary>
        public ConstraintFunctions Function
        {
            get { return ParameterValues.FromParameter<ConstraintFunctions>(_toolpath.GetParameter(TypePath + ".Function")); }
            set { _toolpath.SetParameter(TypePath + ".Function", ParameterValues.ToParameter(value)); }
        }

        /// <summary>
        /// Gets and sets the value the property is compared with: a length for Distance, an angle in degrees otherwise.
        /// Set the Type first.
        /// </summary>
        public double Value
        {
            get { return _toolpath.GetParameterDoubleValue(TypePath + ".Value"); }
            set { _toolpath.SetParameter(TypePath + ".Value", value); }
        }

        /// <summary>
        /// Gets the parameter path of the settings of the current type, such as "...Constraint[0].Distance".
        /// </summary>
        private string TypePath
        {
            get
            {
                var type = Type;
                if (type == LinkConstraintTypes.Unspecified)
                {
                    throw new InvalidOperationException("Set the constraint Type before its Function or Value.");
                }
                return _path + "." + type;
            }
        }

        #endregion
    }
}

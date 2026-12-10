using System;
using System.Globalization;
using System.Xml;
using Autodesk.Geometry;

namespace Autodesk.ProductInterface.PowerMILL
{
    /// <summary>
    /// A section of a hole in a feature set, such as the counterbore or the plain part of a counterbored hole. A hole
    /// that is not compound has one section that repeats the hole.
    /// </summary>
    public class PMHoleSection
    {
        #region Constructors

        /// <summary>
        /// Reads a section or a hole from the XML PowerMill gives for a hole feature.
        /// </summary>
        /// <param name="feature">The feature element.</param>
        internal PMHoleSection(XmlElement feature)
        {
            Name = Text(feature, "Name");
            Diameter = Number(feature, "Diameter");
            Top = Number(feature, "Top");
            Bottom = Number(feature, "Bottom");
            Depth = Number(feature, "Depth");
            Draft = Number(feature, "Draft");
            Position = ToPoint(feature, "Point");
            WorkplanePosition = ToPoint(feature, "WPPoint");
            var axis = Numbers(feature, "Axis");
            Axis = new Vector(axis[0], axis[1], axis[2]);
            HoleType = Text(feature, "HoleType");
            Description = Text(feature, "Description");
            Tags = Text(feature, "HoleTags");

            // The colour components are fractions from 0 to 1
            var colour = feature["Colour"];
            HasColour = colour != null && Text(colour, "Defined") == "1";
            if (HasColour)
            {
                var components = Numbers(colour, "Components");
                ColourRed = ToByte(components[0]);
                ColourGreen = ToByte(components[1]);
                ColourBlue = ToByte(components[2]);
            }
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the name.
        /// </summary>
        public string Name { get; private set; }

        /// <summary>
        /// Gets the diameter at the top.
        /// </summary>
        public MM Diameter { get; private set; }

        /// <summary>
        /// Gets the diameter at the bottom, from the top diameter, the depth and the draft angle.
        /// </summary>
        public MM BottomDiameter
        {
            get { return Diameter.Value - 2 * Depth.Value * Math.Tan(Draft.Value * Math.PI / 180); }
        }

        /// <summary>
        /// Gets the Z of the top, in the feature set's workplane.
        /// </summary>
        public MM Top { get; private set; }

        /// <summary>
        /// Gets the Z of the bottom, in the feature set's workplane.
        /// </summary>
        public MM Bottom { get; private set; }

        /// <summary>
        /// Gets the depth.
        /// </summary>
        public MM Depth { get; private set; }

        /// <summary>
        /// Gets the draft angle.
        /// </summary>
        public Degree Draft { get; private set; }

        /// <summary>
        /// Gets the position of the top centre, in world coordinates.
        /// </summary>
        public Point Position { get; private set; }

        /// <summary>
        /// Gets the position of the top centre, in the feature set's workplane.
        /// </summary>
        public Point WorkplanePosition { get; private set; }

        /// <summary>
        /// Gets the axis direction, from the bottom to the top.
        /// </summary>
        public Vector Axis { get; private set; }

        /// <summary>
        /// Gets the hole type text (set with PMFeatureSet.SetSelectedHolesType). Empty when not set.
        /// </summary>
        public string HoleType { get; private set; }

        /// <summary>
        /// Gets the user description (set with PMFeatureSet.SetSelectedHolesDescription). Empty when not set.
        /// </summary>
        public string Description { get; private set; }

        /// <summary>
        /// Gets the hole tags. Empty when there are none.
        /// </summary>
        public string Tags { get; private set; }

        /// <summary>
        /// Gets whether a colour is defined.
        /// </summary>
        public bool HasColour { get; private set; }

        /// <summary>
        /// Gets the red component of the colour, 0 to 255.
        /// </summary>
        public byte ColourRed { get; private set; }

        /// <summary>
        /// Gets the green component of the colour, 0 to 255.
        /// </summary>
        public byte ColourGreen { get; private set; }

        /// <summary>
        /// Gets the blue component of the colour, 0 to 255.
        /// </summary>
        public byte ColourBlue { get; private set; }

        #endregion

        #region Operations

        /// <summary>
        /// Gets the text of a child element, or an empty string.
        /// </summary>
        internal static string Text(XmlElement parent, string name)
        {
            var child = parent[name];
            return child == null ? string.Empty : child.InnerText.Trim();
        }

        /// <summary>
        /// Gets the number in a child element, or 0.
        /// </summary>
        private static double Number(XmlElement parent, string name)
        {
            var text = Text(parent, name);
            return text.Length == 0 ? 0 : double.Parse(text, CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Gets the numbers in the "real" elements of a child element.
        /// </summary>
        private static double[] Numbers(XmlElement parent, string name)
        {
            var values = new double[3];
            var child = parent[name];
            if (child == null)
            {
                return values;
            }
            var reals = child.GetElementsByTagName("real");
            for (var i = 0; i < reals.Count && i < values.Length; i++)
            {
                values[i] = double.Parse(reals[i].InnerText.Trim(), CultureInfo.InvariantCulture);
            }
            return values;
        }

        /// <summary>
        /// Gets the point in a child element.
        /// </summary>
        private static Point ToPoint(XmlElement parent, string name)
        {
            var xyz = Numbers(parent, name);
            return new Point(xyz[0], xyz[1], xyz[2]);
        }

        /// <summary>
        /// Converts a colour fraction from 0 to 1 to a value from 0 to 255.
        /// </summary>
        private static byte ToByte(double fraction)
        {
            return (byte) Math.Round(Math.Max(0, Math.Min(1, fraction)) * 255);
        }

        #endregion
    }
}

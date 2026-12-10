using System.Collections.Generic;
using System.Xml;

namespace Autodesk.ProductInterface.PowerMILL
{
    /// <summary>
    /// A hole in a feature set. Its own values describe the whole hole; Sections lists its parts from the top down.
    /// </summary>
    public class PMHole : PMHoleSection
    {
        #region Constructors

        /// <summary>
        /// Reads a hole from the XML PowerMill gives for it.
        /// </summary>
        /// <param name="featureSetName">The feature set the hole is in.</param>
        /// <param name="id">The hole's ID.</param>
        /// <param name="feature">The feature element of the hole.</param>
        /// <param name="sections">The feature elements of its sections.</param>
        internal PMHole(string featureSetName, string id, XmlElement feature, IEnumerable<XmlElement> sections) : base(feature)
        {
            FeatureSetName = featureSetName;
            Id = id;
            var list = new List<PMHoleSection>();
            foreach (var section in sections)
            {
                list.Add(new PMHoleSection(section));
            }
            Sections = list;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the name of the feature set the hole is in.
        /// </summary>
        public string FeatureSetName { get; private set; }

        /// <summary>
        /// Gets the unique ID of the hole.
        /// </summary>
        public string Id { get; private set; }

        /// <summary>
        /// Gets the sections of the hole, from the top down.
        /// </summary>
        public IList<PMHoleSection> Sections { get; private set; }

        /// <summary>
        /// Gets whether the hole has more than one section, like a counterbored hole.
        /// </summary>
        public bool IsCompound
        {
            get { return Sections.Count > 1; }
        }

        #endregion
    }
}

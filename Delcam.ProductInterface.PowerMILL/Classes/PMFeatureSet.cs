// **********************************************************************
// *         © COPYRIGHT 2018 Autodesk, Inc.All Rights Reserved         *
// *                                                                    *
// *  Use of this software is subject to the terms of the Autodesk      *
// *  license agreement provided at the time of installation            *
// *  or download, or which otherwise accompanies this software         *
// *  in either electronic or hard copy form.                           *
// **********************************************************************

using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Xml;

namespace Autodesk.ProductInterface.PowerMILL
{
    /// <summary>
    /// Captures a FeatureSet object in PowerMILL.
    /// </summary>
    public class PMFeatureSet : PMEntity
    {
        #region Constructors

        /// <summary>
        /// Initialises the item.
        /// </summary>
        /// <param name="powerMILL">The base instance to interact with PowerMILL.</param>
        internal PMFeatureSet(PMAutomation powerMILL) : base(powerMILL)
        {
        }

        /// <summary>
        /// Initialises the item.
        /// </summary>
        /// <param name="powerMILL">The base instance to interact with PowerMILL.</param>
        /// <param name="name">The new instance name.</param>
        internal PMFeatureSet(PMAutomation powerMILL, string name) : base(powerMILL, name)
        {
        }

        #endregion

        #region Properties

        internal static string FEATURESET_IDENTIFIER = "FEATURESET";

        /// <summary>
        /// Gets the identifier PowerMILL uses to identify this type of entity.
        /// </summary>
        internal override string Identifier
        {
            get { return FEATURESET_IDENTIFIER; }
        }

        /// <summary>
        /// Gets the holes of the feature set, read from PowerMill each time.
        /// </summary>
        public List<PMHole> Holes
        {
            get
            {
                var holes = new List<PMHole>();
                var holesExpression = "filter(components(entity('featureset', \"" + Name + "\")), \"Type == 'hole'\")";

                // One read for every hole's values, one for their IDs, one per hole for its sections
                var features = Elements(holesExpression, "feature");
                var ids = Elements("extract(" + holesExpression + ", 'ID')", "string");
                for (var i = 0; i < features.Count; i++)
                {
                    var sections = Elements(string.Format(CultureInfo.InvariantCulture, "components({0}[{1}])", holesExpression, i),
                                            "feature");
                    var id = i < ids.Count ? ids[i].InnerText.Trim() : string.Empty;
                    holes.Add(new PMHole(Name, id, features[i], sections));
                }
                return holes;
            }
        }

        #endregion

        #region Operations

        /// <summary>
        /// Deletes FeatureSet. It also updates PowerMill.
        /// </summary>
        public override void Delete()
        {
            PowerMill.ActiveProject.FeatureSets.Remove(this);
        }

        /// <summary>
        /// Creates holes in this feature set from the input that is selected (model surfaces, curves or points).
        /// The feature set becomes the active one.
        /// </summary>
        /// <param name="options">The hole creation settings.</param>
        /// <returns>The holes created.</returns>
        public List<PMHole> CreateHoles(PMHoleCreationOptions options)
        {
            var existing = new HashSet<string>(Holes.Select(hole => hole.Name));

            // Holes are created in the active feature set
            PowerMill.DoCommand("ACTIVATE FEATURESET \"" + Name + "\"");

            // The closure tolerance is a session option: keep the user's value to put it back
            string previousTolerance = null;
            if (options.ClosureTolerance.HasValue)
            {
                previousTolerance = PowerMill.GetPowerMillParameter("powermill.Tolerances.Closure").Trim();
                PowerMill.DoCommand(string.Format(CultureInfo.InvariantCulture,
                                                  "EDIT OPTIONS CLOSETOL \"{0}\"",
                                                  options.ClosureTolerance.Value));
            }
            try
            {
                PowerMill.DoCommand(options.SettingCommands().ToArray());
                PowerMill.DoCommand("EDIT FEATURECREATE CREATEHOLES");
            }
            finally
            {
                if (previousTolerance != null)
                {
                    PowerMill.DoCommand("EDIT OPTIONS CLOSETOL \"" + previousTolerance + "\"");
                }
            }
            return Holes.Where(hole => !existing.Contains(hole.Name)).ToList();
        }

        /// <summary>
        /// Selects a hole of the feature set, adding it to the holes already selected.
        /// </summary>
        /// <param name="holeName">The name of the hole.</param>
        public void SelectHole(string holeName)
        {
            PowerMill.DoCommand("EDIT FEATURESET \"" + Name + "\" SELECT \"" + holeName + "\"");
        }

        /// <summary>
        /// Deselects all the holes of the feature set.
        /// </summary>
        public void DeselectAll()
        {
            PowerMill.DoCommand("EDIT FEATURESET \"" + Name + "\" DESELECT ALL");
        }

        /// <summary>
        /// Joins the selected holes into one compound hole.
        /// </summary>
        public void JoinSelectedHoles()
        {
            PowerMill.DoCommand("EDIT FEATURESET \"" + Name + "\" HOLES JOIN");
        }

        /// <summary>
        /// Splits the selected compound holes into one hole per section.
        /// </summary>
        public void ExplodeSelectedHoles()
        {
            PowerMill.DoCommand("EDIT FEATURESET \"" + Name + "\" HOLES EXPLODE");
        }

        /// <summary>
        /// Sets the hole type text of the selected holes.
        /// </summary>
        /// <param name="holeType">The hole type text.</param>
        public void SetSelectedHolesType(string holeType)
        {
            PowerMill.DoCommand("EDIT FEATURESET \"" + Name + "\" HOLES DESCRIPTION TYPE \"" + holeType + "\"");
        }

        /// <summary>
        /// Sets the user description of the selected holes.
        /// </summary>
        /// <param name="description">The description.</param>
        public void SetSelectedHolesDescription(string description)
        {
            PowerMill.DoCommand("EDIT FEATURESET \"" + Name + "\" HOLES DESCRIPTION USER \"" + description + "\"");
        }

        /// <summary>
        /// Evaluates an expression and returns the child elements of its XML that have the specified name.
        /// </summary>
        private List<XmlElement> Elements(string expression, string elementName)
        {
            var document = PowerMill.GetPowerMillParameterXML(expression);
            if (document == null || document.DocumentElement == null)
            {
                return new List<XmlElement>();
            }
            return document.DocumentElement.ChildNodes.OfType<XmlElement>().Where(e => e.Name == elementName).ToList();
        }

        #endregion
    }
}
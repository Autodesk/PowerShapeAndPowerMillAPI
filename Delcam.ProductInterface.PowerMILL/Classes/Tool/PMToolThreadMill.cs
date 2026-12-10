// **********************************************************************
// *         © COPYRIGHT 2018 Autodesk, Inc.All Rights Reserved         *
// *                                                                    *
// *  Use of this software is subject to the terms of the Autodesk      *
// *  license agreement provided at the time of installation            *
// *  or download, or which otherwise accompanies this software         *
// *  in either electronic or hard copy form.                           *
// **********************************************************************

using System;
using Autodesk.Geometry;
using System.Globalization;

namespace Autodesk.ProductInterface.PowerMILL
{
    /// <summary>
    /// Represents a thread mill tool in PowerMill.
    /// </summary>
    /// <remarks></remarks>
    public class PMToolThreadMill : PMTool
    {
        #region Constructors

        /// <summary>
        /// Initialises the item.
        /// </summary>
        /// <param name="powerMILL">The base instance to interact with PowerMILL.</param>
        internal PMToolThreadMill(PMAutomation powerMILL) : base(powerMILL)
        {
        }

        /// <summary>
        /// Initialises the item.
        /// </summary>
        /// <param name="powerMILL">The base instance to interact with PowerMILL.</param>
        /// <param name="name">The new instance name.</param>
        internal PMToolThreadMill(PMAutomation powerMILL, string name) : base(powerMILL, name)
        {
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets and sets the pitch of a Thread Mill tool.
        /// </summary>
        public MM Pitch
        {
            get
            {
                return
                    Convert.ToDouble(PowerMill.GetPowerMillEntityParameter("tool", Name, "pitch").Trim(), CultureInfo.InvariantCulture);
            }
            set { PowerMill.DoCommand("EDIT TOOL \"" + Name + "\" PITCH \"" + value + "\"", "TOOL ACCEPT"); }
        }

        #endregion
    }
}
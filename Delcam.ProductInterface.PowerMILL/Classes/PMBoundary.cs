// **********************************************************************
// *         © COPYRIGHT 2018 Autodesk, Inc.All Rights Reserved         *
// *                                                                    *
// *  Use of this software is subject to the terms of the Autodesk      *
// *  license agreement provided at the time of installation            *
// *  or download, or which otherwise accompanies this software         *
// *  in either electronic or hard copy form.                           *
// **********************************************************************

using System;
using System.Collections.Generic;
using System.Globalization;
using Autodesk.FileSystem;
using Autodesk.Geometry;

namespace Autodesk.ProductInterface.PowerMILL
{
    /// <summary>
    /// Captures a Boundary object in PowerMILL.
    /// </summary>
    public abstract class PMBoundary : PMEntity
    {
        #region Constructors

        /// <summary>
        /// Initialises the item.
        /// </summary>
        /// <param name="powerMILL">The base instance to interact with PowerMILL.</param>
        internal PMBoundary(PMAutomation powerMILL) : base(powerMILL)
        {
        }

        /// <summary>
        /// Initialises the item.
        /// </summary>
        /// <param name="powerMILL">The base instance to interact with PowerMILL.</param>
        /// <param name="name">The new instance name.</param>
        internal PMBoundary(PMAutomation powerMILL, string name) : base(powerMILL, name)
        {
        }

        #endregion

        #region Properties

        internal static string BOUNDARY_IDENTIFIER = "BOUNDARY";

        /// <summary>
        /// Gets the identifier PowerMILL uses to identify this type of entity.
        /// </summary>
        internal override string Identifier
        {
            get { return BOUNDARY_IDENTIFIER; }
        }

        #endregion

        #region Operations

        /// <summary>
        /// Deletes boundary from PowerMill and from the active project boundaries list.
        /// </summary>
        public override void Delete()
        {
            PowerMill.ActiveProject.Boundaries.Remove(this);
        }

        /// <summary>
        /// Inserts the specified toolpath into this Boundary.
        /// </summary>
        /// <param name="toolpath">The toolpath to insert into this Boundary.</param>
        public void InsertToolpath(PMToolpath toolpath)
        {
            PowerMill.DoCommand("EDIT BOUNDARY \"" + Name + "\" INSERT TOOLPATH \"" + toolpath.Name + "\"");
        }

        /// <summary>
        /// Inserts the specified file into this Boundary.
        /// </summary>
        /// <param name="file">The file to insert into this Boundary.</param>
        public void InsertFile(File file)
        {
            PowerMill.DoCommand("EDIT BOUNDARY \"" + Name + "\" INSERT FILE \"" + file.Path + "\"");
        }

        /// <summary>
        /// Write the Boundary to the specified file.  Supported file types are: dgk, ddz, ddx, dxf, pic
        /// </summary>
        /// <param name="file">The file to write to.</param>
        public void WriteToFile(File file)
        {
            PowerMill.DoCommand("KEEP BOUNDARY \"" + Name + "\" FILESAVE \"" + file.Path + "\"");
        }

        /// <summary>
        /// Converts the PMPattern to a list of Polylines.
        /// </summary>
        /// <returns>A list of Polylines</returns>
        public List<Polyline> ToPolylines()
        {
            File tempFile = File.CreateTemporaryFile("pic");
            WriteToFile(tempFile);
            List<Polyline> polylines = Polyline.ReadFromDUCTPictureFile(tempFile);
            tempFile.Delete();
            return polylines;
        }

        /// <summary>
        /// Converts the PMPattern to a list of Splines.
        /// </summary>
        /// <returns>A list of Splines</returns>
        public List<Spline> ToSplines()
        {
            File tempFile = File.CreateTemporaryFile("pic");
            WriteToFile(tempFile);
            List<Spline> splines = Spline.ReadFromDUCTPictureFile(tempFile);
            tempFile.Delete();
            return splines;
        }

        /// <summary>
        /// Fatten the boundary onto the XY Plane at Z = 0.
        /// </summary>
        public void Flat()
        {
            PowerMill.DoCommand(string.Format("EDIT BOUNDARY \"{0}\" CURVEEDITOR START", Name));
            PowerMill.DoCommand("CURVEEDITOR FLATTEN SELECTED");
            PowerMill.DoCommand("CURVEEDITOR FINISH ACCEPT");
        }

        /// <summary>
        /// Gets the number of curves (segments) in the boundary.
        /// </summary>
        public int NumberOfSegments
        {
            get { return ReadInt("segments(entity('boundary', \"" + Name + "\"))"); }
        }

        /// <summary>
        /// Gets the number of selected curves (segments) in the boundary.
        /// </summary>
        public int NumberOfSelectedSegments
        {
            get { return ReadInt("number_selected(entity('boundary', \"" + Name + "\"))"); }
        }

        /// <summary>
        /// Gets and sets whether the boundary can be made private to the toolpath that uses it.
        /// </summary>
        public bool CanBePrivate
        {
            get { return GetParameterBooleanValue("AvailablePrivate"); }
            set { PowerMill.DoCommand("EDIT BOUNDARY \"" + Name + "\" PRIVATE " + (value ? "YES" : "NO")); }
        }

        /// <summary>
        /// Inserts into the boundary the outline of the model surfaces that are selected. When every surface of a
        /// closed solid is selected the set has no outline, so nothing is inserted.
        /// </summary>
        public void InsertSelectedModelSurfaces()
        {
            PowerMill.DoCommand("EDIT BOUNDARY \"" + Name + "\" INSERT MODEL");
        }

        /// <summary>
        /// Offsets the curves of the boundary: outwards for a positive distance, inwards for a negative one.
        /// </summary>
        /// <param name="distance">The offset distance.</param>
        public void Offset(MM distance)
        {
            PowerMill.DoCommand(string.Format(CultureInfo.InvariantCulture,
                                              "EDIT BOUNDARY \"{0}\" OFFSET \"{1}\"",
                                              Name,
                                              distance.Value));
        }

        /// <summary>
        /// Selects all the curves of the boundary.
        /// </summary>
        public void SelectAll()
        {
            PowerMill.DoCommand("EDIT BOUNDARY \"" + Name + "\" SELECT ALL");
        }

        /// <summary>
        /// Deselects all the curves of the boundary.
        /// </summary>
        public void DeselectAll()
        {
            PowerMill.DoCommand("EDIT BOUNDARY \"" + Name + "\" DESELECT ALL");
        }

        /// <summary>
        /// Inverts the selection of the curves of the boundary.
        /// </summary>
        public void InvertSelection()
        {
            PowerMill.DoCommand("EDIT BOUNDARY \"" + Name + "\" SELECT INVERT");
        }

        /// <summary>
        /// Selects the curves of the boundary that duplicate another curve.
        /// </summary>
        public void SelectDuplicates()
        {
            PowerMill.DoCommand("EDIT BOUNDARY \"" + Name + "\" SELECT DUPLICATES");
        }

        /// <summary>
        /// Selects the curves of the boundary whose area is smaller than the specified multiple of the cross-section
        /// area of the active tool. When no tool is active, PowerMill reports "Boundary has no tool and no active tool
        /// defined."
        /// </summary>
        /// <param name="toolAreaRatio">The curve area divided by the active tool's cross-section area.</param>
        public void SelectSmallerThan(double toolAreaRatio)
        {
            PowerMill.DoCommand(string.Format(CultureInfo.InvariantCulture,
                                              "EDIT BOUNDARY \"{0}\" SELECT AREA LT {1}",
                                              Name,
                                              toolAreaRatio));
        }

        /// <summary>
        /// Selects the curves of the boundary whose area is at least the specified multiple of the cross-section
        /// area of the active tool. When no tool is active, PowerMill reports "Boundary has no tool and no active tool
        /// defined."
        /// </summary>
        /// <param name="toolAreaRatio">The curve area divided by the active tool's cross-section area.</param>
        public void SelectLargerThanOrEqualTo(double toolAreaRatio)
        {
            PowerMill.DoCommand(string.Format(CultureInfo.InvariantCulture,
                                              "EDIT BOUNDARY \"{0}\" SELECT AREA GE {1}",
                                              Name,
                                              toolAreaRatio));
        }

        /// <summary>
        /// Deletes the selected curves of the boundary.
        /// </summary>
        public void DeleteSelected()
        {
            PowerMill.DoCommand("DELETE BOUNDARY \"" + Name + "\" SELECTED");
        }

        /// <summary>
        /// Deletes the curves of the boundary that are not selected. The curves that were selected stay, and are no
        /// longer selected. With nothing selected, every curve is deleted.
        /// </summary>
        public void DeleteUnselected()
        {
            // DELETE BOUNDARY "name" UNSELECTED parses but deletes nothing in PowerMill 2023: delete the inverse instead
            InvertSelection();
            DeleteSelected();
        }

        /// <summary>
        /// Evaluates an expression that returns a whole number.
        /// </summary>
        /// <param name="expression">The expression.</param>
        /// <returns>The number.</returns>
        private int ReadInt(string expression)
        {
            return Convert.ToInt32(PowerMill.GetPowerMillParameter(expression).Trim(), CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Polygonise a boundary to a specified tolerance.
        /// </summary>
        /// <param name="smashTolerance">The tolerance used to polygonise boundary.</param>
        public void Smash(double smashTolerance)
        {
            PowerMill.DoCommand(string.Format("EDIT BOUNDARY \"{0}\" SMASH {1}", Name, smashTolerance));
        }

        /// <summary>
        /// Inserts the specified Boundary into this Boundary.
        /// </summary>
        /// <param name="boundary">The boundary to insert into this Boundary.</param>
        public void InsertBoundary(PMBoundary boundary)
        {
            if (boundary == null || !boundary.Exists)
                throw new ArgumentNullException("boundary", "Boundary not found");

            PowerMill.DoCommand("EDIT BOUNDARY \"" + Name + "\" INSERT BOUNDARY \"" + boundary.Name + "\"");
        }

        /// <summary>
        /// Inserts the specified Boundary into this Boundary.
        /// </summary>
        /// <param name="boundaryName">The name of the boundary to insert into this Boundary.</param>
        public void InsertBoundaryByName(string boundaryName)
        {
            PMBoundary boundary = PowerMill.ActiveProject.Boundaries.GetByName(boundaryName);

            if (boundary == null || !boundary.Exists)
                throw new ArgumentNullException("boundary", "Boundary not found");

            PowerMill.DoCommand("EDIT BOUNDARY \"" + Name + "\" INSERT BOUNDARY \"" + boundary.Name + "\"");
        }

        #endregion
    }
}
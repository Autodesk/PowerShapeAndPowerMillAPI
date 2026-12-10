using System;
using System.Collections.Generic;
using System.Globalization;

namespace Autodesk.ProductInterface.PowerMILL
{
    /// <summary>
    /// The settings for creating holes in a feature set with PMFeatureSet.CreateHoles. Settings left null keep
    /// PowerMill's current value.
    /// </summary>
    public class PMHoleCreationOptions
    {
        #region Constructors

        /// <summary>
        /// Creates hole creation settings.
        /// </summary>
        /// <param name="source">What the holes are created from.</param>
        public PMHoleCreationOptions(HoleCreationSources source)
        {
            Source = source;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets what the holes are created from. The input (surfaces, curves, points) must be selected first.
        /// </summary>
        public HoleCreationSources Source { get; private set; }

        /// <summary>
        /// Gets and sets the name the holes are given, followed by _1, _2 ... Spaces are allowed.
        /// </summary>
        public string NameRoot { get; set; }

        /// <summary>
        /// Gets and sets the closure tolerance used to recognise holes (Model and Pairs). It is a PowerMill option
        /// for the whole session, so CreateHoles puts the previous value back afterwards.
        /// </summary>
        public double? ClosureTolerance { get; set; }

        /// <summary>
        /// Gets and sets whether stepped holes become one compound hole (Model).
        /// </summary>
        public bool? CreateCompoundHoles { get; set; }

        /// <summary>
        /// Gets and sets whether only holes along the active workplane's Z axis are found (Model).
        /// </summary>
        public bool? UseActiveWorkplaneOnly { get; set; }

        /// <summary>
        /// Gets and sets the directions holes are found in (Model).
        /// </summary>
        public HoleDirections? Direction { get; set; }

        /// <summary>
        /// Gets and sets whether holes are grouped by axis (Model, Lines).
        /// </summary>
        public bool? GroupByAxis { get; set; }

        /// <summary>
        /// Gets and sets whether holes are made from partial cylinders (Model).
        /// </summary>
        public bool? IncludePartialCylinders { get; set; }

        /// <summary>
        /// Gets and sets the smallest angle a partial cylinder must span, in degrees (Model).
        /// </summary>
        public double? MinimumSpanAngle { get; set; }

        /// <summary>
        /// Gets and sets whether capped cylinders are ignored (Model).
        /// </summary>
        public bool? IgnoreCappedCylinders { get; set; }

        /// <summary>
        /// Gets and sets how the top of the holes is defined (Curves, Circles, Lines, Points).
        /// </summary>
        public HoleDepthDefinitions? TopDefinition { get; set; }

        /// <summary>
        /// Gets and sets the top value used by the top definition (Curves, Circles, Lines, Points).
        /// </summary>
        public double? Top { get; set; }

        /// <summary>
        /// Gets and sets how the bottom of the holes is defined (Curves, Circles, Lines, Points).
        /// </summary>
        public HoleDepthDefinitions? BottomDefinition { get; set; }

        /// <summary>
        /// Gets and sets the bottom value used by the bottom definition (Curves, Circles, Lines, Points).
        /// </summary>
        public double? Bottom { get; set; }

        /// <summary>
        /// Gets and sets the hole diameter (Lines, Points).
        /// </summary>
        public double? Diameter { get; set; }

        /// <summary>
        /// Gets and sets the draft angle, in degrees (Circles, Lines, Points).
        /// </summary>
        public double? Draft { get; set; }

        /// <summary>
        /// Gets and sets whether PowerMill opens the hole editor after creating the holes. False by default, as the
        /// editor waits for the user.
        /// </summary>
        public bool EditAfterCreation { get; set; }

        #endregion

        #region Operations

        /// <summary>
        /// Gets the commands that apply these settings, without the creation itself and the closure tolerance.
        /// </summary>
        internal List<string> SettingCommands()
        {
            var commands = new List<string> {"EDIT FEATURECREATE FILTER " + SourceWord(Source)};

            // The name is the rest of the line: quotes would become part of it
            if (!string.IsNullOrEmpty(NameRoot))
            {
                commands.Add("EDIT FEATURECREATE NAME " + NameRoot);
            }
            if (CreateCompoundHoles.HasValue)
            {
                commands.Add("EDIT FEATURECREATE HOLES COMPOUND " + OnOff(CreateCompoundHoles.Value));
            }
            if (UseActiveWorkplaneOnly.HasValue)
            {
                commands.Add("EDIT FEATURECREATE HOLES FIXED " + OnOff(UseActiveWorkplaneOnly.Value));
            }
            if (Direction.HasValue)
            {
                commands.Add("EDIT FEATURECREATE HOLES DIRECTION " + Direction.Value.ToString().ToUpperInvariant());
            }
            if (GroupByAxis.HasValue)
            {
                commands.Add("EDIT FEATURECREATE MULTAX " + OnOff(GroupByAxis.Value));
            }
            if (IncludePartialCylinders.HasValue)
            {
                commands.Add("EDIT FEATURECREATE HOLES OPEN " + OnOff(IncludePartialCylinders.Value));
            }
            if (MinimumSpanAngle.HasValue)
            {
                commands.Add(Quoted("EDIT FEATURECREATE MIN_ARC_ANGLE", MinimumSpanAngle.Value));
            }
            if (IgnoreCappedCylinders.HasValue)
            {
                commands.Add("EDIT FEATURECREATE HOLES CAPPED " + (IgnoreCappedCylinders.Value ? "EXCLUDE" : "INCLUDE"));
            }
            if (TopDefinition.HasValue)
            {
                commands.Add("EDIT FEATURECREATE TOPDEFINE " + DefinitionWord(TopDefinition.Value));
            }
            if (Top.HasValue)
            {
                commands.Add(Quoted("EDIT FEATURECREATE TOP", Top.Value));
            }
            if (BottomDefinition.HasValue)
            {
                commands.Add("EDIT FEATURECREATE BOTTOMDEFINE " + DefinitionWord(BottomDefinition.Value));
            }
            if (Bottom.HasValue)
            {
                commands.Add(Quoted("EDIT FEATURECREATE BOTTOM", Bottom.Value));
            }
            if (Diameter.HasValue)
            {
                commands.Add(Quoted("EDIT FEATURECREATE DIAMETER", Diameter.Value));
            }
            if (Draft.HasValue)
            {
                commands.Add(Quoted("EDIT FEATURECREATE DRAFT", Draft.Value));
            }
            commands.Add("EDIT FEATURECREATE HOLES EDITONAPPLY " + (EditAfterCreation ? "YES" : "NO"));
            return commands;
        }

        private static string SourceWord(HoleCreationSources source)
        {
            switch (source)
            {
                case HoleCreationSources.Model:
                    return "HOLES";
                case HoleCreationSources.Curves:
                    return "CURVES";
                case HoleCreationSources.Circles:
                    return "CIRCLES";
                case HoleCreationSources.Lines:
                    return "LINES";
                case HoleCreationSources.Points:
                    return "POINTS";
                case HoleCreationSources.Pairs:
                    return "PAIRS";
                default:
                    throw new ArgumentOutOfRangeException("source");
            }
        }

        private static string DefinitionWord(HoleDepthDefinitions definition)
        {
            switch (definition)
            {
                case HoleDepthDefinitions.Absolute:
                    return "ABSOLUTE";
                case HoleDepthDefinitions.Incremental:
                    return "INCREMENTAL";
                case HoleDepthDefinitions.MaximumCurveZ:
                    return "MAXINPUT";
                case HoleDepthDefinitions.MinimumCurveZ:
                    return "MININPUT";
                case HoleDepthDefinitions.CurveCentre:
                    return "CENTRE";
                case HoleDepthDefinitions.Block:
                    return "BLOCK";
                case HoleDepthDefinitions.Line:
                    return "MODEL";
                default:
                    throw new ArgumentOutOfRangeException("definition");
            }
        }

        private static string OnOff(bool on)
        {
            return on ? "ON" : "OFF";
        }

        private static string Quoted(string command, double value)
        {
            return string.Format(CultureInfo.InvariantCulture, "{0} \"{1}\"", command, value);
        }

        #endregion
    }
}

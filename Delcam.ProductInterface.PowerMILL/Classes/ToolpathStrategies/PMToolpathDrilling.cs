// **********************************************************************
// *         © COPYRIGHT 2018 Autodesk, Inc.All Rights Reserved         *
// *                                                                    *
// *  Use of this software is subject to the terms of the Autodesk      *
// *  license agreement provided at the time of installation            *
// *  or download, or which otherwise accompanies this software         *
// *  in either electronic or hard copy form.                           *
// **********************************************************************

using System;

namespace Autodesk.ProductInterface.PowerMILL
{
    /// <summary>
    /// Represents a drilling toolpath strategy in PowerMill.
    /// </summary>
    /// <remarks></remarks>
    public class PMToolpathDrilling : PMToolpath
    {
        #region Constructors

        /// <summary>
        /// Initialises the item.
        /// </summary>
        /// <param name="powerMILL">The base instance to interact with PowerMILL.</param>
        internal PMToolpathDrilling(PMAutomation powerMILL) : base(powerMILL)
        {
        }

        /// <summary>
        /// Initialises the item.
        /// </summary>
        /// <param name="powerMILL">The base instance to interact with PowerMILL.</param>
        /// <param name="name">The new instance name.</param>
        internal PMToolpathDrilling(PMAutomation powerMILL, string name) : base(powerMILL, name)
        {
        }

        #endregion

        #region Properties

        public DrillCycleTypes CycleType
        {
            get
            {
                var drillType =
                        PowerMill.GetPowerMillEntityParameter("toolpath", Name, "drill.type").Trim();
                switch (drillType)
                {
                    case "single_peck":
                        return DrillCycleTypes.SinglePeck;
                    case "deep_drill":
                        return DrillCycleTypes.DeepDrill;
                    case "break_chip":
                        return DrillCycleTypes.BreakChip;
                    case "tap":
                        return DrillCycleTypes.Tap;
                    case "bore_1":
                        return DrillCycleTypes.Ream;
                    case "bore_2":
                        return DrillCycleTypes.CounterBore;
                    case "bore_3":
                    case "bore_4":
                    case "bore_5":
                        return DrillCycleTypes.Bore;
                    case "helical":
                        return DrillCycleTypes.Helical;
                    case "tap_2":
                        return DrillCycleTypes.RigidTapping;
                    case "deep_2":
                        return DrillCycleTypes.DeepDrill;
                    case "heli_2":
                        return DrillCycleTypes.ReverseHelical;
                    case "heli_cw":
                        return DrillCycleTypes.HelicalClockwise;
                    case "heli_2_cw":
                        return DrillCycleTypes.ReverseHelicalClockwise;
                    case "profile":
                        return DrillCycleTypes.Profile;
                    case "profile_cw":
                        return DrillCycleTypes.ProfileClockwise;
                    case "tap_cw":
                        return DrillCycleTypes.TapClockwise;
                    case "tap_2_cw":
                        return DrillCycleTypes.RigidTapping;
                    case "fine":
                        return DrillCycleTypes.FineBoring;
                    case "thread_mill":
                        return DrillCycleTypes.ThreadMill;
                    case "external_thread":
                        return DrillCycleTypes.ExternalThread;
                    default:
                        throw new Exception("Unsupported cycle type - " + drillType);
                }
            }
            set
            {
                // Write the drill type to this toolpath. EDIT DRILL commands only reach the toolpath form,
                // so without the form open they changed the next toolpath created instead.
                SetParameter("Drill.Type", DrillTypeParameterValue(value));
            }
        }

        #endregion

        #region Operations

        /// <summary>
        /// Gets the Drill.Type parameter value of a cycle type.
        /// </summary>
        /// <param name="cycleType">The cycle type.</param>
        /// <returns>The value PowerMill uses for the cycle type.</returns>
        private static string DrillTypeParameterValue(DrillCycleTypes cycleType)
        {
            switch (cycleType)
            {
                case DrillCycleTypes.BreakChip:
                    return "break_chip";
                case DrillCycleTypes.CounterBore:
                    return "bore_2";
                case DrillCycleTypes.DeepDrill:
                    return "deep_drill";
                case DrillCycleTypes.ExternalThread:
                    return "external_thread";
                case DrillCycleTypes.FineBoring:
                    return "fine";
                case DrillCycleTypes.Helical:
                    return "helical";
                case DrillCycleTypes.Profile:
                    return "profile";
                case DrillCycleTypes.Ream:
                    return "bore_1";
                case DrillCycleTypes.RigidTapping:
                    return "tap_2";
                case DrillCycleTypes.SinglePeck:
                    return "single_peck";
                case DrillCycleTypes.Tap:
                    return "tap";
                case DrillCycleTypes.ThreadMill:
                    return "thread_mill";
                case DrillCycleTypes.Bore:
                    return "bore_3";
                case DrillCycleTypes.ReverseHelical:
                    return "heli_2";
                case DrillCycleTypes.HelicalClockwise:
                    return "heli_cw";
                case DrillCycleTypes.ReverseHelicalClockwise:
                    return "heli_2_cw";
                case DrillCycleTypes.ProfileClockwise:
                    return "profile_cw";
                case DrillCycleTypes.TapClockwise:
                    return "tap_cw";
                default:
                    throw new ArgumentOutOfRangeException(nameof(cycleType), cycleType, "Unsupported cycle type");
            }
        }

        #endregion
    }
}
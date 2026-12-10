using System;
using System.Text;

namespace Autodesk.ProductInterface.PowerMILL
{
    /// <summary>
    /// Converts enum members to and from the values PowerMill parameters hold: a member named SafeArea is the value
    /// "safe_area".
    /// </summary>
    internal static class ParameterValues
    {
        /// <summary>
        /// Gets the parameter value of an enum member.
        /// </summary>
        /// <param name="value">The enum member.</param>
        /// <returns>The parameter value.</returns>
        internal static string ToParameter(Enum value)
        {
            var name = value.ToString();
            var builder = new StringBuilder();
            for (var i = 0; i < name.Length; i++)
            {
                if (i > 0 && char.IsUpper(name[i]))
                {
                    builder.Append('_');
                }
                builder.Append(char.ToLowerInvariant(name[i]));
            }
            return builder.ToString();
        }

        /// <summary>
        /// Gets the enum member of a parameter value.
        /// </summary>
        /// <typeparam name="T">The enum type.</typeparam>
        /// <param name="parameterValue">The parameter value.</param>
        /// <returns>The enum member.</returns>
        internal static T FromParameter<T>(string parameterValue) where T : struct
        {
            var wanted = parameterValue.Trim();
            foreach (T member in Enum.GetValues(typeof(T)))
            {
                if (ToParameter((Enum) (object) member) == wanted)
                {
                    return member;
                }
            }
            throw new Exception("Unsupported " + typeof(T).Name + " value - " + wanted);
        }
    }
}

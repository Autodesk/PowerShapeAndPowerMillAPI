using System;
using System.Collections.Generic;
using System.Xml;

namespace Autodesk.ProductInterface.PowerMILL
{
    /// <summary>
    /// The folders of the PowerMill explorer. A folder is named by its path, such as "Toolpath\Roughing\Plate 1",
    /// whose first part is the top-level folder (see <see cref="FolderTypes"/>).
    /// </summary>
    public class PMFolders
    {
        #region Fields

        /// <summary>
        /// The base instance to interact with PowerMill.
        /// </summary>
        private PMAutomation _powerMILL;

        #endregion

        #region Constructors

        /// <summary>
        /// Initialises the folders of the active project.
        /// </summary>
        /// <param name="powerMILL">The base instance to interact with PowerMill.</param>
        internal PMFolders(PMAutomation powerMILL)
        {
            _powerMILL = powerMILL;
        }

        #endregion

        #region Operations

        /// <summary>
        /// Gets the path of a top-level folder, such as "Toolpath".
        /// </summary>
        /// <param name="folderType">The top-level folder.</param>
        /// <returns>The path of the top-level folder.</returns>
        public static string GetRootPath(FolderTypes folderType)
        {
            return folderType.ToString();
        }

        /// <summary>
        /// Creates a folder directly under a top-level folder.
        /// </summary>
        /// <param name="folderType">The top-level folder to create the folder in.</param>
        /// <param name="name">The name of the new folder.</param>
        /// <returns>The path of the new folder.</returns>
        public string CreateFolder(FolderTypes folderType, string name)
        {
            return CreateFolder(GetRootPath(folderType), name);
        }

        /// <summary>
        /// Creates a folder inside another folder.
        /// </summary>
        /// <param name="parentPath">The path of the folder to create the folder in.</param>
        /// <param name="name">The name of the new folder.</param>
        /// <returns>The path of the new folder.</returns>
        public string CreateFolder(string parentPath, string name)
        {
            _powerMILL.DoCommand("CREATE FOLDER \"" + parentPath + "\" \"" + name + "\"");
            return parentPath + "\\" + name;
        }

        /// <summary>
        /// Gets whether a folder exists.
        /// </summary>
        /// <param name="path">The path of the folder.</param>
        /// <returns>True if the folder exists.</returns>
        public bool Exists(string path)
        {
            return _powerMILL.GetPowerMillParameter("folder_exists('" + path + "')").Trim() == "1";
        }

        /// <summary>
        /// Gets the paths of the folders under a top-level folder.
        /// </summary>
        /// <param name="folderType">The top-level folder.</param>
        /// <returns>The paths of its folders.</returns>
        public List<string> GetFolders(FolderTypes folderType)
        {
            return ReadStrings("get_folders('" + GetRootPath(folderType) + "')");
        }

        /// <summary>
        /// Gets the names of the entities directly inside a folder.
        /// </summary>
        /// <param name="path">The path of the folder.</param>
        /// <returns>The names of the entities, in the order of the explorer.</returns>
        public List<string> GetEntityNames(string path)
        {
            return ReadStrings("extract(folder('" + path + "'),'name')");
        }

        /// <summary>
        /// Renames a folder.
        /// </summary>
        /// <param name="path">The path of the folder.</param>
        /// <param name="newName">The new name of the folder.</param>
        /// <returns>The new path of the folder.</returns>
        public string Rename(string path, string newName)
        {
            _powerMILL.DoCommand("RENAME FOLDER \"" + path + "\" \"" + newName + "\"");
            var parentEnd = path.LastIndexOf('\\');
            return parentEnd < 0 ? newName : path.Substring(0, parentEnd) + "\\" + newName;
        }

        /// <summary>
        /// Deletes a folder together with everything inside it: its entities are deleted from the project too.
        /// </summary>
        /// <param name="path">The path of the folder.</param>
        public void Delete(string path)
        {
            // The command names the type of entity the folder holds, which is its top-level folder
            var rootEnd = path.IndexOf('\\');
            var root = rootEnd < 0 ? path : path.Substring(0, rootEnd);
            _powerMILL.DoCommand("DELETE " + root.ToUpperInvariant() + " FOLDER \"" + path + "\"");
            _powerMILL.ActiveProject.Refresh();
        }

        /// <summary>
        /// Activates a folder: entities created afterwards are placed in it.
        /// </summary>
        /// <param name="path">The path of the folder.</param>
        public void Activate(string path)
        {
            _powerMILL.DoCommand("ACTIVATE FOLDER \"" + path + "\"");
        }

        /// <summary>
        /// Deactivates the active folder: entities created afterwards are placed at the top level.
        /// </summary>
        public void Deactivate()
        {
            _powerMILL.DoCommand("DEACTIVATE FOLDER");
        }

        /// <summary>
        /// Moves an entity into a folder, as the last item.
        /// </summary>
        /// <param name="path">The path of the folder.</param>
        /// <param name="entity">The entity to move. It must be of the type the folder holds.</param>
        public void Insert(string path, PMEntity entity)
        {
            _powerMILL.DoCommand("EDIT FOLDER \"" + path + "\" INSERT \"" + entity.Name + "\" LAST");
        }

        /// <summary>
        /// Moves an entity to the start of the folder it is in.
        /// </summary>
        /// <param name="path">The path of the folder.</param>
        /// <param name="entity">The entity to move. It must already be in the folder.</param>
        public void MoveFirst(string path, PMEntity entity)
        {
            _powerMILL.DoCommand("EDIT FOLDER \"" + path + "\" ORDER \"" + path + "\\" + entity.Name + "\" FIRST");
        }

        /// <summary>
        /// Moves an entity to the end of the folder it is in.
        /// </summary>
        /// <param name="path">The path of the folder.</param>
        /// <param name="entity">The entity to move. It must already be in the folder.</param>
        public void MoveLast(string path, PMEntity entity)
        {
            _powerMILL.DoCommand("EDIT FOLDER \"" + path + "\" ORDER \"" + path + "\\" + entity.Name + "\" LAST");
        }

        /// <summary>
        /// Evaluates an expression that returns a list of strings.
        /// </summary>
        /// <param name="expression">The expression.</param>
        /// <returns>The strings in the list.</returns>
        private List<string> ReadStrings(string expression)
        {
            var values = new List<string>();
            var document = _powerMILL.GetPowerMillParameterXML(expression);
            if (document == null)
            {
                return values;
            }
            foreach (XmlElement node in document.GetElementsByTagName("string"))
            {
                values.Add(node.InnerText.Trim());
            }
            return values;
        }

        #endregion
    }
}

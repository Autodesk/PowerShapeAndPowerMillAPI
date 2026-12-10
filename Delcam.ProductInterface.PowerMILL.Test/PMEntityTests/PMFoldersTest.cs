using System;
using System.Linq;
using Autodesk.ProductInterface.PowerMILL;
using NUnit.Framework;

namespace Autodesk.ProductInterface.PowerMILLTest.PMEntityTests
{
    [TestFixture]
    public class PMFoldersTest
    {
        private PMAutomation _powerMill;

        [TestFixtureSetUp]
        public void TestFixtureSetup()
        {
            _powerMill = new PMAutomation(InstanceReuse.UseExistingInstance);
            _powerMill.DialogsOff();
            _powerMill.CloseProject();
        }

        [TestFixtureTearDown]
        public void TestFixtureTearDown()
        {
            _powerMill.DialogsOn();
        }

        [TearDown]
        public void TearDown()
        {
            try
            {
                _powerMill.ActiveProject.Folders.Deactivate();
                _powerMill.CloseProject();
            }
            catch (Exception)
            {
            }
        }

        [Test]
        public void CreateFolderTest()
        {
            var folders = _powerMill.ActiveProject.Folders;

            var path = folders.CreateFolder(FolderTypes.Toolpath, "Alpha");

            Assert.That(path, Is.EqualTo("Toolpath\\Alpha"));
            Assert.That(folders.Exists(path), Is.True);
            Assert.That(folders.GetFolders(FolderTypes.Toolpath), Does.Contain(path));
        }

        [Test]
        public void CreateNestedFolderTest()
        {
            var folders = _powerMill.ActiveProject.Folders;
            var parent = folders.CreateFolder(FolderTypes.Boundary, "Alpha");

            var path = folders.CreateFolder(parent, "Sub");

            Assert.That(path, Is.EqualTo("Boundary\\Alpha\\Sub"));
            Assert.That(folders.Exists(path), Is.True);
        }

        [Test]
        public void InsertAndOrderEntitiesTest()
        {
            var folders = _powerMill.ActiveProject.Folders;
            var first = _powerMill.ActiveProject.Toolpaths.CreateDrillingToolpath();
            var second = _powerMill.ActiveProject.Toolpaths.CreateDrillingToolpath();
            var path = folders.CreateFolder(FolderTypes.Toolpath, "Alpha");

            folders.Insert(path, first);
            folders.Insert(path, second);
            Assert.That(folders.GetEntityNames(path), Is.EqualTo(new[] {first.Name, second.Name}));

            folders.MoveFirst(path, second);
            Assert.That(folders.GetEntityNames(path), Is.EqualTo(new[] {second.Name, first.Name}));

            folders.MoveLast(path, second);
            Assert.That(folders.GetEntityNames(path), Is.EqualTo(new[] {first.Name, second.Name}));
        }

        [Test]
        public void ActivateAndDeactivateFolderTest()
        {
            var folders = _powerMill.ActiveProject.Folders;
            var path = folders.CreateFolder(FolderTypes.Toolpath, "Alpha");

            // A toolpath created while the folder is active goes into it
            folders.Activate(path);
            var inside = _powerMill.ActiveProject.Toolpaths.CreateDrillingToolpath();

            // A toolpath created after deactivating goes to the top level
            folders.Deactivate();
            var outside = _powerMill.ActiveProject.Toolpaths.CreateDrillingToolpath();

            Assert.That(folders.GetEntityNames(path), Is.EqualTo(new[] {inside.Name}));
            Assert.That(folders.GetEntityNames("Toolpath"), Does.Contain(outside.Name));
        }

        [Test]
        public void RenameFolderTest()
        {
            var folders = _powerMill.ActiveProject.Folders;
            var path = folders.CreateFolder(FolderTypes.Toolpath, "Alpha");

            var newPath = folders.Rename(path, "Beta");

            Assert.That(newPath, Is.EqualTo("Toolpath\\Beta"));
            Assert.That(folders.Exists(newPath), Is.True);
            Assert.That(folders.Exists(path), Is.False);
        }

        [Test]
        public void DeleteFolderDeletesItsEntitiesTest()
        {
            var folders = _powerMill.ActiveProject.Folders;
            var kept = _powerMill.ActiveProject.Toolpaths.CreateDrillingToolpath();
            var deleted = _powerMill.ActiveProject.Toolpaths.CreateDrillingToolpath();
            var path = folders.CreateFolder(FolderTypes.Toolpath, "Alpha");
            folders.Insert(path, deleted);

            folders.Delete(path);

            Assert.That(folders.Exists(path), Is.False);
            var names = _powerMill.ActiveProject.Toolpaths.Select(t => t.Name).ToList();
            Assert.That(names, Does.Contain(kept.Name));
            Assert.That(names, Does.Not.Contain(deleted.Name));
        }
    }
}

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
using System.Linq;
using Autodesk.Geometry;
using Autodesk.ProductInterface.PowerMILL;
using Autodesk.ProductInterface.PowerMILLTest.Files;
using NUnit.Framework;

namespace Autodesk.ProductInterface.PowerMILLTest.PMEntityTests
{
    [TestFixture]
    public class PMBoundaryTests
    {
        private PMAutomation _powerMILL;

        [TestFixtureSetUp]
        public void TestFixtureSetup()
        {
            _powerMILL = new PMAutomation(InstanceReuse.UseExistingInstance);
            _powerMILL.DialogsOff();
            _powerMILL.CloseProject();
        }

        [TestFixtureTearDown]
        public void TestFixtureTearDown()
        {
        }

        [TearDown]
        public void TearDown()
        {
            try
            {
                _powerMILL.CloseProject();
            }
            catch (Exception)
            {
            }
        }

        #region Test operations

        [Test]
        public void BlockTest()
        {
            _powerMILL.LoadProject(TestFiles.BoundaryTypes);
            PMBoundary boundary = _powerMILL.ActiveProject.Boundaries[0];
            Assert.IsNotNull(boundary as PMBoundaryBlock);
        }

        [Test]
        public void RestTest()
        {
            _powerMILL.LoadProject(TestFiles.BoundaryTypes);
            PMBoundary boundary = _powerMILL.ActiveProject.Boundaries[1];
            Assert.IsNotNull(boundary as PMBoundaryRest);
        }

        [Test]
        public void SelectedSurfaceTest()
        {
            _powerMILL.LoadProject(TestFiles.BoundaryTypes);
            PMBoundary boundary = _powerMILL.ActiveProject.Boundaries[2];
            Assert.IsNotNull(boundary as PMBoundarySelectedSurface);
        }

        [Test]
        public void ShallowTest()
        {
            _powerMILL.LoadProject(TestFiles.BoundaryTypes);
            PMBoundary boundary = _powerMILL.ActiveProject.Boundaries[3];
            Assert.IsNotNull(boundary as PMBoundaryShallow);
        }

        [Test]
        public void SilhouetteTest()
        {
            _powerMILL.LoadProject(TestFiles.BoundaryTypes);
            PMBoundary boundary = _powerMILL.ActiveProject.Boundaries[4];
            Assert.IsNotNull(boundary as PMBoundarySilhouette);
        }

        [Test]
        public void CollisionTest()
        {
            _powerMILL.LoadProject(TestFiles.BoundaryTypes);
            PMBoundary boundary = _powerMILL.ActiveProject.Boundaries[5];
            Assert.IsNotNull(boundary as PMBoundaryCollisionSafe);
        }

        [Test]
        public void StockModelRestTest()
        {
            _powerMILL.LoadProject(TestFiles.BoundaryTypes);
            PMBoundary boundary = _powerMILL.ActiveProject.Boundaries[6];
            Assert.IsNotNull(boundary as PMBoundaryStockModelRest);
        }

        [Test]
        public void ContactPointTest()
        {
            _powerMILL.LoadProject(TestFiles.BoundaryTypes);
            PMBoundary boundary = _powerMILL.ActiveProject.Boundaries[7];
            Assert.IsNotNull(boundary as PMBoundaryContactPoint);
        }

        [Test]
        public void ContactConversionTest()
        {
            _powerMILL.LoadProject(TestFiles.BoundaryTypes);
            PMBoundary boundary = _powerMILL.ActiveProject.Boundaries[8];
            Assert.IsNotNull(boundary as PMBoundaryContactConversion);
        }

        [Test]
        public void BooleanOperationTest()
        {
            _powerMILL.LoadProject(TestFiles.BoundaryTypes);
            PMBoundary boundary = _powerMILL.ActiveProject.Boundaries[9];
            Assert.IsNotNull(boundary as PMBoundaryBooleanOperation);
        }

        [Test]
        public void UserDefinedTest()
        {
            _powerMILL.LoadProject(TestFiles.BoundaryTypes);
            PMBoundary boundary = _powerMILL.ActiveProject.Boundaries[10];
            Assert.IsNotNull(boundary as PMBoundaryUserDefined);
        }

        [Test]
        public void WriteToFileTest()
        {
            PMBoundary boundary = _powerMILL.ActiveProject.Boundaries.CreateBoundary(TestFiles.CurvesFiles);
            var testFile = FileSystem.File.CreateTemporaryFile("pic");
            boundary.WriteToFile(testFile);
            bool fileExists = testFile.Exists;
            testFile.Delete();
            Assert.AreEqual(true, fileExists);
        }

        [Test]
        public void ToPolylinesTest()
        {
            PMBoundary boundary = _powerMILL.ActiveProject.Boundaries.CreateBoundary(TestFiles.CurvesFiles);
            var polylines = boundary.ToPolylines();
            Assert.AreEqual(2, polylines.Count);
        }

        [Test]
        public void ToSplinesTest()
        {
            PMBoundary boundary = _powerMILL.ActiveProject.Boundaries.CreateBoundary(TestFiles.CurvesFiles);
            var splines = boundary.ToSplines();
            Assert.AreEqual(2, splines.Count);
        }

        [Test]
        public void CreateFromSpline()
        {
            PMBoundary boundary = _powerMILL.ActiveProject.Boundaries.CreateBoundary(TestFiles.CurvesFiles);
            var spline = boundary.ToSplines().First();

            PMBoundary newBoundary = _powerMILL.ActiveProject.Boundaries.CreateBoundary(spline);
            Assert.NotNull(newBoundary);
        }

        [Test]
        public void CreateFromPolyLine()
        {
            PMBoundary boundary = _powerMILL.ActiveProject.Boundaries.CreateBoundary(TestFiles.CurvesFiles);
            var polyline = boundary.ToPolylines().First();

            PMBoundary newBoundary = _powerMILL.ActiveProject.Boundaries.CreateBoundary(polyline);
            Assert.NotNull(newBoundary);
        }

        [Test]
        public void FlatTest()
        {
            PMBoundary boundary = _powerMILL.ActiveProject.Boundaries.CreateBoundary(TestFiles.SihouetteFile);

            Assert.IsTrue(boundary.BoundingBox.ZSize != 0, "Border cannot be flat.");

            boundary.Flat();

            Assert.IsTrue(boundary.BoundingBox.ZSize == 0, "Border must be flat.");
        }

        [Test]
        public void InsertToolpathTest()
        {
            _powerMILL.LoadProject(TestFiles.BasicToolpath);

            var boundary = _powerMILL.ActiveProject.Boundaries.CreateEmptyBoundary();
            var toolpath = _powerMILL.ActiveProject.Toolpaths.First();
            boundary.InsertToolpath(toolpath);
            var result = boundary.ToPolylines();

            Assert.AreEqual(15, result.Count);
            Assert.AreEqual(18, result[0].Count);
        }

        [Test]
        public void DrawAndUndrawAllBoundariesTest()
        {
            _powerMILL.LoadProject(TestFiles.BoundaryTypes);
            _powerMILL.ActiveProject.Boundaries.DrawAll();
            _powerMILL.ActiveProject.Boundaries.UndrawAll();
            Assert.IsTrue(true);
        }

        [Test]
        public void InsertBoundaryTest()
        {
            PMBoundary bToInsert = _powerMILL.ActiveProject.Boundaries.CreateBoundary(TestFiles.CurvesFiles);
            PMBoundary bEmpty = _powerMILL.ActiveProject.Boundaries.CreateEmptyBoundary();
            bEmpty.InsertBoundary(bToInsert);
            Assert.IsTrue(bEmpty.BoundingBox != null);
        }

        [Test]
        public void InsertBoundaryByNameTest()
        {
            PMBoundary bToInsert = _powerMILL.ActiveProject.Boundaries.CreateBoundary(TestFiles.CurvesFiles);
            PMBoundary bEmpty = _powerMILL.ActiveProject.Boundaries.CreateEmptyBoundary();
            bEmpty.InsertBoundaryByName(bToInsert.Name);
            Assert.IsTrue(bEmpty.BoundingBox != null);
        }

        [Test]
        public void CreateBoundaryFromSeveralPolylinesTest()
        {
            var boundary = _powerMILL.ActiveProject.Boundaries.CreateBoundary(new[] {Square(0, 0, 10), Square(20, 0, 10)});

            Assert.That(boundary.NumberOfSegments, Is.EqualTo(2));
        }

        [Test]
        public void CreateCircularBoundaryTest()
        {
            var boundary = _powerMILL.ActiveProject.Boundaries.CreateCircularBoundary(new Point(10, 20, 5), 15);

            Assert.That(boundary.NumberOfSegments, Is.EqualTo(1));
            var box = boundary.BoundingBox;
            Assert.That(box.MinX.Value, Is.EqualTo(-5).Within(0.01));
            Assert.That(box.MaxX.Value, Is.EqualTo(25).Within(0.01));
            Assert.That(box.MinY.Value, Is.EqualTo(5).Within(0.05));
            Assert.That(box.MaxY.Value, Is.EqualTo(35).Within(0.05));
            Assert.That(box.MinZ.Value, Is.EqualTo(5).Within(0.01));
        }

        [Test]
        public void SelectAndDeleteBoundaryCurvesTest()
        {
            // A 10 x 10 square and a 50 x 50 square: 1.27 and 31.8 times the area of a D10 tool
            var tool = _powerMILL.ActiveProject.Tools.CreateEndMillTool();
            tool.Diameter = 10;
            tool.IsActive = true;
            var boundary = _powerMILL.ActiveProject.Boundaries.CreateBoundary(new[] {Square(0, 0, 10), Square(100, 0, 50)});

            boundary.SelectAll();
            Assert.That(boundary.NumberOfSelectedSegments, Is.EqualTo(2));
            boundary.DeselectAll();
            Assert.That(boundary.NumberOfSelectedSegments, Is.EqualTo(0));

            boundary.SelectSmallerThan(10);
            Assert.That(boundary.NumberOfSelectedSegments, Is.EqualTo(1), "Only the small square is under 10 tool areas");
            boundary.DeselectAll();
            boundary.SelectLargerThanOrEqualTo(10);
            Assert.That(boundary.NumberOfSelectedSegments, Is.EqualTo(1), "Only the big square is over 10 tool areas");
            boundary.DeselectAll();
            boundary.SelectSmallerThan(10);

            // Keep the small square: select the big one and delete it
            boundary.InvertSelection();
            Assert.That(boundary.NumberOfSelectedSegments, Is.EqualTo(1));
            boundary.DeleteSelected();
            Assert.That(boundary.NumberOfSegments, Is.EqualTo(1));
            Assert.That(boundary.BoundingBox.MaxX.Value, Is.EqualTo(10).Within(0.01));        }

        [Test]
        public void DeleteUnselectedBoundaryCurvesTest()
        {
            var boundary = _powerMILL.ActiveProject.Boundaries.CreateBoundary(new[] {Square(0, 0, 10), Square(100, 0, 50)});
            var tool = _powerMILL.ActiveProject.Tools.CreateEndMillTool();
            tool.Diameter = 10;
            tool.IsActive = true;

            // Select the small square and delete the other curve
            boundary.SelectSmallerThan(10);
            Assert.That(boundary.NumberOfSelectedSegments, Is.EqualTo(1));
            boundary.DeleteUnselected();

            Assert.That(boundary.NumberOfSegments, Is.EqualTo(1));
            Assert.That(boundary.BoundingBox.MaxX.Value, Is.EqualTo(10).Within(0.01));
        }

        [Test]
        public void SelectDuplicateBoundaryCurvesTest()
        {
            var boundary = _powerMILL.ActiveProject.Boundaries.CreateBoundary(new[] {Square(0, 0, 10), Square(0, 0, 10)});

            boundary.SelectDuplicates();

            Assert.That(boundary.NumberOfSelectedSegments, Is.EqualTo(1));
        }

        [Test]
        public void OffsetBoundaryTest()
        {
            var boundary = _powerMILL.ActiveProject.Boundaries.CreateBoundary(Square(0, 0, 10));

            boundary.Offset(2);

            var box = boundary.BoundingBox;
            Assert.That(box.MaxX.Value - box.MinX.Value, Is.EqualTo(14).Within(0.01));
        }

        [Test]
        public void InsertSelectedModelSurfacesTest()
        {
            // The red surface of the test block is the wall of its tapped hole: its outline is two circles
            _powerMILL.ActiveProject.Models.CreateModel(TestFiles.HolesBlock);
            _powerMILL.ActiveProject.Models.SelectByColour(255, 0, 0);
            var boundary = _powerMILL.ActiveProject.Boundaries.CreateBoundary(Square(200, 0, 10));

            boundary.InsertSelectedModelSurfaces();

            Assert.That(boundary.NumberOfSegments, Is.EqualTo(3));
        }

        [Test]
        public void CanBePrivateTest()
        {
            var boundary = _powerMILL.ActiveProject.Boundaries.CreateBoundary(Square(0, 0, 10));

            boundary.CanBePrivate = true;
            Assert.That(boundary.CanBePrivate, Is.True);
            boundary.CanBePrivate = false;
            Assert.That(boundary.CanBePrivate, Is.False);
        }

        private static Polyline Square(double x, double y, double size)
        {
            return new Polyline(new List<Point>
            {
                new Point(x, y, 0),
                new Point(x + size, y, 0),
                new Point(x + size, y + size, 0),
                new Point(x, y + size, 0),
                new Point(x, y, 0)
            });
        }

        #endregion
    }
}
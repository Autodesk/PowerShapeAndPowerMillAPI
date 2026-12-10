using System;
using System.Linq;
using Autodesk.ProductInterface.PowerMILL;
using Autodesk.ProductInterface.PowerMILLTest.Files;
using NUnit.Framework;

namespace Autodesk.ProductInterface.PowerMILLTest.PMEntityTests
{
    /// <summary>
    /// The test block (HolesBlock.dgk) is 100 x 60 x 30 with, along X at Z 30: a counterbore D11 / D6.6 at X -30,
    /// a tapped D4.3 hole coloured red at X 0, and a counterbore D15 / D9 at X 30.
    /// </summary>
    [TestFixture]
    public class PMFeatureSetHolesTest
    {
        private const double TOLERANCE = 0.001;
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
                _powerMill.CloseProject();
            }
            catch (Exception)
            {
            }
        }

        [Test]
        public void CreateHolesFromModelTest()
        {
            var holes = CreateHolesFromBlock();

            Assert.That(holes.Count, Is.EqualTo(3));
            Assert.That(holes.All(h => h.Name.StartsWith("Hole")), Is.True);

            var counterbore = holes.Single(h => Math.Abs(h.Diameter.Value - 11) < TOLERANCE);
            Assert.That(counterbore.IsCompound, Is.True);
            Assert.That(counterbore.Sections.Select(s => s.Diameter.Value), Is.EqualTo(new[] {11, 6.6}).Within(TOLERANCE));
            Assert.That(counterbore.Sections[0].Depth.Value, Is.EqualTo(6.4).Within(TOLERANCE));
            Assert.That(counterbore.Position.X.Value, Is.EqualTo(-30).Within(TOLERANCE));
            Assert.That(counterbore.Position.Z.Value, Is.EqualTo(30).Within(TOLERANCE));
            Assert.That(counterbore.Axis.K.Value, Is.EqualTo(1).Within(TOLERANCE));
            Assert.That(counterbore.Id, Is.Not.Empty);

            var tapped = holes.Single(h => Math.Abs(h.Diameter.Value - 4.3) < TOLERANCE);
            Assert.That(tapped.IsCompound, Is.False);
            Assert.That(tapped.HasColour, Is.True);
            Assert.That(new[] {tapped.ColourRed, tapped.ColourGreen, tapped.ColourBlue}, Is.EqualTo(new byte[] {255, 0, 0}));

            Assert.That(holes.Any(h => Math.Abs(h.Diameter.Value - 15) < TOLERANCE), Is.True);
        }

        [Test]
        public void ClosureToleranceIsRestoredTest()
        {
            var before = _powerMill.GetPowerMillParameter("powermill.Tolerances.Closure").Trim();

            var holes = CreateHolesFromBlock(0.02);

            Assert.That(holes.Count, Is.EqualTo(3));
            Assert.That(_powerMill.GetPowerMillParameter("powermill.Tolerances.Closure").Trim(), Is.EqualTo(before));
        }

        [Test]
        public void CreateHolesFromCirclesTest()
        {
            // HoleCircles.dgk: circles D8 at (0, 40, 30) and D12 at (20, 40, 30)
            var model = _powerMill.ActiveProject.Models.CreateModel(TestFiles.HoleCircles);
            model.AddToSelection(true);
            var featureSet = _powerMill.ActiveProject.FeatureSets.CreateFeatureset("Circles");
            var options = new PMHoleCreationOptions(HoleCreationSources.Circles)
            {
                NameRoot = "Circle hole",
                TopDefinition = HoleDepthDefinitions.Absolute,
                Top = 30,
                BottomDefinition = HoleDepthDefinitions.Absolute,
                Bottom = 10,
                Draft = 0
            };

            var holes = featureSet.CreateHoles(options);

            Assert.That(holes.Select(h => h.Diameter.Value).OrderBy(d => d), Is.EqualTo(new[] {8.0, 12.0}).Within(TOLERANCE));
            Assert.That(holes.All(h => Math.Abs(h.Depth.Value - 20) < TOLERANCE), Is.True);
            Assert.That(holes.All(h => h.Name.StartsWith("Circle hole")), Is.True);
        }

        [Test]
        public void SetSelectedHolesTypeAndDescriptionTest()
        {
            var holes = CreateHolesFromBlock();
            var featureSet = _powerMill.ActiveProject.FeatureSets.GetByName("Holes");
            var tapped = holes.Single(h => Math.Abs(h.Diameter.Value - 4.3) < TOLERANCE);

            featureSet.DeselectAll();
            featureSet.SelectHole(tapped.Name);
            featureSet.SetSelectedHolesType("Tapped");
            featureSet.SetSelectedHolesDescription("M5");

            var reread = featureSet.Holes;
            var tappedNow = reread.Single(h => h.Name == tapped.Name);
            Assert.That(tappedNow.HoleType, Is.EqualTo("Tapped"));
            Assert.That(tappedNow.Description, Is.EqualTo("M5"));
            Assert.That(reread.Where(h => h.Name != tapped.Name).All(h => h.HoleType == string.Empty), Is.True);
        }

        [Test]
        public void ExplodeAndJoinHolesTest()
        {
            var holes = CreateHolesFromBlock();
            var featureSet = _powerMill.ActiveProject.FeatureSets.GetByName("Holes");
            var counterbore = holes.Single(h => Math.Abs(h.Diameter.Value - 11) < TOLERANCE);

            // The counterbore splits into its two sections
            featureSet.DeselectAll();
            featureSet.SelectHole(counterbore.Name);
            featureSet.ExplodeSelectedHoles();
            var exploded = featureSet.Holes;
            Assert.That(exploded.Count, Is.EqualTo(4));

            // Joining the two parts makes one compound hole again
            var parts = exploded.Where(h => Math.Abs(h.Position.X.Value + 30) < TOLERANCE).ToList();
            Assert.That(parts.Count, Is.EqualTo(2));
            featureSet.DeselectAll();
            parts.ForEach(p => featureSet.SelectHole(p.Name));
            featureSet.JoinSelectedHoles();
            var joined = featureSet.Holes;
            Assert.That(joined.Count, Is.EqualTo(3));
            Assert.That(joined.Single(h => Math.Abs(h.Position.X.Value + 30) < TOLERANCE).IsCompound, Is.True);
        }

        private System.Collections.Generic.List<PMHole> CreateHolesFromBlock(double? closureTolerance = null)
        {
            _powerMill.ActiveProject.Models.CreateModel(TestFiles.HolesBlock);
            _powerMill.ActiveProject.Models.SelectAll();
            var featureSet = _powerMill.ActiveProject.FeatureSets.CreateFeatureset("Holes");
            var options = new PMHoleCreationOptions(HoleCreationSources.Model)
            {
                NameRoot = "Hole",
                ClosureTolerance = closureTolerance,
                CreateCompoundHoles = true,
                Direction = HoleDirections.Both,
                GroupByAxis = true,
                IncludePartialCylinders = false,
                IgnoreCappedCylinders = true
            };
            return featureSet.CreateHoles(options);
        }
    }
}

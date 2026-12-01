using System;
using System.ComponentModel;
using System.Linq;
using System.Xml;
using Bonsai.Expressions;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Bonsai.Spinnaker.Tests
{
    [TestClass]
    public class SpinnakerCaptureTests
    {
        const string SpinnakerAssemblyName = "SpinnakerNET_v140";

        static object LoadWorkflowElement(string resourceName)
        {
            var assembly = typeof(SpinnakerCaptureTests).Assembly;
            using var stream = assembly.GetManifestResourceStream(typeof(SpinnakerCaptureTests).Namespace + "." + resourceName);
            using var reader = XmlReader.Create(stream);
            reader.MoveToContent();
            var builder = (WorkflowBuilder)WorkflowBuilder.Serializer.Deserialize(reader);
            return ExpressionBuilder.GetWorkflowElement(builder.Workflow.Single().Value);
        }

        static void AssertSpinnakerNotLoaded()
        {
            var loaded = AppDomain.CurrentDomain.GetAssemblies().Any(
                assembly => assembly.GetName().Name == SpinnakerAssemblyName);
            Assert.IsFalse(loaded, "The Spinnaker SDK assembly was loaded.");
        }

        [TestMethod]
        public void Deserialize_SavedWorkflow_RestoresCapture()
        {
            // A saved capture operator loads without the Spinnaker SDK and restores every property.
            var element = LoadWorkflowElement("SpinnakerCapture.bonsai");
            Assert.IsInstanceOfType(element, typeof(SpinnakerCapture));
            var capture = (SpinnakerCapture)element;
            Assert.AreEqual(1, capture.Index);
            Assert.AreEqual("12345678", capture.SerialNumber);
            Assert.AreEqual(ColorProcessingAlgorithm.HQLinear, capture.ColorProcessing);
            AssertSpinnakerNotLoaded();
        }

        [TestMethod]
        public void Deserialize_ConfigureOverride_RestoresSubclass()
        {
            // A saved subclass overriding the camera configuration loads without the Spinnaker SDK.
            var element = LoadWorkflowElement("ConfiguredCapture.bonsai");
            Assert.IsInstanceOfType(element, typeof(ConfiguredCapture));
            var capture = (ConfiguredCapture)element;
            Assert.AreEqual("12345678", capture.SerialNumber);
            Assert.AreEqual(ColorProcessingAlgorithm.Bilinear, capture.ColorProcessing);
            Assert.AreEqual(2.5, capture.Gain);
            AssertSpinnakerNotLoaded();
        }

        [TestMethod]
        public void GetProperties_ConfigureOverride_ResolvesWithoutSpinnaker()
        {
            // The properties of a subclass are described and read in plain C# without the Spinnaker SDK.
            var capture = new ConfiguredCapture { ColorProcessing = ColorProcessingAlgorithm.Bilinear, Gain = 2.5 };
            var properties = TypeDescriptor.GetProperties(capture);
            Assert.AreEqual(ColorProcessingAlgorithm.Bilinear, properties[nameof(SpinnakerCapture.ColorProcessing)].GetValue(capture));
            Assert.AreEqual(2.5, properties[nameof(ConfiguredCapture.Gain)].GetValue(capture));
            AssertSpinnakerNotLoaded();
        }
    }
}

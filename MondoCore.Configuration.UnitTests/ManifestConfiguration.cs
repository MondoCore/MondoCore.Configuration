using Bogus;
using Microsoft.Extensions.Configuration;
using Microsoft.VisualStudio.TestPlatform.CommunicationUtilities;
using MondoCore.Common;
using MondoCore.Configuration;
using Moq;
using System.ComponentModel.DataAnnotations;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using ValidationException = System.ComponentModel.DataAnnotations.ValidationException;

namespace MondoCore.Configuration.UnitTests
{
    [TestClass]
    public sealed class ManifestConfigurationTests
    {
        private readonly Mock<IConfiguration> _mockConfiguration = new();

        [TestMethod]
        [DataRow("partials.json")]
        public void ManifestConfiguration_get_partials(string fileName)
        {
            var manifest = LoadManifest(fileName);

            _mockConfiguration.SetupGet(x => x[It.Is<string>(s => s == "OTEL_BLAH")]).Returns("frank");
            _mockConfiguration.SetupGet(x => x[It.Is<string>(s => s == "OTEL_WHAT")]).Returns("frank");

            Assert.IsNotNull(manifest["OTEL_BLAH"]);
            Assert.IsNotNull(manifest["OTEL_WHAT"]);
        }

        #region Private

        private ManifestConfiguration LoadManifest(string fileName)
        { 
            var path = Assembly.GetCallingAssembly().Location.SubstringBefore("\\bin");
            
            using var strm = File.OpenRead(Path.Combine(path, "Samples\\" + fileName));

            return new ManifestConfiguration(_mockConfiguration.Object, new Manifest(strm));
        }

        #endregion
    }
}

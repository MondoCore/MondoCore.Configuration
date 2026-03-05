using Microsoft.Extensions.Configuration;
using Microsoft.VisualStudio.TestPlatform.CommunicationUtilities;
using MondoCore.Common;
using MondoCore.Configuration;
using Moq;
using System.ComponentModel.DataAnnotations;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text.Json;

namespace MondoCore.Configuration.UnitTests
{
    [TestClass]
    public sealed class CompiledConfigurationTests
    {
        private readonly Mock<IConfiguration> _mockConfiguration = new();

        [TestMethod]
        [DataRow("basic.json")]
        public void CompiledConfiguration_Validate(string fileName)
        {
            var manifest = LoadManifest(fileName);

            _mockConfiguration.SetupGet(x => x[It.Is<string>(s => s == "ServiceBusConnectionString")]).Returns("bobsyouruncle");
            _mockConfiguration.SetupGet(x => x[It.Is<string>(s => s == "MaxRetries")]).Returns("5");
            _mockConfiguration.SetupGet(x => x[It.Is<string>(s => s == "AllowExternal")]).Returns("true");

            manifest.Validate(_mockConfiguration.Object);
        }

        [TestMethod]
        [DataRow("basic.json")]
        public void CompiledConfiguration_Validate_fails(string fileName)
        {
            var manifest = LoadManifest(fileName);

            var ex = Assert.ThrowsException<ValidationException>(()=> manifest.Validate(_mockConfiguration.Object));

            Assert.AreEqual("ServiceBusConnectionString", ex.Data["EntryName"]);
        }

        [TestMethod]
        [DataRow("basic.json")]
        public void CompiledConfiguration_Validate_wrong_type_int(string fileName)
        {
            var manifest = LoadManifest(fileName);

            _mockConfiguration.SetupGet(x => x[It.Is<string>(s => s == "ServiceBusConnectionString")]).Returns("bobsyouruncle");
            _mockConfiguration.SetupGet(x => x[It.Is<string>(s => s == "MaxRetries")]).Returns("bob");
            _mockConfiguration.SetupGet(x => x[It.Is<string>(s => s == "AllowExternal")]).Returns("true");

            var ex = Assert.ThrowsException<ValidationException>(()=> manifest.Validate(_mockConfiguration.Object));

            Assert.IsTrue(ex.Message.Contains("is expected to be an integer but was not"));
        }

        [TestMethod]
        [DataRow("basic.json")]
        public void CompiledConfiguration_Validate_wrong_type_bool(string fileName)
        {
            var manifest = LoadManifest(fileName);

            _mockConfiguration.SetupGet(x => x[It.Is<string>(s => s == "ServiceBusConnectionString")]).Returns("bobsyouruncle");
            _mockConfiguration.SetupGet(x => x[It.Is<string>(s => s == "MaxRetries")]).Returns("5");
            _mockConfiguration.SetupGet(x => x[It.Is<string>(s => s == "AllowExternal")]).Returns("frank");

            var ex = Assert.ThrowsException<ValidationException>(()=> manifest.Validate(_mockConfiguration.Object));

            Assert.IsTrue(ex.Message.Contains("is expected to be a boolean value but was not"));
        }

        [TestMethod]
        [DataRow("not_required.json")]
        public void CompiledConfiguration_Validate_not_required(string fileName)
        {
            var manifest = LoadManifest(fileName);

            _mockConfiguration.SetupGet(x => x[It.Is<string>(s => s == "ServiceBusConnectionString")]).Returns("bobsyouruncle");
        }

        [TestMethod]
        [DataRow("basic.json", 1, "is expected to be greater than or equal to")]
        [DataRow("basic.json", 100, "is expected to be less than or equal to")]
        public void CompiledConfiguration_Validate_int_min_max_fails(string fileName, int val, string message)
        {
            var manifest = LoadManifest(fileName);

            _mockConfiguration.SetupGet(x => x[It.Is<string>(s => s == "ServiceBusConnectionString")]).Returns("bobsyouruncle");
            _mockConfiguration.SetupGet(x => x[It.Is<string>(s => s == "MaxRetries")]).Returns(val.ToString());
            _mockConfiguration.SetupGet(x => x[It.Is<string>(s => s == "AllowExternal")]).Returns("true");

            var ex = Assert.ThrowsException<ValidationException>(()=> manifest.Validate(_mockConfiguration.Object));

            Assert.IsTrue(ex.Message.Contains(message));
        }

        [TestMethod]
        [DataRow("decimal.json", 4.5d)]
        [DataRow("decimal.json", 6d)]
        public void CompiledConfiguration_Validate_decimal_min_max(string fileName, double val)
        {
            var manifest = LoadManifest(fileName);

            _mockConfiguration.SetupGet(x => x[It.Is<string>(s => s == "PaymentOverdue")]).Returns(val.ToString());

            manifest.Validate(_mockConfiguration.Object);
        }

        [TestMethod]
        [DataRow("decimal.json", "bobsyouruncle", "is expected to be a decimal value but was not")]
        [DataRow("decimal.json", "1.5", "is expected to be greater than or equal to")]
        [DataRow("decimal.json", "9.5", "is expected to be less than or equal to")]
        public void CompiledConfiguration_Validate_decimal_min_max_fails(string fileName, string val, string message)
        {
            var manifest = LoadManifest(fileName);

            _mockConfiguration.SetupGet(x => x[It.Is<string>(s => s == "PaymentOverdue")]).Returns(val);

            var ex = Assert.ThrowsException<ValidationException>(()=> manifest.Validate(_mockConfiguration.Object));

            Assert.IsTrue(ex.Message.Contains(message), $"Message was expected to contain '{message}' but was '{ex.Message}'");
        }

        [TestMethod]
        [DataRow("startswith.json", "franklin")]
        public void CompiledConfiguration_Validate_startsendswith(string fileName, string val)
        {
            var manifest = LoadManifest(fileName);

            _mockConfiguration.SetupGet(x => x[It.Is<string>(s => s == "ContactName")]).Returns(val);

            manifest.Validate(_mockConfiguration.Object);
        }

        [TestMethod]
        [DataRow("startswith.json", "sfranklin", "is expected to start with")]
        [DataRow("startswith.json", "franklinq", "is expected to end with")]
        [DataRow("startswith.json", "franqlin", "is expected to contain")]
        public void CompiledConfiguration_Validate_startsendswith_fails(string fileName, string val, string message)
        {
            var manifest = LoadManifest(fileName);

            _mockConfiguration.SetupGet(x => x[It.Is<string>(s => s == "ContactName")]).Returns(val);

            var ex = Assert.ThrowsException<ValidationException>(()=> manifest.Validate(_mockConfiguration.Object));

            Assert.IsTrue(ex.Message.Contains(message));
        }

        [TestMethod]
        [DataRow("oneof.json", "dev")]
        [DataRow("oneof.json", "test")]
        [DataRow("oneof.json", "stage")]
        [DataRow("oneof.json", "prod")]
        public void CompiledConfiguration_Validate_oneof(string fileName, string val)
        {
            var manifest = LoadManifest(fileName);

            _mockConfiguration.SetupGet(x => x[It.Is<string>(s => s == "Environment")]).Returns(val);
            _mockConfiguration.SetupGet(x => x[It.Is<string>(s => s == "MaxRetries")]).Returns("6");

            manifest.Validate(_mockConfiguration.Object);
        }

        [TestMethod]
        [DataRow("oneof.json", "joe")]
        [DataRow("oneof.json", "tests")]
        public void CompiledConfiguration_Validate_oneof_fails(string fileName, string val)
        {
            var manifest = LoadManifest(fileName);

            _mockConfiguration.SetupGet(x => x[It.Is<string>(s => s == "Environment")]).Returns(val);
            _mockConfiguration.SetupGet(x => x[It.Is<string>(s => s == "MaxRetries")]).Returns("8");

            var ex = Assert.ThrowsException<ValidationException>(()=> manifest.Validate(_mockConfiguration.Object));

            Assert.IsTrue(ex.Message.Contains("is expected to one of the value in a lookup list"));
        }

        [TestMethod]
        [DataRow("url.json", "https://bob.uncle.com")]
        public void CompiledConfiguration_Validate_url_startsendswith(string fileName, string val)
        {
            var manifest = LoadManifest(fileName);

            _mockConfiguration.SetupGet(x => x[It.Is<string>(s => s == "Website")]).Returns(val);

            manifest.Validate(_mockConfiguration.Object);
        }

        [TestMethod]
        [DataRow("url2.json", "ftps://bob.uncle.com", "is not a valid url")]
        [DataRow("url.json", "https://john.uncle.com", "is expected to start with")]
        [DataRow("url.json", "https://bob.uncle.net", "is expected to end with")]
        [DataRow("url.json", "https://bob.aunt.com", "is expected to contain")]
        public void CompiledConfiguration_Validate_url_startsendswith_fails(string fileName, string val, string message)
        {
            var manifest = LoadManifest(fileName);

            _mockConfiguration.SetupGet(x => x[It.Is<string>(s => s == "Website")]).Returns(val);

            var ex = Assert.ThrowsException<ValidationException>(()=> manifest.Validate(_mockConfiguration.Object));

            Assert.IsTrue(ex.Message.Contains(message));
        }

        [TestMethod]
        [DataRow("email.json", "bob.jones@flaxseed.com")]
        public void CompiledConfiguration_Validate_email_startsendswith(string fileName, string val)
        {
            var manifest = LoadManifest(fileName);

            _mockConfiguration.SetupGet(x => x[It.Is<string>(s => s == "Email")]).Returns(val);

            manifest.Validate(_mockConfiguration.Object);
        }

        [TestMethod]
        [DataRow("email2.json", "bob.jones", "is not a valid email")]
        [DataRow("email.json", "frank.jones@flaxseed.com", "is expected to start with")]
        [DataRow("email.json", "bob.jones@flaxseed.net", "is expected to end with")]
        [DataRow("email.json", "bob.anderson@flaxseed.com", "is expected to contain")]
        public void CompiledConfiguration_Validate_email_startsendswith_fails(string fileName, string val, string message)
        {
            var manifest = LoadManifest(fileName);

            _mockConfiguration.SetupGet(x => x[It.Is<string>(s => s == "Email")]).Returns(val);

            var ex = Assert.ThrowsException<ValidationException>(()=> manifest.Validate(_mockConfiguration.Object));

            Assert.IsTrue(ex.Message.Contains(message), $"Message was expected to contain '{message}' but was '{ex.Message}'");
        }


        [TestMethod]
        [DataRow("regex.json", "bob.jones@flaxseed.com")]
        public void CompiledConfiguration_Validate_regex(string fileName, string val)
        {
            var manifest = LoadManifest(fileName);

            _mockConfiguration.SetupGet(x => x[It.Is<string>(s => s == "Email")]).Returns(val);

            manifest.Validate(_mockConfiguration.Object);
        }

        [TestMethod]
        [DataRow("regex.json", "as45", "is expected to match a pattern but did not")]
        public void CompiledConfiguration_Validate_regex_fails(string fileName, string val, string message)
        {
            var manifest = LoadManifest(fileName);

            _mockConfiguration.SetupGet(x => x[It.Is<string>(s => s == "Email")]).Returns(val);

            var ex = Assert.ThrowsException<ValidationException>(()=> manifest.Validate(_mockConfiguration.Object));

            Assert.IsTrue(ex.Message.Contains(message));
        }

        #region Private

        private static MondoCore.Configuration.Compiled.CompiledConfiguration LoadManifest(string fileName)
        { 
            var path = Assembly.GetCallingAssembly().Location.SubstringBefore("\\bin");
            
            using var strm = File.OpenRead(Path.Combine(path, "Samples\\" + fileName));

            var config = JsonSerializer.Deserialize<MondoCore.Configuration.Configuration>(strm)!;

            return MondoCore.Configuration.Compiled.CompiledConfiguration.Compile(config);
        }

        #endregion
    }
}

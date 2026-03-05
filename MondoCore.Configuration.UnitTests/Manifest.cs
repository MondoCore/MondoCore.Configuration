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
    public sealed class ManifestTests
    {
        private readonly Mock<IConfiguration> _mockConfiguration = new();

        [TestMethod]
        [DataRow("basic.json")]
        public void Manifest_Validate(string fileName)
        {
            var manifest = LoadManifest(fileName);

            _mockConfiguration.SetupGet(x => x[It.Is<string>(s => s == "ServiceBusConnectionString")]).Returns("bobsyouruncle");
            _mockConfiguration.SetupGet(x => x[It.Is<string>(s => s == "MaxRetries")]).Returns("5");
            _mockConfiguration.SetupGet(x => x[It.Is<string>(s => s == "AllowExternal")]).Returns("true");

            manifest.Validate(_mockConfiguration.Object);
        }

        [TestMethod]
        [DataRow("missing_name.json")]
        public void Manifest_Validate_missing_name(string fileName)
        {
            var ex = Assert.ThrowsException<ArgumentException>(()=> LoadManifest(fileName));

            Assert.IsTrue(ex.Message.Contains("The configuration manifest entry name is required"), ex.Message);
        }

        [TestMethod]
        [DataRow("missing_type.json")]
        public void Manifest_Validate_missing_type(string fileName)
        {
            var ex = Assert.ThrowsException<ArgumentException>(()=> LoadManifest(fileName));

            Assert.IsTrue(ex.Message.Contains("The configuration manifest entry type is required"), ex.Message);
        }

        [TestMethod]
        [DataRow("basic.json")]
        public void Manifest_Validate_fails(string fileName)
        {
            var manifest = LoadManifest(fileName);

            var ex = Assert.ThrowsException<ValidationException>(()=> manifest.Validate(_mockConfiguration.Object));

            Assert.AreEqual("ServiceBusConnectionString", ex.Data["EntryName"]);
        }

        [TestMethod]
        [DataRow("basic.json")]
        public void Manifest_Validate_wrong_type(string fileName)
        {
            var manifest = LoadManifest(fileName);

            _mockConfiguration.SetupGet(x => x[It.Is<string>(s => s == "ServiceBusConnectionString")]).Returns("bobsyouruncle");
            _mockConfiguration.SetupGet(x => x[It.Is<string>(s => s == "MaxRetries")]).Returns("bob");

            var ex = Assert.ThrowsException<ValidationException>(()=> manifest.Validate(_mockConfiguration.Object));

            Assert.IsTrue(ex.Message.Contains("is expected to be an integer but was not"));
        }

        [TestMethod]
        [DataRow("not_required.json")]
        public void Manifest_Validate_not_required(string fileName)
        {
            var manifest = LoadManifest(fileName);

            _mockConfiguration.SetupGet(x => x[It.Is<string>(s => s == "ServiceBusConnectionString")]).Returns("bobsyouruncle");
        }

        [TestMethod]
        [DataRow("basic.json", 1, "is expected to be greater than or equal to")]
        [DataRow("basic.json", 100, "is expected to be less than or equal to")]
        public void Manifest_Validate_int_min_max_fails(string fileName, int val, string message)
        {
            var manifest = LoadManifest(fileName);

            _mockConfiguration.SetupGet(x => x[It.Is<string>(s => s == "ServiceBusConnectionString")]).Returns("bobsyouruncle");
            _mockConfiguration.SetupGet(x => x[It.Is<string>(s => s == "MaxRetries")]).Returns(val.ToString());

            var ex = Assert.ThrowsException<ValidationException>(()=> manifest.Validate(_mockConfiguration.Object));

            Assert.IsTrue(ex.Message.Contains(message));
        }

        [TestMethod]
        [DataRow("decimal.json", 4.5d)]
        [DataRow("decimal.json", 6d)]
        public void Manifest_Validate_decimal_min_max(string fileName, double val)
        {
            var manifest = LoadManifest(fileName);

            _mockConfiguration.SetupGet(x => x[It.Is<string>(s => s == "PaymentOverdue")]).Returns(val.ToString());

            manifest.Validate(_mockConfiguration.Object);
        }

        [TestMethod]
        [DataRow("decimal.json", "bobsyouruncle", "is expected to be a decimal value but was not")]
        [DataRow("decimal.json", "1.5", "is expected to be greater than or equal to")]
        [DataRow("decimal.json", "9.5", "is expected to be less than or equal to")]
        public void Manifest_Validate_decimal_min_max_fails(string fileName, string val, string message)
        {
            var manifest = LoadManifest(fileName);

            _mockConfiguration.SetupGet(x => x[It.Is<string>(s => s == "PaymentOverdue")]).Returns(val);

            var ex = Assert.ThrowsException<ValidationException>(()=> manifest.Validate(_mockConfiguration.Object));

            Assert.IsTrue(ex.Message.Contains(message));
        }

        [TestMethod]
        [DataRow("startswith.json", "franklin")]
        public void Manifest_Validate_startsendswith(string fileName, string val)
        {
            var manifest = LoadManifest(fileName);

            _mockConfiguration.SetupGet(x => x[It.Is<string>(s => s == "ContactName")]).Returns(val);

            manifest.Validate(_mockConfiguration.Object);
        }

        [TestMethod]
        [DataRow("not_required2.json")]
        public void Manifest_Validate_not_required2(string fileName)
        {
            var manifest = LoadManifest(fileName);

            manifest.Validate(_mockConfiguration.Object);
        }
        [TestMethod]
        [DataRow("not_required2.json")]
        public void Manifest_Validate_not_required_fails(string fileName)
        {
            var manifest = LoadManifest(fileName);

            _mockConfiguration.SetupGet(x => x[It.Is<string>(s => s == "MaxRetries")]).Returns("bob");

            Assert.ThrowsException<ValidationException>(()=> manifest.Validate(_mockConfiguration.Object));
        }

        [TestMethod]
        [DataRow("startswith.json", "sfranklin", "is expected to start with")]
        [DataRow("startswith.json", "franklinq", "is expected to end with")]
        [DataRow("startswith.json", "franqlin", "is expected to contain")]
        public void Manifest_Validate_startsendswith_fails(string fileName, string val, string message)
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
        public void Manifest_Validate_oneof(string fileName, string val)
        {
            var manifest = LoadManifest(fileName);

            _mockConfiguration.SetupGet(x => x[It.Is<string>(s => s == "Environment")]).Returns(val);
            _mockConfiguration.SetupGet(x => x[It.Is<string>(s => s == "MaxRetries")]).Returns("6");

            manifest.Validate(_mockConfiguration.Object);
        }

        [TestMethod]
        [DataRow("oneof.json", "joe")]
        [DataRow("oneof.json", "tests")]
        public void Manifest_Validate_oneof_fails(string fileName, string val)
        {
            var manifest = LoadManifest(fileName);

            _mockConfiguration.SetupGet(x => x[It.Is<string>(s => s == "Environment")]).Returns(val);
            _mockConfiguration.SetupGet(x => x[It.Is<string>(s => s == "MaxRetries")]).Returns("8");

            var ex = Assert.ThrowsException<ValidationException>(()=> manifest.Validate(_mockConfiguration.Object));

            Assert.IsTrue(ex.Message.Contains("is expected to one of the value in a lookup list"));
        }

        [TestMethod]
        [DataRow("url.json", "https://bob.uncle.com")]
        public void Manifest_Validate_url_startsendswith(string fileName, string val)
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
        public void Manifest_Validate_url_startsendswith_fails(string fileName, string val, string message)
        {
            var manifest = LoadManifest(fileName);

            _mockConfiguration.SetupGet(x => x[It.Is<string>(s => s == "Website")]).Returns(val);

            var ex = Assert.ThrowsException<ValidationException>(()=> manifest.Validate(_mockConfiguration.Object));

            Assert.IsTrue(ex.Message.Contains(message));
        }

        [TestMethod]
        [DataRow("email.json", "bob.jones@flaxseed.com")]
        public void Manifest_Validate_email_startsendswith(string fileName, string val)
        {
            var manifest = LoadManifest(fileName);

            _mockConfiguration.SetupGet(x => x[It.Is<string>(s => s == "Email")]).Returns(val);

            manifest.Validate(_mockConfiguration.Object);
        }

        [TestMethod]
        [DataRow("email2.json", "bob.jones@flaxseed.com")]
        [DataRow("email2.json", "1234567890123456789012345678901234567890123456789012345678901234@iana.org")]
        [DataRow("email2.json", "first.last@[IPv6:1111:2222:3333:4444:5555:6666:12.34.56.78]")]
        [DataRow("email2.json", "\"Abc@def\"@iana.org")]
        [DataRow("email2.json", "!def!xyz%abc@iana.org")]
        [DataRow("email2.json", "test@123.123.123.x123")]
        [DataRow("email2.json", "first.last@[IPv6:::]")]
        public void Manifest_Validate_email_fuzzy(string fileName, string val)
        {
            var manifest = LoadManifest(fileName);

            _mockConfiguration.SetupGet(x => x[It.Is<string>(s => s == "Email")]).Returns(val);

            manifest.Validate(_mockConfiguration.Object);
        }

        [TestMethod]
        [DataRow("email2.json", "bob.jonesijiostttdfjjiostttdfjjiostttdfjjiostttdfjjiostttdfjfoijsdhjdkelee@flaxseed.com")] // Username > 64
        public void Manifest_Validate_email_fuzzy_fails(string fileName, string val)
        {
            var manifest = LoadManifest(fileName);

            _mockConfiguration.SetupGet(x => x[It.Is<string>(s => s == "Email")]).Returns(val);

            var ex = Assert.ThrowsException<ValidationException>(()=> manifest.Validate(_mockConfiguration.Object));
        }

        [TestMethod]
        [DataRow("email2.json", "bob.jones", "is not a valid email")]
        [DataRow("email.json", "frank.jones@flaxseed.com", "is expected to start with")]
        [DataRow("email.json", "bob.jones@flaxseed.net", "is expected to end with")]
        [DataRow("email.json", "bob.anderson@flaxseed.com", "is expected to contain")]
        public void Manifest_Validate_email_startsendswith_fails(string fileName, string val, string message)
        {
            var manifest = LoadManifest(fileName);

            _mockConfiguration.SetupGet(x => x[It.Is<string>(s => s == "Email")]).Returns(val);

            var ex = Assert.ThrowsException<ValidationException>(()=> manifest.Validate(_mockConfiguration.Object));

            Assert.IsTrue(ex.Message.Contains(message));
        }


        [TestMethod]
        [DataRow("regex.json", "bob.jones@flaxseed.com")]
        public void Manifest_Validate_regex(string fileName, string val)
        {
            var manifest = LoadManifest(fileName);

            _mockConfiguration.SetupGet(x => x[It.Is<string>(s => s == "Email")]).Returns(val);

            manifest.Validate(_mockConfiguration.Object);
        }

        [TestMethod]
        [DataRow("regex.json", "as45", "is expected to match a pattern but did not")]
        public void Manifest_Validate_regex_fails(string fileName, string val, string message)
        {
            var manifest = LoadManifest(fileName);

            _mockConfiguration.SetupGet(x => x[It.Is<string>(s => s == "Email")]).Returns(val);

            var ex = Assert.ThrowsException<ValidationException>(()=> manifest.Validate(_mockConfiguration.Object));

            Assert.IsTrue(ex.Message.Contains(message));
        }

        [TestMethod]
        [DataRow(10)]
        [DataRow(50)]
        public void Manifest_Validate_generate(int numItems)
        {
            var sampleData = new Faker<Sample>().StrictMode(false)
                                                       .RuleFor(s => s.Email,   f=> f.Internet.Email(provider: "test.net"))
                                                       .RuleFor(s => s.Url,     f=> f.Internet.Url())
                                                       .Generate(numItems);

            // string entries
            var data = new Faker<Configuration.Entry>().StrictMode(false)
                                                       .RuleFor(s => s.Name,     f=> Guid.NewGuid().ToString())
                                                       .RuleFor(s => s.Type,     f=> "string")
                                                       .RuleFor(s => s.Required, f=> true)
                                                       .RuleFor(s => s.StartsWith, f=> "fred")
                                                       .RuleFor(s => s.EndsWith,   f=> "wilma")
                                                       .Generate(numItems);

            var config = new Configuration();

            foreach(var item in data)
            {
                config.Add(item);
                 _mockConfiguration.SetupGet(x => x[It.Is<string>(s => s == item.Name)]).Returns("fred" + Guid.NewGuid().ToString() + "wilma");
            }

            // int entries
            data = new Faker<Configuration.Entry>().StrictMode(false)
                                                       .RuleFor(s => s.Name,       f=> Guid.NewGuid().ToString())
                                                       .RuleFor(s => s.Type,       f=> "int")
                                                       .RuleFor(s => s.Required,   f=> true)
                                                       .Generate(numItems);

            var r = new Random();

            foreach (var item in data)
            {
                config.Add(item);
                 _mockConfiguration.SetupGet(x => x[It.Is<string>(s => s == item.Name)]).Returns(r.Next().ToString());
            }

            // decimal entries
            data = new Faker<Configuration.Entry>().StrictMode(false)
                                                       .RuleFor(s => s.Name,       f=> Guid.NewGuid().ToString())
                                                       .RuleFor(s => s.Type,       f=> "decimal")
                                                       .RuleFor(s => s.Required,   f=> true)
                                                       .Generate(numItems);

            r = new Random();

            foreach (var item in data)
            {
                config.Add(item);
                 _mockConfiguration.SetupGet(x => x[It.Is<string>(s => s == item.Name)]).Returns(((double)r.Next() / 100d).ToString());
            }

            // email entries
            data = new Faker<Configuration.Entry>().StrictMode(false)
                                                       .RuleFor(s => s.Name,       f=> Guid.NewGuid().ToString())
                                                       .RuleFor(s => s.Type,       f=> "email")
                                                       .RuleFor(s => s.Required,   f=> true)
                                                       .RuleFor(s => s.EndsWith,   f=> "test.net")
                                                       .Generate(numItems);

            var i = 0;

            foreach (var item in data)
            {
                config.Add(item);
                 _mockConfiguration.SetupGet(x => x[It.Is<string>(s => s == item.Name)]).Returns(sampleData[i++].Email);
            }

            // url entries
            data = new Faker<Configuration.Entry>().StrictMode(false)
                                                       .RuleFor(s => s.Name,       f=> Guid.NewGuid().ToString())
                                                       .RuleFor(s => s.Type,       f=> "url")
                                                       .RuleFor(s => s.Required,   f=> true)
                                                       .Generate(numItems);

            i = 0;

            foreach (var item in data)
            {
                config.Add(item);
                 _mockConfiguration.SetupGet(x => x[It.Is<string>(s => s == item.Name)]).Returns(sampleData[i++].Url);
            }

            var manifestJson = JsonSerializer.Serialize(config);
            using var strm = new MemoryStream(UTF8Encoding.Default.GetBytes(manifestJson));

            var manifest = new Manifest(strm);

            manifest.Validate(_mockConfiguration.Object);
        }

        #region Private

        private class Sample
        {
            public string Email { get; set; }
            public string Url { get; set; }
        }

        private static Manifest LoadManifest(string fileName)
        { 
            var path = Assembly.GetCallingAssembly().Location.SubstringBefore("\\bin");
            
            using var strm = File.OpenRead(Path.Combine(path, "Samples\\" + fileName));

            return new Manifest(strm);
        }

        #endregion
    }
}

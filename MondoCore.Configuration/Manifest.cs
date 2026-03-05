
using System.ComponentModel.DataAnnotations;
using System.Text.Json;

using Microsoft.Extensions.Configuration;

using MondoCore.Configuration.Compiled;

namespace MondoCore.Configuration
{
    /// <summary>
    /// A manifest is a JSON document that describes the configuration schema. It is used to validate the configuration values and to provide metadata for the configuration system.
    /// </summary>
    public class Manifest
    {
        private readonly CompiledConfiguration _compiledConfiguration;

        public Manifest(Stream source)
        {
            source.Seek(0, SeekOrigin.Begin);   

            var configuration = JsonSerializer.Deserialize<Configuration>(source)!;

            Validator.ValidateObject(configuration!, new ValidationContext(configuration!), true);

            _compiledConfiguration = CompiledConfiguration.Compile(configuration);
        }

        /// <summary>
        /// Validates the configuration values against the manifest.
        /// </summary>
        public void Validate(IConfiguration configuration)
        {
            _compiledConfiguration.Validate(configuration);
        }

        /// <summary>
        /// Ensures that the manifest contains an entry with the specified name. This is used to validate that the manifest contains the required entries.
        /// </summary>
        public bool EntryExists(string name)
        {
            return _compiledConfiguration.EntryExists(name);    
        }
    }
}

using Microsoft.Extensions.Configuration;
using MondoCore.Common;
using System.ComponentModel.DataAnnotations;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;

[assembly:InternalsVisibleTo("MondoCore.Configuration.UnitTests")]

namespace MondoCore.Configuration.Compiled
{
    /// <summary>
    /// Represents a compiled manifest of configuration entries. This class is responsible for compiling the configuration entries from the provided configuration and validating them against the defined rules.
    /// </summary>
    internal class CompiledConfiguration
    {
        private IDictionary<string, BaseEntry> _entries = new Dictionary<string, BaseEntry>();  

        public static CompiledConfiguration Compile(Configuration configuration)
        {
            var manifest = new CompiledConfiguration();

            foreach (var entry in configuration)
            {
                if(string.IsNullOrWhiteSpace(entry.Type))
                    throw new ArgumentException("The configuration manifest entry type is required").WithData(new { Name = entry.Name });

                switch (entry.Type) 
                {
                    case "int":
                        manifest._entries[entry.Name!] = new IntEntry(entry);
                        break;

                    case "decimal":
                        manifest._entries[entry.Name!] = new DecimalEntry(entry);
                        break;

                    case "string":
                        if(!string.IsNullOrWhiteSpace(entry.OneOf))
                            manifest._entries[entry.Name!] = new OneOfEntry(entry);
                        else
                            manifest._entries[entry.Name!] = new StringEntry(entry);

                        break;

                    case "bool":
                        manifest._entries[entry.Name!] = new BoolEntry(entry);
                        break;

                    case "regex":
                        manifest._entries[entry.Name!] = new RegexEntry(entry);
                        break;

                    case "url":
                        manifest._entries[entry.Name!] = new UrlEntry(entry);
                        break;

                    case "email":
                        manifest._entries[entry.Name!] = new EmailEntry(entry);
                        break;

                    default:
                        throw new ValidationException($"The configuration value '{entry.Name}' has an unsupported type of '{entry.Type}'.").WithData(new { EntryName = entry.Name, Type = entry.Type});

                }
            }

            return manifest;
        }

        /// <summary>
        /// Ensures that the manifest contains an entry with the specified name. This is used to validate that the manifest contains the required entries.
        /// </summary>
        public bool EntryExists(string name)
        {
            if(_entries.ContainsKey(name))
                return true;

            var partials = _entries.Values.Where(e => e.Name.EndsWith("*"));

            foreach(var partial in partials)
            {
                var prefix = partial.Name.SubstringBefore("*");

                if(name.StartsWith(prefix))
                    return true;
            }

            return false;
        }

        /// <summary>
        /// Validates the configuration values against the manifest. This method should be called after the configuration values have been loaded and before they are used. It should throw an exception if the configuration values are invalid.
        /// </summary>
        public void Validate(IConfiguration configuration)
        {
            foreach (var entry in _entries.Values)
            {
                var value = configuration[entry.Name];

                entry.Validate(value);
            }
        }

    }
}

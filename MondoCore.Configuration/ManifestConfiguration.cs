
using System.ComponentModel.DataAnnotations;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Primitives;

using MondoCore.Common;

namespace MondoCore.Configuration
{
    /// <summary>
    /// An implementation of the IConfiguration interface that validates the requests agains the manifest.
    /// </summary>
    public class ManifestConfiguration(IConfiguration source, Manifest manifest) : IConfiguration
    {
        #region IConfiguration

        public string? this[string key] 
        { 
            get  
            {   
                if(!manifest.EntryExists(key))
                    throw new ValidationException($"The configuration entry '{key}' is not defined in the manifest.").WithData(new { EntryName = key });    

                return source[key];
            }

            set 
            { 
                // Do nothing
            }
        }

        public IEnumerable<IConfigurationSection> GetChildren()
        {
            return source.GetChildren();
        }

        public IChangeToken GetReloadToken()
        {
            return source.GetReloadToken();
        }

        public IConfigurationSection GetSection(string key)
        {
            return source.GetSection(key);
        }

        #endregion
    }
}

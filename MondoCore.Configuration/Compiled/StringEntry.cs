/****************************************************************************
 *                                                                           
 *    The MondoCore Libraries  	                                             
 *                                                                           
 *      Namespace: MondoCore.Configuration.Compiled	                                         
 *           File: Stringthis.cs                                                 
 *      Class(es): StringEntry                 
 *        Purpose: Base text based configuration entry for compiled configuration.                                  
 *                                                                           
 *  Original Author: Jim Lightfoot                                           
 *    Creation Date: 2 Mar 2026                                           
 *                                                                           
 *   Copyright (c) 2026 - Jim Lightfoot, All rights reserved            
 *                                                                           
 *  Licensed under the MIT license:                                          
 *    http://www.opensource.org/licenses/mit-license.php                     
 *                                                                           
 ****************************************************************************/

using Microsoft.Extensions.Configuration;
using MondoCore.Common;
using System.ComponentModel.DataAnnotations;
using static MondoCore.Configuration.Configuration;

namespace MondoCore.Configuration.Compiled
{
    /*************************************************************************/
    /*************************************************************************/
    internal class StringEntry : BaseEntry
    {
        /*************************************************************************/
        internal StringEntry(Configuration.Entry entry) : base(entry)
        {
            this.StartsWith  = entry.StartsWith;
            this.EndsWith    = entry.EndsWith;
            this.Contains    = entry.Contains;
        }

        /*************************************************************************/
        public string? StartsWith { get; set; }
        public string? EndsWith   { get; set; }
        public string? Contains   { get; set; }

        /*************************************************************************/
        internal override void Validate(string? value)
        {
            base.Validate(value);

            if(!this.Required && string.IsNullOrWhiteSpace(value))
                return;

            if(this.StartsWith != null && !value!.StartsWith(this.StartsWith!))
            {
                throw new ValidationException($"The configuration value '{this.Name}' is expected to start with '{this.StartsWith}' but was '{value}'.").WithData(new { EntryName = this.Name, Value = value, StartsWith = this.StartsWith});
            }

            if(this.EndsWith != null && !value!.EndsWith(this.EndsWith!))
            {
                throw new ValidationException($"The configuration value '{this.Name}' is expected to end with '{this.StartsWith}' but was '{value}'.").WithData(new { EntryName = this.Name, Value = value, StartsWith = this.StartsWith});
            }

            if(this.Contains != null && !value!.Contains(this.Contains!))
            {
                throw new ValidationException($"The configuration value '{this.Name}' is expected to contain '{this.StartsWith}' but was '{value}'.").WithData(new { EntryName = this.Name, Value = value, StartsWith = this.StartsWith});
            }
        }
    }
}

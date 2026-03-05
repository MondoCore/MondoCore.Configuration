/****************************************************************************
 *                                                                           
 *    The MondoCore Libraries  	                                             
 *                                                                           
 *      Namespace: MondoCore.Configuration.Compiled	                                         
 *           File: OneOfEntry.cs                                                 
 *      Class(es): OneOfEntry                 
 *        Purpose: Configuration entry that validates against a lookup list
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
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using static MondoCore.Configuration.Configuration;

namespace MondoCore.Configuration.Compiled
{
    /*************************************************************************/
    /*************************************************************************/
    internal class OneOfEntry : BaseEntry
    {
        /*************************************************************************/
        internal OneOfEntry(Configuration.Entry entry) : base(entry)
        {
            this.LookupList = entry.OneOf!.Split(',').Select(s => s.Trim()).ToDictionary((k)=> k, (v)=> v);
            this.OneOf = entry.OneOf;
        }

        /*************************************************************************/
        private IDictionary<string, string> LookupList { get; }
        private string OneOf { get; }

        /*************************************************************************/
        internal override void Validate(string? value)
        {
            base.Validate(value);

            if(!this.Required && string.IsNullOrWhiteSpace(value))
                return;

            if(!LookupList.ContainsKey(value!))
                throw new ValidationException($"The configuration value '{this.Name}' is expected to one of the value in a lookup list: '{this.OneOf}' but was '{value}'.").WithData(new { EntryName = this.Name, Value = value, OneOf = this.OneOf});
        }
    }
}

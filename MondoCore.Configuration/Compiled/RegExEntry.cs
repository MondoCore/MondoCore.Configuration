/****************************************************************************
 *                                                                           
 *    The MondoCore Libraries  	                                             
 *                                                                           
 *      Namespace: MondoCore.Configuration.Compiled	                                         
 *           File: RegexEntry.cs                                                 
 *      Class(es): RegexEntry                 
 *        Purpose: A configuration entry that matches against a regex expression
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

using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

using Microsoft.Extensions.Configuration;

using MondoCore.Common;

namespace MondoCore.Configuration.Compiled
{
    /*************************************************************************/
    /*************************************************************************/
    internal class RegexEntry : StringEntry
    {
        /*************************************************************************/
        internal RegexEntry(Configuration.Entry entry) : base(entry)
        {
            this.Regex = new Regex(entry.Pattern!, RegexOptions.Compiled);
            this.Message = "is expected to match a pattern but did not";
        }

        /*************************************************************************/
        internal protected RegexEntry(Configuration.Entry entry, string pattern, string message) : base(entry)
        {
            this.Regex = new Regex(pattern, RegexOptions.Compiled | RegexOptions.IgnoreCase);
            this.Message = message;
        }

        /*************************************************************************/
        private Regex   Regex   { get; init; }
        private string? Message { get; init; }

        /*************************************************************************/
        internal override void Validate(string? value)
        {
            base.Validate(value);

            if(!this.Required && string.IsNullOrWhiteSpace(value))
                return;

            if(!this.Regex.IsMatch(value!))
            {
                var msg = this.Message ?? "is expected to match a pattern but did not";

                throw new ValidationException($"The configuration value '{this.Name}' {msg}.").WithData(new { EntryName = this.Name, Value = value});
            }
        }
    }
}

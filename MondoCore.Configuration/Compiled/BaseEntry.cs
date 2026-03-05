/****************************************************************************
 *                                                                           
 *    The MondoCore Libraries  	                                             
 *                                                                           
 *      Namespace: MondoCore.Configuration.Compiled	                                         
 *           File: BaseEntry.cs                                                 
 *      Class(es): BaseEntry                 
 *        Purpose: Base configuration entry for compiled configuration.                                  
 *                                                                           
 *  Original Author: Jim Lightfoot                                           
 *    Creation Date: 1 Mar 2026                                           
 *                                                                           
 *   Copyright (c) 2026 - Jim Lightfoot, All rights reserved            
 *                                                                           
 *  Licensed under the MIT license:                                          
 *    http://www.opensource.org/licenses/mit-license.php                     
 *                                                                           
 ****************************************************************************/

using System.ComponentModel.DataAnnotations;

using Microsoft.Extensions.Configuration;

using MondoCore.Common;

namespace MondoCore.Configuration.Compiled
{
    /*************************************************************************/
    /*************************************************************************/
    internal abstract class BaseEntry
    {
        public string Name      { get; private init; } = "";
        public bool   Required  { get; private init; }

        /*************************************************************************/
        internal BaseEntry(Configuration.Entry entry)
        {
            this.Name     = string.IsNullOrWhiteSpace(entry.Name) ? throw new ArgumentException("The configuration manifest entry name is required") : entry.Name;
            this.Required = entry.Required;
        }

        /*************************************************************************/
        internal virtual void Validate(string? value)
        {
            if(this.Required && string.IsNullOrWhiteSpace(value))
                throw new ValidationException($"The app setting '{this.Name}' is required but is not configured.").WithData(new { EntryName = this.Name});
        }
    }
}

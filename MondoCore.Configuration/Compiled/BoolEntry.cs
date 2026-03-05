/****************************************************************************
 *                                                                           
 *    The MondoCore Libraries  	                                             
 *                                                                           
 *      Namespace: MondoCore.Configuration.Compiled	                                         
 *           File: BoolEntry.cs                                                 
 *      Class(es): BoolEntry                 
 *        Purpose: Base boolean based configuration entry for compiled configuration.                                  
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

using Microsoft.Extensions.Configuration;
using MondoCore.Common;
using System.ComponentModel.DataAnnotations;
using static MondoCore.Configuration.Configuration;

namespace MondoCore.Configuration.Compiled
{
    /*************************************************************************/
    /*************************************************************************/
    internal class BoolEntry : BaseEntry
    {
        /*************************************************************************/
        internal BoolEntry(Configuration.Entry entry) : base(entry!)
        {
        }

        /*************************************************************************/
        internal override void Validate(string? value)
        {
            base.Validate(value);

            if(this.Required || !string.IsNullOrWhiteSpace(value))
            { 
                if(!bool.TryParse(value, out bool _))
                {
                    throw new ValidationException($"The app setting '{this.Name}' is expected to be a boolean value but was not.").WithData(new { EntryName = this.Name, Value = value});
                }
            }
        }
    }
}

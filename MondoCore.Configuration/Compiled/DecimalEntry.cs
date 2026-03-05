/****************************************************************************
 *                                                                           
 *    The MondoCore Libraries  	                                             
 *                                                                           
 *      Namespace: MondoCore.Configuration.Compiled	                                         
 *           File: DecimalEntry.cs                                                 
 *      Class(es): IntEntry                 
 *        Purpose: Base decimal based configuration entry for compiled configuration.                                  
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
    internal class DecimalEntry : BaseEntry
    {
        /*************************************************************************/
        internal DecimalEntry(Configuration.Entry entry) : base(entry!)
        {
            if(entry.Min.HasValue)
                this.Min = entry.Min.Value;

            if(entry.Max.HasValue)
                this.Max = entry.Max.Value;
        }

        public double? Min { get; set; }
        public double? Max { get; set; }

        /*************************************************************************/
        internal override void Validate(string? value)
        {
            base.Validate(value);

            if(!this.Required && string.IsNullOrWhiteSpace(value))
                return;

            if(!double.TryParse(value, out double dValue))
            {
                throw new ValidationException($"The app setting '{this.Name}' is expected to be a decimal value but was not.").WithData(new { EntryName = this.Name, Value = value});
            }

            if(this.Min.HasValue && dValue < this.Min.Value)
            {
                throw new ValidationException($"The The app setting '{this.Name}' is expected to be greater than or equal to {this.Min.Value} but was {dValue}.").WithData(new { EntryName = this.Name, Value = dValue, Min = this.Min.Value});
            }   

            if(this.Max.HasValue && dValue > this.Max.Value)
            {
                throw new ValidationException($"The The app setting '{this.Name}' is expected to be less than or equal to {this.Max.Value} but was {dValue}.").WithData(new { EntryName = this.Name, Value = dValue, Max = this.Max.Value});
            }  
        }
    }
}

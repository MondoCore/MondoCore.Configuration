/****************************************************************************
 *                                                                           
 *    The MondoCore Libraries  	                                             
 *                                                                           
 *      Namespace: MondoCore.Configuration.Compiled	                                         
 *           File: IntEntry.cs                                                 
 *      Class(es): IntEntry                 
 *        Purpose: Base integer based configuration entry for compiled configuration.                                  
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
    internal class IntEntry : BaseEntry
    {
        /*************************************************************************/
        internal IntEntry(Configuration.Entry entry) : base(entry!)
        {
            if(entry.Min.HasValue)
            {
                this.Min = (int)double.Floor(entry.Min.Value);

                if((double)this.Min != entry.Min)
                    throw new ArgumentOutOfRangeException($"The minimum value for the manifest configuration entry '{this.Name}' should be an integer").WithData(new { EntryName = entry.Name, Min = entry.Min.Value});
            }

            if(entry.Max.HasValue)
            {
                this.Max = (int)double.Floor(entry.Max.Value);

                if((double)this.Max != entry.Max)
                    throw new ArgumentOutOfRangeException($"The maximum value for the manifest configuration entry '{this.Name}' should be an integer.").WithData(new { EntryName = entry.Name, Max = entry.Max.Value});
            }
        }

        /*************************************************************************/
        public int? Min { get; set; }
        public int? Max { get; set; }

        /*************************************************************************/
        internal override void Validate(string? value)
        {
            base.Validate(value);

            if(!this.Required && string.IsNullOrWhiteSpace(value))
                return;

            if(!int.TryParse(value, out int intValue))
            {
                throw new ValidationException($"The app setting '{this.Name}' is expected to be an integer but was not.").WithData(new { EntryName = this.Name, Value = value});
            }

            if(this.Min.HasValue && intValue < this.Min.Value)
            {
                throw new ValidationException($"The The app setting '{this.Name}' is expected to be greater than or equal to {this.Min.Value} but was {intValue}.").WithData(new { EntryName = this.Name, Value = intValue, Min = this.Min.Value});
            }   

            if(this.Max.HasValue && intValue > this.Max.Value)
            {
                throw new ValidationException($"The The app setting '{this.Name}' is expected to be less than or equal to {this.Max.Value} but was {intValue}.").WithData(new { EntryName = this.Name, Value = intValue, Max = this.Max.Value});
            }  
        }
    }
}

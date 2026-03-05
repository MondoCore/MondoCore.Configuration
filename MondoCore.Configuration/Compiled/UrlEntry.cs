/****************************************************************************
 *                                                                           
 *    The MondoCore Libraries  	                                             
 *                                                                           
 *      Namespace: MondoCore.Configuration.Compiled	                                         
 *           File: UrlEntry.cs                                                 
 *      Class(es): UrlEntry                 
 *        Purpose: Config entry to ensure a valid url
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

namespace MondoCore.Configuration.Compiled
{
    /*************************************************************************/
    /*************************************************************************/
    internal class UrlEntry : RegexEntry
    {
        /*************************************************************************/
        internal UrlEntry(Configuration.Entry entry) 
                 : base(entry, 
                        @"^https?:\/\/(?:(?:[A-Za-z0-9\-]+\.)+[A-Za-z]{2,63}|localhost)(?::\d{1,5})?(?:\/\S*)?$", 
                        "is not a valid url")
        {
        }
    }
}

using BingusNametagsPlusPlus.Utilities;
using ExitGames.Client.Photon;
using Photon.Realtime;
using System;

namespace BingusNametagsPlusPlus;

public static class Extensions
{
    public static void Report(this Exception ex) => LogManager.LogException(ex);

    /*
        MIT License

        Copyright (c) 2026 Gorilla Tag Modding Hub

        Permission is hereby granted, free of charge, to any person obtaining a copy
        of this software and associated documentation files (the "Software"), to deal
        in the Software without restriction, including without limitation the rights
        to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
        copies of the Software, and to permit persons to whom the Software is
        furnished to do so, subject to the following conditions:

        The above copyright notice and this permission notice shall be included in all
        copies or substantial portions of the Software.

        THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
        IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
        FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
        AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
        LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
        OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
        SOFTWARE.
    */
    public static RaiseEventOptions ExtractOptions(this EventData ev)
    {
        RaiseEventOptions options = new RaiseEventOptions();

        if (ev.Parameters.ContainsKey(247) && ev.Parameters[247] is EventCaching eventCaching)
            options.CachingOption = eventCaching;

        if (ev.Parameters.ContainsKey(252) && ev.Parameters[252] is int[] targetActors)
            options.TargetActors = targetActors;

        if (ev.Parameters.ContainsKey(240) && ev.Parameters[240] is byte interestGroup)
            options.InterestGroup = interestGroup;

        if (ev.Parameters.ContainsKey(246) && ev.Parameters[246] is ReceiverGroup receivers)
            options.Receivers = receivers;

        if (ev.Parameters.ContainsKey(234) && ev.Parameters[234] is byte flags)
            options.Flags = new WebFlags(flags);

        return options;
    }
}
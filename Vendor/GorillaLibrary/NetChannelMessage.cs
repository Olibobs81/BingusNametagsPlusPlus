using System;
using System.Linq;

namespace BingusNametagsPlusPlus.Vendor.GL;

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

/// <summary>
/// A message sent using a NetChannel.
/// </summary>
public class NetChannelMessage
{
    /// <summary>
    /// The channel that the message was sent on.
    /// </summary>
    public string ChannelName;

    /// <summary>
    /// The type of message that was sent over the channel.
    /// </summary>
    public ChannelMessageType MessageType;

    /// <summary>
    /// An array of players who received the message.
    /// </summary>
    public NetPlayer[] Targets;

    /// <summary>
    /// The player who sent the message.
    /// </summary>
    public NetPlayer Sender;

    /// <summary>
    /// The data that was sent over the network.
    /// </summary>
    public object Data;

    /// <summary>
    /// Attempts to convert the message data into T, and returns if it was successful.
    /// </summary>
    /// <typeparam name="T">The type to convert to.</typeparam>
    /// <param name="data">The output parameter to set. This will be the default value if conversion fails.</param>
    /// <returns>true if conversion is successful, otherwise false.</returns>
    public bool TryGetValue<T>(out T data)
    {
        if (Data is not T askingData)
        {
            data = default;
            return false;
        }

        data = askingData;
        return true;
    }

    internal static bool TryCreate(object[] data, int sendingActorNumber, int[] messageTargets, out NetChannelMessage message)
    {
        if (data[0] is not string channelName ||
            data[1] is not int messageTypeValue)
        {
            message = null;
            return false;
        }

        ChannelMessageType messageType = (ChannelMessageType)messageTypeValue;

        if (!Enum.IsDefined(typeof(ChannelMessageType), messageType))
        {
            message = null;
            return false;
        }

        NetPlayer sender = NetworkSystem.Instance.AllNetPlayers
            .FirstOrDefault(n => sendingActorNumber == n.ActorNumber);

        if (sender is null)
        {
            message = null;
            return false;
        }

        message = new()
        {
            ChannelName = channelName,
            MessageType = messageType,
            Targets = [.. NetworkSystem.Instance.AllNetPlayers.Where(n => messageTargets.Contains(n.ActorNumber))],
            Sender = sender,
            Data = data[3],
        };

        return true;
    }

    private NetChannelMessage() { }
}

/// <summary>
/// The type of channel message.
/// </summary>
public enum ChannelMessageType
{
    /// <summary>
    /// The message was sent to all players in the lobby.
    /// </summary>
    Broadcast = 0,

    /// <summary>
    /// The message was sent to a list of users.
    /// </summary>
    Multicast = 1,

    /// <summary>
    /// The message was sent to a single user.
    /// </summary>
    Unicast = 2
}
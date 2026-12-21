using System;
using System.Collections.Generic;
using System.Linq;
using ExitGames.Client.Photon;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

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
/// Channels can send and receive data across the network.
/// </summary>
public sealed class NetChannel : IDisposable
{
    /// <summary>
    /// The name of the channel.
    /// </summary>
    public string Name;

    /// <summary>
    /// A channel message delegate type.
    /// </summary>
    /// <param name="message">The message that was received.</param>
    public delegate void NetChannelMessageHandler(NetChannelMessage message);

    /// <summary>
    /// Action called when the channel receives a message.
    /// </summary>
    public NetChannelMessageHandler OnReceivedMessage = (_) => { };

    /// <summary>
    /// Send an object on the channel to a player.
    /// </summary>
    /// <param name="data">The object to send.</param>
    /// <param name="targetPlayer">The player that should receive the object.</param>
    /// <exception cref="ArgumentNullException">channel or targetPlayer is null.</exception>
    /// <exception cref="Exception">Most likely thrown if not connected to a room.</exception>
    public void SendMessage(object data, NetPlayer targetPlayer)
    {
        if (targetPlayer == null)
            throw new ArgumentNullException(nameof(targetPlayer));

        if (!NetworkSystem.Instance.InRoom)
            throw new Exception("You are not connected to a room.");

        int[] targetActorNumbers = [targetPlayer.ActorNumber];
        object[] sendData = [Name, (int)ChannelMessageType.Unicast, data];

        RaiseEventOptions raiseEventOptions = new()
        {
            TargetActors = targetActorNumbers
        };

        PhotonNetwork.RaiseEvent(0x47, sendData, raiseEventOptions, SendOptions.SendReliable);
    }

    /// <summary>
    /// Send an object on the channel to players.
    /// </summary>
    /// <param name="data">The object to send.</param>
    /// <param name="targetPlayers">The players that should receive the object.</param>
    /// <exception cref="ArgumentNullException">channel or targetPlayer is null.</exception>
    /// <exception cref="Exception">Most likely thrown if not connected to a room.</exception>
    public void SendMessage(object data, IEnumerable<NetPlayer> targetPlayers)
    {
        if (targetPlayers == null)
            throw new ArgumentNullException(nameof(targetPlayers));

        NetPlayer[] players = targetPlayers.ToArray();

        if (players.Any(n => n is null))
            throw new ArgumentNullException(nameof(targetPlayers));

        if (!NetworkSystem.Instance.InRoom)
            throw new Exception("You are not connected to a room.");

        int[] targetActorNumbers = [.. players.Select(player => player.ActorNumber)];
        object[] sendData = [Name, (int)ChannelMessageType.Multicast, data];

        RaiseEventOptions raiseEventOptions = new()
        {
            TargetActors = targetActorNumbers
        };

        PhotonNetwork.RaiseEvent(0x47, sendData, raiseEventOptions, SendOptions.SendReliable);
    }

    /// <summary>
    /// Send an object on the channel to all players in the room.
    /// </summary>
    /// <param name="data">The object to send.</param>
    /// <param name="sendSelf">Send the message to yourself</param>
    /// <exception cref="ArgumentNullException">channel or targetPlayer is null.</exception>
    /// <exception cref="Exception">Most likely thrown if not connected to a room.</exception>
    public void SendMessage(object data, bool sendSelf = false)
    {
        if (!NetworkSystem.Instance.InRoom)
            throw new Exception("You are not connected to a room.");

        int[] targetActorNumbers = [.. NetworkSystem.Instance.PlayerListOthers.Select(player => player.ActorNumber)];
        object[] sendData = [Name, (int)ChannelMessageType.Broadcast, data];

        RaiseEventOptions raiseEventOptions = new()
        {
            TargetActors = targetActorNumbers
        };

        PhotonNetwork.RaiseEvent(0x47, sendData, raiseEventOptions, SendOptions.SendReliable);

        if (!sendSelf)
            return;

        OnRaiseEvent(0x47, sendData, targetActorNumbers, NetworkSystem.Instance.LocalPlayer.ActorNumber);
    }

    /// <inheritdoc cref="NetChannel"/>
    /// <param name="channelName">The name of the channel.</param>
    public NetChannel(string channelName)
    {
        Name = channelName;

        PhotonNetwork.NetworkingClient.EventReceived += RaiseEventReceived;
    }

    private void RaiseEventReceived(EventData ev)
    {
        OnRaiseEvent(ev.Code, ev.CustomData, ev.ExtractOptions().TargetActors, ev.Sender);
    }

    private void OnRaiseEvent(byte eventCode, object data, int[] targetActors, int callingActor)
    {
        if (eventCode != 0x47)
            return;

        if (data is not object[] channelData || channelData.Length != 4)
            return;

        if (channelData[0] is not string channel || channel != Name)
            return;

        if (!NetChannelMessage.TryCreate(channelData, callingActor, targetActors, out NetChannelMessage message))
            return;

        try { OnReceivedMessage?.Invoke(message); }
        catch (Exception ex)
        {
            Debug.Log(ex);
        }
    }

    /// <inheritdoc cref="IDisposable.Dispose"/>
    public void Dispose()
    {
        PhotonNetwork.NetworkingClient.EventReceived -= RaiseEventReceived;
    }
}
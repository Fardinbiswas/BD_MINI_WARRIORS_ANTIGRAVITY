using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using BDMiniWarriors.Core;
using BDMiniWarriors.Domain.Multiplayer;
using UnityEngine;

namespace BDMiniWarriors.Multiplayer
{
    /// <summary>
    /// Best-effort local Wi-Fi / hotspot UDP beacon discovery.
    /// Android OEMs can block broadcast/multicast, so manual IP:port fallback is always kept active.
    /// </summary>
    public sealed class LanDiscoveryService : IDisposable
    {
        private UdpClient _broadcastClient;
        private UdpClient _listenClient;
        private readonly Dictionary<string, LanDiscoveryBeacon> _discovered = new Dictionary<string, LanDiscoveryBeacon>();
        private readonly Dictionary<string, float> _lastSeen = new Dictionary<string, float>();

        public IEnumerable<LanDiscoveryBeacon> DiscoveredRooms { get { return _discovered.Values; } }

        public bool TryStartAdvertising(ushort discoveryPort = GameplayConstants.DefaultDiscoveryPort)
        {
            Stop();
            try
            {
                _broadcastClient = new UdpClient();
                _broadcastClient.EnableBroadcast = true;
                return true;
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[BDMW Discovery] Broadcast unavailable on this device (manual IP fallback active): " + ex.Message);
                return false;
            }
        }

        public void SendBeacon(LanDiscoveryBeacon beacon, ushort discoveryPort = GameplayConstants.DefaultDiscoveryPort)
        {
            if (_broadcastClient == null || beacon == null) return;
            try
            {
                byte[] payload = beacon.Serialize();
                IPEndPoint ep = new IPEndPoint(IPAddress.Broadcast, discoveryPort);
                _broadcastClient.Send(payload, payload.Length, ep);
            }
            catch
            {
                // Silent fallback: Android hotspot/OEM may refuse UDP broadcast.
            }
        }

        public bool TryStartListening(ushort discoveryPort = GameplayConstants.DefaultDiscoveryPort)
        {
            Stop();
            try
            {
                _listenClient = new UdpClient();
                _listenClient.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
                _listenClient.Client.Bind(new IPEndPoint(IPAddress.Any, discoveryPort));
                _listenClient.EnableBroadcast = true;
                return true;
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[BDMW Discovery] Listen unavailable (use manual IP:port): " + ex.Message);
                return false;
            }
        }

        public void PollIncoming(float nowSeconds)
        {
            if (_listenClient == null) return;
            try
            {
                while (_listenClient.Available > 0)
                {
                    IPEndPoint remote = new IPEndPoint(IPAddress.Any, 0);
                    byte[] data = _listenClient.Receive(ref remote);
                    LanDiscoveryBeacon beacon;
                    if (!LanDiscoveryBeacon.TryDeserialize(data, data.Length, out beacon)) continue;
                    if (beacon.ProtocolVersion != GameplayConstants.ProtocolVersion) continue;

                    if (string.IsNullOrEmpty(beacon.HostIp) || beacon.HostIp == "0.0.0.0")
                    {
                        beacon.HostIp = remote.Address.ToString();
                    }
                    string key = beacon.HostIp + ":" + beacon.HostPort;
                    _discovered[key] = beacon;
                    _lastSeen[key] = nowSeconds;
                }
            }
            catch
            {
                // Ignore transient socket receive interruptions on Android Wi-Fi changes.
            }

            List<string> stale = null;
            foreach (KeyValuePair<string, float> kv in _lastSeen)
            {
                if (nowSeconds - kv.Value > 5.0f)
                {
                    if (stale == null) stale = new List<string>();
                    stale.Add(kv.Key);
                }
            }
            if (stale != null)
            {
                for (int i = 0; i < stale.Count; i++)
                {
                    _discovered.Remove(stale[i]);
                    _lastSeen.Remove(stale[i]);
                }
            }
        }

        public static string GetBestLocalIpv4()
        {
            try
            {
                IPHostEntry host = Dns.GetHostEntry(Dns.GetHostName());
                for (int i = 0; i < host.AddressList.Length; i++)
                {
                    IPAddress ip = host.AddressList[i];
                    if (ip.AddressFamily == AddressFamily.InterNetwork && !IPAddress.IsLoopback(ip))
                    {
                        return ip.ToString();
                    }
                }
            }
            catch { }
            return "127.0.0.1";
        }

        public void Stop()
        {
            if (_broadcastClient != null)
            {
                try { _broadcastClient.Close(); } catch { }
                _broadcastClient = null;
            }
            if (_listenClient != null)
            {
                try { _listenClient.Close(); } catch { }
                _listenClient = null;
            }
        }

        public void Dispose()
        {
            Stop();
        }
    }
}

using System;
using Mirror;
using NodeAgent.Logger;
using UnityEngine;

namespace LostIsland.Network
{
    public class NetworkBootstrap : MonoBehaviour
    {

        #region Lifecycle

        [SerializeField] private int physicsHz = 30;
        [SerializeField] private int serverTargetFrameRate = 60;
        [SerializeField] private ushort defaultPort = 7777;

        private void Awake()
        {
            Time.fixedDeltaTime = 1f / physicsHz;
        }

        private async void Start()
        {
            bool runAsServer = Application.isBatchMode || TryGetArg("-server", out string value);
            if (!runAsServer) return;
            if (NetworkServer.active) return;

            Application.targetFrameRate = serverTargetFrameRate;
            NodeLogger.InstallUnityLogForwarder();

            NetworkServer.OnConnectedEvent += OnClientConnected;
            NetworkServer.OnDisconnectedEvent += OnClientDisconnected;

            if (TryGetArg("-gamePort", out string gamePortStr) && ushort.TryParse(gamePortStr, out ushort gamePort))
            {
                if (Transport.active is PortTransport portTransport)
                {
                    portTransport.Port = gamePort;
                }
            }

            if (NetworkManager.singleton != null)
            {
                NetworkManager.singleton.StartServer();
            }
            else
            {
                Debug.LogError("[LostIsland] NetworkManager.singleton bulunamadı!");
            }

            if (TryGetArg("-instanceId", out string instanceId))
            {
                NodeClient.InstanceId = instanceId;
            }
            if (TryGetArg("-ipcPort", out string ipcPortStr) && ushort.TryParse(ipcPortStr, out ushort ipcPort))
            {
                bool connected = await NodeClient.ConnectAsync(ipcPort);
                if (connected)
                {
                    NodeLogger.Log(NodeLogger.LogLevel.INFO, "[LostIsland] Dedicated server started and connected to NodeAgent.");
                }
            }
        }

        private void OnDestroy()
        {
            NetworkServer.OnConnectedEvent -= OnClientConnected;
            NetworkServer.OnDisconnectedEvent -= OnClientDisconnected;
        }

        #endregion

        #region Connection Events

        private static void OnClientConnected(NetworkConnectionToClient conn)
        {
            NodeLogger.Log(NodeLogger.LogLevel.DEBUG, $"[Server] Client connected. id={conn.connectionId}");
        }

        private static void OnClientDisconnected(NetworkConnectionToClient conn)
        {
            NodeLogger.Log(NodeLogger.LogLevel.DEBUG, $"[Server] Client disconnected. id={conn.connectionId}");
        }

        #endregion

        #region Arguments

        private static bool TryGetArg(string name, out string value)
        {
            string[] args = Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length; i++)
            {
                if (string.Equals(args[i], name, StringComparison.OrdinalIgnoreCase))
                {
                    if (i + 1 < args.Length && !args[i + 1].StartsWith("-"))
                    {
                        value = args[i + 1];
                        return true;
                    }
                    value = null;
                    return false;
                }

                if (args[i].StartsWith(name + "=", StringComparison.OrdinalIgnoreCase))
                {
                    value = args[i].Substring(name.Length + 1);
                    return true;
                }
            }

            value = null;
            return false;
        }

        #endregion
    }
}
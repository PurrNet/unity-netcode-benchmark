#if !QUANTUM_DEV

#region Assets/Photon/Quantum/Runtime/Realtime/Code/AppSettings.cs

// -----------------------------------------------------------------------
// <copyright file="AppSettings.cs" company="Exit Games GmbH">
// Photon Realtime API - Copyright (C) 2022 Exit Games GmbH
// </copyright>
// <summary>Settings for Photon application(s) and the server to connect to.</summary>
// <author>developer@photonengine.com</author>
// ----------------------------------------------------------------------------



namespace Photon.Realtime
{
    using System;
    using Photon.Client;
    using System.Collections.Generic;
    using System.Text;

    #if SUPPORTED_UNITY
    using SupportClass = Photon.Client.SupportClass;
    #endif


    /// <summary>
    /// Settings for Photon application(s) and the server to connect to.
    /// </summary>
    /// <remarks>
    /// This is Serializable for Unity, so it can be included in ScriptableObject instances.
    /// </remarks>
    #if SUPPORTED_UNITY
    [Serializable]
    #endif
    public class AppSettings
    {
        /// <summary>AppId for Realtime or PUN.</summary>
        public string AppIdRealtime;

        /// <summary>AppId for Photon Fusion.</summary>
        public string AppIdFusion;

        /// <summary>AppId for Photon Quantum.</summary>
        public string AppIdQuantum;

        /// <summary>AppId for Photon Chat.</summary>
        public string AppIdChat;

        /// <summary>AppId for Photon Voice.</summary>
        public string AppIdVoice;

        /// <summary>AppId for Photon Video.</summary>
        /// <remarks>Photon Video is a separate SDK and AppId-type. Components that work for Voice and Video alike can use AppIdVoiceOrVideo.</remarks>
        public string AppIdVideo;

        /// <summary>Gets either the AppIdVoice or the AppIdVideo for convenient use in either SDK.</summary>
        /// <remarks>If the Video SDK is enabled, AppIdVideo is preferred. If that is empty, AppIdVoice is returned.</remarks>
        public string AppIdVoiceOrVideo
        {
            #if PHOTON_VOICE_VIDEO_ENABLE
            get { return string.IsNullOrEmpty(this.AppIdVideo) ? this.AppIdVoice : this.AppIdVideo; }
            #else
            get { return string.IsNullOrEmpty(this.AppIdVoice) ? this.AppIdVideo : this.AppIdVoice; }
            #endif
        }

        /// <summary>The AppVersion can be used to identify builds and will split the AppId distinct "Virtual AppIds" (important for matchmaking).</summary>
        public string AppVersion;


        /// <summary>If false, the app will attempt to connect to a Master Server (which is obsolete but sometimes still necessary).</summary>
        /// <remarks>if true, Server points to a NameServer (or is null, using the default), else it points to a MasterServer.</remarks>
        public bool UseNameServer = true;

        /// <summary>Can be set to any of the Photon Cloud's region names to directly connect to that region.</summary>
        /// <remarks>if this IsNullOrEmpty() AND UseNameServer == true, use BestRegion. else, use a server</remarks>
        public string FixedRegion;

        /// <summary>Set to a previous BestRegionSummary value before connecting.</summary>
        /// <remarks>
        /// This is a value used when the client connects to the "Best Region".<br/>
        /// If this is null or empty, all regions gets pinged. Providing a previous summary on connect,
        /// speeds up best region selection and makes the previously selected region "sticky".<br/>
        ///
        /// Unity clients should store the BestRegionSummary in the PlayerPrefs.
        /// You can store the new result by implementing <see cref="IConnectionCallbacks.OnConnectedToMaster"/>.
        /// If <see cref="RealtimeClient.SummaryToCache"/> is not null, store this string.
        /// To avoid storing the value multiple times, you could set SummaryToCache to null.
        /// </remarks>
        #if SUPPORTED_UNITY
        [NonSerialized]
        #endif
        public string BestRegionSummaryFromStorage;

        /// <summary>The address (hostname or IP) of the server to connect to.</summary>
        public string Server;

        /// <summary>If not null, this sets the port of the first Photon server to connect to (that will "forward" the client as needed).</summary>
        public ushort Port;

        /// <summary>
        /// Defines a proxy URL for WebSocket connections. Can be the proxy or point to a .pac file.
        /// </summary>
        /// <remarks>
        /// This URL supports various definitions:
        ///
        /// "user:pass@proxyaddress:port"<br/>
        /// "proxyaddress:port"<br/>
        /// "system:"<br/>
        /// "pac:"<br/>
        /// "pac:http://host/path/pacfile.pac"<br/>
        ///
        /// Important: Don't define a protocol, except to point to a pac file. The proxy address should not begin with http:// or https://.
        /// </remarks>
        public string ProxyServer;

        /// <summary>The network level protocol to use.</summary>
        public ConnectionProtocol Protocol = ConnectionProtocol.Udp;

        /// <summary>Enables the fallback to WSS, should the initial connect to the Name Server fail. Some exceptions apply.</summary>
        /// <remarks>
        /// For security reasons, a fallback to another protocol is not done when using WSS or AuthMode.AuthOnceWss.
        /// That would compromise the expected security.
        ///
        /// If the fallback is impossible or if that connection also fails, the app logic must handle the case.
        /// It might even make sense to just try the same connection settings once more (or ask the user to do something about
        /// the network connectivity, firewalls, etc).
        ///
        /// The fallback will use the default Name Server port as defined by ProtocolToNameServerPort.
        /// </remarks>
        public bool EnableProtocolFallback = true;

        /// <summary>Defines how authentication is done. On each system, once or once via a WSS connection (safe).</summary>
        public AuthModeOption AuthMode = AuthModeOption.AuthOnceWss;

        /// <summary>If true, the Master Server will send statistics for currently used lobbies. Defaults to false.</summary>
        /// <remarks>
        /// The lobby statistics can be useful if your title dynamically uses lobbies, depending (e.g.)
        /// on current player activity or such. The provided list of stats is capped to 500.
        ///
        /// Changing the value while being connected has no immediate effect. Set this before connecting.
        ///
        /// Implement ILobbyCallbacks.OnLobbyStatisticsUpdate to get the list of used lobbies.
        /// </remarks>
        public bool EnableLobbyStatistics;

        /// <summary>Log level for the PhotonPeer and connection. Useful to debug connection related issues.</summary>
        public LogLevel NetworkLogging = LogLevel.Error;

        /// <summary>Log level for the RealtimeClient and callbacks. Useful to get info about the client state, servers it uses and operations called.</summary>
        public LogLevel ClientLogging = LogLevel.Warning;


        /// <summary>If true, the Server field contains a Master Server address (if any address at all).</summary>
        public bool IsMasterServerAddress
        {
            get { return !this.UseNameServer; }
        }

        /// <summary>If true, the client should fetch the region list from the Name Server and find the one with best ping.</summary>
        /// <remarks>See "Best Region" in the online docs.</remarks>
        public bool IsBestRegion
        {
            get { return this.UseNameServer && string.IsNullOrEmpty(this.FixedRegion); }
        }

        /// <summary>If true, the default nameserver address for the Photon Cloud should be used.</summary>
        public bool IsDefaultNameServer
        {
            get { return this.UseNameServer && string.IsNullOrEmpty(this.Server); }
        }

        /// <summary>If true, the default ports for a protocol will be used.</summary>
        public bool IsDefaultPort
        {
            get { return this.Port <= 0; }
        }


        /// <summary>Creates an AppSettings instance with default values.</summary>
        public AppSettings()
        {
        }

        /// <summary>
        /// Initializes the AppSettings with default values or the provided original.
        /// </summary>
        /// <param name="original">If non-null, all values are copied from the original.</param>
        public AppSettings(AppSettings original = null)
        {
            if (original != null)
            {
                original.CopyTo(this);
            }
        }


        /// <summary>Gets the AppId for a specific type of client.</summary>
        /// <remarks>
        /// Components that can work for the Voice SDK or the Video
        /// SDK can use ClientAppType.VoiceOrVideo. It returns AppIdVoiceOrVideo.
        /// </remarks>
        public string GetAppId(ClientAppType ct)
        {
            switch (ct)
            {
                case ClientAppType.Realtime:
                    return this.AppIdRealtime;
                case ClientAppType.Fusion:
                    return this.AppIdFusion;
                case ClientAppType.Quantum:
                    return this.AppIdQuantum;
                case ClientAppType.VoiceOrVideo:
                    return this.AppIdVoiceOrVideo;
                case ClientAppType.Voice:
                    return this.AppIdVoice;
                case ClientAppType.Video:
                    return this.AppIdVideo;
                case ClientAppType.Chat:
                    return this.AppIdChat;
                default:
                    return null;
            }
        }


        /// <summary>Tries to detect the ClientAppType, based on which AppId values are present. Can detect Realtime, Fusion or Quantum. Used when the RealtimeClient.ClientType is set to detect.</summary>
        /// <returns>Most likely to be used ClientAppType or ClientAppType.Detect in conflicts.</returns>
        public ClientAppType ClientTypeDetect()
        {
            bool ra = !string.IsNullOrEmpty(this.AppIdRealtime);
            bool fa = !string.IsNullOrEmpty(this.AppIdFusion);
            bool qa = !string.IsNullOrEmpty(this.AppIdQuantum);

            if (ra && !fa && !qa)
            {
                return ClientAppType.Realtime;
            }
            if (fa && !ra && !qa)
            {
                return ClientAppType.Fusion;
            }
            if (qa && !ra && !fa)
            {
                return ClientAppType.Quantum;
            }

            Log.Error("ConnectUsingSettings requires that the AppSettings contain exactly one value set out of AppIdRealtime, AppIdFusion or AppIdQuantum.");
            return ClientAppType.Detect;
        }


        /// <summary>ToString but with more details.</summary>
        public string ToStringFull()
        {
            var sb = new StringBuilder();

            sb.Append("AppId ");

            var appIds = new List<string>();

            AppendAppIdIfNotEmpty(appIds, "Realtime/PUN", AppIdRealtime);
            AppendAppIdIfNotEmpty(appIds, "Fusion", AppIdFusion);
            AppendAppIdIfNotEmpty(appIds, "Quantum", AppIdQuantum);
            AppendAppIdIfNotEmpty(appIds, "Chat", AppIdChat);
            AppendAppIdIfNotEmpty(appIds, "Voice", AppIdVoice);
            AppendAppIdIfNotEmpty(appIds, "Video", AppIdVideo);

            sb.Append(string.Join(", ", appIds));

            sb.Append($", NameServer: {UseNameServer}");
            sb.Append($", Region: {FixedRegion}");
            sb.Append($", AppVersion: {AppVersion}");
            sb.Append($", Server: {Server}");
            sb.Append($", Port: {Port}");
            sb.Append($", Proxy: {ProxyServer}");
            sb.Append($", AuthMode: {AuthMode}");
            sb.Append($", Protocol: {Protocol}");
            sb.Append($", Enable Protocol Fallback: {EnableProtocolFallback}");
            sb.Append($", Lobby Statistics: {EnableLobbyStatistics}");
            sb.Append($", Network Logging: {NetworkLogging}");
            sb.Append($", Client Logging: {ClientLogging}");

            return sb.ToString();

            void AppendAppIdIfNotEmpty(List<string> list, string label, string value)
            {
                if (!string.IsNullOrEmpty(value))
                {
                    list.Add($"{label}: {HideAppId(value)}");
                }
            }
        }

        /// <summary>Checks if a string is a Guid by attempting to create one.</summary>
        /// <param name="val">The potential guid to check.</param>
        /// <returns>True if new Guid(val) did not fail.</returns>
        public static bool IsAppId(string val)
        {
            try
            {
                new Guid(val);
            }
            catch
            {
                return false;
            }

            return true;
        }


        private string HideAppId(string appId)
        {
            return string.IsNullOrEmpty(appId) || appId.Length < 8
                       ? appId
                       : string.Concat(appId.Substring(0, 8), "***");
        }

        /// <summary>Copies values of this instance to the target.</summary>
        /// <param name="target">Target instance.</param>
        /// <returns>The target.</returns>
        public AppSettings CopyTo(AppSettings target)
        {
            target.AppIdRealtime = this.AppIdRealtime;
            target.AppIdFusion = this.AppIdFusion;
            target.AppIdQuantum = this.AppIdQuantum;
            target.AppIdChat = this.AppIdChat;
            target.AppIdVoice = this.AppIdVoice;
            target.AppIdVideo = this.AppIdVideo;
            target.AppVersion = this.AppVersion;
            target.UseNameServer = this.UseNameServer;
            target.FixedRegion = this.FixedRegion;
            target.BestRegionSummaryFromStorage = this.BestRegionSummaryFromStorage;
            target.Server = this.Server;
            target.Port = this.Port;
            target.ProxyServer = this.ProxyServer;
            target.Protocol = this.Protocol;
            target.AuthMode = this.AuthMode;
            target.EnableLobbyStatistics = this.EnableLobbyStatistics;
            target.ClientLogging = this.ClientLogging;
            target.NetworkLogging = this.NetworkLogging;
            target.EnableProtocolFallback = this.EnableProtocolFallback;
            return target;
        }
    }
}

#endregion


#region Assets/Photon/Quantum/Runtime/Realtime/Code/AsyncExtensions.cs

// -----------------------------------------------------------------------------
// <copyright company="Exit Games GmbH">
// Photon Realtime API - Copyright (C) 2022 Exit Games GmbH
// </copyright>
// <summary>Extension methods to make async use of RealtimeClient.</summary>
// <author>developer@photonengine.com</author>
// -----------------------------------------------------------------------------



namespace Photon.Realtime
{
    using System.Threading;
    using System.Diagnostics.CodeAnalysis;

    #if SUPPORTED_UNITY
    using UnityEngine;
    #if UNITY_EDITOR
    using UnityEditor;
    #endif
    /// <summary>
    /// Does vital initialization to make TPL work in Unity. Should be automatically called by Unity based on the RuntimeInitializeOnLoadMethod attribute.
    /// </summary>
    public class AsyncSetup
    {
        #if UNITY_2022_3_OR_NEWER
        // CancellationTokenSource GlobalCancellationSource replaced by Application.exitCancellationToken
        #else
        /// <summary>
        /// A cancellation token that is used for all tasks related to the Realtime connection.
        /// </summary>
        [SuppressMessage("Domain reload", "UDR0002:Domain Reload Analyzer", Justification = "Is replaced in OnPlayModeStateChanged() when exiting play or edit mode")]
        public static CancellationTokenSource GlobalCancellationSource = new CancellationTokenSource();
        #endif

        /// <summary>
        /// Creates a linked cancel token source that also triggers on global cancellation.
        /// </summary>
        /// <param name="token">Cancel token to be linked with global cancellation.</param>
        /// <returns>A cancel token source liked to the global cancellation.</returns>
        public static CancellationTokenSource CreateLinkedSource(CancellationToken token)
        {
            return CancellationTokenSource.CreateLinkedTokenSource(
                #if UNITY_2022_3_OR_NEWER
                Application.exitCancellationToken
                #else
                GlobalCancellationSource.Token
                #endif
                , token);
        }

        /// <summary>Initialization within Unity. Setting CancellationToken and some more.</summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        public static void Startup()
        {
            // Uses a task factory that creates tasks on the same synchronization context (main thread). This is essential to make TPL comfortably work in Unity.
            AsyncConfig.InitForUnity();

            #if UNITY_2022_3_OR_NEWER

            AsyncConfig.Global.CancellationToken = Application.exitCancellationToken;

            #elif UNITY_EDITOR

            // Unlike coroutines Unity does not stop any task when switching the play mode in the Editor.
            // The global AsyncConfig has a cancellation that will stop all tasks there were created for the connection handling.
            AsyncConfig.Global.CancellationToken = GlobalCancellationSource.Token;
            EditorApplication.playModeStateChanged -= OnPlayModeStateChanged; // without domain reload, Startup() runs again per play session
            EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
            #endif
        }

        #if !UNITY_2022_3_OR_NEWER && UNITY_EDITOR
        private static void OnPlayModeStateChanged(PlayModeStateChange change)
        {
            if (change == PlayModeStateChange.ExitingPlayMode || change == PlayModeStateChange.ExitingEditMode)
            {
                GlobalCancellationSource?.Cancel();
                GlobalCancellationSource?.Dispose();
                GlobalCancellationSource = new CancellationTokenSource();
            }
        }
        #endif
    }
    #endif
}

namespace Photon.Realtime
{
    using System;
    #if UNITY_WEBGL
    using System.Diagnostics;
    #endif
    using System.Threading;
    using System.Threading.Tasks;
    using Photon.Client;

    /// <summary>
    /// Extensions methods to wrap Photon Realtime API calls into <see cref="System.Threading.Tasks"/>.
    /// </summary>
    public static class AsyncExtensions
    {
        internal static AsyncConfig Resolve(this AsyncConfig config)
        {
            return config ?? AsyncConfig.Global;
        }

        /// <summary>
        /// Connect to master server.
        /// </summary>
        /// <param name="client">Client.</param>
        /// <param name="appSettings">App settings.</param>
        /// <param name="config">Optional AsyncConfig, otherwise AsyncConfig.Global is used.</param>
        /// <returns>When connected to master server callback was called. Continues immediately if the client is connected to the Master Server (then no AppSettings are changed).</returns>
        /// <exception cref="DisconnectException">Is thrown when the connection is terminated.</exception>
        /// <exception cref="AuthenticationFailedException">Is thrown when the authentication failed.</exception>
        /// <exception cref="OperationStartException">Is thrown when the operation could not be started.</exception>
        /// <exception cref="OperationException">Is thrown when the operation completed unsuccessfully.</exception>
        /// <exception cref="OperationTimeoutException">Is thrown when the operation timed out.</exception>
        /// <exception cref="OperationCanceledException">Is thrown when the operation have been canceled (AsyncConfig.CancellationSource).</exception>
        public static Task ConnectUsingSettingsAsync(this RealtimeClient client, AppSettings appSettings, AsyncConfig config = null)
        {
            if (client.IsConnectedAndReady && client.Server == ServerConnection.MasterServer)
            {
                return Task.CompletedTask;
            }

            return config.Resolve().TaskFactory.StartNew(() =>
            {
                if (client.State != ClientState.Disconnected && client.State != ClientState.PeerCreated)
                {
                    return Task.FromException(new OperationStartException("Client still connected"));
                }

                // the handler (and its timeout) is created before the call that starts the operation, so a call that blocks or fails still results in a faulted task
                var handler = client.CreateConnectionHandler(true, config.Resolve());
#if DEBUG
                handler.Name = "ConnectUsingSettings";
#endif
                handler.Disposables.Enqueue(client.CallbackMessage.ListenManual<OnDisconnectedMsg>(m => handler.SetException(new DisconnectException(m.cause))));
                handler.Disposables.Enqueue(client.CallbackMessage.ListenManual<OnCustomAuthenticationFailedMsg>(m => handler.SetException(new AuthenticationFailedException(m.debugMessage))));
                handler.Disposables.Enqueue(client.CallbackMessage.ListenManual<OnConnectedToMasterMsg>(m => handler.SetResult(ErrorCode.Ok)));

                if (client.ConnectUsingSettings(appSettings) == false)
                {
                    handler.SetException(new OperationStartException("Failed to start connecting"));
                }

                return handler.Task;
            }).Unwrap();
        }

        /// <summary>
        /// Runs reconnect and rejoin.
        /// </summary>
        /// <param name="client">Client object should be in Disconnected state.</param>
        /// <param name="ticket">Optional Matchmaking Ticket.</param>
        /// <param name="throwOnError">Set ErrorCode as result on RoomJoinFailed.</param>
        /// <param name="config">Optional AsyncConfig, otherwise AsyncConfig.Global is used.</param>
        /// <returns>Returns when inside the room or error</returns>
        /// <exception cref="DisconnectException">Is thrown when the connection terminated.</exception>
        /// <exception cref="OperationStartException">Is thrown when the operation could not be started.</exception>
        /// <exception cref="OperationException">Is thrown when the operation completed unsuccessfully.</exception>
        /// <exception cref="OperationTimeoutException">Is thrown when the operation timed out.</exception>
        /// <exception cref="OperationCanceledException">Is thrown when the operation have been canceled (AsyncConfig.CancellationSource).</exception>
        public static Task<short> ReconnectAndRejoinAsync(this RealtimeClient client, object ticket = null, bool throwOnError = true, AsyncConfig config = null)
        {
            return config.Resolve().TaskFactory.StartNew(() =>
            {
                if (client.State != ClientState.Disconnected && client.State != ClientState.PeerCreated)
                {
                    return Task.FromException<short>(new OperationStartException("Client still connected"));
                }

                var handler = client.CreateConnectionHandler(throwOnError, config.Resolve());
#if DEBUG
                handler.Name = "ReconnectAndRejoin";
#endif
                handler.Disposables.Enqueue(client.CallbackMessage.ListenManual<OnDisconnectedMsg>(m => handler.SetException(new DisconnectException(m.cause))));
                handler.Disposables.Enqueue(client.CallbackMessage.ListenManual<OnJoinedRoomMsg>(m => handler.SetResult(ErrorCode.Ok)));
                handler.Disposables.Enqueue(client.CallbackMessage.ListenManual<OnJoinRoomFailedMsg>(m => {
                    if (throwOnError) {
                        handler.SetException(new OperationException(m.returnCode, m.message));
                    }
                    else {
                        handler.SetResult(m.returnCode);
                    }}));
                handler.Disposables.Enqueue(client.CallbackMessage.ListenManual<OnJoinRandomFailedMsg>(m => {
                    if (throwOnError) {
                        handler.SetException(new OperationException(m.returnCode, m.message));
                    }
                    else {
                        handler.SetResult(m.returnCode);
                    }}));

                if (client.ReconnectAndRejoin(ticket) == false)
                {
                    handler.SetException(new OperationStartException("Failed to start reconnecting"));
                }

                return handler.Task;
            }).Unwrap();
        }

        /// <inheritdoc cref="ReconnectAndRejoinAsync(RealtimeClient, object, bool, AsyncConfig)"/>
        [Obsolete("Use ReconnectAndRejoinAsync(this RealtimeClient client, object ticket, bool throwOnError, AsyncConfig config) instead")]
        public static Task<short> ReconnectAndRejoinAsync(this RealtimeClient client, bool throwOnError = true, AsyncConfig config = null)
        {
            return ReconnectAndRejoinAsync(client, null, throwOnError, config);
        }

        /// <summary>
        /// Reconnect to master server, re-using the existing authentication token (<see cref="RealtimeClient.AuthValues"/>).
        /// </summary>
        /// <remarks>
        /// Authentication errors are not signalled as <see cref="AuthenticationFailedException"/> here (unlike
        /// <see cref="ConnectUsingSettingsAsync"/>). The server rejects the token with an error response and the client
        /// disconnects, so an expired or invalid token arrives as a <see cref="DisconnectException"/>. Check its
        /// <see cref="DisconnectException.Cause"/> for <see cref="DisconnectCause.AuthenticationTicketExpired"/>,
        /// <see cref="DisconnectCause.InvalidAuthentication"/> or <see cref="DisconnectCause.CustomAuthenticationFailed"/>
        /// to tell an auth failure apart from a network drop. Recovering from those means setting fresh
        /// <see cref="RealtimeClient.AuthValues"/> and running a full <see cref="ConnectUsingSettingsAsync"/>.
        ///
        /// <see cref="RealtimeClient.ReconnectToMaster"/> only checks that a token is present, not whether it expired.
        /// </remarks>
        /// <param name="client">Client object should be in Disconnected state.</param>
        /// <param name="config">Optional AsyncConfig, otherwise AsyncConfig.Global is used.</param>
        /// <returns>Returns when connected to the Master Server (OnConnectedToMaster was called).</returns>
        /// <exception cref="DisconnectException">Is thrown when the connection terminated, including when the token was rejected (see remarks).</exception>
        /// <exception cref="OperationStartException">Is thrown when the operation could not be started (client still connected, no known Master Server address or no token).</exception>
        /// <exception cref="OperationTimeoutException">Is thrown when the operation timed out.</exception>
        /// <exception cref="OperationCanceledException">Is thrown when the operation have been canceled (AsyncConfig.CancellationSource).</exception>
        public static Task ReconnectToMasterAsync(this RealtimeClient client, AsyncConfig config = null)
        {
            return config.Resolve().TaskFactory.StartNew(() =>
            {
                if (client.State != ClientState.Disconnected && client.State != ClientState.PeerCreated)
                {
                    return Task.FromException(new OperationStartException("Client still connected"));
                }

                var handler = client.CreateConnectionHandler(true, config.Resolve());
#if DEBUG
                handler.Name = "ReconnectToMaster";
#endif
                handler.Disposables.Enqueue(client.CallbackMessage.ListenManual<OnDisconnectedMsg>(m => handler.SetException(new DisconnectException(m.cause))));
                handler.Disposables.Enqueue(client.CallbackMessage.ListenManual<OnConnectedToMasterMsg>(m => handler.SetResult(ErrorCode.Ok)));

                if (client.ReconnectToMaster() == false)
                {
                    handler.SetException(new OperationStartException("Failed to start reconnecting"));
                }

                return handler.Task;
            }).Unwrap();
        }

        /// <summary>
        /// Disconnects the client.
        /// </summary>
        /// <param name="client">Client.</param>
        /// <param name="config">Optional AsyncConfig, otherwise AsyncConfig.Global is used.</param>
        /// <returns>Returns when the client has successfully disconnected</returns>
        /// <exception cref="DisconnectException">Is thrown when the connection terminated.</exception>
        /// <exception cref="OperationStartException">Is thrown when the operation could not be started.</exception>
        /// <exception cref="OperationException">Is thrown when the operation completed unsuccessfully.</exception>
        /// <exception cref="OperationTimeoutException">Is thrown when the operation timed out.</exception>
        /// <exception cref="OperationCanceledException">Is thrown when the operation have been canceled (AsyncConfig.CancellationSource).</exception>
        public static Task DisconnectAsync(this RealtimeClient client, AsyncConfig config = null)
        {
            return config.Resolve().TaskFactory.StartNew(() =>
            {
                if (client == null)
                {
                    return Task.CompletedTask;
                }

                if (client.State == ClientState.Disconnected || client.State == ClientState.PeerCreated)
                {
                    return Task.CompletedTask;
                }

                var handler = client.CreateConnectionHandler(true, config.Resolve());
#if DEBUG
                handler.Name = "Disconnect";
#endif
                var logLevel = client.LogLevel;

                handler.Disposables.Enqueue(client.CallbackMessage.ListenManual<OnDisconnectedMsg>(m => {
                    //if (logLevel >= LogLevel.Info)
                    //{
                    //    Log.Info($"Disconnected: {m.cause}");
                    //}
                    handler.SetResult(ErrorCode.Ok);
                }));

                if (client.State != ClientState.Disconnecting)
                {
                    client.Disconnect();
                }

                return handler.Task;
            }).Unwrap();
        }

        /// <summary>
        /// Connect to the name server and wait until ping results are available.
        /// Will work when client is already connected or connecting to nameserver.
        /// Will fail when connected to another server type.
        /// The client connection will be disconnected AFTER returning the result. It's not supposed to be useable.
        /// </summary>
        /// <remarks>
        /// A client that is already connected to the Name Server gets sent an OpGetRegions by this method.
        /// A client that is still connecting to it sends that operation by itself, unless its AppSettings.FixedRegion is set.
        /// That case can not produce a region list, so it fails with an OperationStartException right away (disconnect the client first).
        /// </remarks>
        /// <param name="client">Client object.</param>
        /// <param name="appSettings">Photon AppSettings, only uses AppId.</param>
        /// <param name="pingRegions">Ping each region, takes longer to complete.</param>
        /// <param name="config">Async config.</param>
        /// <returns>RegionHandler with filled out EnabledRegions</returns>
        /// <exception cref="DisconnectException">Is thrown when the connection terminated.</exception>
        /// <exception cref="OperationStartException">Is thrown when the operation could not be started.</exception>
        /// <exception cref="OperationException">Is thrown when the operation completed unsuccessfully.</exception>
        /// <exception cref="OperationTimeoutException">Is thrown when the operation timed out.</exception>
        /// <exception cref="OperationCanceledException">Is thrown when the operation have been canceled (AsyncConfig.CancellationSource).</exception>
        public static Task<RegionHandler> ConnectToNameserverAndWaitForRegionsAsync(this RealtimeClient client, AppSettings appSettings, bool pingRegions = true, AsyncConfig config = null)
        {
            var asyncConfig = config.Resolve();
            return asyncConfig.TaskFactory.StartNew(() =>
            {
                bool isDisconnected = client.State == ClientState.Disconnected || client.State == ClientState.PeerCreated;
                bool isOnNameServer = client.State == ClientState.ConnectedToNameServer || client.State == ClientState.ConnectingToNameServer;
                if (!isDisconnected && !isOnNameServer)
                {
                    return Task.FromException<RegionHandler>(new OperationStartException($"Client state ({client.State.ToString()}) unuseable for name server connection."));
                }

                // a client that is still connecting to the Name Server sends OpGetRegions on its own (when encryption got established), but only while no FixedRegion is set.
                // with one, nothing would ever raise OnRegionListReceived, so this fails now instead of waiting for the operation timeout (which WebGL builds don't have).
                if (client.State == ClientState.ConnectingToNameServer && !string.IsNullOrEmpty(client.AppSettings?.FixedRegion))
                {
                    return Task.FromException<RegionHandler>(new OperationStartException($"Client is connecting to the Name Server with FixedRegion '{client.AppSettings.FixedRegion}' set, which skips OpGetRegions. Disconnect the client first."));
                }

                // the handler (and its timeout) is created before the call that starts connecting, so a call that blocks or fails still results in a faulted task
                var handler = client.CreateConnectionHandler(true, asyncConfig);
#if DEBUG
                handler.Name = "ConnectToNameserverAndWaitForRegions";
#endif
                // the GetRegions workflow disconnects the client before it calls OnRegionListReceived and the region pinging runs on after that.
                // so only a disconnect BEFORE the region list arrived ends this operation. later ones are part of the workflow and get ignored.
                bool regionListReceived = false;

                // Because we set PingAvailableRegions ourselves the connection logic started by ConnectUsingSettings is canceled.
                handler.Disposables.Enqueue(client.CallbackMessage.ListenManual<OnRegionListReceivedMsg>(m => {
                    regionListReceived = true;

                    if (pingRegions)
                    {
                        m.regionHandler.PingAvailableRegions(r => handler.SetResult(ErrorCode.Ok));
                    }
                    else
                    {
                        handler.SetResult(ErrorCode.Ok);
                    }
                }));

                handler.Disposables.Enqueue(client.CallbackMessage.ListenManual<OnDisconnectedMsg>(m => {
                    if (!regionListReceived)
                    {
                        handler.SetException(new DisconnectException(m.cause));
                    }
                }));

                if (isDisconnected)
                {
                    // TODO: add different app ids here
                    var appSettingsCopy = new AppSettings(appSettings);
                    appSettingsCopy.FixedRegion = null;

                    client.GetRegions(appSettingsCopy, false);  // deliberately skip this "ping" option. there is an explicit call to PingAvailableRegions() below.
                }

                if (client.RegionHandler?.EnabledRegions != null && client.RegionHandler.EnabledRegions.Count > 0)
                {
                    // regions are known already. complete the handler to stop its service task and unlisten.
                    handler.SetResult(ErrorCode.Ok);
                    return Task.FromResult(client.RegionHandler);
                }

                if (isOnNameServer && client.State == ClientState.ConnectedToNameServer)
                {
                    // the client sits on the Name Server without a region list and nothing else is going to fetch one (OpGetRegions gets sent
                    // automatically only right after encryption got established). without this, the operation could never complete.
                    if (!client.OpGetRegions())
                    {
                        handler.SetException(new OperationStartException("Failed to send GetRegions operation"));
                    }
                }

                var result = handler.Task.ContinueWith(c =>
                {
                    // rethrows the handler's exception, if any
                    c.GetAwaiter().GetResult();
                    return client.RegionHandler;
                }, asyncConfig.TaskScheduler);
                result.ContinueWith(c => client.DisconnectAsync(asyncConfig), asyncConfig.TaskScheduler);
                return result;
            }).Unwrap();
        }

        /// <summary>
        /// Create and join a room.
        /// </summary>
        /// <remarks>
        /// The lobby is only left when the client leaves the Master Server to enter a room on a Game Server
        /// (InLobby becomes false). A failure on the Master Server keeps the client in the lobby. The lobby is
        /// never re-joined automatically. When the entry fails on the Game Server, the client returns to the
        /// Master Server before this task completes, so JoinLobbyAsync can be called right after it.
        /// </remarks>
        /// <param name="client">Client object.</param>
        /// <param name="enterRoomArgs">Enter room params.</param>
        /// <param name="throwOnError">Set ErrorCode as result on RoomCreateFailed or RoomJoinFailed.</param>
        /// <param name="config">Optional AsyncConfig, otherwise AsyncConfig.Global is used.</param>
        /// <returns>When the room has been entered</returns>
        /// <exception cref="DisconnectException">Is thrown when the connection terminated.</exception>
        /// <exception cref="OperationStartException">Is thrown when the operation could not be started.</exception>
        /// <exception cref="OperationException">Is thrown when the operation completed unsuccessfully.</exception>
        /// <exception cref="OperationTimeoutException">Is thrown when the operation timed out.</exception>
        /// <exception cref="OperationCanceledException">Is thrown when the operation have been canceled (AsyncConfig.CancellationSource).</exception>
        public static Task<short> CreateAndJoinRoomAsync(this RealtimeClient client, EnterRoomArgs enterRoomArgs, bool throwOnError = true, AsyncConfig config = null)
        {
            return config.Resolve().TaskFactory.StartNew(() =>
            {
                var handler = client.CreateConnectionHandler(throwOnError, config.Resolve());
#if DEBUG
                handler.Name = "CreateAndJoinRoom";
#endif
                handler.Disposables.Enqueue(client.CallbackMessage.ListenManual<OnDisconnectedMsg>(m => handler.SetException(new DisconnectException(m.cause))));
                handler.Disposables.Enqueue(client.CallbackMessage.ListenManual<OnJoinedRoomMsg>(m => handler.SetResult(ErrorCode.Ok)));
                handler.Disposables.Enqueue(client.CallbackMessage.ListenManual<OnCreateRoomFailedMsg>(m => {
                    if (throwOnError)
                    {
                        handler.SetException(new OperationException(m.returnCode, m.message));
                    }
                    else
                    {
                        handler.SetResult(m.returnCode);
                    }
                }));
                handler.Disposables.Enqueue(client.CallbackMessage.ListenManual<OnJoinRoomFailedMsg>(m => {
                    if (throwOnError)
                    {
                        handler.SetException(new OperationException(m.returnCode, m.message));
                    }
                    else
                    {
                        handler.SetResult(m.returnCode);
                    }
                }));

                if (client.OpCreateRoom(enterRoomArgs) == false)
                {
                    handler.SetException(new OperationStartException("Failed to send CreateRoom operation"));
                }

                return handler.Task;
            }).Unwrap();
        }

        /// <summary>
        /// Join room.
        /// </summary>
        /// <remarks>
        /// The lobby is only left when the client leaves the Master Server to enter a room on a Game Server
        /// (InLobby becomes false). A failure on the Master Server keeps the client in the lobby. The lobby is
        /// never re-joined automatically. When the entry fails on the Game Server, the client returns to the
        /// Master Server before this task completes, so JoinLobbyAsync can be called right after it.
        /// </remarks>
        /// <param name="client">Client object.</param>
        /// <param name="enterRoomArgs">Enter room params.</param>
        /// <param name="throwOnError">Set ErrorCode as result when JoinRoomFailed.</param>
        /// <param name="config">Optional AsyncConfig, otherwise AsyncConfig.Global is used.</param>
        /// <returns>When room has been entered</returns>
        /// <exception cref="DisconnectException">Is thrown when the connection terminated.</exception>
        /// <exception cref="OperationStartException">Is thrown when the operation could not be started.</exception>
        /// <exception cref="OperationException">Is thrown when the operation completed unsuccessfully.</exception>
        /// <exception cref="OperationTimeoutException">Is thrown when the operation timed out.</exception>
        /// <exception cref="OperationCanceledException">Is thrown when the operation have been canceled (AsyncConfig.CancellationSource).</exception>
        public static Task<short> JoinRoomAsync(this RealtimeClient client, EnterRoomArgs enterRoomArgs, bool throwOnError = true, AsyncConfig config = null)
        {
            return config.Resolve().TaskFactory.StartNew(() =>
            {
                var handler = client.CreateConnectionHandler(throwOnError, config.Resolve());
#if DEBUG
                handler.Name = "JoinRoom";
#endif
                handler.Disposables.Enqueue(client.CallbackMessage.ListenManual<OnDisconnectedMsg>(m => handler.SetException(new DisconnectException(m.cause))));
                handler.Disposables.Enqueue(client.CallbackMessage.ListenManual<OnJoinedRoomMsg>(m => handler.SetResult(ErrorCode.Ok)));
                handler.Disposables.Enqueue(client.CallbackMessage.ListenManual<OnJoinRoomFailedMsg>(m => {
                    if (throwOnError)
                    {
                        handler.SetException(new OperationException(m.returnCode, m.message));
                    }
                    else
                    {
                        handler.SetResult(m.returnCode);
                    }
                }));

                if (client.OpJoinRoom(enterRoomArgs) == false)
                {
                    handler.SetException(new OperationStartException("Failed to send JoinRoom operation"));
                }

                return handler.Task;
            }).Unwrap();
        }

        /// <summary>
        /// Rejoin room.
        /// </summary>
        /// <remarks>
        /// The lobby is only left when the client leaves the Master Server to enter a room on a Game Server
        /// (InLobby becomes false). A failure on the Master Server keeps the client in the lobby. The lobby is
        /// never re-joined automatically. When the entry fails on the Game Server, the client returns to the
        /// Master Server before this task completes, so JoinLobbyAsync can be called right after it.
        /// </remarks>
        /// <param name="client">Client object.</param>
        /// <param name="roomName">Room name to rejoin.</param>
        /// <param name="ticket">Matchmaking Ticket for this user and room. Can be null if not used.</param>
        /// <param name="throwOnError">Set ErrorCode as result when JoinRoomFailed.</param>
        /// <param name="config">Optional AsyncConfig, otherwise AsyncConfig.Global is used.</param>
        /// <returns>When room has been entered</returns>
        /// <exception cref="DisconnectException">Is thrown when the connection terminated.</exception>
        /// <exception cref="OperationStartException">Is thrown when the operation could not be started.</exception>
        /// <exception cref="OperationException">Is thrown when the operation completed unsuccessfully.</exception>
        /// <exception cref="OperationTimeoutException">Is thrown when the operation timed out.</exception>
        /// <exception cref="OperationCanceledException">Is thrown when the operation have been canceled (AsyncConfig.CancellationSource).</exception>
        public static Task<short> RejoinRoomAsync(this RealtimeClient client, string roomName, object ticket = null, bool throwOnError = true, AsyncConfig config = null)
        {
            return config.Resolve().TaskFactory.StartNew(() =>
            {

                if (client.State != ClientState.ConnectedToMasterServer)
                {
                    return Task.FromException<short>(new OperationStartException("Must be connected to master server"));
                }

                var handler = client.CreateConnectionHandler(throwOnError, config.Resolve());
#if DEBUG
                handler.Name = "RejoinRoom";
#endif
                handler.Disposables.Enqueue(client.CallbackMessage.ListenManual<OnDisconnectedMsg>(m => handler.SetException(new DisconnectException(m.cause))));
                handler.Disposables.Enqueue(client.CallbackMessage.ListenManual<OnJoinedRoomMsg>(m => handler.SetResult(ErrorCode.Ok)));
                handler.Disposables.Enqueue(client.CallbackMessage.ListenManual<OnJoinRoomFailedMsg>(m => {
                    if (throwOnError)
                    {
                        handler.SetException(new OperationException(m.returnCode, m.message));
                    }
                    else
                    {
                        handler.SetResult(m.returnCode);
                    }
                }));

                if (client.OpRejoinRoom(roomName, ticket) == false)
                {
                    handler.SetException(new OperationStartException("Failed to send RejoinRoom operation"));
                }

                return handler.Task;
            }).Unwrap();
        }

        /// <summary>
        /// Join or create room.
        /// </summary>
        /// <remarks>
        /// The lobby is only left when the client leaves the Master Server to enter a room on a Game Server
        /// (InLobby becomes false). A failure on the Master Server keeps the client in the lobby. The lobby is
        /// never re-joined automatically. When the entry fails on the Game Server, the client returns to the
        /// Master Server before this task completes, so JoinLobbyAsync can be called right after it.
        /// </remarks>
        /// <param name="client">Client object.</param>
        /// <param name="enterRoomArgs">Enter room params.</param>
        /// <param name="throwOnError">Set ErrorCode as result when JoinRoomFailed.</param>
        /// <param name="config">Optional AsyncConfig, otherwise AsyncConfig.Global is used.</param>
        /// <returns>When room has been entered</returns>
        /// <exception cref="DisconnectException">Is thrown when the connection terminated.</exception>
        /// <exception cref="OperationStartException">Is thrown when the operation could not be started.</exception>
        /// <exception cref="OperationException">Is thrown when the operation completed unsuccessfully.</exception>
        /// <exception cref="OperationTimeoutException">Is thrown when the operation timed out.</exception>
        /// <exception cref="OperationCanceledException">Is thrown when the operation have been canceled (AsyncConfig.CancellationSource).</exception>
        public static Task<short> JoinOrCreateRoomAsync(this RealtimeClient client, EnterRoomArgs enterRoomArgs, bool throwOnError = true, AsyncConfig config = null)
        {
            return config.Resolve().TaskFactory.StartNew(() =>
            {
                var handler = client.CreateConnectionHandler(throwOnError, config.Resolve());
#if DEBUG
                handler.Name = "JoinOrCreateRoom";
#endif
                handler.Disposables.Enqueue(client.CallbackMessage.ListenManual<OnDisconnectedMsg>(m => handler.SetException(new DisconnectException(m.cause))));
                handler.Disposables.Enqueue(client.CallbackMessage.ListenManual<OnJoinedRoomMsg>(m => handler.SetResult(ErrorCode.Ok)));
                handler.Disposables.Enqueue(client.CallbackMessage.ListenManual<OnCreateRoomFailedMsg>(m => {
                    if (throwOnError)
                    {
                        handler.SetException(new OperationException(m.returnCode, m.message));
                    }
                    else
                    {
                        handler.SetResult(m.returnCode);
                    }
                }));
                handler.Disposables.Enqueue(client.CallbackMessage.ListenManual<OnJoinRoomFailedMsg>(m => {
                    if (throwOnError)
                    {
                        handler.SetException(new OperationException(m.returnCode, m.message));
                    }
                    else
                    {
                        handler.SetResult(m.returnCode);
                    }
                }));

                if (client.OpJoinOrCreateRoom(enterRoomArgs) == false)
                {
                    handler.SetException(new OperationStartException("Failed to send JoinOrCreateRoom operation"));
                }

                return handler.Task;
            }).Unwrap();
        }

        /// <summary>
        /// Join random or create room
        /// </summary>
        /// <remarks>
        /// The lobby is only left when the client leaves the Master Server to enter a room on a Game Server
        /// (InLobby becomes false). A failure on the Master Server keeps the client in the lobby. The lobby is
        /// never re-joined automatically. When the entry fails on the Game Server, the client returns to the
        /// Master Server before this task completes, so JoinLobbyAsync can be called right after it.
        /// </remarks>
        /// <param name="client">Client object.</param>
        /// <param name="joinRandomRoomParams">Join random room params.</param>
        /// <param name="enterRoomArgs">Enter room params.</param>
        /// <param name="throwOnError">Set ErrorCode as result when operation fails with ErrorCode.</param>
        /// <param name="config">Optional AsyncConfig, otherwise AsyncConfig.Global is used.</param>
        /// <returns>When inside a room</returns>
        /// <exception cref="DisconnectException">Is thrown when the connection terminated.</exception>
        /// <exception cref="OperationStartException">Is thrown when the operation could not be started.</exception>
        /// <exception cref="OperationException">Is thrown when the operation completed unsuccessfully.</exception>
        /// <exception cref="OperationTimeoutException">Is thrown when the operation timed out.</exception>
        /// <exception cref="OperationCanceledException">Is thrown when the operation have been canceled (AsyncConfig.CancellationSource).</exception>
        public static Task<short> JoinRandomOrCreateRoomAsync(this RealtimeClient client, JoinRandomRoomArgs joinRandomRoomParams = null, EnterRoomArgs enterRoomArgs = null, bool throwOnError = true, AsyncConfig config = null)
        {
            return config.Resolve().TaskFactory.StartNew(() =>
            {
                var handler = client.CreateConnectionHandler(throwOnError, config.Resolve());
#if DEBUG
                handler.Name = "JoinRandomOrCreateRoom";
#endif
                handler.Disposables.Enqueue(client.CallbackMessage.ListenManual<OnDisconnectedMsg>(m => handler.SetException(new DisconnectException(m.cause))));
                handler.Disposables.Enqueue(client.CallbackMessage.ListenManual<OnJoinedRoomMsg>(m => handler.SetResult(ErrorCode.Ok)));
                handler.Disposables.Enqueue(client.CallbackMessage.ListenManual<OnCreateRoomFailedMsg>(m => {
                    if (throwOnError)
                    {
                        handler.SetException(new OperationException(m.returnCode, m.message));
                    }
                    else
                    {
                        handler.SetResult(m.returnCode);
                    }
                }));
                handler.Disposables.Enqueue(client.CallbackMessage.ListenManual<OnJoinRandomFailedMsg>(m => {
                    if (throwOnError)
                    {
                        handler.SetException(new OperationException(m.returnCode, m.message));
                    }
                    else
                    {
                        handler.SetResult(m.returnCode);
                    }
                }));
                handler.Disposables.Enqueue(client.CallbackMessage.ListenManual<OnJoinRoomFailedMsg>(m => {
                    if (throwOnError)
                    {
                        handler.SetException(new OperationException(m.returnCode, m.message));
                    }
                    else
                    {
                        handler.SetResult(m.returnCode);
                    }
                }));

                if (client.OpJoinRandomOrCreateRoom(joinRandomRoomParams, enterRoomArgs) == false)
                {
                    handler.SetException(new OperationStartException("Failed to send JoinRandomOrCreateRoom operation"));
                }

                return handler.Task;
            }).Unwrap();
        }

        /// <summary>
        /// Join random room
        /// </summary>
        /// <remarks>
        /// The lobby is only left when the client leaves the Master Server to enter a room on a Game Server
        /// (InLobby becomes false). A failure on the Master Server keeps the client in the lobby. The lobby is
        /// never re-joined automatically. When the entry fails on the Game Server, the client returns to the
        /// Master Server before this task completes, so JoinLobbyAsync can be called right after it.
        /// </remarks>
        /// <param name="client">Client object.</param>
        /// <param name="joinRandomRoomParams">Join random room params.</param>
        /// <param name="throwOnError">Set ErrorCode as result when operation fails with ErrorCode.</param>
        /// <param name="config">Optional AsyncConfig, otherwise AsyncConfig.Global is used.</param>
        /// <returns>When inside a room</returns>
        /// <exception cref="DisconnectException">Is thrown when the connection terminated.</exception>
        /// <exception cref="OperationStartException">Is thrown when the operation could not be started.</exception>
        /// <exception cref="OperationException">Is thrown when the operation completed unsuccessfully.</exception>
        /// <exception cref="OperationTimeoutException">Is thrown when the operation timed out.</exception>
        /// <exception cref="OperationCanceledException">Is thrown when the operation have been canceled (AsyncConfig.CancellationSource).</exception>
        public static Task<short> JoinRandomRoomAsync(this RealtimeClient client, JoinRandomRoomArgs joinRandomRoomParams = null, bool throwOnError = true, AsyncConfig config = null)
        {
            return config.Resolve().TaskFactory.StartNew(() =>
            {
                var handler = client.CreateConnectionHandler(throwOnError, config.Resolve());
#if DEBUG
                handler.Name = "JoinRandomRoom";
#endif
                handler.Disposables.Enqueue(client.CallbackMessage.ListenManual<OnDisconnectedMsg>(m => handler.SetException(new DisconnectException(m.cause))));
                handler.Disposables.Enqueue(client.CallbackMessage.ListenManual<OnJoinedRoomMsg>(m => handler.SetResult(ErrorCode.Ok)));
                handler.Disposables.Enqueue(client.CallbackMessage.ListenManual<OnJoinRandomFailedMsg>(m => {
                    if (throwOnError)
                    {
                        handler.SetException(new OperationException(m.returnCode, m.message));
                    }
                    else
                    {
                        handler.SetResult(m.returnCode);
                    }
                }));

                if (client.OpJoinRandomRoom(joinRandomRoomParams) == false)
                {
                    handler.SetException(new OperationStartException("Failed to send JoinRandomRoom operation"));
                }

                return handler.Task;
            }).Unwrap();
        }

        /// <summary>
        /// Leave room
        /// </summary>
        /// <remarks>
        /// The task completes when the client is back on the Master Server. The lobby the client was in before
        /// it entered the room is not re-joined automatically (InLobby is false): call JoinLobbyAsync if needed.
        /// </remarks>
        /// <param name="client">Client object.</param>
        /// <param name="becomeInactive">If true, this player becomes inactive in the game and can return later (if PlayerTTL of the room is != 0).</param>
        /// <param name="throwOnError">Set ErrorCode as result when operation fails with ErrorCode.</param>
        /// <param name="config">Optional AsyncConfig, otherwise AsyncConfig.Global is used.</param>
        /// <returns>When the room has been left and the connection to the master server was resumed.</returns>
        /// <exception cref="DisconnectException">Is thrown when the connection terminated.</exception>
        /// <exception cref="OperationStartException">Is thrown when the operation could not be started.</exception>
        /// <exception cref="OperationException">Is thrown when the operation completed unsuccessfully.</exception>
        /// <exception cref="OperationTimeoutException">Is thrown when the operation timed out.</exception>
        /// <exception cref="OperationCanceledException">Is thrown when the operation have been canceled (AsyncConfig.CancellationSource).</exception>
        public static Task LeaveRoomAsync(this RealtimeClient client, bool becomeInactive = false, bool throwOnError = true, AsyncConfig config = null)
        {
            return config.Resolve().TaskFactory.StartNew(() =>
            {
                if (client.State != ClientState.Joined)
                {
                    return Task.FromException(new OperationStartException("Must be inside a room"));
                }

                var handler = client.CreateConnectionHandler(throwOnError, config.Resolve());
#if DEBUG
                handler.Name = "LeaveRoom";
#endif
                handler.Disposables.Enqueue(client.CallbackMessage.ListenManual<OnDisconnectedMsg>(m => handler.SetException(new DisconnectException(m.cause))));
                handler.Disposables.Enqueue(client.CallbackMessage.ListenManual<OnConnectedToMasterMsg>(m => handler.SetResult(ErrorCode.Ok)));

                if (client.OpLeaveRoom(becomeInactive) == false)
                {
                    handler.SetException(new OperationStartException("Failed to send LeaveRoom operation"));
                }

                return handler.Task;
            }).Unwrap();
        }

        /// <summary>
        /// Join a Lobby
        /// </summary>
        /// <param name="client">Client object.</param>
        /// <param name="lobby">Lobby to Join.</param>
        /// <param name="throwOnError">Set ErrorCode as result when operation fails with ErrorCode.</param>
        /// <param name="config">Optional AsyncConfig, otherwise AsyncConfig.Global is used.</param>
        /// <returns>When inside a Lobby</returns>
        public static Task<short> JoinLobbyAsync(this RealtimeClient client, TypedLobby lobby = null, bool throwOnError = true, AsyncConfig config = null)
        {
            return config.Resolve().TaskFactory.StartNew(() =>
            {
                var handler = client.CreateConnectionHandler(throwOnError, config.Resolve());
#if DEBUG
                handler.Name = "JoinLobby";
#endif
                handler.Disposables.Enqueue(client.CallbackMessage.ListenManual<OnDisconnectedMsg>(m => handler.SetException(new DisconnectException(m.cause))));
                handler.Disposables.Enqueue(client.CallbackMessage.ListenManual<OnJoinedLobbyMsg>(m => handler.SetResult(ErrorCode.Ok)));

                if (client.OpJoinLobby(lobby) == false)
                {
                    handler.SetException(new OperationStartException("Failed to send JoinLobby operation"));
                }

                return handler.Task;
            }).Unwrap();
        }

        /// <summary>
        /// Leave a Lobby
        /// </summary>
        /// <param name="client">Client object.</param>
        /// <param name="throwOnError">Set ErrorCode as result when operation fails with ErrorCode.</param>
        /// <param name="config">Optional AsyncConfig, otherwise AsyncConfig.Global is used.</param>
        /// <returns>When inside a Lobby</returns>
        public static Task<short> LeaveLobbyAsync(this RealtimeClient client, bool throwOnError = true, AsyncConfig config = null)
        {
            if (client.State == ClientState.ConnectedToMasterServer)
            {
                return Task.FromResult((short)ErrorCode.Ok);
            }
            else if (client.State != ClientState.JoinedLobby)
            {
                return Task.FromException<short>(new OperationStartException("Must be inside a lobby"));
            }

            return config.Resolve().TaskFactory.StartNew(() =>
            {
                var handler = client.CreateConnectionHandler(throwOnError, config.Resolve());
#if DEBUG
                handler.Name = "LeaveLobby";
#endif
                handler.Disposables.Enqueue(client.CallbackMessage.ListenManual<OnDisconnectedMsg>(m => handler.SetException(new DisconnectException(m.cause))));
                handler.Disposables.Enqueue(client.CallbackMessage.ListenManual<OnLeftLobbyMsg>(m => handler.SetResult(ErrorCode.Ok)));

                if (client.OpLeaveLobby() == false)
                {
                    handler.SetException(new OperationStartException("Failed to send LeaveLobby operation"));
                }

                return handler.Task;
            }).Unwrap();
        }

        /// <summary>
        /// Create a <see cref="AsyncOperationHandler"/> instance, sets up the Photon callbacks, schedules removing them, create a connection service task.
        /// The handler will monitor the Photon callbacks and complete, fault accordingly.
        /// <see cref="AsyncOperationHandler.Task"/> can complete with ErrorCode.Ok, exception on errors and a timeout <see cref="OperationTimeoutException"/>.
        /// </summary>
        /// <param name="client">Client.</param>
        /// <param name="throwOnErrors">The default implementation will throw an exception on every unexpected result, set this to false to return a result ErrorCode instead.</param>
        /// <param name="config">Optional AsyncConfig, otherwise AsyncConfig.Global is used.</param>
        /// <returns>Photon Connection Handler object</returns>
        public static AsyncOperationHandler CreateConnectionHandler(this RealtimeClient client, bool throwOnErrors = true, AsyncConfig config = null)
        {
            var handler = new AsyncOperationHandler(config.Resolve().OperationTimeoutSec);

            //client.AddCallbackTarget(handler);
            //handler.Task.ContinueWith(t =>
            //{
            //    client.RemoveCallbackTarget(handler);
            //}, config.Resolve().TaskScheduler);

            CreateServiceTask(client, handler.Token, handler.CompletionSource, handler, config.Resolve());

            return handler;
        }

        /// <summary>
        /// Starts a task that calls <see cref="RealtimeClient.Service()"/> every updateIntervalMs milliseconds.
        /// The task is stopped by the cancellation token from <see cref="AsyncOperationHandler.Token"/>.
        /// It will set an exception on the <see cref="AsyncOperationHandler"/> TaskCompletionSource if after the timeout it is still not completed.
        /// </summary>
        /// <param name="client">Client.</param>
        /// <param name="token">Cancellation token to stop the update loop.</param>
        /// <param name="completionSource">Completion source is notified on an exception in Service().</param>
        /// <param name="disposable">OperationHandler requires disposing.</param>
        /// <param name="config">Optional AsyncConfig, otherwise AsyncConfig.Global is used.</param>
        public static void CreateServiceTask(this RealtimeClient client, CancellationToken token, TaskCompletionSource<short> completionSource = null, IDisposable disposable = null, AsyncConfig config = null)
        {
            config.Resolve().TaskFactory.StartNew(async () =>
            {
                // use combined tokens to support cancel all tasks (Unity)
                var linkedCancellationSource = default(CancellationTokenSource);
                var combinedToken = token;
                if (config.Resolve().CancellationToken != CancellationToken.None)
                {
                    try
                    {
                        linkedCancellationSource = CancellationTokenSource.CreateLinkedTokenSource(token, config.Resolve().CancellationToken);
                        combinedToken = linkedCancellationSource.Token;
                    }
                    catch (Exception e)
                    {
                        completionSource?.TrySetException(e);
                    }
                }

                if (config.Resolve().CreateServiceTask)
                {
#if UNITY_WEBGL
                    var sw = new Stopwatch();
#endif

                    while (combinedToken.IsCancellationRequested == false)
                    {
                        try
                        {
                            // TODO: replace by sendoutgoing verbose?
                            client.Service();

#if UNITY_WEBGL
                            sw.Restart();
                            while (combinedToken.IsCancellationRequested == false && sw.ElapsedMilliseconds < config.Resolve().ServiceIntervalMs)
                            {
                                // Task.Delay() requires threading which is not supported on WebGL. Using this yield seems to be the simplest workaround.
                                await Task.Yield();
                            }
#else
                            await Task.Delay(config.Resolve().ServiceIntervalMs, combinedToken);
#endif

                        }
                        catch (OperationCanceledException)
                        {
                            // operation handled notified it ended (breaking out of Task.Delay)
                            break;
                        }
                        catch (Exception e)
                        {
                            // exception in service, try to stop the operation handler
                            completionSource?.TrySetException(e);
                            break;
                        }
                    };
                }
                else if (completionSource != null)
                {
                    // wait for completion or cancellation. WhenAny does not throw, so the cleanup below always runs
                    var canceled = new TaskCompletionSource<bool>();
                    using (combinedToken.Register(() => canceled.TrySetResult(true)))
                    {
                        await Task.WhenAny(completionSource.Task, canceled.Task);
                    }
                }

                // if the (handler) token did not signal, and the task is still running, mark it as cancelled
                if (token.IsCancellationRequested == false && completionSource != null)
                {
                    switch (completionSource.Task.Status)
                    {
                        case TaskStatus.RanToCompletion: break;
                        case TaskStatus.Faulted: break;
                        case TaskStatus.Canceled: break;
                        default:
                            completionSource.TrySetException(new OperationCanceledException("Operation canceled"));
                            break;
                    }
                }

                disposable?.Dispose();
                linkedCancellationSource?.Dispose();
            }, TaskCreationOptions.LongRunning);
        }

        /// <summary>
        /// Returns a task that is completed when the connection disconnects.
        /// This does not create a service handler not does the task timeout.
        /// </summary>
        /// <param name="client">Client object.</param>
        /// <param name="config">Async config.</param>
        /// <returns>Task that completes upon disconnect</returns>
        /// <exception cref="OperationCanceledException">Is thrown when the operation have been canceled (AsyncConfig.CancellationSource).</exception>
        public static Task WaitForDisconnect(this RealtimeClient client, AsyncConfig config = null)
        {
            return config.Resolve().TaskFactory.StartNew(() =>
            {
                if (client == null)
                {
                    return Task.CompletedTask;
                }

                if (client.State == ClientState.Disconnected || client.State == ClientState.PeerCreated)
                {
                    return Task.CompletedTask;
                }

                var handler = new AsyncOperationHandler();
                handler.Disposables.Enqueue(client.CallbackMessage.ListenManual<OnDisconnectedMsg>(m => handler.SetResult(ErrorCode.Ok)));
                return handler.Task;
            }).Unwrap();
        }
    }
}

namespace Photon.Realtime
{
    using System;
    using System.Collections.Concurrent;
    using System.Threading;
    using System.Threading.Tasks;

    /// <summary>
    /// The operation handler is used to monitor the Photon Realtime operation callbacks for an async task.
    /// </summary>
    /// <remarks>
    /// The handler completes its task from inside the client's dispatch (i.e. while the peer holds its dispatch lock).
    /// The completion source therefore uses RunContinuationsAsynchronously: awaiting code is never run inline on the
    /// dispatching thread, so it can't deadlock by (synchronously) waiting for something that needs the dispatch lock
    /// (e.g. Disconnect(), Connect() or another Service() call). Exception: Unity WebGL, as it's single threaded anyways.
    /// </remarks>
    public class AsyncOperationHandler : IDisposable
    {
        private TaskCompletionSource<short> _result;
        private CancellationTokenSource _cancellation;

        /// <summary>
        /// Returns the task to complete.
        /// </summary>
        public Task<short> Task => _result.Task;
        /// <summary>
        /// The completion source to trigger by operation callbacks.
        /// </summary>
        public TaskCompletionSource<short> CompletionSource => _result;
        /// <summary>
        /// The cancellation token for the operation timeout, will return CancellationToken.None if no timeout is set.
        /// </summary>
        public CancellationToken Token => _cancellation == null ? CancellationToken.None : _cancellation.Token;
        /// <summary>
        /// Returns if cancellation has been requested.
        /// </summary>
        public bool IsCancellationRequested => _cancellation == null ? false : _cancellation.IsCancellationRequested;
        /// <summary>
        /// A collection of additional objects or callbacks that need to be disposed once the operation handler is done.
        /// For example subscriptions to <see cref="RealtimeClient.CallbackMessage"/>.
        /// </summary>
        public ConcurrentQueue<IDisposable> Disposables { get; private set; }
        /// <summary>
        /// The name of the operation handler, only set in DEBUG build configuration.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Create a new operation handler with a timeout.
        /// </summary>
        /// <remarks>
        /// A timeout only faults the <see cref="Task"/>. Without a service task (<see cref="AsyncExtensions.CreateServiceTask"/>), dispose the handler yourself.
        /// </remarks>
        /// <param name="operationTimeoutSec">Operation timeout in seconds.</param>
        public AsyncOperationHandler(float operationTimeoutSec)
        {
            #if UNITY_WEBGL
            _result = new TaskCompletionSource<short>();
            #else
            _result = new TaskCompletionSource<short>(TaskCreationOptions.RunContinuationsAsynchronously);
            #endif
            _cancellation = new CancellationTokenSource(TimeSpan.FromSeconds(operationTimeoutSec));
            // runs on a timer thread: only fault the task, the service task disposes on the Service() thread
            _cancellation.Token.Register(() => _result.TrySetException(new OperationTimeoutException($"Operation timed out {Name}")));
            Disposables = new ConcurrentQueue<IDisposable>();
        }

        /// <summary>
        /// Create a new operation handler without a timeout.
        /// </summary>
        public AsyncOperationHandler()
        {

            #if UNITY_WEBGL
            _result = new TaskCompletionSource<short>();
            #else
            _result = new TaskCompletionSource<short>(TaskCreationOptions.RunContinuationsAsynchronously);
            #endif
            Disposables = new ConcurrentQueue<IDisposable>();
        }

        /// <summary>
        /// Set the result and complete the operation handler.
        /// </summary>
        /// <param name="result">Result.</param>
        public void SetResult(short result)
        {
            if (_result.TrySetResult(result))
            {
                // Signal waiting is over
                if (_cancellation != null && _cancellation.IsCancellationRequested == false)
                {
                    _cancellation.Cancel();
                }

                Dispose();
            }
        }

        /// <summary>
        /// Set an exception as result and complete the operation handler.
        /// </summary>
        /// <param name="e">Exception to raise.</param>
        public void SetException(Exception e)
        {
            if (_result.TrySetException(e))
            {
                // Signal waiting is over
                if (_cancellation != null && _cancellation.IsCancellationRequested == false)
                {
                    _cancellation.Cancel();
                }

                Dispose();
            }
        }

        /// <summary>
        /// Dispose the handler and dispose all its <see cref="Disposables"/>.
        /// </summary>
        public void Dispose()
        {
            _cancellation?.Dispose();
            _cancellation = null;

            while (Disposables.TryDequeue(out IDisposable di))
            {
                di.Dispose();
            }
        }
    }
}

namespace Photon.Realtime
{
    using System.Diagnostics.CodeAnalysis;
    using System.Threading;
    using System.Threading.Tasks;

    /// <summary>
    /// The Photon Realtime async extension configuration is used in all async calls and will use the <see cref="Global"/> if not explicitly set.
    /// </summary>
    #if UNITY_6000_5_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]  // see [RuntimeInitializeOnLoadMethod] AsyncSetup.Startup() -> AsyncConfig.InitForUnity()
    #endif
    public class AsyncConfig
    {
        /// <summary>
        /// The global async config used by all async calls if no explicit config is passed.
        /// </summary>
        [SuppressMessage("Domain reload", "UDR0001:Domain Reload Analyzer", Justification = "Is reset during Startup() -> AsyncConfig.InitForUnity()")]
        public static AsyncConfig Global = new AsyncConfig();

        /// <summary>
        /// Runs client.Service() during the operation.
        /// </summary>
        public bool CreateServiceTask { get; set; } = true;

        /// <summary>
        /// Update interval of the ServiceTask
        /// </summary>
        public int ServiceIntervalMs { get; set; } = 10;

        /// <summary>
        /// Timeout for operations will cause a OperationCanceled exception.
        /// </summary>
        public float OperationTimeoutSec { get; set; } = 15.0f;

        /// <summary>
        /// Customize the task factory. Default is Task.Factory.
        /// </summary>
        public TaskFactory TaskFactory { get; set; } = Task.Factory;

        /// <summary>
        /// Get the task scheduler from the TaskFactory, otherwise TaskScheduler.Default.
        /// </summary>
        public TaskScheduler TaskScheduler
        {
            get
            {
                if (TaskFactory?.Scheduler != null)
                {
                    return TaskFactory.Scheduler;
                }

                return TaskScheduler.Default;
            }
        }

        /// <summary>
        /// A cancellation token that is used by default in Photon Realtime async tasks and can be used to globally cancel everything.
        /// </summary>
        public CancellationToken CancellationToken { get; set; }

        /// <summary>
        /// Is the cancellation requested.
        /// </summary>
        public bool IsCancellationRequested => CancellationToken.IsCancellationRequested;

        /// <summary>
        /// Set the Global config to work with Unity.
        /// </summary>
        public static void InitForUnity()
        {
            Global = CreateUnityAsyncConfig();
        }

        /// <summary>
        /// Creates a config that works in Unity: only runs tasks on the main thread plus a CancellationSource.
        /// </summary>
        /// <returns>AsyncConfig</returns>
        public static AsyncConfig CreateUnityAsyncConfig()
        {
            return new AsyncConfig { TaskFactory = CreateUnityTaskFactory() };
        }

        /// <summary>
        /// Create a task factory that work in Unity: only runs tasks on the main thread.
        /// </summary>
        /// <returns>AsyncConfig</returns>
        public static TaskFactory CreateUnityTaskFactory()
        {
            return new TaskFactory(
              CancellationToken.None,
              TaskCreationOptions.DenyChildAttach,
              TaskContinuationOptions.DenyChildAttach | TaskContinuationOptions.ExecuteSynchronously,
              TaskScheduler.FromCurrentSynchronizationContext());
        }
    }
}

namespace Photon.Realtime
{
    using System;
    using System.Threading;

    /// <summary>
    /// Can be used inside a using-scope to keep updating the connection.
    /// </summary>
    public class ConnectionServiceScope : IDisposable
    {
        private CancellationTokenSource cancellationTokenSource;

        /// <summary>
        /// Creates a service task that calls <see cref="RealtimeClient.Service()"/> regularly.
        /// </summary>
        /// <param name="client">Client connection object.</param>
        /// <param name="config">Async config.</param>
        public ConnectionServiceScope(RealtimeClient client, AsyncConfig config = null)
        {
            cancellationTokenSource = new CancellationTokenSource();
            client.CreateServiceTask(cancellationTokenSource.Token, config: config.Resolve());
        }

        /// <summary>
        /// Dispose the service task and stop calling Service().
        /// </summary>
        public void Dispose()
        {
            cancellationTokenSource.Cancel();
            cancellationTokenSource.Dispose();
            cancellationTokenSource = null;
        }
    }
}

namespace Photon.Realtime
{
    using System;

    /// <summary>
    /// Is used by the <see cref="AsyncExtensions"/> to signal disconnects.
    /// </summary>
    public class DisconnectException : Exception
    {
        /// <summary>
        /// Disconnect cause.
        /// </summary>
        public DisconnectCause Cause;
        /// <summary>
        /// Create disconnect exception with cause.
        /// </summary>
        /// <param name="cause">Disconnect cause.</param>
        public DisconnectException(DisconnectCause cause) : base($"DisconnectException: {cause}")
        {
            Cause = cause;
        }
    }

    /// <summary>
    /// Is used by the <see cref="AsyncExtensions"/> to signal authentication errors during connect.
    /// </summary>
    public class AuthenticationFailedException : Exception
    {
        /// <summary>
        /// Create authentication failed exception.
        /// </summary>
        /// <param name="message">Debug message.</param>
        public AuthenticationFailedException(string message) : base(message)
        {
        }
    }

    /// <summary>
    /// Is used by the <see cref="AsyncExtensions"/> to signal that the requested operation failed.
    /// </summary>
    public class OperationException : Exception
    {
        /// <summary>
        /// Error code specific to the Photon Realtime operation.
        /// </summary>
        public short ErrorCode;
        /// <summary>
        /// Create an operation exception with error code and message.
        /// </summary>
        /// <param name="errorCode">Error code.</param>
        /// <param name="message">Debug message.</param>
        public OperationException(short errorCode, string message) : base($"{message} (ErrorCode: {errorCode})")
        {
            ErrorCode = errorCode;
        }
    }

    /// <summary>
    /// Is used by the <see cref="AsyncExtensions"/> to signal that the operation could not be started.
    /// </summary>
    public class OperationStartException : Exception
    {
        /// <summary>
        /// Create an operation start exception with message.
        /// </summary>
        /// <param name="message">Debug message.</param>
        public OperationStartException(string message) : base(message)
        {
        }
    }

    /// <summary>
    /// Is used by the <see cref="AsyncExtensions"/> to signal that the operation timed out.
    /// The operation timeout is controlled by the <see cref="AsyncConfig.OperationTimeoutSec"/>.
    /// </summary>
    public class OperationTimeoutException : Exception
    {
        /// <summary>
        /// Create a operation timeout exception with message.
        /// </summary>
        /// <param name="message">Debug message.</param>
        public OperationTimeoutException(string message) : base(message)
        {
        }
    }
}


#endregion


#region Assets/Photon/Quantum/Runtime/Realtime/Code/AuthenticationValues.cs

// ----------------------------------------------------------------------------
// <copyright file="AuthenticationValues.cs" company="Exit Games GmbH">
// Photon Realtime API - Copyright (C) 2022 Exit Games GmbH
// </copyright>
// <summary>
// Provides operations implemented by Photon servers.
// </summary>
// <author>developer@photonengine.com</author>
// ----------------------------------------------------------------------------



namespace Photon.Realtime
{
    using System;
    using System.Text.RegularExpressions;
    using System.Collections.Generic;


    /// <summary>
    /// Container for user authentication in Photon. Set AuthValues before you connect - all else is handled.
    /// </summary>
    /// <remarks>
    /// On Photon, user authentication is optional but can be useful in many cases.
    /// If you want to FindFriends, a unique ID per user is very practical.
    ///
    /// There are basically three options for user authentication: None at all, the client sets some UserId
    /// or you can use some account web-service to authenticate a user (and set the UserId server-side).
    ///
    /// Custom Authentication lets you verify end-users by some kind of login or token. It sends those
    /// values to Photon which will verify them before granting access or disconnecting the client.
    ///
    /// The AuthValues are sent in OpAuthenticate when you connect, so they must be set before you connect.
    /// If the AuthValues.UserId is null or empty when it's sent to the server, then the Photon Server assigns a UserId!
    ///
    /// The Photon Cloud Dashboard will let you enable this feature and set important server values for it.
    /// https://dashboard.photonengine.com
    /// </remarks>
    public class AuthenticationValues
    {
        /// <summary>See AuthType.</summary>
        private CustomAuthenticationType authType = CustomAuthenticationType.None;

        /// <summary>The type of authentication provider that should be used. Defaults to None (no auth whatsoever).</summary>
        /// <remarks>Several auth providers are available and CustomAuthenticationType.Custom can be used if you build your own service.</remarks>
        public CustomAuthenticationType AuthType
        {
            get { return this.authType; }
            set { this.authType = value; }
        }

        /// <summary>This string must contain any (http get) parameters expected by the used authentication service. By default, username and token.</summary>
        /// <remarks>
        /// Maps to operation parameter 216.
        /// Standard http get parameters are used here and passed on to the service that's defined in the server (Photon Cloud Dashboard).
        /// </remarks>
        public string AuthGetParameters { get; set; }

        /// <summary>Data to be passed-on to the auth service via POST. Default: null (not sent). Either string or byte[] (see setters).</summary>
        /// <remarks>Maps to operation parameter 214.</remarks>
        public object AuthPostData { get; private set; }

        /// <summary>Internal <b>Photon token</b>. After initial authentication, Photon provides a token for this client, subsequently used as (cached) validation.</summary>
        /// <remarks>Any token for custom authentication should be set via SetAuthPostData or AddAuthParameter.</remarks>
        protected internal object Token { get; set; }

        /// <summary>The UserId should be a unique identifier per user. This is for finding friends, etc..</summary>
        /// <remarks>See remarks of AuthValues for info about how this is set and used.</remarks>
        public string UserId { get; set; }


        /// <summary>Creates empty auth values without any info.</summary>
        public AuthenticationValues()
        {
        }

        /// <summary>Creates minimal info about the user. If this is authenticated or not, depends on the set AuthType.</summary>
        /// <param name="userId">Some UserId to set in Photon.</param>
        public AuthenticationValues(string userId)
        {
            this.UserId = userId;
        }

        /// <summary>Sets the data to be passed-on to the auth service via POST.</summary>
        /// <remarks>AuthPostData is just one value. Each SetAuthPostData replaces any previous value. It can be either a string, a byte[] or a dictionary.</remarks>
        /// <param name="stringData">String data to be used in the body of the POST request. Null or empty string will set AuthPostData to null.</param>
        public virtual void SetAuthPostData(string stringData)
        {
            this.AuthPostData = (string.IsNullOrEmpty(stringData)) ? null : stringData;
        }

        /// <summary>Sets the data to be passed-on to the auth service via POST.</summary>
        /// <remarks>AuthPostData is just one value. Each SetAuthPostData replaces any previous value. It can be either a string, a byte[] or a dictionary.</remarks>
        /// <param name="byteData">Binary token / auth-data to pass on.</param>
        public virtual void SetAuthPostData(byte[] byteData)
        {
            this.AuthPostData = byteData;
        }

        /// <summary>Sets data to be passed-on to the auth service as Json (Content-Type: "application/json") via Post.</summary>
        /// <remarks>AuthPostData is just one value. Each SetAuthPostData replaces any previous value. It can be either a string, a byte[] or a dictionary.</remarks>
        /// <param name="dictData">A authentication-data dictionary will be converted to Json and passed to the Auth webservice via HTTP Post.</param>
        public virtual void SetAuthPostData(Dictionary<string, object> dictData)
        {
            this.AuthPostData = dictData;
        }

        /// <summary>Adds a key-value pair to the get-parameters used for Custom Auth (AuthGetParameters).</summary>
        /// <remarks>This method does uri-encoding for you.</remarks>
        /// <param name="key">Key for the value to set.</param>
        /// <param name="value">Some value relevant for Custom Authentication.</param>
        public virtual void AddAuthParameter(string key, string value)
        {
            string ampersand = string.IsNullOrEmpty(this.AuthGetParameters) ? "" : "&";
            this.AuthGetParameters = string.Format("{0}{1}{2}={3}", this.AuthGetParameters, ampersand, System.Uri.EscapeDataString(key), System.Uri.EscapeDataString(value));
        }

        /// <summary>Shallow validation if the mandatory data / parameters are set for the given AuthType.</summary>
        /// <returns>True if mandatory values are set.</returns>
        public virtual bool AreValid()
        {
            switch (this.authType)
            {
                case CustomAuthenticationType.Steam:
                    return this.AuthGetParametersContain("ticket");

                case CustomAuthenticationType.NintendoSwitch:
                case CustomAuthenticationType.Epic:
                case CustomAuthenticationType.Facebook:
                case CustomAuthenticationType.FacebookGaming:
                    return this.AuthGetParametersContain("token");

                case CustomAuthenticationType.Oculus:
                    return this.AuthGetParametersContain("userid", "nonce");


                case CustomAuthenticationType.PlayStation4:
                case CustomAuthenticationType.PlayStation5:
                    return this.AuthGetParametersContain("userName", "token", "env");

                case CustomAuthenticationType.Xbox:
                    return this.AuthPostData != null;

                case CustomAuthenticationType.Viveport:
                    return this.AuthGetParametersContain("userToken");

                case CustomAuthenticationType.None:
                case CustomAuthenticationType.Custom:
                    // no checks needed (None) or possible (Custom)
                    break;
            }

            return true;
        }

        /// <summary>Uses Regex to make sure the url-parameters are in the AuthGetParameters and have some value.</summary>
        /// <param name="keys">Keys which must be present.</param>
        /// <returns>False if any key isn't present with "=" and some value in the AuthGetParameters.</returns>
        public bool AuthGetParametersContain(params string[] keys)
        {
            if (string.IsNullOrEmpty(this.AuthGetParameters))
            {
                return false;
            }

            if (keys == null)
            {
                return true;
            }

            foreach (string key in keys)
            {
                string keyEquals = $".*{key}=\\w+";
                bool ok = Regex.IsMatch(this.AuthGetParameters, keyEquals);

                if (!ok)
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Transform this object into string.
        /// </summary>
        /// <returns>String info about this object's values.</returns>
        public override string ToString()
        {
            return string.Format("AuthenticationValues = AuthType: {0} UserId: {1}{2}{3}{4}",
                                 this.AuthType,
                                 this.UserId,
                                 string.IsNullOrEmpty(this.AuthGetParameters) ? " GetParameters: yes" : "",
                                 this.AuthPostData == null ? "" : " PostData: yes",
                                 this.Token == null ? "" : " Token: yes");
        }

        /// <summary>
        /// Make a copy of the current object.
        /// </summary>
        /// <param name="copy">The object to be copied into.</param>
        /// <returns>The copied object.</returns>
        public AuthenticationValues CopyTo(AuthenticationValues copy)
        {
            copy.AuthType = this.AuthType;
            copy.AuthGetParameters = this.AuthGetParameters;
            copy.AuthPostData = this.AuthPostData;
            copy.UserId = this.UserId;
            return copy;
        }
    }
}

#endregion


#region Assets/Photon/Quantum/Runtime/Realtime/Code/Callbacks.cs

// -----------------------------------------------------------------------
// <copyright file="Callbacks.cs" company="Exit Games GmbH">
// Photon Realtime API - Copyright (C) 2022 Exit Games GmbH
// </copyright>
// <summary>
// Definitions of Interfaces and implementations of "Callback Containers".
// </summary>
// <author>developer@photonengine.com</author>
// ----------------------------------------------------------------------------



namespace Photon.Realtime
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Diagnostics;
    using Photon.Client;

    #if SUPPORTED_UNITY
    using UnityEngine;
    using Debug = UnityEngine.Debug;
    using SupportClass = Photon.Client.SupportClass;
    #endif

    /// <summary>
    /// Collection of "organizational" callbacks for the Realtime Api to cover: Connection and Regions.
    /// </summary>
    /// <remarks>
    /// Classes that implement this interface must be registered to get callbacks for various situations.
    ///
    /// To register for callbacks, call <see cref="RealtimeClient.AddCallbackTarget"/> and pass the class implementing this interface
    /// To stop getting callbacks, call <see cref="RealtimeClient.RemoveCallbackTarget"/> and pass the class implementing this interface
    ///
    /// </remarks>
    /// \ingroup callbacks
    public interface IConnectionCallbacks
    {
        /// <summary>Obsolete. Replaced by better logging. Was: Called to signal that the "low level connection" got established.</summary>
        [Obsolete("Use OnConnectedToMaster or check the debug logging if you need to know if the client ever connected.")]
        void OnConnected();

        /// <summary>
        /// Called when the client is connected to the Master Server and ready for matchmaking and other tasks.
        /// </summary>
        /// <remarks>
        /// The list of available rooms won't become available unless you join a lobby via RealtimeClient.OpJoinLobby.
        /// You can join rooms and create them even without being in a lobby. The default lobby is used in that case.
        /// </remarks>
        void OnConnectedToMaster();

        /// <summary>
        /// Called after disconnecting from the Photon server. It could be a failure or an explicit disconnect call
        /// </summary>
        /// <remarks>
        ///  The reason for this disconnect is provided as DisconnectCause.
        /// </remarks>
        void OnDisconnected(DisconnectCause cause);

        /// <summary>
        /// Called when the Name Server provided a list of regions for your title.
        /// </summary>
        /// <remarks>
        /// This callback is called as soon as the list is available. No pings were sent for Best Region selection yet.
        /// If the client is set to connect to the Best Region (lowest ping), one or more regions get pinged.
        /// Not all regions are pinged. As soon as the results are final, the client will connect to the best region,
        /// so you can check the ping results when connected to the Master Server.
        ///
        /// Check the RegionHandler class description, to make use of the provided values.
        /// </remarks>
        /// <param name="regionHandler">The currently used RegionHandler.</param>
        void OnRegionListReceived(RegionHandler regionHandler);


        /// <summary>
        /// Called when your Custom Authentication service responds with additional data.
        /// </summary>
        /// <remarks>
        /// Custom Authentication services can include some custom data in their response.
        /// When present, that data is made available in this callback as Dictionary.
        /// While the keys of your data have to be strings, the values can be either string or a number (in Json).
        /// You need to make extra sure, that the value type is the one you expect. Numbers become (currently) int64.
        ///
        /// Example: void OnCustomAuthenticationResponse(Dictionary&lt;string, object&gt; data) { ... }
        /// </remarks>
        /// <see href="https://doc.photonengine.com/en-us/realtime/current/reference/custom-authentication" target="_blank">Custom Authentication</see>
        void OnCustomAuthenticationResponse(Dictionary<string, object> data);

        /// <summary>
        /// Called when the custom authentication failed. Followed by disconnect!
        /// </summary>
        /// <remarks>
        /// Custom Authentication can fail due to user-input, bad tokens/secrets.
        /// If authentication is successful, this method is not called. Implement OnJoinedLobby() or OnConnectedToMaster() (as usual).
        ///
        /// During development of a game, it might also fail due to wrong configuration on the server side.
        /// In those cases, logging the debugMessage is very important.
        ///
        /// Unless you setup a custom authentication service for your app (in the [Dashboard](https://dashboard.photonengine.com)),
        /// this won't be called!
        /// </remarks>
        /// <param name="debugMessage">Contains a debug message why authentication failed. This has to be fixed during development.</param>
        void OnCustomAuthenticationFailed(string debugMessage);
    }


    /// <summary>Callback message for OnConnected callback.</summary>
    [Obsolete("Rely on OnConnectedToMasterMsg or on the debug logging.")]
    public class OnConnectedMsg
    {
    }

    /// <summary>Callback message for OnConnectedToMaster callback.</summary>
    public class OnConnectedToMasterMsg
    {
    }

    /// <summary>Callback message for OnDisconnected callback.</summary>
    public class OnDisconnectedMsg
    {
        /// <summary>The cause for this disconnect.</summary>
        public DisconnectCause cause;
    }

    /// <summary>Callback message for OnRegionList callback.</summary>
    public class OnRegionListReceivedMsg
    {
        /// <summary>Current RegionHandler instance, containing the regions list.</summary>
        public RegionHandler regionHandler;
    }

    /// <summary>Callback message for OnCustomAuthenticationResponse callback.</summary>
    public class OnCustomAuthenticationResponseMsg
    {
        /// <summary>See OnCustomAuthenticationResponse callback.</summary>
        public Dictionary<string, object> data;
    }

    /// <summary>Callback message for OnCustomAuthenticationFailed callback.</summary>
    public class OnCustomAuthenticationFailedMsg
    {
        /// <summary>Debug message containing hints on why/how the authentication failed.</summary>
        public string debugMessage;
    }


    /// <summary>
    /// Collection of "organizational" callbacks for the Realtime Api to cover the Lobby.
    /// </summary>
    /// <remarks>
    /// Classes that implement this interface must be registered to get callbacks for various situations.
    ///
    /// To register for callbacks, call <see cref="RealtimeClient.AddCallbackTarget"/> and pass the class implementing this interface
    /// To stop getting callbacks, call <see cref="RealtimeClient.RemoveCallbackTarget"/> and pass the class implementing this interface
    ///
    /// </remarks>
    /// \ingroup callbacks
    public interface ILobbyCallbacks
    {

        /// <summary>
        /// Called on entering a lobby on the Master Server. The actual room-list updates will call OnRoomListUpdate.
        /// </summary>
        /// <remarks>
        /// While in the lobby, the roomlist is automatically updated in fixed intervals (which you can't modify in the public cloud).
        /// The room list gets available via OnRoomListUpdate.
        /// </remarks>
        void OnJoinedLobby();

        /// <summary>
        /// Called after leaving a lobby.
        /// </summary>
        /// <remarks>
        /// When you leave a lobby, [OpCreateRoom](@ref RealtimeClient.OpCreateRoom) and [OpJoinRandomRoom](@ref RealtimeClient.OpJoinRandomRoom)
        /// automatically refer to the default lobby.
        /// </remarks>
        void OnLeftLobby();

        /// <summary>
        /// Called for any update of the room-listing while in a lobby (InLobby) on the Master Server.
        /// </summary>
        /// <remarks>
        /// Each item is a RoomInfo which might include custom properties (provided you defined those as lobby-listed when creating a room).
        /// Not all types of lobbies provide a listing of rooms to the client. Some are silent and specialized for server-side matchmaking.
        ///
        /// The list is sorted using two criteria: open or closed, full or not. So the list is composed of three groups, in this order:
        ///
        /// first group: open and not full (joinable).<br/>
        /// second group: full but not closed (not joinable).<br/>
        /// third group: closed (not joinable, could be full or not).<br/>
        ///
        /// In each group, entries do not have any particular order (random).
        ///
        /// The list of rooms (or rooms' updates) is also limited in number, see Lobby Limits.
        /// </remarks>
        void OnRoomListUpdate(List<RoomInfo> roomList);

        /// <summary>
        /// Called when the Master Server sent an update for the Lobby Statistics.
        /// </summary>
        /// <remarks>
        /// This callback has two preconditions:
        /// AppSettings.EnableLobbyStatistics must be set to true, before this client connects.
        /// And the client has to be connected to the Master Server, which is providing the info about lobbies.
        /// </remarks>
        void OnLobbyStatisticsUpdate(List<TypedLobbyInfo> lobbyStatistics);
    }


    /// <summary>Callback message for OnJoinedLobby callback.</summary>
    public class OnJoinedLobbyMsg
    {
    }

    /// <summary>Callback message for OnLeftLobby callback.</summary>
    public class OnLeftLobbyMsg
    {
    }

    /// <summary>Callback message for OnRoomListUpdate callback.</summary>
    public class OnRoomListUpdateMsg
    {
        /// <summary>List of changes for this lobby update.</summary>
        public List<RoomInfo> roomList;

        /// <summary>Internal constructor.</summary>
        internal OnRoomListUpdateMsg(List<RoomInfo> roomList)
        {
            this.roomList = roomList;
        }
    }

    /// <summary>Callback message for OnLobbyStatisticsUpdate callback.</summary>
    public class OnLobbyStatisticsUpdateMsg
    {
        /// <summary>List of statistics about currently used lobbies.</summary>
        public List<TypedLobbyInfo> lobbyStatistics;

        /// <summary>Internal constructor.</summary>
        internal OnLobbyStatisticsUpdateMsg(List<TypedLobbyInfo> lobbyStatistics)
        {
            this.lobbyStatistics = lobbyStatistics;
        }
    }


    /// <summary>
    /// Collection of "organizational" callbacks for the Realtime Api to cover Matchmaking.
    /// </summary>
    /// <remarks>
    /// Classes that implement this interface must be registered to get callbacks for various situations.
    ///
    /// To register for callbacks, call <see cref="RealtimeClient.AddCallbackTarget"/> and pass the class implementing this interface
    /// To stop getting callbacks, call <see cref="RealtimeClient.RemoveCallbackTarget"/> and pass the class implementing this interface
    ///
    /// </remarks>
    /// \ingroup callbacks
    public interface IMatchmakingCallbacks
    {

        /// <summary>
        /// Called when the server sent the response to a FindFriends request.
        /// </summary>
        /// <remarks>
        /// After calling OpFindFriends, the Master Server will cache the friend list and send updates to the friend
        /// list. The friends includes the name, userId, online state and the room (if any) for each requested user/friend.
        ///
        /// Use the friendList to update your UI and store it, if the UI should highlight changes.
        /// </remarks>
        void OnFriendListUpdate(List<FriendInfo> friendList);

        /// <summary>
        /// Called when this client created a room and entered it. OnJoinedRoom() will be called as well.
        /// </summary>
        /// <remarks>
        /// This callback is only called on the client which created a room (see OpCreateRoom).
        ///
        /// As any client might close (or drop connection) anytime, there is a chance that the
        /// creator of a room does not execute OnCreatedRoom.
        ///
        /// If you need specific room properties or a "start signal", implement OnMasterClientSwitched()
        /// and make each new MasterClient check the room's state.
        /// </remarks>
        void OnCreatedRoom();

        /// <summary>
        /// Called when the server couldn't create a room (OpCreateRoom failed).
        /// </summary>
        /// <remarks>
        /// Creating a room may fail for various reasons. Most often, the room already exists (roomname in use) or
        /// the RoomOptions clash and it's impossible to create the room.
        ///
        /// When creating a room fails on a Game Server:
        /// The client will cache the failure internally and returns to the Master Server before it calls the fail-callback.
        /// This way, the client is ready to find/create a room at the moment of the callback.
        /// In this case, the client skips calling OnConnectedToMaster but returning to the Master Server will still call OnConnected.
        /// Treat callbacks of OnConnected as pure information that the client could connect.
        /// </remarks>
        /// <param name="returnCode">Operation ReturnCode from the server.</param>
        /// <param name="message">Debug message for the error.</param>
        void OnCreateRoomFailed(short returnCode, string message);

        /// <summary>
        /// Called when the RealtimeClient entered a room, no matter if this client created it or simply joined.
        /// </summary>
        /// <remarks>
        /// When this is called, you can access the existing players in Room.Players, their custom properties and Room.CustomProperties.
        ///
        /// In this callback, you could create player objects. For example in Unity, instantiate a prefab for the player.
        ///
        /// If you want a match to be started "actively", enable the user to signal "ready" (using OpRaiseEvent or a Custom Property).
        /// </remarks>
        void OnJoinedRoom();

        /// <summary>
        /// Called when a previous OpJoinRoom call failed on the server.
        /// </summary>
        /// <remarks>
        /// Joining a room may fail for various reasons. Most often, the room is full or does not exist anymore
        /// (due to someone else being faster or closing the room).
        ///
        /// When joining a room fails on a Game Server:
        /// The client will cache the failure internally and returns to the Master Server before it calls the fail-callback.
        /// This way, the client is ready to find/create a room at the moment of the callback.
        /// In this case, the client skips calling OnConnectedToMaster but returning to the Master Server will still call OnConnected.
        /// Treat callbacks of OnConnected as pure information that the client could connect.
        /// </remarks>
        /// <param name="returnCode">Operation ReturnCode from the server.</param>
        /// <param name="message">Debug message for the error.</param>
        void OnJoinRoomFailed(short returnCode, string message);

        /// <summary>
        /// Called when a previous OpJoinRandom call failed on the server.
        /// </summary>
        /// <remarks>
        /// The most common causes are that a room is full or does not exist (due to someone else being faster or closing the room).
        ///
        /// This operation is only ever sent to the Master Server. Once a room is found by the Master Server, the client will
        /// head off to the designated Game Server and use the operation Join on the Game Server.
        ///
        /// When using multiple lobbies (via OpJoinLobby or a TypedLobby parameter), another lobby might have more/fitting rooms.<br/>
        /// </remarks>
        /// <param name="returnCode">Operation ReturnCode from the server.</param>
        /// <param name="message">Debug message for the error.</param>
        void OnJoinRandomFailed(short returnCode, string message);

        /// <summary>
        /// Called when the local user/client left a room, so the game's logic can clean up it's internal state.
        /// </summary>
        /// <remarks>
        /// When leaving a room, the RealtimeClient will disconnect the Game Server and connect to the Master Server.
        /// This wraps up multiple internal actions.
        ///
        /// Wait for the callback OnConnectedToMaster, before you use lobbies and join or create rooms.
        ///
        /// OnLeftRoom also gets called, when the application quits.
        /// It makes sense to check static ConnectionHandler.AppQuits before loading scenes in OnLeftRoom().
        /// </remarks>
        void OnLeftRoom();
    }


    /// <summary>Callback message for OnFriendListUpdate callback.</summary>
    public class OnFriendListUpdateMsg
    {
        /// <summary>List of friends for this update.</summary>
        public List<FriendInfo> friendList;

        internal OnFriendListUpdateMsg(List<FriendInfo> friendList)
        {
            this.friendList = friendList;
        }
    }

    /// <summary>Callback message for OnCreatedRoom callback.</summary>
    public class OnCreatedRoomMsg
    {
    }

    /// <summary>Callback message for OnCreateRoomFailed callback.</summary>
    public class OnCreateRoomFailedMsg
    {
        /// <summary>Return code for this callback. See OnCreateRoomFailed.</summary>
        public short returnCode;
        /// <summary>Message for this callback. See OnCreateRoomFailed.</summary>
        public string message;

        internal OnCreateRoomFailedMsg(short returnCode, string message)
        {
            this.returnCode = returnCode;
            this.message = message;
        }

    }

    /// <summary>Callback message for OnJoinedRoom callback.</summary>
    public class OnJoinedRoomMsg
    {
    }

    /// <summary>Callback message for OnJoinRoomFailed callback.</summary>
    public class OnJoinRoomFailedMsg
    {
        /// <summary>Return code for this callback. See OnJoinRoomFailed.</summary>
        public short returnCode;
        /// <summary>Message for this callback. See OnJoinRoomFailed.</summary>
        public string message;

        internal OnJoinRoomFailedMsg(short returnCode, string message)
        {
            this.returnCode = returnCode;
            this.message = message;
        }
    }

    /// <summary>Callback message for OnJoinRandomFailed callback.</summary>
    public class OnJoinRandomFailedMsg
    {
        /// <summary>Return code for this callback. See OnJoinRandomFailed.</summary>
        public short returnCode;
        /// <summary>Message for this callback. See OnJoinRandomFailed.</summary>
        public string message;

        internal OnJoinRandomFailedMsg(short returnCode, string message)
        {
            this.returnCode = returnCode;
            this.message = message;
        }
    }

    /// <summary>Callback message for OnLeftRoom callback.</summary>
    public class OnLeftRoomMsg
    {
    }


    /// <summary>
    /// Collection of "in room" callbacks for the Realtime Api to cover: Players entering or leaving, property updates and Master Client switching.
    /// </summary>
    /// <remarks>
    /// Classes that implement this interface must be registered to get callbacks for various situations.
    ///
    /// To register for callbacks, call <see cref="RealtimeClient.AddCallbackTarget"/> and pass the class implementing this interface
    /// To stop getting callbacks, call <see cref="RealtimeClient.RemoveCallbackTarget"/> and pass the class implementing this interface
    ///
    /// </remarks>
    /// \ingroup callbacks
    public interface IInRoomCallbacks
    {
        /// <summary>
        /// Called when a remote player entered the room. This Player is already added to the playerlist.
        /// </summary>
        /// <remarks>
        /// If your game starts with a certain number of players, this callback can be useful to check the
        /// Room.playerCount and find out if you can start.
        /// </remarks>
        void OnPlayerEnteredRoom(Player newPlayer);

        /// <summary>
        /// Called when a remote player left the room or became inactive. Check otherPlayer.IsInactive.
        /// </summary>
        /// <remarks>
        /// If another player leaves the room or if the server detects a lost connection, this callback will
        /// be used to notify your game logic.
        ///
        /// Depending on the room's setup, players may become inactive, which means they may return and retake
        /// their spot in the room. In such cases, the Player stays in the Room.Players dictionary.
        ///
        /// If the player is not just inactive, it gets removed from the Room.Players dictionary, before
        /// the callback is called.
        /// </remarks>
        void OnPlayerLeftRoom(Player otherPlayer);


        /// <summary>
        /// Called when room properties changed. The propertiesThatChanged contain only the keys that changed.
        /// </summary>
        /// <remarks>
        /// In most cases, this method gets called when some player changes the Room Properties.
        /// However, there are also "Well Known Properties" (which use byte keys) and this callback may include them.
        /// Especially when entering a room, the server will also send the required Well Known Properties and they
        /// are not filtered out for the OnRoomPropertiesUpdate callback.
        ///
        /// You can safely ignore the byte typed keys in propertiesThatChanged.
        ///
        /// Changing properties is usually done by Room.SetCustomProperties.
        /// </remarks>
        /// <param name="propertiesThatChanged"></param>
        void OnRoomPropertiesUpdate(PhotonHashtable propertiesThatChanged);

        /// <summary>
        /// Called when custom player-properties are changed.
        /// </summary>
        /// <remarks>
        /// Changing properties must be done by Player.SetCustomProperties, which causes this callback locally, too.
        /// </remarks>
        /// <param name="targetPlayer">Contains Player that changed.</param>
        /// <param name="changedProps">Contains the properties that changed.</param>
        void OnPlayerPropertiesUpdate(Player targetPlayer, PhotonHashtable changedProps);

        /// <summary>
        /// Called after switching to a new MasterClient when the current one leaves.
        /// </summary>
        /// <remarks>
        /// This is not called when this client enters a room.
        /// The former MasterClient is still in the player list when this method get called.
        /// </remarks>
        void OnMasterClientSwitched(Player newMasterClient);
    }


    /// <summary>Callback message for OnPlayerEnteredRoom callback.</summary>
    public class OnPlayerEnteredRoomMsg
    {
        /// <summary>Reference of player who joined.</summary>
        public Player newPlayer;

        internal OnPlayerEnteredRoomMsg(Player newPlayer)
        {
            this.newPlayer = newPlayer;
        }
    }

    /// <summary>Callback message for OnPlayerLeftRoom callback.</summary>
    public class OnPlayerLeftRoomMsg
    {
        /// <summary>Reference of player who left.</summary>
        public Player otherPlayer;

        internal OnPlayerLeftRoomMsg(Player otherPlayer)
        {
            this.otherPlayer = otherPlayer;
        }
    }

    /// <summary>Callback message for OnRoomPropertiesUpdate callback.</summary>
    public class OnRoomPropertiesUpdateMsg
    {
        /// <summary>Hashtable of properties that changed.</summary>
        public PhotonHashtable changedProps;

        internal OnRoomPropertiesUpdateMsg(PhotonHashtable propertiesThatChanged)
        {
            this.changedProps = propertiesThatChanged;
        }

        /// <summary>Hashtable of properties that changed.</summary>
        [Obsolete("Use changedProps.")]
        public PhotonHashtable propertiesThatChanged
        {
            get { return this.changedProps; }
            set { this.changedProps = value; }
        }
    }

    /// <summary>Callback message for OnPlayerPropertiesUpdate callback.</summary>
    public class OnPlayerPropertiesUpdateMsg
    {
        /// <summary>Reference to player whose properties changed.</summary>
        public Player targetPlayer;
        /// <summary>Hashtable of properties that changed.</summary>
        public PhotonHashtable changedProps;

        internal OnPlayerPropertiesUpdateMsg(Player targetPlayer, PhotonHashtable changedProps)
        {
            this.targetPlayer = targetPlayer;
            this.changedProps = changedProps;
        }
    }

    /// <summary>Callback message for OnMasterClientSwitched callback.</summary>
    public class OnMasterClientSwitchedMsg
    {
        /// <summary>Reference of player who is now the Master Client.</summary>
        public Player newMasterClient;

        internal OnMasterClientSwitchedMsg(Player newMasterClient)
        {
            this.newMasterClient = newMasterClient;
        }
    }

    /// <summary>
    /// Interface for <see cref="EventCode.ErrorInfo"/> event callback for the Realtime Api.
    /// </summary>
    /// <remarks>
    /// Classes that implement this interface must be registered to get callbacks for various situations.
    ///
    /// To register for callbacks, call <see cref="RealtimeClient.AddCallbackTarget"/> and pass the class implementing this interface
    /// To stop getting callbacks, call <see cref="RealtimeClient.RemoveCallbackTarget"/> and pass the class implementing this interface
    ///
    /// </remarks>
    /// \ingroup callbacks
    public interface IErrorInfoCallback
    {
        /// <summary>
        /// Called when the client receives an event from the server indicating that an error happened there.
        /// </summary>
        /// <remarks>
        /// In most cases this could be either:
        /// 1. an error from webhooks plugin (if HasErrorInfo is enabled), read more here:
        /// https://doc.photonengine.com/en-us/realtime/current/gameplay/web-extensions/webhooks#options
        /// 2. an error sent from a custom server plugin via PluginHost.BroadcastErrorInfoEvent, see example here:
        /// https://doc.photonengine.com/en-us/server/current/plugins/manual#handling_http_response
        /// 3. an error sent from the server, for example, when the limit of cached events has been exceeded in the room
        /// (all clients will be disconnected and the room will be closed in this case)
        /// read more here: https://doc.photonengine.com/en-us/realtime/current/gameplay/cached-events#special_considerations
        ///
        /// If you implement <see cref="IOnEventCallback.OnEvent"/> or <see cref="RealtimeClient.EventReceived"/> you will also get this event.
        /// </remarks>
        /// <param name="errorInfo">Object containing information about the error</param>
        void OnErrorInfo(ErrorInfo errorInfo);
    }

    /// <summary>Callback message for OnErrorInfo callback.</summary>
    public class OnErrorInfoMsg
    {
        /// <summary>Debug / error message.</summary>
        public ErrorInfo errorInfo;

        internal OnErrorInfoMsg(ErrorInfo errorInfo)
        {
            this.errorInfo = errorInfo;
        }
    }


    /// <summary>
    /// Event callback for the Realtime Api. Covers events from the server and those sent by clients via OpRaiseEvent.
    /// </summary>
    /// <remarks>
    /// Classes that implement this interface must be registered to get callbacks for various situations.
    ///
    /// To register for callbacks, call <see cref="RealtimeClient.AddCallbackTarget"/> and pass the class implementing this interface
    /// To stop getting callbacks, call <see cref="RealtimeClient.RemoveCallbackTarget"/> and pass the class implementing this interface
    ///
    /// </remarks>
    /// \ingroup callbacks
    public interface IOnEventCallback
    {
        /// <summary>Called for any incoming events.</summary>
        /// <remarks>
        /// To receive events, implement IOnEventCallback in any class and register it via AddCallbackTarget
        /// (either in RealtimeClient or PhotonNetwork).
        ///
        /// With the EventData.Sender you can look up the Player who sent the event.
        ///
        /// It is best practice to assign an eventCode for each different type of content and action, so the Code
        /// will be essential to read the incoming events.
        /// </remarks>
        void OnEvent(EventData photonEvent);
    }


    /// <summary>
    /// Called for any incoming messages. For "raw" messages the message parameter is an ArraySegment&lt;byte&gt;.
    /// </summary>
    /// <remarks>
    /// Classes that implement this interface must be registered to get callbacks for various situations.
    ///
    /// To register for callbacks, call <see cref="RealtimeClient.AddCallbackTarget"/> and pass the class implementing this interface
    /// To stop getting callbacks, call <see cref="RealtimeClient.RemoveCallbackTarget"/> and pass the class implementing this interface
    ///
    /// </remarks>
    /// \ingroup callbacks
    public interface IOnMessageCallback
    {
        /// <summary>Called for any incoming messages. For "raw" messages the message parameter is an ArraySegment&lt;byte&gt;.</summary>
        /// <remarks>
        /// To receive events, implement IOnEventCallback in any class and register it via AddCallbackTarget.
        ///
        /// Raw messages do not contain a pre-defined structure.
        /// It is entirely up to the game logic to send and receive useful binary data.
        /// </remarks>
        void OnMessage(bool isRawMessage, object message);
    }



    internal class CallbackTargetChange
    {
        public readonly object Target;
        /// <summary>Add if true, remove if false.</summary>
        public readonly bool AddTarget;

        public CallbackTargetChange(object target, bool addTarget)
        {
            this.Target = target;
            this.AddTarget = addTarget;
        }
    }

    /// <summary>
    /// Container type for callbacks defined by IConnectionCallbacks. See AddCallbackTarget.
    /// </summary>
    /// <remarks>
    /// While the interfaces of callbacks wrap up the methods that will be called,
    /// the container classes implement a simple way to call a method on all registered objects.
    /// </remarks>
    public class ConnectionCallbacksContainer : List<IConnectionCallbacks>, IConnectionCallbacks
    {
        private readonly RealtimeClient client;

        /// <summary>Constructs a new container for the given client.</summary>
        /// <param name="client">The client which this container related to.</param>
        public ConnectionCallbacksContainer(RealtimeClient client)
        {
            this.client = client;
        }

        /// <summary>Interface implementation.</summary>
        public void OnConnected()
        {
            //this.client.UpdateCallbackTargets();

            //foreach (IConnectionCallbacks target in this)
            //{
            //    target.OnConnected();
            //}
            //this.client.CallbackMessage.Raise(new OnConnectedMsg());
        }

        /// <summary>Interface implementation.</summary>
        public void OnConnectedToMaster()
        {
            this.client.UpdateCallbackTargets();

            foreach (IConnectionCallbacks target in this)
            {
                target.OnConnectedToMaster();
            }
            this.client.CallbackMessage.Raise(new OnConnectedToMasterMsg());
        }

        /// <summary>Interface implementation.</summary>
        public void OnRegionListReceived(RegionHandler regionHandler)
        {
            string summaryString = this.client.AppSettings.BestRegionSummaryFromStorage ?? "N/A";
            Log.Info($"OnRegionListReceived({regionHandler.AvailableRegionCodes}) previous Summary: {summaryString}", this.client.LogLevel, this.client.LogPrefix);
            this.client.UpdateCallbackTargets();

            foreach (IConnectionCallbacks target in this)
            {
                target.OnRegionListReceived(regionHandler);
            }
            this.client.CallbackMessage.Raise(new OnRegionListReceivedMsg() {regionHandler = regionHandler});
        }

        /// <summary>Interface implementation.</summary>
        public void OnDisconnected(DisconnectCause cause)
        {
            if (this.client.Handler != null)
            {
                this.client.Handler.RemoveInstance();
            }

            string debugInfo = string.Empty;
            if (cause != DisconnectCause.ApplicationQuit && cause != DisconnectCause.DisconnectByClientLogic)
            {
                Log.Warn($"OnDisconnected({cause}) PeerId: {this.client.RealtimePeer.PeerID} SystemConnectionSummary: {this.client.SystemConnectionSummary} Server: {this.client.CurrentServerAddress}", this.client.LogLevel, this.client.LogPrefix);
            }
            else
            {
                Log.Info($"OnDisconnected({cause})", this.client.LogLevel, this.client.LogPrefix);
            }
            this.client.UpdateCallbackTargets();

            foreach (IConnectionCallbacks target in this)
            {
                target.OnDisconnected(cause);
            }
            this.client.CallbackMessage.Raise(new OnDisconnectedMsg() {cause = cause});
        }

        /// <summary>Interface implementation.</summary>
        public void OnCustomAuthenticationResponse(Dictionary<string, object> data)
        {
            Log.Info("OnCustomAuthenticationResponse()", this.client.LogLevel, this.client.LogPrefix);
            this.client.UpdateCallbackTargets();

            foreach (IConnectionCallbacks target in this)
            {
                target.OnCustomAuthenticationResponse(data);
            }
            this.client.CallbackMessage.Raise(new OnCustomAuthenticationResponseMsg() {data = data});
        }

        /// <summary>Interface implementation.</summary>
        public void OnCustomAuthenticationFailed(string debugMessage)
        {
            Log.Error($"OnCustomAuthenticationFailed() debugMessage: {debugMessage}", this.client.LogLevel, this.client.LogPrefix);
            this.client.UpdateCallbackTargets();

            foreach (IConnectionCallbacks target in this)
            {
                target.OnCustomAuthenticationFailed(debugMessage);
            }
            this.client.CallbackMessage.Raise(new OnCustomAuthenticationFailedMsg() {debugMessage = debugMessage});
        }
    }


    /// <summary>
    /// Container type for callbacks defined by IMatchmakingCallbacks. See MatchMakingCallbackTargets.
    /// </summary>
    /// <remarks>
    /// While the interfaces of callbacks wrap up the methods that will be called,
    /// the container classes implement a simple way to call a method on all registered objects.
    /// </remarks>
    public class MatchMakingCallbacksContainer : List<IMatchmakingCallbacks>, IMatchmakingCallbacks
    {
        private readonly RealtimeClient client;

        /// <summary>Constructs a new container for the given client.</summary>
        /// <param name="client">The client which this container related to.</param>
        public MatchMakingCallbacksContainer(RealtimeClient client)
        {
            this.client = client;
        }

        /// <summary>Interface implementation.</summary>
        public void OnCreatedRoom()
        {
            Log.Info($"OnCreatedRoom() name: {this.client.CurrentRoom}", this.client.LogLevel, this.client.LogPrefix);
            this.client.UpdateCallbackTargets();

            foreach (IMatchmakingCallbacks target in this)
            {
                target.OnCreatedRoom();
            }
            this.client.CallbackMessage.Raise(new OnCreatedRoomMsg());
        }

        /// <summary>Interface implementation.</summary>
        public void OnJoinedRoom()
        {
            Log.Info($"OnJoinedRoom() {this.client.CurrentRoom}", this.client.LogLevel, this.client.LogPrefix);
            this.client.UpdateCallbackTargets();

            foreach (IMatchmakingCallbacks target in this)
            {
                target.OnJoinedRoom();
            }
            this.client.CallbackMessage.Raise(new OnJoinedRoomMsg());
        }

        /// <summary>Interface implementation.</summary>
        public void OnCreateRoomFailed(short returnCode, string message)
        {
            Log.Error($"OnCreateRoomFailed({returnCode}, \"{message}\")", this.client.LogLevel, this.client.LogPrefix);
            this.client.UpdateCallbackTargets();

            foreach (IMatchmakingCallbacks target in this)
            {
                target.OnCreateRoomFailed(returnCode, message);
            }
            this.client.CallbackMessage.Raise(new OnCreateRoomFailedMsg(returnCode, message));
        }

        /// <summary>Interface implementation.</summary>
        public void OnJoinRandomFailed(short returnCode, string message)
        {
            Log.Warn($"OnJoinRandomFailed({returnCode}, \"{message}\")", this.client.LogLevel, this.client.LogPrefix);
            this.client.UpdateCallbackTargets();

            foreach (IMatchmakingCallbacks target in this)
            {
                target.OnJoinRandomFailed(returnCode, message);
            }
            this.client.CallbackMessage.Raise(new OnJoinRandomFailedMsg(returnCode, message));
        }

        /// <summary>Interface implementation.</summary>
        public void OnJoinRoomFailed(short returnCode, string message)
        {
            Log.Error($"OnJoinRoomFailed({returnCode}, \"{message}\")", this.client.LogLevel, this.client.LogPrefix);
            this.client.UpdateCallbackTargets();

            foreach (IMatchmakingCallbacks target in this)
            {
                target.OnJoinRoomFailed(returnCode, message);
            }
            this.client.CallbackMessage.Raise(new OnJoinRoomFailedMsg(returnCode, message));
        }

        /// <summary>Interface implementation.</summary>
        public void OnLeftRoom()
        {
            Log.Info("OnLeftRoom()", this.client.LogLevel, this.client.LogPrefix);
            this.client.UpdateCallbackTargets();

            foreach (IMatchmakingCallbacks target in this)
            {
                target.OnLeftRoom();
            }
            this.client.CallbackMessage.Raise(new OnLeftRoomMsg());
        }

        /// <summary>Interface implementation.</summary>
        public void OnFriendListUpdate(List<FriendInfo> friendList)
        {
            Log.Debug("OnFriendListUpdate()", this.client.LogLevel, this.client.LogPrefix);
            this.client.UpdateCallbackTargets();

            foreach (IMatchmakingCallbacks target in this)
            {
                target.OnFriendListUpdate(friendList);
            }
            this.client.CallbackMessage.Raise(new OnFriendListUpdateMsg(friendList: friendList));
        }
    }


    /// <summary>
    /// Container type for callbacks defined by IInRoomCallbacks. See InRoomCallbackTargets.
    /// </summary>
    /// <remarks>
    /// While the interfaces of callbacks wrap up the methods that will be called,
    /// the container classes implement a simple way to call a method on all registered objects.
    /// </remarks>
    internal class InRoomCallbacksContainer : List<IInRoomCallbacks>, IInRoomCallbacks
    {
        private readonly RealtimeClient client;

        public InRoomCallbacksContainer(RealtimeClient client)
        {
            this.client = client;
        }

        public void OnPlayerEnteredRoom(Player newPlayer)
        {
            Log.Info($"OnPlayerEnteredRoom() Player: {newPlayer}", this.client.LogLevel, this.client.LogPrefix);
            this.client.UpdateCallbackTargets();

            foreach (IInRoomCallbacks target in this)
            {
                target.OnPlayerEnteredRoom(newPlayer);
            }
            this.client.CallbackMessage.Raise(new OnPlayerEnteredRoomMsg(newPlayer: newPlayer));
        }

        public void OnPlayerLeftRoom(Player otherPlayer)
        {
            Log.Info($"OnPlayerLeftRoom() Player: {otherPlayer}", this.client.LogLevel, this.client.LogPrefix);
            this.client.UpdateCallbackTargets();

            foreach (IInRoomCallbacks target in this)
            {
                target.OnPlayerLeftRoom(otherPlayer);
            }
            this.client.CallbackMessage.Raise(new OnPlayerLeftRoomMsg(otherPlayer: otherPlayer));
        }

        public void OnRoomPropertiesUpdate(PhotonHashtable propertiesThatChanged)
        {
            Log.Debug("OnRoomPropertiesUpdate()", this.client.LogLevel, this.client.LogPrefix);
            this.client.UpdateCallbackTargets();

            foreach (IInRoomCallbacks target in this)
            {
                target.OnRoomPropertiesUpdate(propertiesThatChanged);
            }
            this.client.CallbackMessage.Raise(new OnRoomPropertiesUpdateMsg(propertiesThatChanged: propertiesThatChanged));
        }

        public void OnPlayerPropertiesUpdate(Player targetPlayer, PhotonHashtable changedProp)
        {
            Log.Debug("OnPlayerPropertiesUpdate()", this.client.LogLevel, this.client.LogPrefix);
            this.client.UpdateCallbackTargets();

            foreach (IInRoomCallbacks target in this)
            {
                target.OnPlayerPropertiesUpdate(targetPlayer, changedProp);
            }
            this.client.CallbackMessage.Raise(new OnPlayerPropertiesUpdateMsg(targetPlayer: targetPlayer, changedProps: changedProp));
        }

        public void OnMasterClientSwitched(Player newMasterClient)
        {
            Log.Info("OnMasterClientSwitched()", this.client.LogLevel, this.client.LogPrefix);
            this.client.UpdateCallbackTargets();

            foreach (IInRoomCallbacks target in this)
            {
                target.OnMasterClientSwitched(newMasterClient);
            }
            this.client.CallbackMessage.Raise(new OnMasterClientSwitchedMsg(newMasterClient: newMasterClient));
        }
    }


    /// <summary>
    /// Container type for callbacks defined by ILobbyCallbacks. See LobbyCallbackTargets.
    /// </summary>
    /// <remarks>
    /// While the interfaces of callbacks wrap up the methods that will be called,
    /// the container classes implement a simple way to call a method on all registered objects.
    /// </remarks>
    internal class LobbyCallbacksContainer : List<ILobbyCallbacks>, ILobbyCallbacks
    {
        private readonly RealtimeClient client;

        public LobbyCallbacksContainer(RealtimeClient client)
        {
            this.client = client;
        }

        public void OnJoinedLobby()
        {
            Log.Info("OnJoinedLobby()", this.client.LogLevel, this.client.LogPrefix);
            this.client.UpdateCallbackTargets();

            foreach (ILobbyCallbacks target in this)
            {
                target.OnJoinedLobby();
            }
            this.client.CallbackMessage.Raise(new OnJoinedLobbyMsg());
        }

        public void OnLeftLobby()
        {
            Log.Info("OnLeftLobby()", this.client.LogLevel, this.client.LogPrefix);
            this.client.UpdateCallbackTargets();

            foreach (ILobbyCallbacks target in this)
            {
                target.OnLeftLobby();
            }
            this.client.CallbackMessage.Raise(new OnLeftLobbyMsg());
        }

        public void OnRoomListUpdate(List<RoomInfo> roomList)
        {
            Log.Debug("OnRoomListUpdate()", this.client.LogLevel, this.client.LogPrefix);
            this.client.UpdateCallbackTargets();

            foreach (ILobbyCallbacks target in this)
            {
                target.OnRoomListUpdate(roomList);
            }
            this.client.CallbackMessage.Raise(new OnRoomListUpdateMsg(roomList: roomList));
        }

        public void OnLobbyStatisticsUpdate(List<TypedLobbyInfo> lobbyStatistics)
        {
            Log.Debug("OnLobbyStatisticsUpdate()", this.client.LogLevel, this.client.LogPrefix);
            this.client.UpdateCallbackTargets();

            foreach (ILobbyCallbacks target in this)
            {
                target.OnLobbyStatisticsUpdate(lobbyStatistics);
            }
            this.client.CallbackMessage.Raise(new OnLobbyStatisticsUpdateMsg(lobbyStatistics: lobbyStatistics));
        }
    }


    /// <summary>
    /// Container type for callbacks defined by <see cref="IErrorInfoCallback"/>. See <see cref="RealtimeClient.ErrorInfoCallbackTargets"/>.
    /// </summary>
    /// <remarks>
    /// While the interfaces of callbacks wrap up the methods that will be called,
    /// the container classes implement a simple way to call a method on all registered objects.
    /// </remarks>
    internal class ErrorInfoCallbacksContainer : List<IErrorInfoCallback>, IErrorInfoCallback
    {
        private RealtimeClient client;

        public ErrorInfoCallbacksContainer(RealtimeClient client)
        {
            this.client = client;
        }

        public void OnErrorInfo(ErrorInfo errorInfo)
        {
            Log.Error($"OnErrorInfo({errorInfo.Info})", this.client.LogLevel, this.client.LogPrefix);
            this.client.UpdateCallbackTargets();

            foreach (IErrorInfoCallback target in this)
            {
                target.OnErrorInfo(errorInfo);
            }
            this.client.CallbackMessage.Raise(new OnErrorInfoMsg(errorInfo));
        }
    }
}

#endregion


#region Assets/Photon/Quantum/Runtime/Realtime/Code/CustomTypesUnity.cs

// ----------------------------------------------------------------------------
// <copyright file="CustomTypesUnity.cs" company="Exit Games GmbH">
// Photon Realtime API - Copyright (C) 2022 Exit Games GmbH
// </copyright>
// <summary>Sets up support for Unity-specific types.</summary>
// <author>developer@exitgames.com</author>
// ----------------------------------------------------------------------------



#if SUPPORTED_UNITY
namespace Photon.Realtime
{
    using Photon.Realtime;
    using Photon.Client;
    using UnityEngine;
    using Debug = UnityEngine.Debug;


    /// <summary>
    /// Internally used class, containing de/serialization methods for various Unity-specific classes.
    /// Adding those to the Photon serialization protocol allows you to send them in events, etc.
    /// </summary>
    #if UNITY_6000_5_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    #endif
    internal static class CustomTypesUnity
    {
        private const int SizeV2 = 2 * 4;
        private const int SizeV3 = 3 * 4;
        private const int SizeQuat = 4 * 4;


        /// <summary>Register de/serializer methods for Unity specific types. Makes the types usable in RaiseEvent and PUN.</summary>
        internal static void Register()
        {
            PhotonPeer.RegisterType(typeof(Vector2), (byte) 'W', SerializeVector2, DeserializeVector2);
            PhotonPeer.RegisterType(typeof(Vector3), (byte) 'V', SerializeVector3, DeserializeVector3);
            PhotonPeer.RegisterType(typeof(Quaternion), (byte) 'Q', SerializeQuaternion, DeserializeQuaternion);
        }


        #region Custom De/Serializer Methods

        private static readonly byte[] memVector3 = new byte[SizeV3];

        private static short SerializeVector3(StreamBuffer outStream, object customobject)
        {
            Vector3 vo = (Vector3) customobject;

            int index = 0;
            lock (memVector3)
            {
                byte[] bytes = memVector3;
                MessageProtocol.Serialize(vo.x, bytes, ref index);
                MessageProtocol.Serialize(vo.y, bytes, ref index);
                MessageProtocol.Serialize(vo.z, bytes, ref index);
                outStream.Write(bytes, 0, SizeV3);
            }

            return SizeV3;
        }

        private static object DeserializeVector3(StreamBuffer inStream, short length)
        {
            Vector3 vo = new Vector3();
            if (length != SizeV3)
            {
                return vo;
            }

            lock (memVector3)
            {
                inStream.Read(memVector3, 0, SizeV3);
                int index = 0;
                MessageProtocol.Deserialize(out vo.x, memVector3, ref index);
                MessageProtocol.Deserialize(out vo.y, memVector3, ref index);
                MessageProtocol.Deserialize(out vo.z, memVector3, ref index);
            }

            return vo;
        }


        private static readonly byte[] memVector2 = new byte[SizeV2];

        private static short SerializeVector2(StreamBuffer outStream, object customobject)
        {
            Vector2 vo = (Vector2) customobject;
            lock (memVector2)
            {
                byte[] bytes = memVector2;
                int index = 0;
                MessageProtocol.Serialize(vo.x, bytes, ref index);
                MessageProtocol.Serialize(vo.y, bytes, ref index);
                outStream.Write(bytes, 0, SizeV2);
            }

            return SizeV2;
        }

        private static object DeserializeVector2(StreamBuffer inStream, short length)
        {
            Vector2 vo = new Vector2();
            if (length != SizeV2)
            {
                return vo;
            }

            lock (memVector2)
            {
                inStream.Read(memVector2, 0, SizeV2);
                int index = 0;
                MessageProtocol.Deserialize(out vo.x, memVector2, ref index);
                MessageProtocol.Deserialize(out vo.y, memVector2, ref index);
            }

            return vo;
        }


        private static readonly byte[] memQuarternion = new byte[SizeQuat];

        private static short SerializeQuaternion(StreamBuffer outStream, object customobject)
        {
            Quaternion o = (Quaternion) customobject;

            lock (memQuarternion)
            {
                byte[] bytes = memQuarternion;
                int index = 0;
                MessageProtocol.Serialize(o.w, bytes, ref index);
                MessageProtocol.Serialize(o.x, bytes, ref index);
                MessageProtocol.Serialize(o.y, bytes, ref index);
                MessageProtocol.Serialize(o.z, bytes, ref index);
                outStream.Write(bytes, 0, SizeQuat);
            }

            return 4 * 4;
        }

        private static object DeserializeQuaternion(StreamBuffer inStream, short length)
        {
            Quaternion o = Quaternion.identity;
            if (length != SizeQuat)
            {
                return o;
            }

            lock (memQuarternion)
            {
                inStream.Read(memQuarternion, 0, SizeQuat);
                int index = 0;
                MessageProtocol.Deserialize(out o.w, memQuarternion, ref index);
                MessageProtocol.Deserialize(out o.x, memQuarternion, ref index);
                MessageProtocol.Deserialize(out o.y, memQuarternion, ref index);
                MessageProtocol.Deserialize(out o.z, memQuarternion, ref index);
            }

            return o;
        }

        #endregion
    }
}
#endif

#endregion


#region Assets/Photon/Quantum/Runtime/Realtime/Code/EnterRoomArgs.cs

// -----------------------------------------------------------------------------
// <copyright company="Exit Games GmbH">
// Photon Realtime API - Copyright (C) 2022 Exit Games GmbH
// </copyright>
// <summary>Room creation options.</summary>
// <author>developer@photonengine.com</author>
// -----------------------------------------------------------------------------


namespace Photon.Realtime
{
    using System;


    /// <summary>Parameters for creating rooms.</summary>
    public class EnterRoomArgs
    {
        /// <summary>The name of the room to create. If null, the server generates a unique name. If not null, it must be unique and new or will cause an error.</summary>
        public string RoomName;
        /// <summary>The RoomOptions define the optional behaviour of rooms.</summary>
        public RoomOptions RoomOptions;
        /// <summary>A lobby to attach the new room to. If set, this overrides a joined lobby (if any). Only used when this client creates the room (OpCreateRoom / OpJoinOrCreateRoom); ignored on pure join.</summary>
        public TypedLobby Lobby;
        /// <summary>A list of users who are expected to join the room along with this client. Reserves slots for rooms with MaxPlayers value.</summary>
        public string[] ExpectedUsers;

        /// <summary>Ticket for matchmaking. Provided by a plugin / server and contains a list of party members who should join the same room (among other things).</summary>
        public object Ticket;

        /// <summary>Internally used value to skip some values when the operation is sent to the Master Server.</summary>
        protected internal bool OnGameServer = true; // defaults to true! better send more parameter than too few (GS needs all)
        /// <summary>Internally used value to check which join mode we should call.</summary>
        protected internal JoinMode JoinMode;


        /// <summary>Creates a new instance of EnterRoomArgs with the same referenced values still referencing the same RoomOptions.</summary>
        /// <remarks>
        /// This instance contains a unique reference to the room name, which can be changed
        /// when the server assigns a room name - independent from other clients using the same EnterRoomArgs.
        ///
        /// RealtimeClient.enterRoomArgumentsCache should use a new instance of EnterRoomArgs,
        /// so you can run multiple clients and all share the same EnterRoomArgs initially
        /// but get assigned to individual rooms by the Master Server. If there is only
        /// one instance of EnterRoomArgs, they will all share that, which is a fairly hard to
        /// debug use case.
        /// 
        /// Hence this fix / workaround.
        /// 
        /// It is OK to re-use the RoomOptions on the other hand.
        /// </remarks>
        /// <param name="o">Original EnterRoomArgs to copy values from.</param>
        /// <returns>New instance of EnterRoomArgs, re-using the instance of RoomOptions.</returns>
        internal static EnterRoomArgs ShallowCopyToNewArgs(EnterRoomArgs o)
        {
            EnterRoomArgs result = new EnterRoomArgs();

            if (o != null)
            {
                result.RoomName = o.RoomName;
                result.RoomOptions = o.RoomOptions;
                result.Lobby = o.Lobby;
                result.ExpectedUsers = o.ExpectedUsers;
                result.Ticket = o.Ticket;
                result.JoinMode = o.JoinMode;
            }

            return result;
        }
    }



    /// <summary>Renamed to EnterRoomArgs.</summary>
    [Obsolete("Use EnterRoomArgs")]
    public class EnterRoomParams : EnterRoomArgs
    {
    }
}

#endregion


#region Assets/Photon/Quantum/Runtime/Realtime/Code/Enums.cs

// -----------------------------------------------------------------------
// <copyright file="Enums.cs" company="Exit Games GmbH">
// Photon Realtime API - Copyright (C) 2022 Exit Games GmbH
// </copyright>
// <summary>Enum defines for Photon Realtime API.</summary>
// <author>developer@photonengine.com</author>
// ----------------------------------------------------------------------------



namespace Photon.Realtime
{
    using System;

    #if SUPPORTED_UNITY
    using UnityEngine;
    using Debug = UnityEngine.Debug;
    using SupportClass = Photon.Client.SupportClass;
    #endif

    /// <summary>
    /// State values for a client, which handles switching Photon server types, some operations, etc.
    /// </summary>
    /// \ingroup publicApi
    public enum ClientState
    {
        /// <summary>Peer is created but not used yet.</summary>
        PeerCreated,

        /// <summary>Transition state while connecting to a server. On the Photon Cloud this sends the AppId and AuthenticationValues (UserID).</summary>
        Authenticating,

        /// <summary>Not Used.</summary>
        Authenticated,

        /// <summary>The client sent an OpJoinLobby and if this was done on the Master Server, it will result in. Depending on the lobby, it gets room listings.</summary>
        JoiningLobby,

        /// <summary>The client is in a lobby, connected to the MasterServer. Depending on the lobby, it gets room listings.</summary>
        JoinedLobby,

        /// <summary>Transition from MasterServer to GameServer.</summary>
        DisconnectingFromMasterServer,

        /// <summary>Transition to GameServer (client authenticates and joins/creates a room).</summary>
        ConnectingToGameServer,

        /// <summary>Connected to GameServer (going to auth and join game).</summary>
        ConnectedToGameServer,

        /// <summary>Transition state while joining or creating a room on GameServer.</summary>
        Joining,

        /// <summary>The client entered a room. The CurrentRoom and Players are known and you can now raise events.</summary>
        Joined,

        /// <summary>Transition state when leaving a room.</summary>
        Leaving,

        /// <summary>Transition from GameServer to MasterServer (after leaving a room/game).</summary>
        DisconnectingFromGameServer,

        /// <summary>Connecting to MasterServer (includes sending authentication values).</summary>
        ConnectingToMasterServer,

        /// <summary>The client disconnects (from any server). This leads to state Disconnected.</summary>
        Disconnecting,

        /// <summary>The client is no longer connected (to any server). Connect to MasterServer to go on.</summary>
        Disconnected,

        /// <summary>Connected to MasterServer. You might use matchmaking or join a lobby now.</summary>
        ConnectedToMasterServer,

        /// <summary>Client connects to the NameServer. This process includes low level connecting and setting up encryption. When done, state becomes ConnectedToNameServer.</summary>
        ConnectingToNameServer,

        /// <summary>Client is connected to the NameServer and established encryption already. You should call OpGetRegions.</summary>
        ConnectedToNameServer,

        /// <summary>Clients disconnects (specifically) from the NameServer (usually to connect to the MasterServer).</summary>
        DisconnectingFromNameServer,

        /// <summary>Client was unable to connect to Name Server and will attempt to connect with an alternative network protocol (TCP).</summary>
        ConnectWithFallbackProtocol
    }


    /// <summary>Definition of parameters for encryption data (included in Authenticate operation response).</summary>
    internal class EncryptionDataParameters
    {
        /// <summary>
        /// Key for encryption mode
        /// </summary>
        public const byte Mode = 0;
        /// <summary>
        /// Key for first secret
        /// </summary>
        public const byte Secret1 = 1;
        /// <summary>
        /// Key for second secret
        /// </summary>
        public const byte Secret2 = 2;
    }

    /// <summary>
    /// Internal state, how this peer gets into a particular room (joining it or creating it).
    /// </summary>
    internal enum JoinType
    {
        /// <summary>This client creates a room, gets into it (no need to join) and can set room properties.</summary>
        CreateRoom,

        /// <summary>The room existed already and we join into it (not setting room properties).</summary>
        JoinRoom,

        /// <summary>Done on Master Server and (if successful) followed by a Join on Game Server.</summary>
        JoinRandomRoom,

        /// <summary>Done on Master Server and (if successful) followed by a Join or Create on Game Server.</summary>
        JoinRandomOrCreateRoom,

        /// <summary>Client is either joining or creating a room. On Master- and Game-Server.</summary>
        JoinOrCreateRoom
    }


    /// <summary>Enumeration of causes for Disconnects (used in RealtimeClient.DisconnectedCause).</summary>
    /// <remarks>Read the individual descriptions to find out what to do about this type of disconnect.</remarks>
    public enum DisconnectCause
    {
        /// <summary>No error was tracked.</summary>
        None,

        /// <summary>OnStatusChanged: The server is not available or the address is wrong. Make sure the port is provided and the server is up.</summary>
        ExceptionOnConnect,

        /// <summary>OnStatusChanged: Dns resolution for a hostname failed. The exception for this is being caught and logged with error level.</summary>
        DnsExceptionOnConnect,

        /// <summary>OnStatusChanged: The server address was parsed as IPv4 illegally. An illegal address would be e.g. 192.168.1.300. IPAddress.TryParse() will let this pass but our check won't.</summary>
        ServerAddressInvalid,

        /// <summary>OnStatusChanged: Some internal exception caused the socket code to fail. This may happen if you attempt to connect locally but the server is not available. In doubt: Contact Exit Games.</summary>
        Exception,

        /// <summary>OnStatusChanged: The server disconnected this client due to timing out (missing acknowledgement from the client).</summary>
        ServerTimeout,

        /// <summary>OnStatusChanged: This client detected that the server's responses are not received in due time.</summary>
        ClientTimeout,

        /// <summary>OnStatusChanged: The server disconnected this client from within the room's logic (the C# code).</summary>
        DisconnectByServerLogic,

        /// <summary>OnStatusChanged: The server disconnected this client for unknown reasons.</summary>
        DisconnectByServerReasonUnknown,

        /// <summary>OnOperationResponse: Authenticate in the Photon Cloud with invalid AppId. Update your subscription or contact Exit Games.</summary>
        InvalidAuthentication,

        /// <summary>OnOperationResponse: Authenticate in the Photon Cloud with invalid client values or custom authentication setup in Cloud Dashboard.</summary>
        CustomAuthenticationFailed,

        /// <summary>The authentication ticket should provide access to any Photon Cloud server without doing another authentication-service call. However, the ticket expired.</summary>
        AuthenticationTicketExpired,

        /// <summary>OnOperationResponse: Authenticate (temporarily) failed when using a Photon Cloud subscription without CCU Burst. Update your subscription.</summary>
        MaxCcuReached,

        /// <summary>OnOperationResponse: Authenticate when the app's Photon Cloud subscription is locked to some (other) region(s). Update your subscription or master server address.</summary>
        InvalidRegion,

        /// <summary>OnOperationResponse: Operation that's (currently) not available for this client (not authorized usually). Only tracked for op Authenticate.</summary>
        OperationNotAllowedInCurrentState,

        /// <summary>OnStatusChanged: The client disconnected from within the logic (the C# code).</summary>
        DisconnectByClientLogic,

        /// <summary>The client called an operation too frequently and got disconnected due to hitting the OperationLimit. This triggers a client-side disconnect, too.</summary>
        /// <remarks>To protect the server, some operations have a limit. When an OperationResponse fails with ErrorCode.OperationLimitReached, the client disconnects.</remarks>
        DisconnectByOperationLimit,

        /// <summary>The client received a "Disconnect Message" from the server. Check the debug logs for details.</summary>
        DisconnectByDisconnectMessage,

        /// <summary>Used in case the application quits. Can be useful to not load new scenes or re-connect in OnDisconnected.</summary>
        /// <remarks>ConnectionHandler.OnDisable() will use this, if the Unity engine already called OnApplicationQuit (ConnectionHandler.AppQuits = true).</remarks>
        ApplicationQuit,

        /// <summary>Used by the ConnectionHandler to end a connection for lack of RealtimeClient.Service calls.</summary>
        /// <remarks>
        /// Without calling Service (or SendOutgoingCommands and DispatchIncomingCommands), the network connection does not process
        /// messages and events. This can happen if apps are in the background or the main loop is paused (due to loading assets, etc).
        ///
        /// ConnectionHandler.KeepAliveInBackground defines how long the connection is kept alive without calls to Service.
        /// Closing such connections prevents clients from staying connected "forever" without actually processing network updates
        /// (which would waste CCUs and connections).
        /// </remarks>
        ClientServiceInactivity
    }


    /// <summary>Available server (types) for internally used field: server.</summary>
    /// <remarks>Photon uses 3 different roles of servers: Name Server, Master Server and Game Server.</remarks>
    public enum ServerConnection
    {
        /// <summary>This server is where matchmaking gets done and where clients can get lists of rooms in lobbies.</summary>
        MasterServer,

        /// <summary>This server handles a number of rooms to execute and relay the messages between players (in a room).</summary>
        GameServer,

        /// <summary>This server is used initially to get the address (IP) of a Master Server for a specific region. Not used for Photon OnPremise (self hosted).</summary>
        NameServer
    }


    /// <summary>Defines which sort of app the RealtimeClient is used for: Realtime or Voice.</summary>
    public enum ClientAppType
    {
        /// <summary>Default client type. Detects type by checking AppSettings of one (and only one) is set of: AppIdRealtime, AppIdFusion or AppIdQuantum.</summary>
        Detect,

        /// <summary>Realtime apps are for gaming / interaction. Also used by PUN 2.</summary>
        Realtime,

        /// <summary>Voice apps stream audio.</summary>
        Voice,

        /// <summary>Chat apps distribute messages in channels for a large number of subscribers.</summary>
        Chat,

        /// <summary>Fusion clients are for matchmaking and relay in Photon Fusion.</summary>
        Fusion,

        /// <summary>Quantum clients are for matchmaking and relay in Photon Quantum.</summary>
        Quantum,

        /// <summary>Video apps stream video (and audio).</summary>
        Video,

        /// <summary>Can be used when components work for either App Type.</summary>
        /// <remarks>Have a look at AppSettings.GetAppId(ClientAppType ct).</remarks>
        VoiceOrVideo
    }


    /// <summary>
    /// Defines how the communication gets encrypted.
    /// </summary>
    public enum EncryptionMode
    {
        /// <summary>
        /// This is the default encryption mode: Messages get encrypted only on demand (when you send operations with the "encrypt" parameter set to true).
        /// </summary>
        PayloadEncryption,

        ///// <summary>
        ///// With this encryption mode for UDP, the connection gets setup and all further datagrams get encrypted almost entirely. On-demand message encryption (like in PayloadEncryption) is unavailable.
        ///// </summary>
        //DatagramEncryption = 10,
        ///// <summary>
        ///// With this encryption mode for UDP, the connection gets setup with random sequence numbers and all further datagrams get encrypted almost entirely. On-demand message encryption (like in PayloadEncryption) is unavailable.
        ///// </summary>
        //DatagramEncryptionRandomSequence = 11,
        ///// <summary>
        ///// Same as above except that GCM mode is used to encrypt data.
        ///// </summary>
        //DatagramEncryptionGCMRandomSequence = 12,
        /// <summary>
        /// Datagram Encryption with GCM.
        /// </summary>
        DatagramEncryptionGCM = 13,
    }


    /// <summary>Used in the RoomOptionFlags parameter, this bitmask toggles options in the room.</summary>
    [Flags]
    internal enum RoomOptionBit : int
    {
        CheckUserOnJoin = 0x01,           // toggles a check of the UserId when joining (enabling returning to a game)
        DeleteCacheOnLeave = 0x02,        // deletes cache on leave
        SuppressRoomEvents = 0x04,        // suppresses all room events
        PublishUserId = 0x08,             // signals that we should publish userId
        DeleteNullProps = 0x10,           // signals that we should remove property if its value was set to null. see RoomOption to Delete Null Properties
        BroadcastPropsChangeToAll = 0x20, // signals that we should send PropertyChanged event to all room players including initiator
        SuppressPlayerInfo = 0x40,        // disables events join and leave from the server as well as property broadcasts in a room (to minimize traffic)
    }


    /// <summary>
    /// ErrorCode defines the default codes associated with Photon client/server communication.
    /// </summary>
    public class ErrorCode
    {
        /// <summary>(0) is always "OK", anything else an error or specific situation.</summary>
        public const int Ok = 0;

        // server - Photon low(er) level: <= 0

        /// <summary>
        /// (-3) Operation can't be executed yet (e.g. OpJoin can't be called before being authenticated, RaiseEvent cant be used before getting into a room).
        /// </summary>
        /// <remarks>
        /// Before you call any operations on the Cloud servers, the automated client workflow must complete its authorization.
        /// Wait until State is: JoinedLobby or ConnectedToMasterServer
        /// </remarks>
        public const int OperationNotAllowedInCurrentState = -3;

        /// <summary>(-2) The operation you called could not be executed on the server.</summary>
        /// <remarks>
        /// Make sure you are connected to the server you expect.
        ///
        /// This code is used in several cases:
        /// The arguments/parameters of the operation might be out of range, missing entirely or conflicting.
        /// The operation you called is not implemented on the server (application). Server-side plugins affect the available operations.
        /// </remarks>
        public const int InvalidOperation = -2;

        /// <summary>(-1) Something went wrong in the server. Try to reproduce and contact Exit Games.</summary>
        public const int InternalServerError = -1;

        // server - client: 0x7FFF and down
        // logic-level error codes start with short.max

        /// <summary>(32767) Authentication failed. Possible cause: AppId is unknown to Photon (in cloud service).</summary>
        public const int InvalidAuthentication = 0x7FFF;

        /// <summary>(32766) GameId (name) already in use (can't create another). Change name.</summary>
        public const int GameIdAlreadyExists = 0x7FFF - 1;

        /// <summary>(32765) Game is full. This rarely happens when some player joined the room before your join completed.</summary>
        public const int GameFull = 0x7FFF - 2;

        /// <summary>(32764) Game is closed and can't be joined. Join another game.</summary>
        public const int GameClosed = 0x7FFF - 3;

        /// <summary>(32762) All servers are busy. This is a temporary issue and the game logic should try again after a brief wait time.</summary>
        /// <remarks>
        /// This error may happen for all operations that create rooms. The operation response will contain this error code.
        ///
        /// This error is very unlikely to happen as we monitor load on all servers and add them on demand.
        /// However, it's good to be prepared for a shortage of machines or surge in CCUs.
        /// </remarks>
        public const int ServerFull = 0x7FFF - 5;

        /// <summary>(32761) Not in use currently.</summary>
        public const int UserBlocked = 0x7FFF - 6;

        /// <summary>(32760) Random matchmaking only succeeds if a room exists that is neither closed nor full. Repeat in a few seconds or create a new room.</summary>
        public const int NoRandomMatchFound = 0x7FFF - 7;

        /// <summary>(32758) Join can fail if the room (name) is not existing (anymore). This can happen when players leave while you join.</summary>
        public const int GameDoesNotExist = 0x7FFF - 9;

        /// <summary>(32757) Authorization on the Photon Cloud failed because the concurrent users (CCU) limit of the app's subscription is reached.</summary>
        /// <remarks>
        /// Unless you have a plan with "CCU Burst", clients might fail the authentication step during connect.
        /// Affected client are unable to call operations. Please note that players who end a game and return
        /// to the master server will disconnect and re-connect, which means that they just played and are rejected
        /// in the next minute / re-connect.
        /// This is a temporary measure. Once the CCU is below the limit, players will be able to connect an play again.
        ///
        /// OpAuthorize is part of connection workflow but only on the Photon Cloud, this error can happen.
        /// Self-hosted Photon servers with a CCU limited license won't let a client connect at all.
        /// </remarks>
        public const int MaxCcuReached = 0x7FFF - 10;

        /// <summary>(32756) Authorization on the Photon Cloud failed because the app's subscription does not allow to use a particular region's server.</summary>
        /// <remarks>
        /// Some subscription plans for the Photon Cloud are region-bound. Servers of other regions can't be used then.
        /// Check your master server address and compare it with your Photon Cloud Dashboard's info.
        /// https://dashboard.photonengine.com
        ///
        /// OpAuthorize is part of connection workflow but only on the Photon Cloud, this error can happen.
        /// Self-hosted Photon servers with a CCU limited license won't let a client connect at all.
        /// </remarks>
        public const int InvalidRegion = 0x7FFF - 11;

        /// <summary>
        /// (32755) Custom Authentication of the user failed due to setup reasons (see Cloud Dashboard) or the provided user data (like username or token). Check error message for details.
        /// </summary>
        public const int CustomAuthenticationFailed = 0x7FFF - 12;

        /// <summary>(32753) The Authentication ticket expired. Usually, this is refreshed behind the scenes. Connect (and authorize) again.</summary>
        public const int AuthenticationTicketExpired = 0x7FF1;

        /// <summary>
        /// (32752) A server-side plugin or WebHook failed and reported an error. Check the OperationResponse.DebugMessage.
        /// </summary>
        /// <remarks>A typical case is when a plugin prevents a user from creating or joining a room.
        /// If this is prohibited, that reports to the client as a plugin error.<br/>
        /// Same for WebHooks.</remarks>
        public const int PluginReportedError = 0x7FFF - 15;

        /// <summary>
        /// (32751) CreateGame/JoinGame/Join operation fails if expected plugin does not correspond to loaded one.
        /// </summary>
        public const int PluginMismatch = 0x7FFF - 16;

        /// <summary>
        /// (32750) for join requests. Indicates the current peer already called join and is joined to the room.
        /// </summary>
        public const int JoinFailedPeerAlreadyJoined = 32750; // 0x7FFF - 17,

        /// <summary>
        /// (32749)  for join requests. Indicates the list of InactiveActors already contains an actor with the requested ActorNr or UserId.
        /// </summary>
        public const int JoinFailedFoundInactiveJoiner = 32749; // 0x7FFF - 18,

        /// <summary>
        /// (32748) for join requests. Indicates the list of Actors (active and inactive) did not contain an actor with the requested ActorNr or UserId.
        /// </summary>
        public const int JoinFailedWithRejoinerNotFound = 32748; // 0x7FFF - 19,

        /// <summary>
        /// (32747) for join requests. Note: for future use - Indicates the requested UserId was found in the ExcludedList.
        /// </summary>
        public const int JoinFailedFoundExcludedUserId = 32747; // 0x7FFF - 20,

        /// <summary>
        /// (32746) for join requests. Indicates the list of ActiveActors already contains an actor with the requested ActorNr or UserId.
        /// </summary>
        public const int JoinFailedFoundActiveJoiner = 32746; // 0x7FFF - 21,

        /// <summary>
        /// (32745)  for SetProperties and RaiseEvent (if flag HttpForward is true) requests. Indicates the maximum allowed http requests per minute was reached.
        /// </summary>
        public const int HttpLimitReached = 32745; // 0x7FFF - 22,

        /// <summary>
        /// (32744) for WebRpc requests. Indicates the the call to the external service failed.
        /// </summary>
        public const int ExternalHttpCallFailed = 32744; // 0x7FFF - 23,

        /// <summary>
        /// (32743) for operations with defined limits (as in calls per second, content count or size).
        /// </summary>
        public const int OperationLimitReached = 32743; // 0x7FFF - 24,

        /// <summary>
        /// (32742) Server error during matchmaking with slot reservation. E.g. the reserved slots can not exceed MaxPlayers.
        /// </summary>
        public const int SlotError = 32742; // 0x7FFF - 25,

        /// <summary>
        /// (32741) Server will react with this error if invalid encryption parameters provided by token
        /// </summary>
        public const int InvalidEncryptionParameters = 32741; // 0x7FFF - 24,

    }


    /// <summary>
    /// Class for constants. These (byte) values define "well known" properties for an Actor / Player.
    /// </summary>
    /// <remarks>
    /// These constants are used internally.
    /// "Custom properties" have to use a string-type as key. They can be assigned at will.
    /// </remarks>
    public class ActorProperties
    {
        /// <summary>(255) Name of a player/actor.</summary>
        [Obsolete("Renamed. Use ActorProperties.NickName.")]
        public const byte PlayerName = 255;

        /// <summary>(255) NickName of a player/actor.</summary>
        public const byte NickName = 255;

        /// <summary>(254) Tells you if the player is currently in this game (getting events live).</summary>
        /// <remarks>A server-set value for async games, where players can leave the game and return later.</remarks>
        public const byte IsInactive = 254;

        /// <summary>(253) UserId of the player. Sent when room gets created with RoomOptions.PublishUserId = true.</summary>
        public const byte UserId = 253;
    }


    /// <summary>
    /// Class for constants. These (byte) values are for "well known" room/game properties used in Photon Realtime.
    /// </summary>
    /// <remarks>
    /// These constants are used internally.
    /// "Custom properties" have to use a string-type as key. They can be assigned at will.
    /// </remarks>
    public class GamePropertyKey
    {
        /// <summary>(255) Max number of players that "fit" into this room. 0 is for "unlimited".</summary>
        public const byte MaxPlayers = 255;

        /// <summary>(243) Integer-typed max number of players that "fit" into a room. 0 is for "unlimited". Important: Code changed. See remarks.</summary>
        /// <remarks>This was code 244 for a brief time (Realtime v4.1.7.2 to v4.1.7.4) and those versions must be replaced or edited!</remarks>
        public const byte MaxPlayersInt = 243;

        /// <summary>(254) Makes this room listed or not in the lobby on master.</summary>
        public const byte IsVisible = 254;

        /// <summary>(253) Allows more players to join a room (or not).</summary>
        public const byte IsOpen = 253;

        /// <summary>(252) Current count of players in the room. Used only in the lobby on master.</summary>
        public const byte PlayerCount = 252;

        /// <summary>(251) True if the room is to be removed from room listing (used in update to room list in lobby on master)</summary>
        public const byte Removed = 251;

        /// <summary>(250) A list of the room properties to pass to the RoomInfo list in a lobby. This is used in CreateRoom, which defines this list once per room.</summary>
        public const byte PropsListedInLobby = 250;

        /// <summary>(249) Equivalent of Operation Join parameter CleanupCacheOnLeave.</summary>
        public const byte CleanupCacheOnLeave = 249;

        /// <summary>(248) Code for MasterClientId, which is synced by server. When sent as op-parameter this is (byte)203. As room property this is (byte)248.</summary>
        /// <remarks>Tightly related to ParameterCode.MasterClientId.</remarks>
        public const byte MasterClientId = (byte)248;

        /// <summary>(247) Code for ExpectedUsers in a room. Matchmaking keeps a slot open for the players with these userIDs.</summary>
        public const byte ExpectedUsers = (byte)247;

        /// <summary>(246) Player Time To Live. How long any player can be inactive (due to disconnect or leave) before the user gets removed from the playerlist (freeing a slot).</summary>
        public const byte PlayerTtl = (byte)246;

        /// <summary>(245) Room Time To Live. How long a room stays available (and in server-memory), after the last player becomes inactive. After this time, the room gets persisted or destroyed.</summary>
        public const byte EmptyRoomTtl = (byte)245;
    }


    /// <summary>
    /// Class for constants. These values are for events defined by Photon Realtime.
    /// </summary>
    /// <remarks>They start at 255 and go DOWN. Your own in-game events can start at 0. These constants are used internally.</remarks>
    public class EventCode
    {
        /// <summary>(230) Initial list of RoomInfos (in lobby on Master)</summary>
        public const byte GameList = 230;

        /// <summary>(229) Update of RoomInfos to be merged into "initial" list (in lobby on Master)</summary>
        public const byte GameListUpdate = 229;

        /// <summary>(228) Currently not used. State of queueing in case of server-full</summary>
        public const byte QueueState = 228;

        /// <summary>(227) Currently not used. Event for matchmaking</summary>
        public const byte Match = 227;

        /// <summary>(226) Event with stats about this application (players, rooms, etc)</summary>
        public const byte AppStats = 226;

        /// <summary>(224) This event provides a list of lobbies with their player and game counts.</summary>
        public const byte LobbyStats = 224;

        /// <summary>(255) Event Join: someone joined the game. The new actorNumber is provided as well as the properties of that actor (if set in OpJoin).</summary>
        public const byte Join = (byte)255;

        /// <summary>(254) Event Leave: The player who left the game can be identified by the actorNumber.</summary>
        public const byte Leave = (byte)254;

        /// <summary>(253) When you call OpSetProperties with the broadcast option "on", this event is fired. It contains the properties being set.</summary>
        public const byte PropertiesChanged = (byte)253;

        /// (252) When player left game unexpected and the room has a playerTtl != 0, this event is fired to let everyone know about the timeout.
        /// Obsolete. Replaced by Leave. public const byte Disconnect = LiteEventCode.Disconnect;

        /// <summary>(251) Sent by Photon Cloud when a plugin-call or webhook-call failed or events cache limit exceeded. Usually, the execution on the server continues, despite the issue. Contains: ParameterCode.Info.</summary>
        /// <seealso href="https://doc.photonengine.com/en-us/realtime/current/reference/webhooks#options"/>
        public const byte ErrorInfo = 251;

        /// <summary>(250) Sent by Photon whent he event cache slice was changed. Done by OpRaiseEvent.</summary>
        public const byte CacheSliceChanged = 250;

        /// <summary>(223) Sent by Photon to update a token before it times out.</summary>
        public const byte AuthEvent = 223;

        /// <summary>(220) Used with some first party plugins (e.g. Matchmaking Tickets and Voice Interest Management).</summary>
        /// <remarks>The content of a CommandEvent is of type object[] and the first entry in it a byte naming the use. Refer to CommandEventSubcode.</remarks>
        public const byte CommandEvent = 220;
    }


    /// <summary>Class for constants. Codes for parameters of Operations and Events.</summary>
    /// <remarks>These constants are used internally.</remarks>
    public class ParameterCode
    {
        /// <summary>(237) A bool parameter for creating games. If set to true, no room events are sent to the clients on join and leave. Default: false (and not sent).</summary>
        public const byte SuppressRoomEvents = 237;

        /// <summary>(236) Time To Live (TTL) for a room when the last player leaves. Keeps room in memory for case a player re-joins soon. In milliseconds.</summary>
        public const byte EmptyRoomTTL = 236;

        /// <summary>(235) Time To Live (TTL) for an 'actor' in a room. If a client disconnects, this actor is inactive first and removed after this timeout. In milliseconds.</summary>
        public const byte PlayerTTL = 235;

        /// <summary>(234) Optional parameter of OpRaiseEvent and OpSetCustomProperties to forward the event/operation to a web-service.</summary>
        public const byte EventForward = 234;

        /// <summary>(233) Used in EvLeave to describe if a user is inactive (and might come back) or not. In rooms with PlayerTTL, becoming inactive is the default case.</summary>
        public const byte IsInactive = (byte)233;

        /// <summary>(232) Used when creating rooms to define if any userid can join the room only once.</summary>
        public const byte CheckUserOnJoin = (byte)232;

        /// <summary>(231) Code for "Check And Swap" (CAS) when changing properties.</summary>
        public const byte ExpectedValues = (byte)231;

        /// <summary>(230) Address of a (game) server to use.</summary>
        public const byte Address = 230;

        /// <summary>(229) Count of players in this application in a rooms (used in stats event)</summary>
        public const byte PeerCount = 229;

        /// <summary>(228) Count of games in this application (used in stats event)</summary>
        public const byte GameCount = 228;

        /// <summary>(227) Count of players on the master server (in this app, looking for rooms)</summary>
        public const byte MasterPeerCount = 227;

        /// <summary>(225) User's ID</summary>
        public const byte UserId = 225;

        /// <summary>(224) Your application's ID: a name on your own Photon or a GUID on the Photon Cloud</summary>
        public const byte ApplicationId = 224;

        /// <summary>(223) Not used currently (as "Position"). If you get queued before connect, this is your position</summary>
        public const byte Position = 223;

        /// <summary>(223) Modifies the matchmaking algorithm used for OpJoinRandom. Allowed parameter values are defined in enum MatchmakingMode.</summary>
        public const byte MatchMakingType = 223;

        /// <summary>(222) List of RoomInfos about open / listed rooms</summary>
        public const byte GameList = 222;

        /// <summary>(221) Internally used to establish encryption</summary>
        public const byte Token = 221;

        /// <summary>(220) Version of your application</summary>
        public const byte AppVersion = 220;

        /// <summary>(255) Code for the gameId/roomName (a unique name per room). Used in OpJoin and similar.</summary>
        public const byte RoomName = (byte)255;

        /// <summary>(250) Code for broadcast parameter of OpSetProperties method.</summary>
        public const byte Broadcast = (byte)250;

        /// <summary>(252) Code for list of players in a room.</summary>
        public const byte ActorList = (byte)252;

        /// <summary>(254) Code of the Actor of an operation. Used for property get and set.</summary>
        public const byte ActorNr = (byte)254;

        /// <summary>(249) Code for property set (PhotonHashtable).</summary>
        public const byte PlayerProperties = (byte)249;

        /// <summary>(245) Code of data/custom content of an event. Used in OpRaiseEvent.</summary>
        public const byte CustomEventContent = (byte)245;

        /// <summary>(245) Code of data of an event. Used in OpRaiseEvent.</summary>
        public const byte Data = (byte)245;

        /// <summary>(244) Code used when sending some code-related parameter, like OpRaiseEvent's event-code.</summary>
        /// <remarks>This is not the same as the Operation's code, which is no longer sent as part of the parameter Dictionary in Photon 3.</remarks>
        public const byte Code = (byte)244;

        /// <summary>(248) Code for property set (PhotonHashtable).</summary>
        public const byte GameProperties = (byte)248;

        /// <summary>
        /// (251) Code for property-set (PhotonHashtable). This key is used when sending only one set of properties.
        /// If either ActorProperties or GameProperties are used (or both), check those keys.
        /// </summary>
        public const byte Properties = (byte)251;

        /// <summary>(253) Code of the target Actor of an operation. Used for property set. Is 0 for game</summary>
        public const byte TargetActorNr = (byte)253;

        /// <summary>(246) Code to select the receivers of events (used in Lite, Operation RaiseEvent).</summary>
        public const byte ReceiverGroup = (byte)246;

        /// <summary>(247) Code for caching events while raising them.</summary>
        public const byte Cache = (byte)247;

        /// <summary>(241) Bool parameter of CreateGame Operation. If true, server cleans up roomcache of leaving players (their cached events get removed).</summary>
        public const byte CleanupCacheOnLeave = (byte)241;

        /// <summary>(240) Code for "group" operation-parameter (as used in Op RaiseEvent).</summary>
        public const byte Group = 240;

        /// <summary>(239) The "Remove" operation-parameter can be used to remove something from a list. E.g. remove groups from player's interest groups.</summary>
        public const byte Remove = 239;

        /// <summary>(239) Used in Op Join to define if UserIds of the players are broadcast in the room. Useful for FindFriends and reserving slots for expected users.</summary>
        public const byte PublishUserId = 239;

        /// <summary>(238) The "Add" operation-parameter can be used to add something to some list or set. E.g. add groups to player's interest groups.</summary>
        public const byte Add = 238;

        /// <summary>(218) Content for EventCode.ErrorInfo and internal debug operations.</summary>
        public const byte Info = 218;

        /// <summary>(217) This key's (byte) value defines the target custom authentication type/service the client connects with. Used in OpAuthenticate</summary>
        public const byte ClientAuthenticationType = 217;

        /// <summary>(216) This key's (string) value provides parameters sent to the custom authentication type/service the client connects with. Used in OpAuthenticate</summary>
        public const byte ClientAuthenticationParams = 216;

        /// <summary>(215) The JoinMode enum defines which variant of joining a room will be executed: Join only if available, create if not exists or re-join.</summary>
        public const byte JoinMode = 215;

        /// <summary>(214) This key's (string or byte[]) value provides parameters sent to the custom authentication service setup in Photon Dashboard. Used in OpAuthenticate</summary>
        public const byte ClientAuthenticationData = 214;

        /// <summary>(203) Code for MasterClientId, which is synced by server. When sent as op-parameter this is code 203.</summary>
        /// <remarks>Tightly related to GamePropertyKey.MasterClientId.</remarks>
        public const byte MasterClientId = (byte)203;

        /// <summary>(1) Used in Op FindFriends request. Value must be string[] of friends to look up.</summary>
        public const byte FindFriendsRequestList = (byte)1;

        /// <summary>(2) Used in Op FindFriends request. An integer containing option-flags to filter the results.</summary>
        public const byte FindFriendsOptions = (byte)2;

        /// <summary>(1) Used in Op FindFriends response. Contains bool[] list of online states (false if not online).</summary>
        public const byte FindFriendsResponseOnlineList = (byte)1;

        /// <summary>(2) Used in Op FindFriends response. Contains string[] of room names ("" where not known or no room joined).</summary>
        public const byte FindFriendsResponseRoomIdList = (byte)2;

        /// <summary>(213) Used in matchmaking-related methods and when creating a room to name a lobby (to join or to attach a room to).</summary>
        public const byte LobbyName = (byte)213;

        /// <summary>(212) Used in matchmaking-related methods and when creating a room to define the type of a lobby. Combined with the lobby name this identifies the lobby.</summary>
        public const byte LobbyType = (byte)212;

        /// <summary>(211) This (optional) parameter can be sent in Op Authenticate to turn on Lobby Stats (info about lobby names and their user- and game-counts).</summary>
        public const byte LobbyStats = (byte)211;

        /// <summary>(210) Used for region values in OpAuth and OpGetRegions.</summary>
        public const byte Region = (byte)210;

        /// <summary>Obsolete (WebRPC removed in v5). (209) Path of the WebRPC that got called. Also known as "WebRpc Name". Type: string.</summary>
        public const byte UriPath = 209;

        /// <summary>Obsolete (WebRPC removed in v5). (208) Parameters for a WebRPC as: Dictionary&lt;string, object&gt;. This will get serialized to JSon.</summary>
        public const byte WebRpcParameters = 208;

        /// <summary>Obsolete (WebRPC removed in v5). (207) ReturnCode for the WebRPC, as sent by the web service (not by Photon, which uses ErrorCode). Type: byte.</summary>
        public const byte WebRpcReturnCode = 207;

        /// <summary>Obsolete (WebRPC removed in v5). (206) Message returned by WebRPC server. Analog to Photon's debug message. Type: string.</summary>
        public const byte WebRpcReturnMessage = 206;

        /// <summary>(205) Used to define a "slice" for cached events. Slices can easily be removed from cache. Type: int.</summary>
        public const byte CacheSliceIndex = 205;

        /// <summary>(204) Informs the server of the expected plugin setup.</summary>
        /// <remarks>
        /// The operation will fail in case of a plugin mismatch returning error code PluginMismatch 32751(0x7FFF - 16).
        /// Setting string[]{} means the client expects no plugin to be setup.
        /// Note: for backwards compatibility null omits any check.
        /// </remarks>
        public const byte Plugins = 204;

        /// <summary>(202) Used by the server in Operation Responses, when it sends the nickname of the client (the user's nickname).</summary>
        public const byte NickName = 202;

        /// <summary>(201) Informs user about name of plugin load to game</summary>
        public const byte PluginName = 201;

        /// <summary>(200) Informs user about version of plugin load to game</summary>
        public const byte PluginVersion = 200;

        /// <summary>(196) Cluster info provided in OpAuthenticate/OpAuthenticateOnce responses.</summary>
        public const byte Cluster = 196;

        /// <summary>(195) Protocol which will be used by client to connect master/game servers. Used for nameserver.</summary>
        public const byte ExpectedProtocol = 195;

        /// <summary>(194) Set of custom parameters which are sent in auth request.</summary>
        public const byte CustomInitData = 194;

        /// <summary>(193) How are we going to encrypt data.</summary>
        public const byte EncryptionMode = 193;

        /// <summary>(192) Parameter of Authentication, which contains encryption keys (depends on AuthMode and EncryptionMode).</summary>
        public const byte EncryptionData = 192;

        /// <summary>(191) An int parameter summarizing several boolean room-options with bit-flags.</summary>
        public const byte RoomOptionFlags = 191;

        /// <summary>(190) A matchmaking ticket provided from the server side. With these tickets, the server can define various values to be used in matchmaking.</summary>
        public const byte Ticket = 190;

        /// <summary>(189) With this value in a Ticket, the server can define a party / group for matchmaking. Groups will be matched into the same game (as soon as one was found).</summary>
        /// <remarks>This is defined in tickets and not sent by the clients. Here for completeness.</remarks>
        public const byte MatchmakingGroupId = 189;

        /// <summary>(188) Parameter key to let the server know it may queue the client in low-ccu matchmaking situations.</summary>
        public const byte AllowRepeats = 188;
    }


    /// <summary>
    /// Class for constants. Contains operation codes.
    /// </summary>
    /// <remarks>These constants are used internally.</remarks>
    public class OperationCode
    {
        /// <summary>(231) Authenticates this peer and connects to a virtual application</summary>
        public const byte AuthenticateOnce = 231;

        /// <summary>(230) Authenticates this peer and connects to a virtual application</summary>
        public const byte Authenticate = 230;

        /// <summary>(229) Joins lobby (on master)</summary>
        public const byte JoinLobby = 229;

        /// <summary>(228) Leaves lobby (on master)</summary>
        public const byte LeaveLobby = 228;

        /// <summary>(227) Creates a game (or fails if name exists)</summary>
        public const byte CreateGame = 227;

        /// <summary>(226) Join game (by name)</summary>
        public const byte JoinGame = 226;

        /// <summary>(225) Joins random game (on master)</summary>
        public const byte JoinRandomGame = 225;

        // public const byte CancelJoinRandom = 224; // obsolete, cause JoinRandom no longer is a "process". now provides result immediately

        /// <summary>(254) Code for OpLeave, to get out of a room.</summary>
        public const byte Leave = (byte)254;

        /// <summary>(253) Raise event (in a room, for other actors/players)</summary>
        public const byte RaiseEvent = (byte)253;

        /// <summary>(252) Set Properties (of room or actor/player)</summary>
        public const byte SetProperties = (byte)252;

        /// <summary>(251) Get Properties</summary>
        public const byte GetProperties = (byte)251;

        /// <summary>(248) Operation code to change interest groups in Rooms (Lite application and extending ones).</summary>
        public const byte ChangeGroups = (byte)248;

        /// <summary>(222) Request the rooms and online status for a list of friends (by name, which should be unique).</summary>
        public const byte FindFriends = 222;

        /// <summary>(221) Request statistics about a specific list of lobbies (their user and game count).</summary>
        public const byte GetLobbyStats = 221;

        /// <summary>(220) Get list of regional servers from a NameServer.</summary>
        public const byte GetRegions = 220;

        /// <summary>(218) Operation to set some server settings. Used with different parameters on various servers.</summary>
        public const byte ServerSettings = 218;

        /// <summary>(217) Get the game list matching a supplied sql filter (SqlListLobby only) </summary>
        public const byte GetGameList = 217;
    }

    /// <summary>Defines possible values for OpJoinRoom and OpJoinOrCreate. It tells the server if the room can be only be joined normally, created implicitly or found on a web-service for Turnbased games.</summary>
    /// <remarks>These values are not directly used by a game but implicitly set.</remarks>
    public enum JoinMode : byte
    {
        /// <summary>Regular join. The room must exist.</summary>
        Default = 0,

        /// <summary>Join or create the room if it's not existing. Used for OpJoinOrCreate for example.</summary>
        CreateIfNotExists = 1,

        /// <summary>The room might be out of memory and should be loaded (if possible) from a Turnbased web-service.</summary>
        JoinOrRejoin = 2,

        /// <summary>Only re-join will be allowed. If the user is not yet in the room, this will fail.</summary>
        RejoinOnly = 3,
    }

    /// <summary>
    /// Options for matchmaking rules for OpJoinRandom.
    /// </summary>
    public enum MatchmakingMode : byte
    {
        /// <summary>Fills up rooms (oldest first) to get players together as fast as possible. Default.</summary>
        /// <remarks>Makes most sense with MaxPlayers > 0 and games that can only start with more players.</remarks>
        FillRoom = 0,

        /// <summary>Distributes players across available rooms sequentially but takes filter into account. Without filter, rooms get players evenly distributed.</summary>
        SerialMatching = 1,

        /// <summary>Joins a (fully) random room. Expected properties must match but aside from this, any available room might be selected.</summary>
        RandomMatching = 2
    }


    /// <summary>
    /// Lite - OpRaiseEvent lets you chose which actors in the room should receive events.
    /// By default, events are sent to "Others" but you can overrule this.
    /// </summary>
    public enum ReceiverGroup : byte
    {
        /// <summary>Default value (not sent). Anyone else gets my event.</summary>
        Others = 0,

        /// <summary>Everyone in the current room (including this peer) will get this event.</summary>
        All = 1,

        /// <summary>The server sends this event only to the actor with the lowest actorNumber.</summary>
        /// <remarks>The "master client" does not have special rights but is the one who is in this room the longest time.</remarks>
        MasterClient = 2,
    }

    /// <summary>
    /// Lite - OpRaiseEvent allows you to cache events and automatically send them to joining players in a room.
    /// Events are cached per event code and player: Event 100 (example!) can be stored once per player.
    /// Cached events can be modified, replaced and removed.
    /// </summary>
    /// <remarks>
    /// Caching works only combination with ReceiverGroup options Others and All.
    /// </remarks>
    public enum EventCaching : byte
    {
        /// <summary>Default value (not sent).</summary>
        DoNotCache = 0,

        ///// <summary>Will merge this event's keys with those already cached.</summary>
        //[Obsolete]
        //MergeCache = 1,

        ///// <summary>Replaces the event cache for this eventCode with this event's content.</summary>
        //[Obsolete]
        //ReplaceCache = 2,

        ///// <summary>Removes this event (by eventCode) from the cache.</summary>
        //[Obsolete]
        //RemoveCache = 3,

        /// <summary>Adds an event to the room's cache</summary>
        AddToRoomCache = 4,

        /// <summary>Adds this event to the cache for actor 0 (becoming a "globally owned" event in the cache).</summary>
        AddToRoomCacheGlobal = 5,

        /// <summary>Remove fitting event from the room's cache.</summary>
        RemoveFromRoomCache = 6,

        /// <summary>Removes events of players who already left the room (cleaning up).</summary>
        RemoveFromRoomCacheForActorsLeft = 7,

        /// <summary>Increase the index of the sliced cache.</summary>
        SliceIncreaseIndex = 10,

        /// <summary>Set the index of the sliced cache. You must set RaiseEventArgs.CacheSliceIndex for this.</summary>
        SliceSetIndex = 11,

        /// <summary>Purge cache slice with index. Exactly one slice is removed from cache. You must set RaiseEventArgs.CacheSliceIndex for this.</summary>
        SlicePurgeIndex = 12,

        /// <summary>Purge cache slices with specified index and anything lower than that. You must set RaiseEventArgs.CacheSliceIndex for this.</summary>
        SlicePurgeUpToIndex = 13,
    }

    /// <summary>Used with EventCode.CommandEvent (220) by some first party plugins (e.g. Matchmaking Tickets and Voice Interest Management).</summary>
    enum CommandEventSubcode: byte
    {
        /// <summary>Targets "Ticket Plugin".</summary>
        GenerateTicket = 1,
        /// <summary>Targets "Voice Interest Management Plugin".</summary>
        UpdateMute = 2,
        /// <summary>Targets "Voice Interest Management Plugin".</summary>
        UpdateProximity = 3
    }

    /// <summary>
    /// Flags for "types of properties", being used as filter in OpGetProperties.
    /// </summary>
    [Flags]
    public enum PropertyTypeFlag : byte
    {
        /// <summary>(0x00) Flag type for no property type.</summary>
        None = 0x00,

        /// <summary>(0x01) Flag type for game-attached properties.</summary>
        Game = 0x01,

        /// <summary>(0x02) Flag type for actor related propeties.</summary>
        Actor = 0x02,

        /// <summary>(0x01) Flag type for game AND actor properties. Equal to 'Game'</summary>
        GameAndActor = Game | Actor
    }

    /// <summary>Types of lobbies define their behaviour and capabilities. Check each value for details.</summary>
    /// <remarks>Values of this enum must be matched by the server.</remarks>
    public enum LobbyType : byte
    {
        /// <summary>Standard type and behaviour: While joined to this lobby clients get room-lists and JoinRandomRoom can use a simple filter to match properties (perfectly).</summary>
        Default = 0,
        /// <summary>This lobby type lists rooms like Default but JoinRandom has a parameter for SQL-like "where" clauses for filtering. This allows bigger, less, or and and combinations.</summary>
        Sql = 2,
        /// <summary>Use LobbyType.Sql</summary>
        [Obsolete("Use LobbyType.Sql")]
        SqlLobby = 2,
        /// <summary>This lobby does not send lists of games. It is only used for OpJoinRandomRoom. It keeps rooms available for a while when there are only inactive users left.</summary>
        AsyncRandom = 3,
        /// <summary>Use LobbyType.AsyncRandom</summary>
        [Obsolete("Use LobbyType.AsyncRandom")]
        AsyncRandomLobby = 3
    }

    /// <summary>
    /// Options for authentication modes. From "classic" auth on each server to AuthOnce (on NameServer).
    /// </summary>
    public enum AuthModeOption
    {
        /// <summary>Authenticate on each server.</summary>
        Auth,
        /// <summary>Authenticate once on the Name Server and use Token otherwise.</summary>
        AuthOnce,
        /// <summary>Authenticate once on the Name Server and use Token otherwise. Connections to Name Server is WSS (secure).</summary>
        AuthOnceWss
    }


    /// <summary>
    /// Options for optional "Custom Authentication" services used with Photon. Used by OpAuthenticate after connecting to Photon.
    /// </summary>
    public enum CustomAuthenticationType : byte
    {
        /// <summary>Use a custom authentication service. Currently, the only implemented option.</summary>
        Custom = 0,

        /// <summary>Authenticates users by their Steam Account. Set Steam's ticket as "ticket" via AddAuthParameter().</summary>
        Steam = 1,

        /// <summary>Authenticates users by their Facebook Account. Set Facebook's token as "token" via AddAuthParameter().</summary>
        Facebook = 2,

        /// <summary>Authenticates users by their Oculus Account and token. Set Oculus' userid as "userid" and nonce as "nonce" via AddAuthParameter().</summary>
        Oculus = 3,

        /// <summary>Authenticates users by their PSN Account and token on PS4. Set token as "token", env as "env" and userName as "userName" via AddAuthParameter().</summary>
        PlayStation4 = 4,

        /// <summary>Authenticates users by their Xbox Account. Pass the XSTS token via SetAuthPostData(byte[]).</summary>
        Xbox = 5,

        /// <summary>Authenticates users by their HTC Viveport Account. Set userToken as "userToken" via AddAuthParameter().</summary>
        Viveport = 10,

        /// <summary>Authenticates users by their NSA ID. Set Nintendo's token as "token" and appversion as "appversion" via AddAuthParameter(). The appversion is optional.</summary>
        NintendoSwitch = 11,

        /// <summary>Authenticates users by their PSN Account and token on PS5. Set token as "token", env as "env" and userName as "userName" via AddAuthParameter().</summary>
        PlayStation5 = 12,

        /// <summary>Authenticates users with Epic Online Services (EOS). Set token as "token" and ownershipToken as "ownershipToken" via AddAuthParameter(). The ownershipToken is optional.</summary>
        Epic = 13,

        /// <summary>Authenticates users with Facebook Gaming api. Set Facebook's token as "token" via AddAuthParameter().</summary>
        FacebookGaming = 15,

        /// <summary>Disables custom authentication. Same as not providing any AuthenticationValues for connect (more precisely for: OpAuthenticate).</summary>
        None = byte.MaxValue
    }


}

#endregion


#region Assets/Photon/Quantum/Runtime/Realtime/Code/ErrorInfo.cs

// -----------------------------------------------------------------------------
// <copyright company="Exit Games GmbH">
// Photon Realtime API - Copyright (C) 2022 Exit Games GmbH
// </copyright>
// <summary>Error information event type.</summary>
// <author>developer@photonengine.com</author>
// -----------------------------------------------------------------------------


namespace Photon.Realtime
{
    using Photon.Client;


    /// <summary>
    /// Class wrapping the received <see cref="EventCode.ErrorInfo"/> event.
    /// </summary>
    /// <remarks>
    /// This is passed inside <see cref="IErrorInfoCallback.OnErrorInfo"/> callback.
    /// If you implement <see cref="IOnEventCallback.OnEvent"/> or <see cref="RealtimeClient.EventReceived"/> you will also get <see cref="EventCode.ErrorInfo"/> but not parsed.
    ///
    /// In most cases this could be either:
    /// 1. an error from webhooks plugin (if HasErrorInfo is enabled), read more here:
    /// https://doc.photonengine.com/en-us/realtime/current/gameplay/web-extensions/webhooks#options
    /// 2. an error sent from a custom server plugin via PluginHost.BroadcastErrorInfoEvent, see example here:
    /// https://doc.photonengine.com/en-us/server/current/plugins/manual#handling_http_response
    /// 3. an error sent from the server, for example, when the limit of cached events has been exceeded in the room
    /// (all clients will be disconnected and the room will be closed in this case)
    /// read more here: https://doc.photonengine.com/en-us/realtime/current/gameplay/cached-events#special_considerations
    /// </remarks>
    public class ErrorInfo
    {
        /// <summary>
        /// String containing information about the error.
        /// </summary>
        public readonly string Info;

        /// <summary>Creates a new ErrorInfo from a (Photon) event.</summary>
        /// <param name="eventData">The event to read.</param>
        public ErrorInfo(EventData eventData)
        {
            this.Info = eventData[ParameterCode.Info] as string;
        }

        /// <summary>Provides a string representation of this instance.</summary>
        /// <returns>String representation of this instance.</returns>
        public override string ToString()
        {
            return string.Format("ErrorInfo: {0}", this.Info);
        }
    }
}

#endregion


#region Assets/Photon/Quantum/Runtime/Realtime/Code/EventBetter.cs

// -----------------------------------------------------------------------
// <copyright file="EventBetter.cs" company="Exit Games GmbH">
// Photon Realtime API - Copyright (C) 2022 Exit Games GmbH
// </copyright>
// <summary>Settings for Photon application(s) and the server to connect to.</summary>
// <author>developer@photonengine.com</author>
// ----------------------------------------------------------------------------

// EventBetter
// Copyright (c) 2018, Piotr Gwiazdowski <gwiazdorrr+github at gmail.com> a.k.a. <piotr.gwiazdowski@exitgames.com>



namespace Photon.Realtime
{
    using System;
    using System.Collections.Concurrent;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.Reflection;


    #if NET_4_6
    using System.Threading.Tasks;
    #endif


    #if SUPPORTED_UNITY
    using UnityEngine;
    using Debug = UnityEngine.Debug;
    #endif


    /// <summary>
    /// Allows registering for individual callbacks of the Photon Realtime API, using Message Types.
    /// </summary>
    /// <remarks>
    /// Intentionally made partial, in case you want to extend it easily.
    ///
    /// In Unity, the EventBetterWorker is used to clean up unused registrations in LateUpdate() automatically.
    /// In .Net apps, the game logic should RemoveUnusedHandlers.
    /// </remarks>
    public partial class EventBetter
    {
        #if SUPPORTED_UNITY
        /// <summary>
        /// Register a message handler.
        ///
        /// The <paramref name="handler"/> will be invoked every time a message of type <typeparamref name="MessageType"/> is raised,
        /// unless <paramref name="listener"/> gets destroyed or one of Unlisten/Clear methods is called.
        /// </summary>
        /// <typeparam name="ListenerType"></typeparam>
        /// <typeparam name="MessageType"></typeparam>
        /// <param name="listener"></param>
        /// <param name="handler"></param>
        /// <param name="once">After the <paramref name="handler"/> is invoked - unlisten automatically.</param>
        /// <param name="exculdeInactive">If <paramref name="listener"/> is a Behaviour or GameObject, will only invoke <paramref name="handler"/>
        /// if <paramref name="listener"/> is active and enabled.</param>
        /// <exception cref="System.InvalidOperationException">Thrown if the internal worker has been disabled somehow.</exception>
        public  void Listen<ListenerType, MessageType>(ListenerType listener, System.Action<MessageType> handler,
            bool once = false,
            bool exculdeInactive = false)
            where ListenerType : UnityEngine.Object
        {
            HandlerFlags flags = HandlerFlags.IsUnityObject;

            if (once)
                flags |= HandlerFlags.Once;
            if (exculdeInactive)
                flags |= HandlerFlags.OnlyIfActiveAndEnabled;

            RegisterInternal(listener, handler, flags);
        }

        /// <summary>
        /// Unregisters all <typeparamref name="MessageType"/> handlers for a given listener.
        /// </summary>
        /// <typeparam name="MessageType"></typeparam>
        /// <param name="listener"></param>
        /// <returns>True if there were any handlers, false otherwise.</returns>
        public  bool Unlisten<MessageType>(UnityEngine.Object listener)
        {
            if (listener == null)
                throw new ArgumentNullException("listener");

            return UnregisterInternal(typeof(MessageType), listener, (eventEntry, index, referenceListener) => object.ReferenceEquals(eventEntry.listeners[index], referenceListener));
        }

        /// <summary>
        /// Unregisters all message types for a given listener.
        /// </summary>
        /// <param name="listener"></param>
        /// <returns>True if there were any handlers, false otherwise.</returns>
        public  bool UnlistenAll(UnityEngine.Object listener)
        {
            if (listener == null)
                throw new ArgumentNullException("listener");

            bool anyListeners = false;
            foreach (var entry in s_entriesList)
            {
                anyListeners |= UnregisterInternal(entry, listener, (eventEntry, index, referenceListener) => object.ReferenceEquals(eventEntry.listeners[index], referenceListener));
            }

            return anyListeners;
        }
        #endif

        /// <summary>
        /// Register a message handler. No listener, you unregister by calling <see cref="IDisposable.Dispose">Dispose</see> on returned object.
        /// Handler is not limited in what it is allowed to capture.
        /// </summary>
        /// <typeparam name="MessageType"></typeparam>
        /// <param name="handler"></param>
        /// <returns></returns>
        public IDisposable ListenManual<MessageType>(System.Action<MessageType> handler)
        {
            // use the dict as a listener here, it will ensure the handler is going to live forever
            var actualHandler = RegisterInternal<object, MessageType>(s_entries, (msg) => handler(msg), HandlerFlags.None);
            return new ManualHandlerDisposable()
            {
                Handler = actualHandler,
                MessageType = typeof(MessageType),
                EventBetterInstance = this
            };
        }

        /// <summary>
        /// Invoke all registered handlers for this message type immediately.
        /// </summary>
        /// <typeparam name="MessageType"></typeparam>
        /// <param name="message"></param>
        /// <returns>True if there are any handlers for this message type, false otherwise.</returns>
        public bool Raise<MessageType>(MessageType message)
        {
            return RaiseInternal(message);
        }



        /// <summary>
        /// Unregisters everything.
        /// </summary>
        public void Clear()
        {
            s_entries.Clear();
            s_entriesList.Clear();
            if (s_worker != null)
            {
                #if SUPPORTED_UNITY
                UnityEngine.Object.Destroy(s_worker.gameObject);
                #endif
                s_worker = null;
            }
        }

        /// <summary>
        /// Removes handlers that will now longer be called because their listeners have been destroyed. Normally
        /// there's no reason to call that, since EventBetter does it behind the scenes in every LateUpdate.
        /// </summary>
        public void RemoveUnusedHandlers()
        {
            foreach (var entry in s_entriesList)
            {
                RemoveUnusedHandlers(entry);
            }
        }


        #region Coroutine Support

        /// <summary>
        /// Use this in coroutines. Yield will return when at least one event of type <typeparamref name="MessageType"/>
        /// has been raised. To get the messages use <see cref="YieldListener{MessageType}.First"/> or
        /// <see cref="YieldListener{MessageType}.Messages"/>
        /// </summary>
        /// <typeparam name="MessageType"></typeparam>
        /// <returns></returns>
        public YieldListener<MessageType> ListenWait<MessageType>() where MessageType : class
        {
            return new YieldListener<MessageType>();
        }


        /// <summary>Listener for specific message type.</summary>
        /// <typeparam name="MessageType">Type of message to listen to.</typeparam>
        public class YieldListener<MessageType> : System.Collections.IEnumerator, IDisposable where MessageType : class
        {
            private Delegate handler;

            internal List<MessageType> Messages { get; private set; }
            internal EventBetter EventBetterInstance;

            internal MessageType First
            {
                get
                {
                    if (Messages == null || Messages.Count == 0)
                        return null;
                    return Messages[0];
                }
            }

            internal YieldListener()
            {
                handler = EventBetterInstance.RegisterInternal<YieldListener<MessageType>, MessageType>(this, (msg) => OnMessage(msg), HandlerFlags.DontInvokeIfAddedInAHandler);
            }

            /// <summary>Disposes YieldListener instance and unlistens the handler.</summary>
            public void Dispose()
            {
                if (handler != null)
                {
                    EventBetterInstance.UnlistenHandler(typeof(MessageType), handler);
                    handler = null;
                }
            }

            private void OnMessage(MessageType msg)
            {
                if (Messages == null)
                {
                    Messages = new List<MessageType>();
                }

                Messages.Add(msg);
            }

            bool System.Collections.IEnumerator.MoveNext()
            {
                if (Messages != null)
                {
                    Dispose();
                    return false;
                }

                return true;
            }

            object System.Collections.IEnumerator.Current
            {
                get { return null; }
            }

            void System.Collections.IEnumerator.Reset()
            {
            }
        }

        #endregion


        #region Async Support

        #if NET_4_6

        //TODO: re-enable the code instance based
        //public  async Task<MessageType> ListenAsync<MessageType>()
        //{
        //    var tcs = new TaskCompletionSource<MessageType>();

        //    var handler = RegisterInternal<object, MessageType>(s_entries,
        //        (msg) => tcs.SetResult(msg), HandlerFlags.DontInvokeIfAddedInAHandler);

        //    try
        //    {
        //        return await tcs.Task;
        //    }
        //    finally
        //    {
        //        EventBetter.UnlistenHandler(typeof(MessageType), handler);
        //    }
        //}

        #endif

        #endregion


        #region Private

        private class ManualHandlerDisposable : IDisposable
        {
            public Type MessageType { get; set; }
            public Delegate Handler { get; set; }
            public EventBetter EventBetterInstance { get; set; }

            private object disposeLock = new object();

            public void Dispose()
            {
                lock (disposeLock)
                {
                    if (Handler == null)
                    {
                        return;
                    }

                    try
                    {
                        if (EventBetterInstance != null)
                        {
                            EventBetterInstance.UnlistenHandler(MessageType, Handler);
                        }
                    }
                    finally
                    {
                        MessageType = null;
                        Handler = null;
                        EventBetterInstance = null;
                    }
                }
            }
        }


        [Flags]
        private enum HandlerFlags
        {
            None = 0,
            OnlyIfActiveAndEnabled = 1 << 0,
            Once = 1 << 1,
            DontInvokeIfAddedInAHandler = 1 << 2,
            IsUnityObject = 1 << 3,
        }


        #if SUPPORTED_UNITY
        #if UNITY_6000_4_OR_NEWER
        private sealed class EventBetterWorker : MonoBehaviour
        {
            private EntityId instanceId;
            
            [NonSerialized]
            public EventBetter EventBetterInstance;

            void Awake()
            {
                instanceId = this.GetEntityId();
            }

            private void LateUpdate()
            {
                Debug.Assert(EventBetterInstance != null && instanceId.Equals(EventBetterInstance.s_worker.instanceId));
                EventBetterInstance.RemoveUnusedHandlers();
            }
        }
        #else
        private sealed class EventBetterWorker : MonoBehaviour
        {
            private int instanceId;
            
            [NonSerialized]
            public EventBetter EventBetterInstance;

            void Awake()
            {
                instanceId = this.GetInstanceID();
            }

            private void LateUpdate()
            {
                Debug.Assert(EventBetterInstance != null && instanceId == EventBetterInstance.s_worker.instanceId);
                EventBetterInstance.RemoveUnusedHandlers();
            }
        }
        #endif
        #else
        private sealed class EventBetterWorker
        {
        }
        #endif


        private class EventEntry
        {
            public uint invocationCount = 0;
            public bool needsCleanup = false;
            public readonly List<object> listeners = new List<object>();
            public readonly List<Delegate> handlers = new List<Delegate>();
            public readonly List<HandlerFlags> flags = new List<HandlerFlags>();

            public int Count
            {
                get { return listeners.Count; }
            }

            public bool HasFlag(int i, HandlerFlags flag)
            {
                return (flags[i] & flag) == flag;
            }

            public void SetFlag(int i, HandlerFlags flag, bool value)
            {
                if (value)
                {
                    flags[i] |= flag;
                }
                else
                {
                    flags[i] &= ~flag;
                }
            }

            public void Add(object listener, Delegate handler, HandlerFlags flag)
            {
                UnityAssertListSize();

                // if not in a handler, don't set this flag as it would ignore first
                // nested handler
                if (invocationCount == 0)
                    flag &= ~HandlerFlags.DontInvokeIfAddedInAHandler;

                listeners.Add(listener);
                handlers.Add(handler);
                flags.Add(flag);
            }

            public void NullifyAt(int i)
            {
                UnityAssertListSize();
                listeners[i] = null;
                handlers[i] = null;
                flags[i] = HandlerFlags.None;
            }

            public void RemoveAt(int i)
            {
                UnityAssertListSize();
                listeners.RemoveAt(i);
                handlers.RemoveAt(i);
                flags.RemoveAt(i);
            }

            [Conditional("SUPPORTED_UNITY")]
            private void UnityAssertListSize()
            {
                #if SUPPORTED_UNITY
                UnityEngine.Debug.Assert(listeners.Count == handlers.Count);
                #endif
            }

        }


        /// <summary>
        /// For lookups.
        /// </summary>
        private ConcurrentDictionary<Type, EventEntry> s_entries = new ConcurrentDictionary<Type, EventEntry>();

        /// <summary>
        /// For faster iteration.
        /// </summary>
        private List<EventEntry> s_entriesList = new List<EventEntry>();

        /// <summary>
        /// For removing dead handlers.
        /// </summary>
        private EventBetterWorker s_worker;


        private bool RaiseInternal<T>(T message)
        {
            EventEntry entry;

            if (!s_entries.TryGetValue(typeof(T), out entry))
                return false;

            bool hadActiveHandlers = false;

            var invocationCount = ++entry.invocationCount;

            try
            {
                int initialCount = entry.Count;

                for (int i = 0; i < entry.Count; ++i)
                {
                    var listener = GetAliveTarget(entry.listeners[i]);

                    bool removeHandler = true;

                    if (listener != null)
                    {
                        #if SUPPORTED_UNITY
                        if (entry.HasFlag(i, HandlerFlags.OnlyIfActiveAndEnabled))
                        {
                            var behaviour = listener as UnityEngine.Behaviour;
                            if (!ReferenceEquals(behaviour, null))
                            {
                                if (!behaviour.isActiveAndEnabled)
                                    continue;
                            }

                            var go = listener as GameObject;
                            if (!ReferenceEquals(go, null))
                            {
                                if (!go.activeInHierarchy)
                                    continue;
                            }
                        }
                        #endif

                        if (i >= initialCount)
                        {
                            // this is a new handler; if it has a protection flag, don't call it
                            if (entry.HasFlag(i, HandlerFlags.DontInvokeIfAddedInAHandler))
                            {
                                entry.SetFlag(i, HandlerFlags.DontInvokeIfAddedInAHandler, false);
                                continue;
                            }
                        }

                        if (!entry.HasFlag(i, HandlerFlags.Once))
                        {
                            removeHandler = false;
                        }

                        ((Action<T>)entry.handlers[i])(message);

                        hadActiveHandlers = true;
                    }

                    if (removeHandler)
                    {
                        if (invocationCount == 1)
                        {
                            // it's OK to compact now
                            entry.RemoveAt(i);
                            --i;
                            --initialCount;
                        }
                        else
                        {
                            // need to wait
                            entry.needsCleanup = true;
                            entry.NullifyAt(i);
                        }
                    }
                }
            }
            finally
            {
                #if SUPPORTED_UNITY
                UnityEngine.Debug.Assert(invocationCount == entry.invocationCount);
                #endif
                --entry.invocationCount;

                if (invocationCount == 1 && entry.needsCleanup)
                {
                    entry.needsCleanup = false;
                    RemoveUnusedHandlers(entry);
                }
            }

            return hadActiveHandlers;
        }

        private Delegate RegisterInternal<ListenerType, MessageType>(ListenerType listener, System.Action<MessageType> handler, HandlerFlags flags)
        {
            return RegisterInternal<MessageType>(listener, handler, flags);
        }

        private Delegate RegisterInternal<T>(object listener, Action<T> handler, HandlerFlags flags)
        {
            if (listener == null)
                throw new ArgumentNullException("listener");
            if (handler == null)
                throw new ArgumentNullException("handler");

            if ((flags & HandlerFlags.IsUnityObject) == HandlerFlags.IsUnityObject)
            {
                #if SUPPORTED_UNITY
                Debug.Assert(listener is UnityEngine.Object);
                #endif
                EnsureWorkerExistsAndIsActive();
            }

            EventEntry entry;
            if (!this.s_entries.TryGetValue(typeof(T), out entry))
            {
                entry = new EventEntry();
                entry = this.s_entries.GetOrAdd(typeof(T), entry);
                this.s_entriesList.Add(entry);
            }

            entry.Add(listener, handler, flags);

            return handler;
        }

        private bool UnlistenHandler(Type messageType, Delegate handler)
        {
            return this.UnregisterInternal(messageType, handler, (eventEntry, index, _handler) => eventEntry.handlers[index] == _handler);
        }

        private bool UnregisterInternal<ParamType>(Type messageType, ParamType param, Func<EventEntry, int, ParamType, bool> predicate)
        {
            EventEntry entry;
            if (!s_entries.TryGetValue(messageType, out entry))
            {
                return false;
            }

            return UnregisterInternal(entry, param, predicate);
        }

        private bool UnregisterInternal<ParamType>(EventEntry entry, ParamType param, Func<EventEntry, int, ParamType, bool> predicate)
        {
            bool found = false;

            for (int i = 0; i < entry.Count; ++i)
            {
                if (entry.listeners[i] == null)
                    continue;

                if (predicate != null && !predicate(entry, i, param))
                    continue;

                found = true;
                if (entry.invocationCount == 0)
                {
                    // it's ok to compact now
                    entry.RemoveAt(i);
                    --i;
                }
                else
                {
                    // need to wait
                    entry.needsCleanup = true;
                    entry.NullifyAt(i);
                }
            }

            return found;
        }

        private static object GetAliveTarget(object target)
        {
            #if SUPPORTED_UNITY
            if (ReferenceEquals(target, null))
                return null;

            if (target is UnityEngine.Object unityObject && !unityObject)
                return null;
            #endif

            return target;
        }

        private void RemoveUnusedHandlers(EventEntry entry)
        {
            for (int i = 0; i < entry.Count; ++i)
            {
                var listener = entry.listeners[i];
                if (entry.HasFlag(i, HandlerFlags.IsUnityObject))
                {
                    #if SUPPORTED_UNITY
                    if ((UnityEngine.Object)listener != null)
                        continue;
                    #endif
                }
                else
                {
                    if (listener != null)
                        continue;
                }

                if (entry.invocationCount == 0)
                    entry.RemoveAt(i--);
                else
                    entry.NullifyAt(i);
            }
        }

        private void EnsureWorkerExistsAndIsActive()
        {
            #if SUPPORTED_UNITY
            if (s_worker != null)
            {
                if (!s_worker.isActiveAndEnabled)
                    throw new InvalidOperationException("EventBetterWorker is disabled");

                return;
            }

            var go = new GameObject("EventBetterWorker", typeof(EventBetterWorker));
            go.hideFlags = HideFlags.HideAndDontSave;
            GameObject.DontDestroyOnLoad(go);

            s_worker = go.GetComponent<EventBetterWorker>();
            if (!s_worker)
                throw new InvalidOperationException("Unable to create EventBetterWorker");

            this.s_worker.EventBetterInstance = this;
            #endif
        }

        #endregion
    }
}

#endregion


#region Assets/Photon/Quantum/Runtime/Realtime/Code/Extensions.cs

// ----------------------------------------------------------------------------
// <copyright file="Extensions.cs" company="Exit Games GmbH">
// Photon Realtime API - Copyright (C) 2022 Exit Games GmbH
// </copyright>
// <summary>
// Helpful methods and extensions for Hashtables, etc.
// </summary>
// <author>developer@photonengine.com</author>
// ----------------------------------------------------------------------------



namespace Photon.Realtime
{
    using System;
    using System.Collections;
	using System.Collections.Generic;
    using Photon.Client;

    #if SUPPORTED_UNITY
    using UnityEngine;
    using Debug = UnityEngine.Debug;
    using SupportClass = Photon.Client.SupportClass;
    #endif


    /// <summary>
    /// This static class defines some useful extension methods for several existing classes (e.g. Vector3, float and others).
    /// </summary>
    public static class Extensions
    {
        /// <summary>Used to get a "stable" hashcode for strings.</summary>
        /// <remarks>Used by RealtimeClient.GetMatchmakingHash for matchmaking debugging.</remarks>
        /// <see href="https://stackoverflow.com/questions/36845430/persistent-hashcode-for-strings"/>
        /// <param name="str">String to create hashcode for.</param>
        /// <returns>Hashcode of string.</returns>
        public static int GetStableHashCode(this string str)
        {
            // https://stackoverflow.com/questions/36845430/persistent-hashcode-for-strings
            unchecked
            {
                int hash1 = 5381;
                int hash2 = hash1;

                for (int i = 0; i < str.Length && str[i] != '\0'; i += 2)
                {
                    hash1 = ((hash1 << 5) + hash1) ^ str[i];
                    if (i == str.Length - 1 || str[i + 1] == '\0')
                        break;
                    hash2 = ((hash2 << 5) + hash2) ^ str[i + 1];
                }

                return hash1 + (hash2 * 1566083941);
            }
        }


        /// <summary>Helper method for debugging of IDictionary content, including type-information. Using this is not performant.</summary>
        /// <remarks>Should only be used for debugging as necessary.</remarks>
        /// <param name="origin">A PhotonHashtable.</param>
        /// <returns>String of the content of the IDictionary.</returns>
        public static string ToStringFull(this PhotonHashtable origin)
        {
            return SupportClass.DictionaryToString(origin, false);
        }

        /// <summary>Helper method for debugging of List&lt;T&gt; content. Using this is not performant.</summary>
        /// <remarks>Should only be used for debugging as necessary.</remarks>
        /// <param name="data">Any List&lt;T&gt; where T implements .ToString().</param>
        /// <returns>A comma-separated string containing each value's ToString().</returns>
        public static string ToStringFull<T>(this List<T> data)
		{
			if (data == null) return "null";

			string[] sb = new string[data.Count];
			for (int i = 0; i < data.Count; i++)
			{
				object o = data[i];
				sb[i] = (o != null) ? o.ToString() : "null";
			}

			return string.Join(", ", sb);
		}

        /// <summary>
        /// Converts a byte-array to string (useful as debugging output).
        /// Uses BitConverter.ToString(list) internally after a null-check of list.
        /// </summary>
        /// <param name="list">Byte-array to convert to string.</param>
        /// <param name="count">Count of bytes to convert to string. If negative, list.Length is used. Optional. Default: -1. </param>
        /// <returns>
        /// List of bytes as string.
        /// </returns>
        public static string ToStringFull(this byte[] list, int count = -1)
        {
            return SupportClass.ByteArrayToString(list, count);
        }

        /// <summary>
        /// Converts an ArraySegment&lt;byte&gt; to string (useful as debugging output).
        /// Uses BitConverter.ToString(segment) internally.
        /// </summary>
        /// <param name="segment">ArraySegment&lt;byte&gt; to convert to string.</param>
        /// <param name="count">Count of bytes to convert to string. If negative segment.Count is used. Optional. Default: -1. </param>
        /// <returns>
        /// List of bytes as string.
        /// </returns>
        public static string ToStringFull(this ArraySegment<byte> segment, int count = -1)
        {
            if (count < 0 || count > segment.Count)
            {
                count = segment.Count;
            }

            return BitConverter.ToString(segment.Array, segment.Offset, count);
        }

        /// <summary>Helper method for debugging of object[] content. Using this is not performant.</summary>
        /// <remarks>Should only be used for debugging as necessary.</remarks>
        /// <param name="data">Any object[].</param>
        /// <returns>A comma-separated string containing each value's ToString().</returns>
        public static string ToStringFull(this object[] data)
        {
            if (data == null) return "null";

            string[] sb = new string[data.Length];
            for (int i = 0; i < data.Length; i++)
            {
                object o = data[i];
                sb[i] = (o != null) ? o.ToString() : "null";
            }

            return string.Join(", ", sb);
        }


        /// <summary>
        /// Checks if the given IDictionary only contains keys of type string (to be acceptable as Custom Properties).
        /// </summary>
        /// <param name="original">Collection to check.</param>
        /// <param name="NullOrZeroAccepted">If it's ok that the hashtable is null or empty. Defines the return value for those cases.</param>
        /// <returns>NullOrZeroAccepted if the original is null or empty. True if existing keys are of type string or int.</returns>
        public static bool CustomPropKeyTypesValid(this PhotonHashtable original, bool NullOrZeroAccepted = false)
        {
            if (original == null || original.Count == 0)
            {
                return NullOrZeroAccepted;
            }

            foreach (var entry in original)
            {
                if (!(entry.Key is string || entry.Key is int))
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Checks if the given object[] only contains keys of type string (to be acceptable as Custom Properties in lobby).
        /// </summary>
        public static bool CustomPropKeyTypesValid(this object[] array, bool NullOrZeroAccepted = false)
        {
            if (array == null || array.Length == 0)
            {
                return NullOrZeroAccepted;
            }

            foreach (var entry in array)
            {
                if (!(entry is string || entry is int))
                {
                    return false;
                }
            }

            return true;
        }


        /// <summary>Used by StripKeysWithNullValues.</summary>
        /// <remarks>
        /// By making keysWithNullValue a static variable to clear before using, allocations only happen during the warm-up phase
        /// as the list needs to grow. Once it hit the high water mark for keys you need to remove.
        /// </remarks>
        #if UNITY_6000_5_OR_NEWER
        [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]  // cleared before use
        #endif
        private static readonly List<object> keysWithNullValue = new List<object>();

        /// <summary>Removes all keys with null values.</summary>
        /// <remarks>
        /// Photon properties are removed by setting their value to null. Changes the original IDictionary!
        /// Uses lock(keysWithNullValue), which should be no problem in expected use cases.
        /// </remarks>
        /// <param name="original">The IDictionary to strip of keys with null value.</param>
        public static void StripKeysWithNullValues(this PhotonHashtable original)
        {
            lock (keysWithNullValue)
            {
                keysWithNullValue.Clear();

                foreach (var entry in original)
                {
                    if (entry.Value == null)
                    {
                        keysWithNullValue.Add(entry.Key);
                    }
                }

                for (int i = 0; i < keysWithNullValue.Count; i++)
                {
                    var key = keysWithNullValue[i];
                    original.Remove(key);
                }
            }
        }

        /// <summary>
        /// Merges all keys from addHash into the target. Adds new keys and updates the values of existing keys in target.
        /// </summary>
        /// <param name="target">The IDictionary to update.</param>
        /// <param name="addHash">The IDictionary containing data to merge into target.</param>
        public static void Merge(this PhotonHashtable target, PhotonHashtable addHash)
        {
            if (addHash == null || target.Equals(addHash))
            {
                return;
            }

            foreach (object key in addHash.Keys)
            {
                target[key] = addHash[key];
            }
        }

        /// <summary>
        /// Merges keys of type string to target PhotonHashtable.
        /// </summary>
        /// <remarks>
        /// Does not remove keys from target (so non-string keys CAN be in target if they were before).
        /// </remarks>
        /// <param name="target">The target IDictionary passed in plus all string-typed keys from the addHash.</param>
        /// <param name="addHash">A IDictionary that should be merged partly into target to update it.</param>
        public static void MergeStringKeys(this PhotonHashtable target, PhotonHashtable addHash)
        {
            if (addHash == null || target.Equals(addHash))
            {
                return;
            }

            foreach (var entry in addHash)
            {
                // only merge keys of type string
                if (entry.Key is string)
                {
                    target[entry.Key] = entry.Value;
                }
            }
        }

        /// <summary>
        /// Merges keys of type string and int to target PhotonHashtable.
        /// </summary>
        /// <remarks>
        /// Does not remove keys from target (so non-string keys CAN be in target if they were before).
        /// </remarks>
        /// <param name="target">The target PhotonHashtable passed in plus all string- or int-typed keys from the addHash.</param>
        /// <param name="addHash">A IDictionary that should be merged partly into target to update it.</param>
        public static void MergeValidCustomProperties(this PhotonHashtable target, PhotonHashtable addHash)
        {
            if (addHash == null || target.Equals(addHash))
            {
                return;
            }

            foreach (var entry in addHash)
            {
                // only merge keys of type string
                if (entry.Key is string || entry.Key is int)
                {
                    target[entry.Key] = entry.Value;
                }
            }
        }


        /// <summary>
        /// Checks if a particular integer value is in an int-array.
        /// </summary>
        /// <remarks>This might be useful to look up if a particular actorNumber is in the list of players of a room.</remarks>
        /// <param name="target">The array of ints to check.</param>
        /// <param name="nr">The number to lookup in target.</param>
        /// <returns>True if nr was found in target.</returns>
        public static bool Contains(this int[] target, int nr)
        {
            if (target == null)
            {
                return false;
            }

            for (int index = 0; index < target.Length; index++)
            {
                if (target[index] == nr)
                {
                    return true;
                }
            }

            return false;
        }
    }
}



#endregion


#region Assets/Photon/Quantum/Runtime/Realtime/Code/FindFriendsArgs.cs

// -----------------------------------------------------------------------------
// <copyright company="Exit Games GmbH">
// Photon Realtime API - Copyright (C) 2022 Exit Games GmbH
// </copyright>
// <summary>Arguments for FindFriends.</summary>
// <author>developer@photonengine.com</author>
// -----------------------------------------------------------------------------


namespace Photon.Realtime
{
    using System;

    /// <summary>
    /// Options for OpFindFriends can be combined to filter which rooms of friends are returned.
    /// </summary>
    public class FindFriendsArgs
    {
        /// <summary>Include a friend's room only if it is created and confirmed by the game server.</summary>
        public bool CreatedOnGs = false; //flag: 0x01
        /// <summary>Include a friend's room only if it is visible (using Room.IsVisible).</summary>
        public bool Visible = false; //flag: 0x02
        /// <summary>Include a friend's room only if it is open (using Room.IsOpen).</summary>
        public bool Open = false; //flag: 0x04

        /// <summary>Turns the bool args into an integer, which is sent as option flags for Op FindFriends.</summary>
        /// <returns>The args applied to bits of an integer.</returns>
        internal int ToIntFlags()
        {
            int optionFlags = 0;
            if (this.CreatedOnGs)
            {
                optionFlags = optionFlags | 0x1;
            }
            if (this.Visible)
            {
                optionFlags = optionFlags | 0x2;
            }
            if (this.Open)
            {
                optionFlags = optionFlags | 0x4;
            }
            return optionFlags;
        }
    }


    /// <summary>Renamed to FindFriendsArgs.</summary>
    [Obsolete("Use FindFriendsArgs")]
    public class FindFriendsOptions : FindFriendsArgs
    {
    }
}

#endregion


#region Assets/Photon/Quantum/Runtime/Realtime/Code/FriendInfo.cs

// ----------------------------------------------------------------------------
// <copyright file="FriendInfo.cs" company="Exit Games GmbH">
// Photon Realtime API - Copyright (C) 2022 Exit Games GmbH
// </copyright>
// <summary>
// Collection of values related to a user / friend.
// </summary>
// <author>developer@photonengine.com</author>
// ----------------------------------------------------------------------------



namespace Photon.Realtime
{
    using Photon.Client;

    #if SUPPORTED_UNITY
    using SupportClass = Photon.Client.SupportClass;
    #endif


    /// <summary>Stores info about a friend's online state and in which room he/she is.</summary>
    /// <see cref="RealtimeClient.OpFindFriends"/>
    public class FriendInfo
    {
        /// <summary>The UserId of the friend. Should be set and authenticated with Custom Authentication.</summary>
        public string UserId { get; internal protected set; }

        /// <summary>True if the friend is online.</summary>
        public bool IsOnline { get; internal protected set; }

        /// <summary>The name of the room this friend is currently in. Could be used for JoinRoom. Null otherwise.</summary>
        public string Room { get; internal protected set; }

        /// <summary>True if the friend is in a room.</summary>
        public bool IsInRoom
        {
            get { return this.IsOnline && !string.IsNullOrEmpty(this.Room); }
        }

        /// <summary>Returns a string summarizing this FriendInfo.</summary>
        public override string ToString()
        {
            return string.Format("{0}\t is: {1}", this.UserId, (!this.IsOnline) ? "offline" : this.IsInRoom ? "playing" : "on master");
        }
    }
}


#endregion


#region Assets/Photon/Quantum/Runtime/Realtime/Code/JoinRandomRoomArgs.cs

// -----------------------------------------------------------------------------
// <copyright company="Exit Games GmbH">
// Photon Realtime API - Copyright (C) 2022 Exit Games GmbH
// </copyright>
// <summary>Join Random Arguments.</summary>
// <author>developer@photonengine.com</author>
// -----------------------------------------------------------------------------


namespace Photon.Realtime
{
    using System;
    using Photon.Client;

    /// <summary>
    /// Parameters for the matchmaking of JoinRandomRoom and JoinRandomOrCreateRoom.
    /// </summary>
    /// <remarks>
    /// More about matchmaking: <see href="https://doc.photonengine.com/en-us/pun/current/manuals-and-demos/matchmaking-and-lobby"/>.
    /// </remarks>
    public class JoinRandomRoomArgs
    {
        /// <summary>The custom room properties a room must have to fit. All key-values must be present to match. In SQL Lobby, use SqlLobbyFilter instead.</summary>
        public PhotonHashtable ExpectedCustomRoomProperties;
        /// <summary>Filters by the MaxPlayers value of rooms. Must be a positive number (or the client will not send it) and below the Max Players limit set for the AppId.</summary>
        public int ExpectedMaxPlayers;
        /// <summary>The MatchmakingMode affects how rooms get filled. By default, the server fills rooms.</summary>
        public MatchmakingMode MatchingType;
        /// <summary>The lobby in which to match. The type affects how filters are applied. If null and the client is already in a non-default lobby, that lobby is used; otherwise TypedLobby.Default.</summary>
        public TypedLobby Lobby;
        /// <summary>SQL query to filter room matches. Only honored when the target lobby's LobbyType is SqlLobby; ignored for default-typed lobbies. For default-typed lobbies, use ExpectedCustomRoomProperties instead.</summary>
        public string SqlLobbyFilter;
        /// <summary>The expected users list blocks player slots for your friends or team mates to join the room, too.</summary>
        /// <remarks>See: https://doc.photonengine.com/en-us/pun/v2/lobby-and-matchmaking/matchmaking-and-lobby#matchmaking_slot_reservation </remarks>
        public string[] ExpectedUsers;        
        /// <summary>Optionally, the server side may provide a matchmaking ticket, which defines some values for matchmaking. This is not readable by clients.</summary>
        public object Ticket;
    }


    /// <summary>Renamed to JoinRandomRoomArgs.</summary>
    [Obsolete("Use JoinRandomRoomArgs")]
    public class OpJoinRandomRoomParams : JoinRandomRoomArgs
    {
    }
}

#endregion


#region Assets/Photon/Quantum/Runtime/Realtime/Code/Lobby.cs

// -----------------------------------------------------------------------
// <copyright file="Lobby.cs" company="Exit Games GmbH">
// Photon Realtime API - Copyright (C) 2022 Exit Games GmbH
// </copyright>
// <summary>
// LobbyInfo and Lobby classes for Photon Realtime API.
// </summary>
// <author>developer@photonengine.com</author>
// ----------------------------------------------------------------------------



namespace Photon.Realtime
{
    #if SUPPORTED_UNITY
    using UnityEngine;
    using Debug = UnityEngine.Debug;
    using SupportClass = Photon.Client.SupportClass;
    #endif


    /// <summary>
    /// Info for a lobby on the server. Used when <see cref="AppSettings.EnableLobbyStatistics"/> is true (can be passed to ConnectUsingSettings).
    /// </summary>
    public class TypedLobbyInfo : TypedLobby
    {
        /// <summary>Count of players that currently joined this lobby.</summary>
        public int PlayerCount { get; private set; }

        /// <summary>Count of rooms currently associated with this lobby.</summary>
        public int RoomCount { get; private set; }


        internal TypedLobbyInfo(string name, LobbyType type, int playerCount, int roomCount) : base (name, type)
        {
            this.PlayerCount = playerCount;
            this.RoomCount = roomCount;
        }

        /// <summary>Returns a string representation of this TypedLobbyInfo.</summary>
        /// <returns>String representation of this TypedLobbyInfo.</returns>
        public override string ToString()
        {
            return $"LobbyInfo '{this.Name}'[{this.Type}] rooms: {RoomCount}, players: {PlayerCount}]";
        }
    }


    /// <summary>Refers to a specific lobby on the server.</summary>
    /// <remarks>
    /// Name and Type combined are the unique identifier for a lobby.<br/>
    /// The server will create lobbies "on demand", so no registration or setup is required.<br/>
    /// An empty or null Name always points to the "default lobby" as special case.
    /// </remarks>
    #if UNITY_6000_5_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    #endif
    public class TypedLobby
    {
        /// <summary>
        /// Name of the lobby. Default: null, pointing to the "default lobby".
        /// </summary>
        /// <remarks>
        /// If Name is null or empty, a TypedLobby will point to the "default lobby". This ignores the Type value and always acts as  <see cref="LobbyType.Default"/>.
        /// </remarks>
        public string Name { get; }

        /// <summary>
        /// Type (and behaviour) of the lobby.
        /// </summary>
        /// <remarks>
        /// If Name is null or empty, a TypedLobby will point to the "default lobby". This ignores the Type value and always acts as  <see cref="LobbyType.Default"/>.
        /// </remarks>
        public LobbyType Type { get; }


        /// <summary>
        /// A reference to the default lobby which is the unique lobby that uses null as name and is of type <see cref="LobbyType.Default"/>.
        /// </summary>
        /// <remarks>
        /// There is only a single lobby with an empty name on the server. It is always of type <see cref="LobbyType.Default"/>.<br/>
        /// On the other hand, this is a shortcut and reusable reference to the default lobby.<br/>
        /// </remarks>
        public static TypedLobby Default
        {
            get
            {
                return DefaultLobby;
            }
        }

        // immutable global instance - no need to reset
        private static readonly TypedLobby DefaultLobby = new TypedLobby();


        /// <summary>
        /// Returns if this instance points to the "default lobby" (<see cref="TypedLobby.Default"/>).
        /// </summary>
        /// <remarks>
        /// This comes up to checking if the Name is null or empty.
        /// <see cref="LobbyType.Default"/> is not the same thing as the "default lobby" (<see cref="TypedLobby.Default"/>).
        /// </remarks>
        public bool IsDefault
        {
            get { return string.IsNullOrEmpty(this.Name); }
        }

        
        /// <summary>
        /// Creates a new TypedLobby instance, initialized to the given values.
        /// </summary>
        /// <param name="name">Some string to identify a lobby. Should be non null and non empty.</param>
        /// <param name="type">The type of a lobby defines its behaviour.</param>
        public TypedLobby(string name, LobbyType type)
        {
            if (string.IsNullOrEmpty(name))
            {
                Log.Warn("Make sure to always set a name when creating a new Lobby!");
            }
            this.Name = name;
            this.Type = type;
        }

        /// <summary>
        /// Creates a new TypedLobby instance, initialized to the values of the given original.
        /// </summary>
        /// <param name="original">Used to initialize the new instance.</param>
        public TypedLobby(TypedLobby original = null)
        {
            if (original == null)
            {
                return;
            }

            this.Name = original.Name;
            this.Type = original.Type;
        }

        /// <summary>Returns a string representation of this TypedLobby.</summary>
        /// <returns>String representation of this TypedLobby.</returns>
        public override string ToString()
        {
            return $"'{this.Name}'[{this.Type}]";
        }
    }
}


#endregion


#region Assets/Photon/Quantum/Runtime/Realtime/Code/Log.cs

// ----------------------------------------------------------------------------
// <copyright file="Log.cs" company="Exit Games GmbH">
// Photon Realtime API - Copyright (C) 2022 Exit Games GmbH
// </copyright>
// <summary>
// Logging Helper.
// </summary>
// <author>developer@photonengine.com</author>
// ----------------------------------------------------------------------------



namespace Photon.Realtime
{
    using System;
    using System.Text;
    using Stopwatch = System.Diagnostics.Stopwatch;
    using Conditional = System.Diagnostics.ConditionalAttribute;
    using System.Diagnostics.CodeAnalysis;

    using Photon.Client;

    #if SUPPORTED_UNITY
    using UnityEngine;
    using SupportClass = Photon.Client.SupportClass;
    #endif


    /// <summary>Static class to provide customizable log functionality.</summary>
    #if UNITY_6000_5_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]  // see [RuntimeInitializeOnLoadMethod] InitStatic()
    #endif
    public static class Log
    {
        /// <summary>Enumerates options for log prefixing.</summary>
        public enum PrefixOptions 
        { 
            /// <summary>No prefix.</summary>
            None, 
            /// <summary>Prefix with timestamp.</summary>
            Time, 
            /// <summary>Prefix with message's log level.</summary>
            Level, 
            /// <summary>Prefix with timestamp and log level.</summary>
            TimeAndLevel
        }
        
        /// <summary>Enumerates options for log output stream. Default: Console.</summary>
        public enum LogOutputOption
        {
            /// <summary>Auto becomes UnityDebug if this is a Unity build. Defaults to: Console.</summary>
            Auto, 
            /// <summary>Logs via Console.WriteLine.</summary>
            Console,
            /// <summary>Logs via Debug.WriteLine.</summary>
            Debug,
            /// <summary>Logs via UnityEngine.Debug.Log.</summary>
            UnityDebug
        }

        /// <summary>Prefix option for logging.</summary>
        public static PrefixOptions LogPrefix = PrefixOptions.None;

        private static Action<string> onError;
        private static Action<string> onWarn;
        private static Action<string> onInfo;
        private static Action<string> onDebug;
        private static Action<Exception, string> onException;
        private static Stopwatch sw;


        #if SUPPORTED_UNITY
        /// <summary>Re-initialize the logging also without Domain Reload.</summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void InitStatic()
        {
            Init(LogOutputOption.UnityDebug);
        }
        #endif

        /// <summary>Static constructor will initialize the logging actions.</summary>
        static Log()
        {
            Init(LogOutputOption.Auto);
        }

        
        /// <summary>Initializes the logging to selected output stream. LogPrefix is set to PrefixOptions.None.</summary>
        /// <remarks>Auto becomes UnityDebug if this is a Unity build. Defaults to: Console.</remarks>
        /// <param name="logOutput"></param>
        public static void Init(LogOutputOption logOutput)
        {
            LogPrefix = PrefixOptions.None;

            onError = null;
            onWarn = null;
            onInfo = null;
            onDebug = null;
            onException = null;
            
            sw = new Stopwatch();
            sw.Restart();

            #if !SUPPORTED_UNITY
            if (logOutput == LogOutputOption.UnityDebug || logOutput == LogOutputOption.Auto)
            {
                logOutput = LogOutputOption.Console;
            }
            #else
            if (logOutput == LogOutputOption.UnityDebug || logOutput == LogOutputOption.Auto)
            {
                onError = UnityEngine.Debug.LogError;
                onWarn = UnityEngine.Debug.LogWarning;
                onInfo = UnityEngine.Debug.Log;
                onDebug = UnityEngine.Debug.Log;
                return;
            }
            #endif

            if (logOutput == LogOutputOption.Console)
            {
                onError = (msg) => Console.WriteLine(msg);
                onWarn = (msg) => Console.WriteLine(msg);
                onInfo = (msg) => Console.WriteLine(msg);
                onDebug = (msg) => Console.WriteLine(msg);
                return;
            }

            if (logOutput == LogOutputOption.Debug)
            {
                onError = (msg) => System.Diagnostics.Debug.WriteLine(msg);
                onWarn = (msg) => System.Diagnostics.Debug.WriteLine(msg);
                onInfo = (msg) => System.Diagnostics.Debug.WriteLine(msg);
                onDebug = (msg) => System.Diagnostics.Debug.WriteLine(msg);
                return;
            }
        }

        /// <summary>
        /// Initialize the logging actions to custom actions. Note: These are initialized by default.
        /// </summary>
        /// <param name="error">Log errors.</param>
        /// <param name="warn">Log warnings.</param>
        /// <param name="info">Log info.</param>
        /// <param name="debug">Log debugging / tracing.</param>
        /// <param name="exception">Log exceptions.</param>
        public static void Init(Action<string> error, Action<string> warn, Action<string> info, Action<string> debug, Action<Exception, string> exception)
        {
            sw = new Stopwatch();
            sw.Restart();

            onError = error;
            onWarn = warn;
            onInfo = info;
            onDebug = debug;
            onException = exception;
        }


        [SuppressMessage("Domain reload", "UDR0001:Domain Reload Analyzer", Justification = "Exists to be re-used. Domain reload not needed.")]
        private static readonly StringBuilder prefixesBuilder = new StringBuilder();


        /// <summary>Prefixes the message with timestamp, log level and prefix.</summary>
        private static string ApplyPrefixes(string msg, LogLevel lvl = LogLevel.Error, string prefix = null)
        {
            lock (prefixesBuilder)
            {
                prefixesBuilder.Clear();
                if (LogPrefix == PrefixOptions.Time || LogPrefix == PrefixOptions.TimeAndLevel)
                {
                    TimeSpan span = sw.Elapsed;
                    if (span.Minutes > 0)
                    {
                        prefixesBuilder.Append('[')
                                       .Append(span.Minutes)
                                       .Append(':')
                                       .Append(span.Seconds.ToString("D2"))
                                       .Append('.')
                                       .Append(span.Milliseconds.ToString("D3"))
                                       .Append(']');
                    }
                    else
                    {
                        prefixesBuilder.Append('[')
                                       .Append(span.Seconds.ToString("D2"))
                                       .Append('.')
                                       .Append(span.Milliseconds.ToString("D3"))
                                       .Append(']');
                    }
                }
                if (LogPrefix == PrefixOptions.Level || LogPrefix == PrefixOptions.TimeAndLevel)
                {
                    prefixesBuilder.Append('[')
                                   .Append(lvl.ToString())
                                   .Append(']');
                }
                if (!string.IsNullOrEmpty(prefix))
                {
                    prefixesBuilder.Append(prefix).Append(": ");
                }
                else if (prefixesBuilder.Length > 0)
                {
                    prefixesBuilder.Append(' ');
                }
                prefixesBuilder.Append(msg);
                return prefixesBuilder.ToString();
            }
        }


        /// <summary>Check level, format message and call onException to log.</summary>
        /// <param name="ex">The exception to log.</param>
        /// <param name="lvl">The logging level of the instance that is about to log this message (if the level is equal or greater than this message.</param>
        /// <param name="prefix">String to place in front of the actual message.</param>
        public static void Exception(Exception ex, LogLevel lvl = LogLevel.Error, string prefix = null)
        {
            if (lvl < LogLevel.Error || onException == null)
            {
                return;
            }

            string output = ApplyPrefixes(ex.Message, lvl, prefix);
            onException(ex, output);
        }

        /// <summary>Check level, format message and call onError to log.</summary>
        /// <param name="msg">The message to log.</param>
        /// <param name="lvl">The logging level of the instance that is about to log this message (if the level is equal or greater than this message.</param>
        /// <param name="prefix">String to place in front of the actual message.</param>
        public static void Error(string msg, LogLevel lvl = LogLevel.Error, string prefix = null)
        {
            if (lvl < LogLevel.Error || onError == null)
            {
                return;
            }

            string output = ApplyPrefixes(msg, lvl, prefix);
            onError(output);
        }

        /// <summary>Check level, format message and call onWarn to log.</summary>
        /// <param name="msg">The message to log.</param>
        /// <param name="lvl">The logging level of the instance that is about to log this message (if the level is equal or greater than this message.</param>
        /// <param name="prefix">String to place in front of the actual message.</param>
        [Conditional("DEBUG"), Conditional("PHOTON_LOG_WARNING")]
        public static void Warn(string msg, LogLevel lvl = LogLevel.Warning, string prefix = null)
        {
            if (lvl < LogLevel.Warning || onWarn == null)
            {
                return;
            }

            string output = ApplyPrefixes(msg, lvl, prefix);
            onWarn(output);
        }

        /// <summary>Check level, format message and call onInfo to log.</summary>
        /// <param name="msg">The message to log.</param>
        /// <param name="lvl">The logging level of the instance that is about to log this message (if the level is equal or greater than this message.</param>
        /// <param name="prefix">String to place in front of the actual message.</param>
        [Conditional("DEBUG"), Conditional("PHOTON_LOG_INFO")]
        public static void Info(string msg, LogLevel lvl = LogLevel.Info, string prefix = null)
        {
            if (lvl < LogLevel.Info || onInfo == null)
            {
                return;
            }

            string output = ApplyPrefixes(msg, lvl, prefix);
            onInfo(output);
        }

        /// <summary>Check level, format message and call onDebug to log.</summary>
        /// <param name="msg">The message to log.</param>
        /// <param name="lvl">The logging level of the instance that is about to log this message (if the level is equal or greater than this message.</param>
        /// <param name="prefix">String to place in front of the actual message.</param>
        [Conditional("DEBUG"), Conditional("PHOTON_LOG_DEBUG")]
        public static void Debug(string msg, LogLevel lvl = LogLevel.Debug, string prefix = null)
        {
            if (lvl < LogLevel.Debug || onDebug == null)
            {
                return;
            }

            string output = ApplyPrefixes(msg, lvl, prefix);
            onDebug(output);
        }
    }
}

#endregion


#region Assets/Photon/Quantum/Runtime/Realtime/Code/MatchmakingExtensions.cs

// -----------------------------------------------------------------------------
// <copyright company="Exit Games GmbH">
// Photon Realtime API - Copyright (C) 2022 Exit Games GmbH
// </copyright>
// <summary>Extension methods for simple, async matchmaking.</summary>
// <author>developer@photonengine.com</author>
// -----------------------------------------------------------------------------


namespace Photon.Realtime
{
    using Photon.Client;
    using System;
    using System.Collections;
    #if UNITY_WEBGL
    using System.Diagnostics;
    #endif
    using System.Threading.Tasks;

    /// <summary>
    /// An extension class to wrap some of the most common Photon matchmaking calls.
    /// </summary>
    public static class MatchmakingExtensions
    {
        /// <summary>
        /// Run the Photon connection logic to connect to a game server and enter a room.
        /// This method only returns after successfully entered a room.
        /// This method throws an exception on any errors.
        /// </summary>
        /// <param name="client">Optionally client object to start the matchmaking with. Can be null.</param>
        /// <param name="arguments">Photon matchmaking arguments.</param>
        /// <returns>Client connection object that is connected to a Photon room</returns>
        /// <exception cref="ArgumentException">Arguments were incomplete.</exception>
        /// <exception cref="DisconnectException">Is thrown when the connection terminated.</exception>
        /// <exception cref="AuthenticationFailedException">Is thrown when the authentication failed.</exception>
        /// <exception cref="OperationStartException">Is thrown when the operation could not be started.</exception>
        /// <exception cref="OperationException">Is thrown when the operation completed unsuccessfully.</exception>
        /// <exception cref="OperationTimeoutException">Is thrown when the operation timed out.</exception>
        /// <exception cref="OperationCanceledException">Is thrown when the operation have been canceled (AsyncConfig.CancellationSource).</exception>
        public static Task<RealtimeClient> ConnectToRoomAsync(this RealtimeClient client, MatchmakingArguments arguments)
        {
            return ConnectToRoomAsync(arguments, client);
        }

        /// <inheritdoc cref="ConnectToRoomAsync(RealtimeClient, MatchmakingArguments)"/>
        public static Task<RealtimeClient> ConnectToRoomAsync(MatchmakingArguments arguments, RealtimeClient client = null)
        {
            arguments.Validate();

            if (arguments.PhotonSettings != null)
            {
                Log.Info("Connecting to room", arguments.PhotonSettings.ClientLogging);
            }

            var asyncConfig = arguments.AsyncConfig ?? AsyncConfig.Global;

            return asyncConfig.TaskFactory.StartNew(async () =>
            {
                client = client ?? arguments.NetworkClient ?? new RealtimeClient();
                var isRandom = string.IsNullOrEmpty(arguments.RoomName);
                var canCreate = arguments.CanOnlyJoin == false;


                if (client.IsConnected == false)
                {
                    // if entirely offline, auth values and CRC can be set
                    if (arguments.AuthValues != null)
                    {
                        client.AuthValues = arguments.AuthValues.CopyTo(new AuthenticationValues());
                    }

                    client.CrcEnabled = arguments.EnableCrc;
                }

                await client.ConnectUsingSettingsAsync(arguments.PhotonSettings, asyncConfig);


                short result = 0;
                if (isRandom)
                {
                    if (canCreate)
                    {
                        result = await client.JoinRandomOrCreateRoomAsync(
                            arguments.BuildJoinRandomRoomArgs(),
                            arguments.BuildEnterRoomArgs(),
                            config: asyncConfig);
                    }
                    else
                    {
                        result = await client.JoinRandomRoomAsync(
                            arguments.BuildJoinRandomRoomArgs(),
                            config: asyncConfig);
                    }
                }
                else
                {
                    if (canCreate)
                    {
                        result = await client.JoinOrCreateRoomAsync(
                            arguments.BuildEnterRoomArgs(),
                            config: asyncConfig);
                    }
                    else
                    {
                        result = await client.JoinRoomAsync(
                            arguments.BuildEnterRoomArgs(),
                            config: asyncConfig);
                    }
                }

                if (result == ErrorCode.Ok)
                {
                    if (arguments.ReconnectInformation != null)
                    {
                        arguments.ReconnectInformation.Set(client);
                    }
                    return client;
                }

                throw new OperationException(result, $"Failed to connect and join with error '{result}'");
            }).Unwrap();
        }

        /// <summary>
        /// Run different Photon reconnection logic to reconnect to a game server and re-enter a room.
        /// Requires <see cref="MatchmakingReconnectInformation"/> to be initialized.
        /// Different reconnection strategies are applied to rejoin a room. Also works after an app restart if the ReconnectInformation is correctly set up.
        /// This method only returns after successfully re-entered the room.
        /// This method throws an exception on any errors.
        /// </summary>
        /// <param name="client">Optionally client object to start the matchmaking with. Can be null.</param>
        /// <param name="arguments">Photon matchmaking arguments.</param>
        /// <returns>Client connection object that is connected to a Photon room</returns>
        /// <exception cref="ArgumentException">Arguments were incomplete, reconnection information not set or invalid.</exception>
        /// <exception cref="DisconnectException">Is thrown when the connection terminated.</exception>
        /// <exception cref="AuthenticationFailedException">Is thrown when the authentication failed.</exception>
        /// <exception cref="OperationStartException">Is thrown when the operation could not be started.</exception>
        /// <exception cref="OperationException">Is thrown when the operation completed unsuccessfully.</exception>
        /// <exception cref="OperationTimeoutException">Is thrown when the operation timed out.</exception>
        /// <exception cref="OperationCanceledException">Is thrown when the operation have been canceled (AsyncConfig.CancellationSource).</exception>
        public static Task<RealtimeClient> ReconnectToRoomAsync(this RealtimeClient client, MatchmakingArguments arguments)
        {
            return ReconnectToRoomAsync(arguments, client);
        }

        /// <inheritdoc cref="ReconnectToRoomAsync(RealtimeClient, MatchmakingArguments)"/>
        public static Task<RealtimeClient> ReconnectToRoomAsync(MatchmakingArguments arguments, RealtimeClient client = null)
        {
            arguments.Validate();

            if (arguments.ReconnectInformation == null)
            {
                throw new ArgumentException("ReconnectInformation missing");
            }

            if (arguments.ReconnectInformation.AppVersion != arguments.PhotonSettings.AppVersion)
            {
                throw new ArgumentException("AppVersion mismatch");
            }

            if (string.IsNullOrEmpty(arguments.ReconnectInformation.UserId))
            {
                throw new ArgumentException("UserId not set");
            }

            if (arguments.AuthValues != null && arguments.ReconnectInformation.UserId != arguments.AuthValues.UserId)
            {
                throw new ArgumentException("UserId mismatch");
            }

            if (arguments.ReconnectInformation.HasTimedOut)
            {
                Log.Warn($"ReconnectInformation timed out: {arguments.ReconnectInformation.Timeout} (now = {DateTime.UtcNow} UTC)");
            }

            Log.Info($"Reconnecting to room {arguments.ReconnectInformation.Room}");


            var asyncConfig = arguments.AsyncConfig ?? AsyncConfig.Global;
            var cancelToken = asyncConfig.CancellationToken;

            return asyncConfig.TaskFactory.StartNew(async () =>
            {
                client = (client ?? arguments.NetworkClient) ?? new RealtimeClient();


                // result for the OpReconnectAndRejoin / OpReJoin. compare to related ErrorCode values
                short? result = null;

                // Try to fast reconnect only if ClientTTL is > 0
                if (arguments.CanRejoin && arguments.FastReconnectDisabled == false)
                {
                    // attempt a ReconnectAndRejoin() first (this may throw an exception if the reconnect values are not available but that is to be expected)
                    try
                    {
                        result = await client.ReconnectAndRejoinAsync(ticket: arguments.Ticket, config: asyncConfig);

                        if (result.HasValue && result.Value == ErrorCode.Ok)
                        {
                            // successfully used ReconnectAndRejoin()
                            // update ReconnectInfo and return client
                            arguments.ReconnectInformation?.Set(client);
                            return client;
                        }
                    }
                    catch (Exception ex)
                    {
                        // could be for a number of reasons. this is a normal case at runtime and we could just go on with the code below. just log
                        Log.Info($"Direct reconnect via ReconnectAndRejoinAsync() failed (Message: {ex}). Attempting a normal connect and rejoin.", client.LogLevel, client.LogPrefix);
                    }
                }

                // We expect the connection to either be offline or connected to Master or Lobby
                if (client.IsConnected && !(client.State == ClientState.ConnectedToMasterServer || client.State == ClientState.JoinedLobby)) {
                    // Wait for disconnect
                    await client.DisconnectAsync(asyncConfig);
                }

                // the following code tries to get the client into the expected room anyway
                // try to connect and re-join or join the room (last resort: as new actor)

                if (client.IsConnected == false)
                {
                    // if entirely offline, auth values and CRC can be set
                    if (arguments.AuthValues != null)
                    {
                        client.AuthValues = arguments.AuthValues.CopyTo(new AuthenticationValues());
                    }

                    client.CrcEnabled = arguments.EnableCrc;
                    arguments.PhotonSettings.FixedRegion = arguments.ReconnectInformation.Region;


                    // if this fails, the async task fails. this is mandatory, so exceptions have to be handled where the result is needed.
                    await client.ConnectUsingSettingsAsync(arguments.PhotonSettings, asyncConfig);
                }


                #if UNITY_WEBGL
                var sw = new Stopwatch();
                #endif

                var canRejoin = arguments.CanRejoin;
                var joinIterations = 0;
                while (joinIterations++ < 10)
                {
                    // -> GameDoesNotExist
                    // -> PluginReportedError (webhook failed)
                    // -> JoinFailedWithRejoinerNotFound (PlayerTTL ran out)
                    // -> JoinFailedFoundActiveJoiner (another client with the same user id is connected)
                    if (result.HasValue)
                    {
                        if (result.Value == ErrorCode.Ok)
                        {
                            // Success
                            break;
                        }
                        else if (result.Value == ErrorCode.JoinFailedFoundActiveJoiner)
                        {
                            // This will happen when the client created a new connection and the corresponding actor is still marked active in the room (10 second timeout).
                            // TODO: do we get same actor (playerTTL > 0)
                            #if UNITY_WEBGL
                            sw.Restart();
                            while (cancelToken.IsCancellationRequested == false && sw.ElapsedMilliseconds < 1000)
                            {
                                // Task.Delay() requires threading which is not supported on WebGL. Using this yield seems to be the simplest workaround.
                                await Task.Yield();
                            }
                            #else
                            await Task.Delay(1000, cancelToken);
                            #endif
                        }
                        else if (result.Value == ErrorCode.JoinFailedWithRejoinerNotFound)
                        {
                            // We tried to rejoin but there is no inactive actor in the room, try joining instead.
                            canRejoin = false;
                        }
                        else
                        {
                            // Error
                            throw new OperationException(result.Value, $"Failed to join the room with error '{result}'");
                        }
                    }

                    if (joinIterations > 1)
                    {
                        Log.Info($"Reconnection attempt ({joinIterations}/10)", client.LogLevel, client.LogPrefix);
                    }

                    if (cancelToken.IsCancellationRequested)
                    {
                        throw new TaskCanceledException();
                    }

                    if (canRejoin)
                    {
                        result = await client.RejoinRoomAsync(arguments.ReconnectInformation.Room, ticket: arguments.Ticket, throwOnError: false, config: asyncConfig);
                    }
                    else
                    {
                        result = await client.JoinRoomAsync(arguments.BuildEnterRoomArgs().SetRoomName(arguments.ReconnectInformation.Room), throwOnError: false, config: asyncConfig);
                    }
                }

                if (result.HasValue && result.Value == ErrorCode.Ok && arguments.ReconnectInformation != null)
                {
                    arguments.ReconnectInformation.Set(client);
                }

                return client;
            }).Unwrap();
        }

        private static EnterRoomArgs SetRoomName(this EnterRoomArgs args, string roomName)
        {
            args.RoomName = roomName;
            return args;
        }

        private static EnterRoomArgs BuildEnterRoomArgs(this MatchmakingArguments arguments)
        {
            return new EnterRoomArgs
            {
                RoomName = arguments.RoomName,
                Lobby = arguments.Lobby,
                Ticket = arguments.Ticket,
                ExpectedUsers = arguments.ExpectedUsers,
                RoomOptions = arguments.CustomRoomOptions ?? new RoomOptions()
                {
                    MaxPlayers = (byte)arguments.MaxPlayers,
                    IsOpen = arguments.IsRoomOpen.HasValue ? arguments.IsRoomOpen.Value : true,
                    IsVisible = arguments.IsRoomVisible.HasValue ? arguments.IsRoomVisible.Value : true,
                    DeleteNullProperties = true,
                    PlayerTtl = arguments.PlayerTtlInSeconds * 1000,
                    EmptyRoomTtl = arguments.EmptyRoomTtlInSeconds * 1000,
                    Plugins = arguments.Plugins,
                    SuppressRoomEvents = false,
                    SuppressPlayerInfo = false,
                    PublishUserId = true,
                    CustomRoomProperties = arguments.CustomProperties,
                    CustomRoomPropertiesForLobby = arguments.CustomLobbyProperties,
                }
            };
        }

        private static JoinRandomRoomArgs BuildJoinRandomRoomArgs(this MatchmakingArguments arguments)
        {
            return new JoinRandomRoomArgs
            {
                Ticket = arguments.Ticket,
                ExpectedUsers = arguments.ExpectedUsers,
                ExpectedCustomRoomProperties = arguments.CustomProperties,
                SqlLobbyFilter = arguments.SqlLobbyFilter,
                ExpectedMaxPlayers = arguments.MaxPlayers,
                Lobby = arguments.Lobby,
                MatchingType = arguments.RandomMatchingType
            };
        }
    }
}

namespace Photon.Realtime
{
    using Photon.Client;
    using System;
    using System.Collections;
#if NETCOREAPP3_1_OR_GREATER
    using System.Text.Json.Serialization;
#endif

    /// <summary>
    /// The arguments list for the matchmaking extension method ConnectToRoomAsync().
    /// </summary>
    public struct MatchmakingArguments
    {
        /// <summary>
        /// Photon Realtime <see cref="AppSettings"/>.
        /// </summary>
        public AppSettings PhotonSettings;
        /// <summary>
        /// Player TTL setting in seconds.
        /// A non-zero value is required to enable rejoin (and therefore fast reconnect via <see cref="ReconnectToRoomAsync(RealtimeClient, MatchmakingArguments)"/>).
        /// -1 keeps the user in the room for the lifetime of the room; a positive value defines the inactive window in seconds.
        /// 0 (the default) disables rejoin entirely.
        /// Will be configured as <see cref="EnterRoomArgs.RoomOptions"/>.PlayerTtl when creating a Photon room.
        /// </summary>
        public int PlayerTtlInSeconds;
        /// <summary>
        /// Empty room TTL setting in seconds.
        /// Only meaningful together with <see cref="PlayerTtlInSeconds"/> &gt; 0; defines how long an emptied room
        /// persists in memory so inactive players can rejoin.
        /// Will be configured as <see cref="EnterRoomArgs.RoomOptions"/>.EmptyRoomTtl when creating a Photon room.
        /// </summary>
        public int EmptyRoomTtlInSeconds;
        /// <summary>
        /// Set a desired room name to create or join. If RoomName is null random matchmaking is used.
        /// Will be configured as <see cref="EnterRoomArgs.RoomOptions"/>.RoomName when creating a Photon room.
        /// </summary>
        public string RoomName;
        /// <summary>
        /// Max clients for the Photon room. 0 = unlimited.
        /// Set on <see cref="JoinRandomRoomArgs.ExpectedMaxPlayers"/> and <see cref="EnterRoomArgs.RoomOptions"/>.MaxPlayers.
        /// </summary>
        public int MaxPlayers;
        /// <summary>
        /// Configure if the connect request can also create rooms or if it only tries to join.
        /// </summary>
        public bool CanOnlyJoin;
        /// <summary>
        /// Async configuration that include TaskFactory and global cancellation support. If null then <see cref="AsyncConfig.Global"/> is used.
        /// </summary>
        public AsyncConfig AsyncConfig;
        /// <summary>
        /// Optionally provide a client object. If null a new client object is created during the matchmaking process.
        /// </summary>
        public RealtimeClient NetworkClient;
        /// <summary>
        /// Provide authentication values for the Photon server connection. Use this in conjunction with custom authentication. This field is created when <see cref="UserId"/> is set.
        /// </summary>
        public AuthenticationValues AuthValues;
        /// <summary>
        /// Photon server plugin to connect to.
        /// </summary>
        public string PluginName;
        /// <summary>
        /// Optional object to save and load reconnect information.
        /// </summary>
        public MatchmakingReconnectInformation ReconnectInformation;
        /// <summary>
        /// Custom room properties.
        /// Set on <see cref="EnterRoomArgs.RoomOptions"/> and <see cref="JoinRandomRoomArgs.ExpectedCustomRoomProperties"/>
        /// </summary>
        public PhotonHashtable CustomProperties;
        /// <summary>
        /// An optional list of users users list blocks player slots for your friends or team mates to join the room, too.
        /// Set as <see cref="EnterRoomArgs.ExpectedUsers"/> or <see cref="JoinRandomRoomArgs.ExpectedUsers"/>.
        /// </summary>
        public string[] ExpectedUsers;
        /// <summary>
        /// Optional Photon Realtime lobby to use for matchmaking.
        /// Used for <see cref="JoinRandomRoomArgs.Lobby"/> and <see cref="EnterRoomArgs.Lobby"/>.
        /// </summary>
        public TypedLobby Lobby;
        /// <summary>
        /// Optional list of room properties that are used for lobby matchmaking.
        /// Will be configured as <see cref="EnterRoomArgs.RoomOptions"/>.CustomRoomPropertiesForLobby
        /// — the subset of <see cref="CustomProperties"/> that the Master Server sends to lobby clients.
        /// </summary>
        public string[] CustomLobbyProperties;
        /// <summary>
        /// Optional SQL query to filter room matches used for <see cref="JoinRandomRoomArgs.SqlLobbyFilter"/>.
        /// </summary>
        public string SqlLobbyFilter;
        /// <summary>
        /// Optional Photon matchmaking ticket.
        /// Used for <see cref="JoinRandomRoomArgs.Ticket"/> and <see cref="EnterRoomArgs.Ticket"/>.
        /// </summary>
        public object Ticket;
        /// <summary>
        /// The MatchmakingMode affects how rooms get filled for random matchmaking. By default, the server fills rooms.
        /// Set on <see cref="JoinRandomRoomArgs.MatchingType"/>
        /// </summary>
        public MatchmakingMode RandomMatchingType;
        /// <summary>
        /// Optionally set explicit room options to use for <see cref="EnterRoomArgs.RoomOptions"/>.
        /// No properties will be set internally when this is set (see BuildEnterRoomArgs).
        /// </summary>
        public RoomOptions CustomRoomOptions;
        /// <summary>
        /// Optionally set an explicit initial <see cref="RoomOptions.IsVisible"/> value. Default is <see langword="true"/>
        /// </summary>
        public bool? IsRoomVisible;
        /// <summary>
        /// Optionally set an explicit initial <see cref="RoomOptions.IsOpen"/> value. Default is <see langword="true"/>
        /// </summary>
        public bool? IsRoomOpen;
        /// <summary>
        /// Enable CRC for Photon networking to detect corrupted packages.
        /// Building the checksum with <see cref="RealtimeClient.CrcEnabled"/> has a low processing overhead but increases integrity of sent and received data.
        /// </summary>
        public bool EnableCrc;
        /// <summary>
        /// When false (default), <see cref="ReconnectToRoomAsync(RealtimeClient, MatchmakingArguments)"/> first attempts
        /// <see cref="RealtimeClient.ReconnectAndRejoin"/> (the fast path that reuses the existing connection state)
        /// before falling back to a full reconnect. Set to true to always use the full path, e.g. when the prior
        /// connection is known to be unrecoverable.
        /// </summary>
        public bool FastReconnectDisabled;

        /// <summary>
        /// Creates authentication values object in field <see cref="AuthValues"/> and sets the <see cref="AuthenticationValues.UserId"/>.
        /// This property will be ignored in Json serialization.
        /// </summary>
#if NETCOREAPP3_1_OR_GREATER
      [JsonIgnore]
#endif
        public string UserId
        {
            get
            {
                return AuthValues?.UserId;
            }
            set
            {
                if (AuthValues == null)
                {
                    AuthValues = new AuthenticationValues();
                }
                AuthValues.UserId = value;
            }
        }

        /// <summary>
        /// Returns <see cref="PluginName"/> as a string array.
        /// </summary>
#if NETCOREAPP3_1_OR_GREATER
      [JsonIgnore]
#endif
        public string[] Plugins => string.IsNullOrEmpty(PluginName) ? new string[0] : new string[1] { PluginName };

        /// <summary>
        /// Returns if a client can rejoin a room which is only valid when <see cref="PlayerTtlInSeconds"/> is greater the 0.
        /// </summary>
#if NETCOREAPP3_1_OR_GREATER
      [JsonIgnore]
#endif
        public bool CanRejoin => PlayerTtlInSeconds > 0;

        /// <summary>
        /// Print some fields verbose.
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return $"PhotonSettings {PhotonSettings.ToStringFull()}\n" +
              $"PlayerTtlInSeconds: {PlayerTtlInSeconds}\n" +
              $"EmptyRoomTtlInSeconds${EmptyRoomTtlInSeconds}\n" +
              $"RoomName {RoomName}\n" +
              $"MaxPlayers {MaxPlayers}\n" +
              $"CanOnlyJoin {CanOnlyJoin}\n" +
              $"RealtimeClient {NetworkClient} \n" +
              $"AuthValues {AuthValues} \n" +
              $"ReconnectInformation {ReconnectInformation}";
        }

        /// <summary>
        /// Run validation and throw on missing fields.
        /// </summary>
        /// <exception cref="ArgumentException">Is thrown when some minimum configurations are missing.</exception>
        public void Validate()
        {
            Assert(MaxPlayers >= 0, "MaxPlayer must be greater or equal than 0");
            Assert(MaxPlayers < 256, "MaxPlayer must be less than 256");
            Assert(PhotonSettings != null, "PhotonSettings must be set");
        }

        private static void Assert(bool expected, string message)
        {
            if (!expected)
            {
                throw new ArgumentException(message);
            }
        }
    }
}

namespace Photon.Realtime
{
    using System;
#if NETCOREAPP3_1_OR_GREATER
    using System.Text.Json.Serialization;
#endif

    /// <summary>
    /// Reconnection information storage.
    /// Internally runs <see cref="Set(RealtimeClient, TimeSpan)"/> during <see cref="MatchmakingExtensions.ConnectToRoomAsync(RealtimeClient, MatchmakingArguments)"/>.
    /// </summary>
    [Serializable]
    public class MatchmakingReconnectInformation
    {
        /// <summary>
        /// The room name the client was connected to.
        /// </summary>
        public string Room;
        /// <summary>
        /// The region the client was connected to.
        /// </summary>
        public string Region;
        /// <summary>
        /// The app version used in the former connection.
        /// </summary>
        public string AppVersion;
        /// <summary>
        /// The user id the client used to connect to the server.
        /// </summary>
        public string UserId;
        /// <summary>
        /// The timeout after this information is considered to useable.
        /// </summary>
        public long TimeoutInTicks;
        /// <summary>
        /// The default timeout that is used when <see cref="Set(RealtimeClient)"/> is called.
        /// </summary>
        public int DefaultTimeout = 20;

        /// <summary>
        /// Set and get <see cref="TimeoutInTicks"/>.
        /// </summary>
#if NETCOREAPP3_1_OR_GREATER
      [JsonIgnore]
#endif
        public DateTime Timeout
        {
            get => new DateTime(TimeoutInTicks);
            set => TimeoutInTicks = value.Ticks;
        }

        /// <summary>
        /// Checks the timeout and returns false when it ran out.
        /// </summary>
#if NETCOREAPP3_1_OR_GREATER
      [JsonIgnore]
#endif
        public bool HasTimedOut => Timeout < DateTime.UtcNow;

        /// <summary>
        /// Set is called from the matchmaking when the connection has been successful.
        /// </summary>
        /// <param name="client">Photon client object.</param>
        public virtual void Set(RealtimeClient client) {
            Set(client, TimeSpan.FromSeconds(DefaultTimeout));
        }

        /// <summary>
        /// Update all info.
        /// </summary>
        /// <param name="client">Photon client object.</param>
        /// <param name="timeSpan">When is this data considered be too old to use.</param>
        public void Set(RealtimeClient client, TimeSpan timeSpan)
        {
            if (client == null)
            {
                return;
            }

            Room = client.CurrentRoom.Name;
            Region = client.CurrentRegion;
            Timeout = DateTime.UtcNow + timeSpan;
            UserId = client.UserId;
            AppVersion = client.AppSettings.AppVersion;
        }

        /// <summary>
        /// Print readable information about its fields.
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return $"Room '{Room}' Region '{Region}' Timeout {Timeout}' AppVersion '{AppVersion}' UserId '{UserId}'";
        }
    }
}


#endregion


#region Assets/Photon/Quantum/Runtime/Realtime/Code/PhotonPing.cs

// ----------------------------------------------------------------------------
// <copyright file="PhotonPing.cs" company="Exit Games GmbH">
// Photon Realtime API - Copyright (C) 2022 Exit Games GmbH
// </copyright>
// <summary>
// This file includes various PhotonPing implementations for different APIs,
// platforms and protocols.
// The RegionPinger class is the instance which selects the Ping implementation
// to use.
// </summary>
// <author>developer@exitgames.com</author>
// ----------------------------------------------------------------------------



namespace Photon.Realtime
{
    using System;
    using System.Collections;
    using System.Threading;

    #if !NO_SOCKET
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.Net.Sockets;
    #endif

    #if UNITY_WEBGL
    // import UnityWebRequest
    using UnityEngine.Networking;
    #endif

    /// <summary>
    /// Abstract implementation of PhotonPing, ase for pinging servers to find the "Best Region".
    /// </summary>
    #if UNITY_6000_5_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]  // RandomIdProvider is random no matter initialization
    #endif
    public abstract class PhotonPing : IDisposable
    {
        /// <summary>Caches the last exception/error message, if any.</summary>
        public string DebugString = "";

        /// <summary>True of the ping was successful.</summary>
        public bool Successful;

        /// <summary>True if there was any result.</summary>
        protected internal bool GotResult;

        /// <summary>Length of a ping.</summary>
        protected internal int PingLength = 13;

        /// <summary>Bytes to send in a (Photon UDP) ping.</summary>
        protected internal byte[] PingBytes = new byte[] { 0x7d, 0x7d, 0x7d, 0x7d, 0x7d, 0x7d, 0x7d, 0x7d, 0x7d, 0x7d, 0x7d, 0x7d, 0x00 };

        /// <summary>Randomized number to identify a ping.</summary>
        protected internal byte PingId;

        private static readonly System.Random RandomIdProvider = new System.Random();

        /// <summary>Begins sending a ping.</summary>
        public abstract bool StartPing(string ip);

        /// <summary>Check if done.</summary>
        public abstract bool Done();

        /// <summary>Dispose of this ping.</summary>
        public abstract void Dispose();

        /// <summary>Initialize this ping (GotResult, Successful, PingId).</summary>
        protected internal void Init()
        {
            this.GotResult = false;
            this.Successful = false;
            this.PingId = (byte)(RandomIdProvider.Next(255));
        }
    }


    #if !NO_SOCKET
    /// <summary>Uses C# Socket class from System.Net.Sockets (as Unity usually does).</summary>
    /// <remarks>Incompatible with Windows 8 Store/Phone API.</remarks>
    public class PingMono : PhotonPing
    {
        private Socket sock;

        /// <summary>
        /// Sends a "Photon Ping" to a server.
        /// </summary>
        /// <param name="ip">Address in IPv4 or IPv6 format. An address containing a '.' will be interpreted as IPv4.</param>
        /// <returns>True if the Photon Ping could be sent.</returns>
        public override bool StartPing(string ip)
        {
            this.Init();

            try
            {
                if (this.sock == null)
                {
                    if (ip.Contains("."))
                    {
                        this.sock = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
                    }
                    else
                    {
                        this.sock = new Socket(AddressFamily.InterNetworkV6, SocketType.Dgram, ProtocolType.Udp);
                    }

                    this.sock.ReceiveTimeout = 5000;
                    this.sock.Connect(ip, RegionHandler.UdpPortToPing);
                }


                this.PingBytes[this.PingBytes.Length - 1] = this.PingId;
                this.sock.Send(this.PingBytes);
                this.PingBytes[this.PingBytes.Length - 1] = (byte)(this.PingId+1);  // this buffer is re-used for the result/receive. invalidate the result now.
            }
            catch (Exception e)
            {
                this.sock = null;
                System.Diagnostics.Debug.WriteLine(e.ToString());

                // bubble up
                throw;
            }

            return false;
        }

        /// <summary>Check if done.</summary>
        public override bool Done()
        {
            if (this.GotResult || this.sock == null)
            {
                return true;    // this just indicates the ping is no longer waiting. this.Successful value defines if the roundtrip completed
            }

            int read = 0;
            try
            {
                if (!this.sock.Poll(0, SelectMode.SelectRead))
                {
                    return false;
                }

                read = this.sock.Receive(this.PingBytes, SocketFlags.None);
            }
            catch (Exception ex)
            {
                if (this.sock != null)
                {
                    this.sock.Close();
                    this.sock = null;
                }
                this.DebugString += " Exception of socket! " + ex.GetType() + " ";
                return true;    // this just indicates the ping is no longer waiting. this.Successful value defines if the roundtrip completed
            }

            bool replyMatch = this.PingBytes[this.PingBytes.Length - 1] == this.PingId && read == this.PingLength;
            if (!replyMatch)
            {
                this.DebugString += " ReplyMatch is false! ";
            }


            this.Successful = replyMatch;
            this.GotResult = true;
            return true;
        }

        /// <summary>Dispose of this ping.</summary>
        public override void Dispose()
        {
            if (this.sock == null) { return; }

            try
            {
                this.sock.Close();
            }
            catch
            {
                // ignored / not of interest
            }

            this.sock = null;
        }

    }
    #endif


    #if NATIVE_SOCKETS
    /// <summary>Abstract base class to provide proper resource management for the below native ping implementations</summary>
    public abstract class PingNative : PhotonPing
    {
        // Native socket states - according to EnetConnect.h state definitions
        protected enum NativeSocketState : byte
        {
            Disconnected = 0,
            Connecting = 1,
            Connected = 2,
            ConnectionError = 3,
            SendError = 4,
            ReceiveError = 5,
            Disconnecting = 6
        }

        protected IntPtr pConnectionHandler = IntPtr.Zero;

        ~PingNative()
        {
            Dispose();
        }
    }

    /// <summary>Uses dynamic linked native Photon socket library via DllImport("PhotonSocketPlugin") attribute (as done by Unity Android and Unity PS3).</summary>
    public class PingNativeDynamic : PingNative
    {
        public override bool StartPing(string ip)
        {
            lock (SocketUdpNativeDynamic.syncer)
            {
                base.Init();

                if(pConnectionHandler == IntPtr.Zero)
                {
                    pConnectionHandler = SocketUdpNativeDynamic.egconnect(ip);
                    SocketUdpNativeDynamic.egservice(pConnectionHandler);
                    byte state = SocketUdpNativeDynamic.eggetState(pConnectionHandler);
                    while (state == (byte) NativeSocketState.Connecting)
                    {
                        SocketUdpNativeDynamic.egservice(pConnectionHandler);
                        state = SocketUdpNativeDynamic.eggetState(pConnectionHandler);
                    }
                }

                PingBytes[PingBytes.Length - 1] = PingId;
                SocketUdpNativeDynamic.egsend(pConnectionHandler, PingBytes, PingBytes.Length);
                SocketUdpNativeDynamic.egservice(pConnectionHandler);

                PingBytes[PingBytes.Length - 1] = (byte) (PingId - 1);
                return true;
            }
        }

        public override bool Done()
        {
            lock (SocketUdpNativeDynamic.syncer)
            {
                if (this.GotResult || pConnectionHandler == IntPtr.Zero)
                {
                    return true;
                }

                int available = SocketUdpNativeDynamic.egservice(pConnectionHandler);
                if (available < PingLength)
                {
                    return false;
                }

                int pingBytesLength = PingBytes.Length;
                int bytesInRemainginDatagrams = SocketUdpNativeDynamic.egread(pConnectionHandler, PingBytes, ref pingBytesLength);
                this.Successful = (PingBytes != null && PingBytes[PingBytes.Length - 1] == PingId);
                //Debug.Log("Successful: " + this.Successful + " bytesInRemainginDatagrams: " + bytesInRemainginDatagrams + " PingId: " + PingId);

                this.GotResult = true;
                return true;
            }
        }

        public override void Dispose()
        {
            lock (SocketUdpNativeDynamic.syncer)
            {
                if (this.pConnectionHandler != IntPtr.Zero)
                    SocketUdpNativeDynamic.egdisconnect(this.pConnectionHandler);
                this.pConnectionHandler = IntPtr.Zero;
            }
            GC.SuppressFinalize(this);
        }
    }

    #if NATIVE_SOCKETS && NATIVE_SOCKETS_STATIC
    /// <summary>Uses static linked native Photon socket library via DllImport("__Internal") attribute (as done by Unity iOS and Unity Switch).</summary>
    public class PingNativeStatic : PingNative
    {
        public override bool StartPing(string ip)
        {
            base.Init();

            lock (SocketUdpNativeStatic.syncer)
            {
                if(pConnectionHandler == IntPtr.Zero)
                {
                    pConnectionHandler = SocketUdpNativeStatic.egconnect(ip);
                    SocketUdpNativeStatic.egservice(pConnectionHandler);
                    byte state = SocketUdpNativeStatic.eggetState(pConnectionHandler);
                    while (state == (byte) NativeSocketState.Connecting)
                    {
                        SocketUdpNativeStatic.egservice(pConnectionHandler);
                        state = SocketUdpNativeStatic.eggetState(pConnectionHandler);
                        Thread.Sleep(0); // suspending execution for a moment is critical on Switch for the OS to update the socket
                    }
                }

                PingBytes[PingBytes.Length - 1] = PingId;
                SocketUdpNativeStatic.egsend(pConnectionHandler, PingBytes, PingBytes.Length);
                SocketUdpNativeStatic.egservice(pConnectionHandler);

                PingBytes[PingBytes.Length - 1] = (byte) (PingId - 1);
                return true;
            }
        }

        public override bool Done()
        {
            lock (SocketUdpNativeStatic.syncer)
            {
                if (this.GotResult || pConnectionHandler == IntPtr.Zero)
                {
                    return true;
                }

                int available = SocketUdpNativeStatic.egservice(pConnectionHandler);
                if (available < PingLength)
                {
                    return false;
                }

                int pingBytesLength = PingBytes.Length;
                int bytesInRemainginDatagrams = SocketUdpNativeStatic.egread(pConnectionHandler, PingBytes, ref pingBytesLength);
                this.Successful = (PingBytes != null && PingBytes[PingBytes.Length - 1] == PingId);
                //Debug.Log("Successful: " + this.Successful + " bytesInRemainginDatagrams: " + bytesInRemainginDatagrams + " PingId: " + PingId);

                this.GotResult = true;
                return true;
            }
        }

        public override void Dispose()
        {
            lock (SocketUdpNativeStatic.syncer)
            {
                if (pConnectionHandler != IntPtr.Zero)
                    SocketUdpNativeStatic.egdisconnect(pConnectionHandler);
                pConnectionHandler = IntPtr.Zero;
            }
            GC.SuppressFinalize(this);
        }
    }
    #endif
    #endif


    #if UNITY_WEBGL
    public class PingHttp : PhotonPing
    {
        private UnityWebRequest webRequest;

        public override bool StartPing(string address)
        {
            base.Init();

            #if UNITY_EDITOR && !UNITY_6000_0_OR_NEWER
            // to work around an issue with UnityWebRequest in Editor (2021 at least), use http to ping in-Editor
            string scheme = "http://";
            #else
            string scheme = "https://";
            #endif

            address = $"{scheme}{address}/photon/m/?ping&r={UnityEngine.Random.Range(0, 10000)}";

            this.webRequest = UnityWebRequest.Get(address);
            this.webRequest.SendWebRequest();
            return true;
        }

        public override bool Done()
        {
            if (this.webRequest.isDone)
            {
                Successful = true;
                return true;
            }

            return false;
        }

        public override void Dispose()
        {
            this.webRequest.Dispose();
        }
    }
    #endif
}

#endregion


#region Assets/Photon/Quantum/Runtime/Realtime/Code/PhotonUtilitiesUnity.cs

// -----------------------------------------------------------------------
// <copyright file="PhotonUtilitiesUnity.cs" company="Exit Games GmbH">
// Photon Realtime API - Copyright (C) 2022 Exit Games GmbH
// </copyright>
// <summary>
//   Unity Editor Utils for Photon
// </summary>
// <author>developer@exitgames.com</author>
// ----------------------------------------------------------------------------



#if SUPPORTED_UNITY && UNITY_EDITOR

namespace Photon.Realtime
{
    using System;
    using System.Linq;

    using UnityEngine;
    using UnityEditor;
    using UnityEditor.Build;

    [InitializeOnLoad]
    public static class PhotonUtilitiesUnity
    {
        static PhotonUtilitiesUnity()
        {
            //ApplyDefinesRealtimeV4();     // to be used in Realtime v4 (a.k.a. LoadBalancing)
            ApplyDefinesRealtimeV5();       // to be used in Realtime v5
        }

        private static void ApplyDefinesRealtimeV4()
        {
            #if !PHOTON_REALTIME_4
            AddScriptingDefineSymbolToAllBuildTargetGroups("PHOTON_REALTIME_4");
            #endif
        }

        private static void ApplyDefinesRealtimeV5()
        {
            #if !PHOTON_REALTIME_5_OR_NEWER
            AddScriptingDefineSymbolToAllBuildTargetGroups("PHOTON_REALTIME_5_OR_NEWER");
            #endif
        }


        /// <summary>Adds a given scripting define symbol to all build target groups.</summary>
        /// <param name="defineSymbol">Define symbol.</param>
        public static void AddScriptingDefineSymbolToAllBuildTargetGroups(string defineSymbol)
        {
            var defineSymbols = GetCurrentDefines()
                               .Split(';')
                               .Select(d => d.Trim())
                               .ToList();

            if (!defineSymbols.Contains(defineSymbol))
            {
                defineSymbols.Add(defineSymbol);

                try
                {
                    SetCurrentDefines(string.Join(";", defineSymbols.ToArray()));
                }
                catch (Exception e)
                {
                    Debug.Log("Could not set Photon " + defineSymbol + " defines for current build target. Caught: " + e);
                }
            }
        }


        private static string GetCurrentDefines()
        {
            #if UNITY_SERVER
            var defines = PlayerSettings.GetScriptingDefineSymbols(UnityEditor.Build.NamedBuildTarget.Server);
            #else
            var group   = BuildPipeline.GetBuildTargetGroup(EditorUserBuildSettings.activeBuildTarget);
            var defines = PlayerSettings.GetScriptingDefineSymbols(NamedBuildTarget.FromBuildTargetGroup(group));
            #endif

            return defines;
        }

        private static void SetCurrentDefines(string defines)
        {
            #if UNITY_SERVER
            PlayerSettings.SetScriptingDefineSymbols(UnityEditor.Build.NamedBuildTarget.Server, defines);
            #else
            var group = BuildPipeline.GetBuildTargetGroup(EditorUserBuildSettings.activeBuildTarget);
            PlayerSettings.SetScriptingDefineSymbols(NamedBuildTarget.FromBuildTargetGroup(group), defines);
            #endif
        }
    }
}
#endif

#endregion


#region Assets/Photon/Quantum/Runtime/Realtime/Code/Player.cs

// ----------------------------------------------------------------------------
// <copyright file="Player.cs" company="Exit Games GmbH">
// Photon Realtime API - Copyright (C) 2022 Exit Games GmbH
// </copyright>
// <summary>
// Defines a Player for the Realtime API.
// </summary>
// <author>developer@photonengine.com</author>
// ----------------------------------------------------------------------------



namespace Photon.Realtime
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using Photon.Client;

    #if SUPPORTED_UNITY
    using UnityEngine;
    using SupportClass = Photon.Client.SupportClass;
    #endif


    /// <summary>
    /// Summarizes a "player" within a room, identified (in that room) by ID (or "actorNumber").
    /// </summary>
    /// <remarks>
    /// Each player has a actorNumber, valid for that room. It's -1 until assigned by server (and client logic).
    /// </remarks>
    public class Player
    {
        /// <summary>
        /// Used internally to identify the masterclient of a room.
        /// </summary>
        protected internal Room RoomReference { get; set; }


        /// <summary>Backing field for property.</summary>
        private int actorNumber = -1;

        /// <summary>Identifier of this player in current room. Also known as: actorNumber or actorNumber. It's -1 outside of rooms.</summary>
        /// <remarks>The ID is assigned per room and only valid in that context. It will change even on leave and re-join. IDs are never re-used per room.</remarks>
        public int ActorNumber
        {
            get { return this.actorNumber; }
        }


        /// <summary>Only one player is controlled by each client. Others are not local.</summary>
        public readonly bool IsLocal;

        /// <summary>True if this player was inactive and did become active again.</summary>
        public bool HasRejoined
        {
            get; internal set;
        }


        /// <summary>Background field for nickName.</summary>
		private string nickName = string.Empty;

        /// <summary>Nickname of this player. Non-unique and not authenticated. Synced automatically in a room.</summary>
        /// <remarks>
        /// A player might change his own nickname in a room (it's only a property).
        /// Setting this value updates the server and other players (using OpSetProperties internally).
        /// </remarks>
        public string NickName
        {
            get
            {
                return this.nickName;
            }
            set
            {
                if (!string.IsNullOrEmpty(this.nickName) && this.nickName.Equals(value))
                {
                    return;
                }

                this.nickName = value;

                // update a room, if we changed our nickName locally
                if (this.IsLocal)
                {
                    this.SetNickNameProperty();
                }
            }
        }

        /// <summary>UserId of the player, available when the room got created with RoomOptions.PublishUserId = true.</summary>
        /// <remarks>Useful for <see cref="RealtimeClient.OpFindFriends"/> and blocking slots in a room for expected players (e.g. in <see cref="RealtimeClient.OpCreateRoom"/>).</remarks>
        public string UserId { get; internal set; }

        /// <summary>
        /// True if this player is the Master Client of the current room.
        /// </summary>
        public bool IsMasterClient
        {
            get
            {
                if (this.RoomReference == null)
                {
                    return false;
                }

                return this.ActorNumber == this.RoomReference.MasterClientId;
            }
        }

        /// <summary>If this player in the room is currently inactive (not being connected and not getting "live" events).</summary>
        /// <remarks>
        /// Inactive players keep their spot in a room but otherwise behave as if offline (no matter what their actual connection status is).
        /// The room needs a PlayerTTL != 0. If a player is inactive for longer than PlayerTTL, the server will remove this player from the room.
        /// For a client "rejoining" a room, is the same as joining it: It gets properties, cached events and then the live events.
        /// </remarks>
        public bool IsInactive { get; protected internal set; }

        /// <summary>Read-only cache for custom properties of player. Set via Player.SetCustomProperties.</summary>
        /// <remarks>
        /// Don't modify the content of this PhotonHashtable. Use SetCustomProperties and the
        /// properties of this class to modify values. When you use those, the client will
        /// sync values with the server.
        /// </remarks>
        /// <see cref="SetCustomProperties"/>
        public PhotonHashtable CustomProperties { get; set; }

        /// <summary>Can be used to store a reference that's useful to know "by player".</summary>
        /// <remarks>Example: Set a player's character as Tag by assigning the GameObject on Instantiate.</remarks>
        public object TagObject;


        /// <summary>
        /// Creates a player instance.
        /// </summary>
        /// <param name="nickName">NickName of the player (a "well known property").</param>
        /// <param name="actorNumber">ID or ActorNumber of this player in the current room (a shortcut to identify each player in room)</param>
        /// <param name="isLocal">If this is the local peer's player (or a remote one).</param>
        /// <param name="playerProperties">A PhotonHashtable of custom properties to be synced. Must use String-typed keys and serializable datatypes as values.</param>
        protected internal Player(string nickName, int actorNumber, bool isLocal, PhotonHashtable playerProperties = null)
        {
            this.IsLocal = isLocal;
            this.actorNumber = actorNumber;
            this.NickName = nickName;

            this.CustomProperties = new PhotonHashtable();
            this.InternalCacheProperties(playerProperties);
        }


        /// <summary>
        /// Get a Player by ActorNumber (Player.ID).
        /// </summary>
        /// <param name="id">ActorNumber of the a player in this room.</param>
        /// <returns>Player or null.</returns>
        public Player Get(int id)
        {
            if (this.RoomReference == null)
            {
                return null;
            }

            return this.RoomReference.GetPlayer(id);
        }

        /// <summary>Gets this Player's next Player, as sorted by ActorNumber (Player.ID). Wraps around.</summary>
        /// <returns>Player or null.</returns>
        public Player GetNext()
        {
            return GetNextFor(this.ActorNumber);
        }

        /// <summary>Gets a Player's next Player, as sorted by ActorNumber (Player.ID). Wraps around.</summary>
        /// <remarks>Useful when you pass something to the next player. For example: passing the turn to the next player.</remarks>
        /// <param name="currentPlayer">The Player for which the next is being needed.</param>
        /// <returns>Player or null.</returns>
        public Player GetNextFor(Player currentPlayer)
        {
            if (currentPlayer == null)
            {
                return null;
            }
            return GetNextFor(currentPlayer.ActorNumber);
        }

        /// <summary>Gets a Player's next Player, as sorted by ActorNumber (Player.ID). Wraps around.</summary>
        /// <remarks>Useful when you pass something to the next player. For example: passing the turn to the next player.</remarks>
        /// <param name="currentPlayerId">The ActorNumber (Player.ID) for which the next is being needed.</param>
        /// <returns>Player or null.</returns>
        public Player GetNextFor(int currentPlayerId)
        {
            if (this.RoomReference == null || this.RoomReference.Players == null || this.RoomReference.Players.Count < 2)
            {
                return null;
            }

            Dictionary<int, Player> players = this.RoomReference.Players;
            int nextHigherId = int.MaxValue;    // we look for the next higher ID
            int lowestId = currentPlayerId;     // if we are the player with the highest ID, there is no higher and we return to the lowest player's id

            foreach (int playerid in players.Keys)
            {
                if (playerid < lowestId)
                {
                    lowestId = playerid;        // less than any other ID (which must be at least less than this player's id).
                }
                else if (playerid > currentPlayerId && playerid < nextHigherId)
                {
                    nextHigherId = playerid;    // more than our ID and less than those found so far.
                }
            }

            //UnityEngine.Debug.LogWarning("Debug. " + currentPlayerId + " lower: " + lowestId + " higher: " + nextHigherId + " ");
            //UnityEngine.Debug.LogWarning(this.RoomReference.GetPlayer(currentPlayerId));
            //UnityEngine.Debug.LogWarning(this.RoomReference.GetPlayer(lowestId));
            //if (nextHigherId != int.MaxValue) UnityEngine.Debug.LogWarning(this.RoomReference.GetPlayer(nextHigherId));
            return (nextHigherId != int.MaxValue) ? players[nextHigherId] : players[lowestId];
        }


        /// <summary>Caches properties for new Players or when updates of remote players are received. Use SetCustomProperties() for a synced update.</summary>
        /// <remarks>
        /// This only updates the CustomProperties and doesn't send them to the server.
        /// Mostly used when creating new remote players, where the server sends their properties.
        /// </remarks>
        protected internal void InternalCacheProperties(PhotonHashtable properties)
        {
            if (properties == null || properties.Count == 0 || this.CustomProperties.Equals(properties))
            {
                return;
            }

            // only remote player instances update their NickName from the properties
            if (!this.IsLocal && properties.ContainsKey(ActorProperties.NickName))
            {
                string nameInServersProperties = (string)properties[ActorProperties.NickName];
                this.NickName = nameInServersProperties;
            }

            if (properties.ContainsKey(ActorProperties.UserId))
            {
                this.UserId = (string)properties[ActorProperties.UserId];
            }
            if (properties.ContainsKey(ActorProperties.IsInactive))
            {
                this.IsInactive = (bool)properties[ActorProperties.IsInactive]; //well-known property for players
            }

            this.CustomProperties.MergeValidCustomProperties(properties);
            this.CustomProperties.StripKeysWithNullValues();
        }


        /// <summary>
        /// Brief summary string of the Player: ActorNumber and NickName
        /// </summary>
        public override string ToString()
        {
            return string.Format("#{0:00} '{1}'",this.ActorNumber, this.NickName);
        }

        /// <summary>
        /// String summary of the Player: player.ID, name and all custom properties of this user.
        /// </summary>
        /// <remarks>
        /// Use with care and not every frame!
        /// Converts the customProperties to a String on every single call.
        /// </remarks>
        public string ToStringFull()
        {
            return string.Format("#{0:00} '{1}'{2} {3}", this.ActorNumber, this.NickName, this.IsInactive ? " (inactive)" : "", this.CustomProperties.ToStringFull());
        }

        /// <summary>
        /// If players are equal (by GetHasCode, which returns this.ID).
        /// </summary>
        public override bool Equals(object p)
        {
            Player pp = p as Player;
            return (pp != null && this.GetHashCode() == pp.GetHashCode());
        }

        /// <summary>
        /// Accompanies Equals, using the ID (actorNumber) as HashCode to return.
        /// </summary>
        public override int GetHashCode()
        {
            return this.ActorNumber;
        }

        /// <summary>
        /// Used internally, to update this client's playerID when assigned (doesn't change after assignment).
        /// </summary>
        protected internal void ChangeLocalID(int newID)
        {
            if (!this.IsLocal)
            {
                //Debug.LogError("ERROR You should never change Player IDs!");
                return;
            }

            this.actorNumber = newID;
        }



        /// <summary>
        /// Updates and synchronizes this Player's Custom Properties. Optionally, expectedProperties can be provided as condition.
        /// </summary>
        /// <remarks>
        /// Custom Properties are a set of string keys and arbitrary values which is synchronized
        /// for the players in a Room. They are available when the client enters the room, as
        /// they are in the response of OpJoin and OpCreate.
        ///
        /// Custom Properties either relate to the (current) Room or a Player (in that Room).
        ///
        /// Both classes locally cache the current key/values and make them available as
        /// property: CustomProperties. This is provided only to read them.
        /// You must use the method SetCustomProperties to set/modify them.
        ///
        /// Any client can set any Custom Properties anytime (when in a room).
        /// It's up to the game logic to organize how they are best used.
        ///
        /// You should call SetCustomProperties only with key/values that are new or changed. This reduces
        /// traffic and performance.
        ///
        /// Unless you define some expectedProperties, setting key/values is always permitted.
        /// In this case, the property-setting client will not receive the new values from the server but
        /// instead update its local cache in SetCustomProperties.
        ///
        /// If you define expectedProperties, the server will skip updates if the server property-cache
        /// does not contain all expectedProperties with the same values.
        /// In this case, the property-setting client will get an update from the server and update it's
        /// cached key/values at about the same time as everyone else.
        ///
        /// The benefit of using expectedProperties can be only one client successfully sets a key from
        /// one known value to another.
        /// As example: Store who owns an item in a Custom Property "ownedBy". It's 0 initally.
        /// When multiple players reach the item, they all attempt to change "ownedBy" from 0 to their
        /// actorNumber. If you use expectedProperties {"ownedBy", 0} as condition, the first player to
        /// take the item will have it (and the others fail to set the ownership).
        ///
        /// Properties get saved with the game state for Turnbased games (which use IsPersistent = true).
        /// </remarks>
        /// <param name="propertiesToSet">PhotonHashtable of Custom Properties to be set. </param>
        /// <param name="expectedValues">If non-null, these are the property-values the server will check as condition for this update.</param>
        /// <returns>
        /// False if propertiesToSet is null or empty or have no keys (of allowed types).
        /// True in offline mode even if expectedProperties are used.
        /// If not in a room, returns true if local player and expectedValues are null.
        /// (Use this to cache properties to be sent when joining a room).
        /// Otherwise, returns if this operation could be sent to the server.
        /// </returns>
        public bool SetCustomProperties(PhotonHashtable propertiesToSet, PhotonHashtable expectedValues = null)
        {
            if (!propertiesToSet.CustomPropKeyTypesValid())
            {
                Log.Error("Player.SetCustomProperties() failed. Parameter propertiesToSet must be non-null, not empty and contain only int or string keys.");
                return false;
            }

            if (expectedValues != null && !expectedValues.CustomPropKeyTypesValid())
            {
                Log.Error("Player.SetCustomProperties() failed. Parameter expectedValues must contain only int or string keys if it is not null.");
                return false;
            }

            if (this.RoomReference != null)
            {
                if (this.RoomReference.IsOffline)
                {
                    this.CustomProperties.MergeValidCustomProperties(propertiesToSet);
                    this.CustomProperties.StripKeysWithNullValues();

                    // invoking callbacks
                    this.RoomReference.RealtimeClient.InRoomCallbackTargets.OnPlayerPropertiesUpdate(this, propertiesToSet);
                    return true;
                }
                else
                {
                    // send (sync) these new values if in online room
                    return this.RoomReference.RealtimeClient.OpSetPropertiesOfActor(this.actorNumber, propertiesToSet, expectedValues);
                }
            }
            if (this.IsLocal)
            {
                if (expectedValues == null)
                {
                    this.CustomProperties.MergeValidCustomProperties(propertiesToSet);
                    this.CustomProperties.StripKeysWithNullValues();
                    return true;
                }
            }

            return false;
        }


        /// <summary>Updates the server, if the NickName in the custom properties (coming from the server) is not correct.</summary>
        internal bool UpdateNickNameOnJoined()
        {
            if (this.RoomReference == null || this.RoomReference.CustomProperties == null || !this.IsLocal)
            {
                return false;
            }

            string nickStoredInCustomProps = this.CustomProperties[ActorProperties.NickName] as string;
            if (!string.Equals(this.NickName, nickStoredInCustomProps))
            {
                return this.SetNickNameProperty();
            }

            return true;
        }

        /// <summary>Uses OpSetPropertiesOfActor to sync this player's NickName (server is being updated with this.NickName).</summary>
        private bool SetNickNameProperty()
        {
            if (this.RoomReference != null && !this.RoomReference.IsOffline)
            {
                PhotonHashtable properties = new PhotonHashtable();
                properties[ActorProperties.NickName] = this.NickName;
                return this.RoomReference.RealtimeClient.OpSetPropertiesOfActor(this.ActorNumber, properties);
            }

            return false;
        }
    }
}

#endregion


#region Assets/Photon/Quantum/Runtime/Realtime/Code/ProtocolPorts.cs

// -----------------------------------------------------------------------------
// <copyright company="Exit Games GmbH">
// Photon Realtime API - Copyright (C) 2022 Exit Games GmbH
// </copyright>
// <summary>Storage of port per server definition.</summary>
// <author>developer@photonengine.com</author>
// -----------------------------------------------------------------------------


namespace Photon.Realtime
{
    using System;
    using Photon.Client;


    /// <summary>Container for port definitions for the RealtimeClient. Ports that are non-zero can be used to override assigned ports coming from the server.</summary>
    public class ProtocolPorts
    {
        /// <summary>Set of UDP server ports.</summary>
        public ServerPorts Udp = new ServerPorts() { NameServer = 27000, MasterServer = 27001, GameServer = 27002 };
        /// <summary>Set of TCP server ports.</summary>
        public ServerPorts Tcp = new ServerPorts() { NameServer = 4533 };
        /// <summary>Set of WebSocket server ports.</summary>
        public ServerPorts Ws = new ServerPorts() { NameServer = 80 };
        /// <summary>Set of WebSocket Secure server ports.</summary>
        public ServerPorts Wss = new ServerPorts() { NameServer = 443 };

        /// <summary>Gets the port for the given protocol and server type.</summary>
        public ushort Get(ConnectionProtocol protocol, ServerConnection serverType)
        {
            switch (protocol)
            {
                case ConnectionProtocol.Udp:
                    return this.Udp.Get(serverType);
                case ConnectionProtocol.Tcp:
                    return this.Tcp.Get(serverType);
                case ConnectionProtocol.WebSocket:
                    return this.Ws.Get(serverType);
                case ConnectionProtocol.WebSocketSecure:
                    return this.Wss.Get(serverType);
            }

            throw new ArgumentOutOfRangeException(nameof(protocol), protocol, null);
        }

        /// <summary>Configure this instance with default UDP server ports: 27000-27002.</summary>
        public void SetUdpDefault()
        {
            this.Udp = new ServerPorts() { NameServer = 27000, MasterServer = 27001, GameServer = 27002 };
        }

        /// <summary>Configure this instance with old UDP server ports: 5055-5058.</summary>
        public void SetUdpDefaultOld()
        {
            this.Udp = new ServerPorts() { NameServer = 5058, MasterServer = 5055, GameServer = 5056 };
        }

        /// <summary>Configure this instance with default TCP server ports: 4530-4533. Note: there is just one port range for TCP.</summary>
        public void SetTcpDefault()
        {
            this.Tcp = new ServerPorts() { NameServer = 4533, MasterServer = 4530, GameServer = 4531 };
        }

        /// <summary>Configure this instance with default WS server ports: 80.</summary>
        public void SetWsDefault()
        {
            this.Ws = new ServerPorts() { NameServer = 80, MasterServer = 80, GameServer = 80 };
        }

        /// <summary>Configure this instance with old Photon WS server ports: 9090-9093.</summary>
        public void SetWsDefaultOld()
        {
            this.Ws = new ServerPorts() { NameServer = 9093, MasterServer = 9090, GameServer = 9091 };
        }

        /// <summary>Configure this instance with default WSS server ports: 443.</summary>
        public void SetWssDefault()
        {
            this.Wss = new ServerPorts() { NameServer = 443, MasterServer = 443, GameServer = 443 };
        }

        /// <summary>Configure this instance with old Photon WSS server ports: 19090-19093.</summary>
        public void SetWssDefaultOld()
        {
            this.Wss = new ServerPorts() { NameServer = 19093, MasterServer = 19090, GameServer = 19091 };
        }

        /// <summary>Configure this instance with old Photon server ports for all protocols.</summary>
        public void SetOldDefaults()
        {
            this.SetUdpDefaultOld();
            this.SetTcpDefault();
            this.SetWsDefaultOld();
            this.SetWssDefaultOld();
        }
    }

    /// <summary>Struct to keep port-values per server.</summary>
    public struct ServerPorts
    {
        /// <summary>Typical ports: UDP: 5058 or 27000, TCP: 4533, WSS: 19093 or 443.</summary>
        public ushort NameServer;

        /// <summary>Typical ports: UDP: 5056 or 27001, TCP: 4530, WSS: 19090 or 443.</summary>
        public ushort MasterServer;

        /// <summary>Typical ports: UDP: 5055 or 27002, TCP: 4531, WSS: 19091 or 443.</summary>
        public ushort GameServer;

        /// <summary>Gets the stored port for a specific ServerConnection / type.</summary>
        /// <param name="serverType">Server type.</param>
        /// <returns>Port to user or zero as default (do not override with 0).</returns>
        /// <exception cref="ArgumentOutOfRangeException">If the server type is unknown.</exception>
        public ushort Get(ServerConnection serverType)
        {
            switch (serverType)
            {
                case ServerConnection.NameServer:
                    return this.NameServer;
                case ServerConnection.MasterServer:
                    return this.MasterServer;
                case ServerConnection.GameServer:
                    return this.GameServer;
            }
            throw new ArgumentOutOfRangeException(nameof(serverType), serverType, null);
        }
    }
}

#endregion


#region Assets/Photon/Quantum/Runtime/Realtime/Code/RaiseEventArgs.cs

// -----------------------------------------------------------------------------
// <copyright company="Exit Games GmbH">
// Photon Realtime API - Copyright (C) 2022 Exit Games GmbH
// </copyright>
// <summary>Argument for Op RaiseEvent.</summary>
// <author>developer@photonengine.com</author>
// -----------------------------------------------------------------------------


namespace Photon.Realtime
{
    /// <summary>Aggregates several less-often used args for operation RaiseEvent. See field descriptions for usage details.</summary>
    #if UNITY_6000_5_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]  // members of readonly structs can not be modified
    #endif
    public struct RaiseEventArgs
    {
        /// <summary>Default args: CachingOption: DoNotCache, InterestGroup: 0, targetActors: null, receivers: Others, sequenceChannel: 0.</summary>
        public static readonly RaiseEventArgs Default = new RaiseEventArgs();

        /// <summary>Defines if the server should simply send the event, put it in the cache or remove events that are like this one.</summary>
        /// <remarks>
        /// When using option: SliceSetIndex, SlicePurgeIndex or SlicePurgeUpToIndex, set a CacheSliceIndex. All other args except SequenceChannel get ignored.
        /// </remarks>
        public EventCaching CachingOption;

        /// <summary>The number of the Interest Group to send this to. 0 goes to all users but to get 1 and up, clients must subscribe to the group first.</summary>
        public byte InterestGroup;

        /// <summary>A list of Player.ActorNumbers to send this event to. You can implement events that just go to specific users this way.</summary>
        public int[] TargetActors;

        /// <summary>Sends the event to All, MasterClient or Others (default). Be careful with MasterClient, as the client might disconnect before it got the event and it gets lost.</summary>
        public ReceiverGroup Receivers;

        ///// <summary>Used along with CachingOption SliceSetIndex, SlicePurgeIndex or SlicePurgeUpToIndex if you want to set or purge a specific cache-slice.</summary>
        //public int CacheSliceIndex;
    }
}

#endregion


#region Assets/Photon/Quantum/Runtime/Realtime/Code/RealtimeClient.cs

// -----------------------------------------------------------------------
// <copyright file="RealtimeClient.cs" company="Exit Games GmbH">
// Photon Realtime API - Copyright (C) 2022 Exit Games GmbH
// </copyright>
// <summary>
// Provides state and operations for the Photon Realtime API.
// </summary>
// <author>developer@photonengine.com</author>
// ----------------------------------------------------------------------------



namespace Photon.Realtime
{
    using System;
    using System.Net;
    using System.Text;
    using System.Collections;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.Globalization;
    using Photon.Client;

    #if SUPPORTED_UNITY
    using UnityEngine;
    using Debug = UnityEngine.Debug;
    using SupportClass = Photon.Client.SupportClass;
    #endif


    /// <summary>
    /// Main class of the Photon Realtime API.
    /// It keeps (connection) state and will automatically execute transitions from Name Server to Master Server and Game Servers.
    /// </summary>
    /// <remarks>
    /// The State of this class is essential to know when a client is in a lobby (or just on the master)
    /// and when in a game where the actual gameplay should take place.
    /// To react to state changes and server events, implement the callback interfaces (IConnectionCallbacks,
    /// IMatchmakingCallbacks, IInRoomCallbacks, ILobbyCallbacks, IErrorInfoCallbacks) and register an
    /// instance via <see cref="AddCallbackTarget"/>. Inheriting from RealtimeClient or Player is no longer
    /// recommended in v5.
    /// We try to provide demo to each platform where this api can be used, so lookout for those.
    /// </remarks>
    public partial class RealtimeClient : IPhotonPeerListener
    {
        /// <summary>
        /// The client uses a PhotonPeer to communicate with the server. Public for ease-of-use, as some settings are directly made on it.
        /// </summary>
        public readonly PhotonPeer RealtimePeer;

        [Obsolete("Use RealtimePeer")]
        public PhotonPeer LoadBalancingPeer { get { return this.RealtimePeer; } }

        /// <summary>Prefixes for all logging messages. Useful if there are multiple clients.</summary>
        public string LogPrefix;

        /// <summary>Level of logging this client does. Default: LogLevel.Warn. This is independent from LogLevelPeer.</summary>
        public LogLevel LogLevel = LogLevel.Warning;

        /// <summary>Level of logging for PhotonPeer (networking layer).</summary>
        public LogLevel LogLevelPeer
        {
            get
            {
                return this.RealtimePeer.LogLevel;
            }
            set
            {
                this.RealtimePeer.LogLevel = value;
            }
        }

        /// <summary>Millisecond interval at which stats are being logged if the LogLevel is at least Info. Default: 5000.</summary>
        public int LogStatsInterval = 5000;

        /// <summary>Used to measure interval of statistics logging (LogLevel.Debug).</summary>
        private int lastStatsLogTime;

        /// <summary>
        /// Gets or sets the binary protocol version used by this client
        /// </summary>
        /// <remarks>
        /// Use this always instead of setting it via <see cref="RealtimePeer"/>
        /// (<see cref="PhotonPeer.SerializationProtocolType"/>) directly, especially when WSS protocol is used.
        /// </remarks>
        public SerializationProtocol SerializationProtocol
        {
            get
            {
                return this.RealtimePeer.SerializationProtocolType;
            }
            set
            {
                this.RealtimePeer.SerializationProtocolType = value;
            }
        }

        /// <summary>Enables CRC checksums on outgoing and incoming packets. Adds a small CPU cost in exchange for detecting corrupted data on the wire.</summary>
        public bool CrcEnabled
        {
            get { return this.RealtimePeer.CrcEnabled; }
            set { this.RealtimePeer.CrcEnabled = value; }
        }

        /// <summary>Stores this client's AppSettings, as applied by ConnectUsingSettings().</summary>
        /// <remarks>This is a unique copy of the settings passed to ConnectUsingSettings().</remarks>
        public AppSettings AppSettings { get; private set; }


        /// <summary>The AppID for the Photon Cloud. If you host a Photon Server yourself, make up and use a GUID.</summary>
        [Obsolete("Use RealtimeClient.AppSettings.GetAppId(this.ClientType) instead.")]
        public string AppId
        {
            get
            {
                if (this.AppSettings == null)
                {
                    return null;
                }

                return this.AppSettings.GetAppId(this.ClientType);
            }
        }

        /// <summary>The AppVersion this client should use. Replaced by this.AppSettings.AppVersion.</summary>
        [Obsolete("Use AppSettings.AppVersion instead. ConnectUsingSettings() will overwrite the AppVersion!")]
        public string AppVersion
        {
            get
            {
                if (this.AppSettings == null)
                {
                    return null;
                }

                return this.AppSettings.AppVersion;
            }
        }


        /// <summary>The ClientAppType defines which sort of AppId should be expected. The RealtimeClient supports Realtime and Voice app types. Default: Realtime.</summary>
        public ClientAppType ClientType { get; set; }

        /// <summary>User authentication values to be sent to the Photon server right after connecting.</summary>
        /// <remarks>Set this property or pass AuthenticationValues by Connect(..., authValues).</remarks>
        public AuthenticationValues AuthValues { get; set; }

        /// <summary>Defines how the communication gets encrypted.</summary>
        public EncryptionMode EncryptionMode = EncryptionMode.PayloadEncryption;


        ///<summary>Simplifies getting the token for connect/init requests, if this feature is enabled.</summary>
        private object TokenForInit
        {
            get
            {
                if (this.AppSettings.AuthMode == AuthModeOption.Auth || this.AuthValues == null)
                {
                    return null;
                }
                return this.AuthValues.Token;
            }
        }

        /// <summary>Name Server Host Name for Photon Cloud. Without port and without any prefix.</summary>
        public string NameServerHost = "ns.photonengine.io";

        /// <summary>Name Server Address for Photon Cloud (based on current protocol). You can use the default values and usually won't have to set this value.</summary>
        public string NameServerAddress { get { return this.GetNameServerAddress(); } }

        /// <summary>Defines the ports to use per protocol and server-type.</summary>
        /// <remarks>
        /// ProtocolPorts define a port per protocol and Photon server type.
        /// At a minimum, the Name Server port for the selected protocol must be non zero.
        ///
        /// If ports for Master Server and Game Server are 0, the client will just use whatever address it got for the corresponding server.
        ///
        /// In case of using the AuthMode AutOnceWss, the Name Server protocol is wss, while udp or tcp will be used on the master server and game server.
        /// Set the ports accordingly per protocol and server.
        /// </remarks>
        public ProtocolPorts ProtocolPorts = new ProtocolPorts();

        /// <summary>The currently used server address (if any). The type of server is defined by Server property.</summary>
        public string CurrentServerAddress { get { return this.RealtimePeer.ServerAddress; } }

        /// <summary>Your Master Server address. In PhotonCloud, call ConnectUsingSettings() to find your Master Server via the Name Server.</summary>
        /// <remarks>
        /// In the Photon Cloud, explicit definition of a Master Server Address is not best practice.
        /// The Photon Cloud has a "Name Server" which redirects clients to a specific Master Server (per Region and AppId).
        /// </remarks>
        public string MasterServerAddress { get; set; }

        /// <summary>The game server's address for a particular room. In use temporarily, as assigned by master.</summary>
        public string GameServerAddress { get; protected internal set; }

        /// <summary>Provides a custom function to re-write server addresses in case the client must use a third party relay.</summary>
        /// <remarks>
        /// Discord Activities can only communicate with the domain discord.com.
        /// A forwarding system based on paths is used to replace addresses that are not on that domain.
        /// </remarks>
        public Func<string, ServerConnection, string> AddressRewriter;

        /// <summary>The server this client is currently connected or connecting to.</summary>
        /// <remarks>
        /// Each server (NameServer, MasterServer, GameServer) allow some operations and reject others.
        /// </remarks>
        public ServerConnection Server { get; private set; }

        /// <summary>Backing field for property.</summary>
        private ClientState state = ClientState.PeerCreated;

        /// <summary>Current state this client is in. Careful: several states are "transitions" that lead to other states.</summary>
        public ClientState State
        {
            get
            {
                return this.state;
            }

            set
            {
                if (this.state == value)
                {
                    return;
                }
                ClientState previousState = this.state;
                this.state = value;

                var stateChanged = this.StateChanged;
                stateChanged?.Invoke(previousState, this.state);
            }
        }

        /// <summary>
        /// The ConnectionHandler instance, which is used to keep alive the connection if this client's Service() does not get called regularly.
        /// </summary>
        public ConnectionHandler Handler
        {
            get;
            private set;
        }

        /// <summary>Returns if this client is currently connected or connecting to some type of server.</summary>
        /// <remarks>This is even true while switching servers. Use IsConnectedAndReady to check only for those states that enable you to send Operations.</remarks>
        public bool IsConnected { get { return this.State != ClientState.PeerCreated && this.State != ClientState.Disconnected; } }


        /// <summary>
        /// A refined version of IsConnected which is true only if your connection is ready to send operations.
        /// </summary>
        /// <remarks>
        /// Not all operations can be called on all types of servers. If an operation is unavailable on the currently connected server,
        /// this will result in a OperationResponse with ErrorCode != 0.
        ///
        /// Examples: The NameServer allows OpGetRegions which is not available anywhere else.
        /// The MasterServer does not allow you to send events (OpRaiseEvent) and on the GameServer you are unable to join a lobby (OpJoinLobby).
        ///
        /// To check which server you are on, use: <see cref="Server"/>.
        /// </remarks>
        public bool IsConnectedAndReady
        {
            get
            {
                switch (this.State)
                {
                    case ClientState.PeerCreated:
                    case ClientState.Disconnected:
                    case ClientState.Disconnecting:
                    case ClientState.DisconnectingFromGameServer:
                    case ClientState.DisconnectingFromMasterServer:
                    case ClientState.DisconnectingFromNameServer:
                    case ClientState.Authenticating:
                    case ClientState.ConnectingToGameServer:
                    case ClientState.ConnectingToMasterServer:
                    case ClientState.ConnectingToNameServer:
                    case ClientState.Joining:
                    case ClientState.Leaving:
                        return false;   // we are not ready to execute any operations
                }

                return true;
            }
        }


        /// <summary>Register a method to be called when this client's ClientState gets set. Better use the callbacks to react to specific situations.</summary>
        /// <remarks>This can be useful to react to being connected, joined into a room, etc.</remarks>
        public event Action<ClientState, ClientState> StateChanged;

        /// <summary>Register a method to be called when an event got dispatched. Gets called after the RealtimeClient handled the internal events first.</summary>
        /// <remarks>
        /// This is an alternative to extending RealtimeClient to override OnEvent().
        ///
        /// Note that OnEvent is calling EventReceived after it handled internal events first.
        /// That means for example: Joining players will already be in the player list but leaving
        /// players will already be removed from the room.
        /// </remarks>
        public event Action<EventData> EventReceived;
        /// <summary>Register a method to be called when a message got dispatched. Gets called after the RealtimeClient handled the message internally.</summary>
        public event Action<bool, object> MessageReceived;


        /// <summary>Register a method to be called when an operation response is received.</summary>
        /// <remarks>
        /// This is an alternative to extending RealtimeClient to override OnOperationResponse().
        ///
        /// Note that OnOperationResponse gets executed before your Action is called.
        /// That means for example: The OpJoinLobby response already set the state to "JoinedLobby"
        /// and the response to OpLeave already triggered the Disconnect before this is called.
        /// </remarks>
        public event Action<OperationResponse> OpResponseReceived;


        /// <summary>Wraps up the target objects for a group of callbacks, so they can be called conveniently.</summary>
        /// <remarks>By using Add or Remove, objects can "subscribe" or "unsubscribe" for this group  of callbacks.</remarks>
        /// <remarks>This is public for PUN to call for offline rooms.</remarks>
        internal ConnectionCallbacksContainer ConnectionCallbackTargets;

        /// <summary>Wraps up the target objects for a group of callbacks, so they can be called conveniently.</summary>
        /// <remarks>By using Add or Remove, objects can "subscribe" or "unsubscribe" for this group  of callbacks.</remarks>
        /// <remarks>This is public for PUN to call for offline rooms.</remarks>
        internal MatchMakingCallbacksContainer MatchMakingCallbackTargets;

        /// <summary>Wraps up the target objects for a group of callbacks, so they can be called conveniently.</summary>
        /// <remarks>By using Add or Remove, objects can "subscribe" or "unsubscribe" for this group  of callbacks.</remarks>
        internal InRoomCallbacksContainer InRoomCallbackTargets;

        /// <summary>Wraps up the target objects for a group of callbacks, so they can be called conveniently.</summary>
        /// <remarks>By using Add or Remove, objects can "subscribe" or "unsubscribe" for this group  of callbacks.</remarks>
        internal LobbyCallbacksContainer LobbyCallbackTargets;

        /// <summary>Wraps up the target objects for a group of callbacks, so they can be called conveniently.</summary>
        /// <remarks>By using Add or Remove, objects can "subscribe" or "unsubscribe" for this group  of callbacks.</remarks>
        internal ErrorInfoCallbacksContainer ErrorInfoCallbackTargets;


        /// <summary>Summarizes (aggregates) the different causes for disconnects of a client.</summary>
        /// <remarks>
        /// A disconnect can be caused by: errors in the network connection or some vital operation failing
        /// (which is considered "high level"). While operations always trigger a call to OnOperationResponse,
        /// connection related changes are treated in OnStatusChanged.
        /// The DisconnectCause is set in either case and summarizes the causes for any disconnect in a single
        /// state value which can be used to display (or debug) the cause for disconnection.
        /// </remarks>
        public DisconnectCause DisconnectedCause { get; protected set; }
        
        /// <summary>Defaults to null. Set when the client receives a disconnect info message with a debug string. Reset to null in connect methods.</summary>
        public string DisconnectMessage;


        /// <summary>
        /// After a to a connection loss or timeout, this summarizes the most relevant system conditions which might have contributed to the loss.
        /// </summary>
        /// <remarks>
        /// </remarks>
        public SystemConnectionSummary SystemConnectionSummary;


        /// <summary>Returns CurrentLobby != null.</summary>
        public bool InLobby
        {
            get { return this.CurrentLobby != null; }
        }

        /// <summary>The lobby this client currently uses. Defined when joining a lobby or creating rooms</summary>
        public TypedLobby CurrentLobby { get; internal set; }

        /// <summary>Used by OpJoinLobby to store the target lobby until the server confirms joining it.</summary>
        private TypedLobby targetLobbyCache;

        /// <summary>Privately used to wrap up lobby stats provided in OnLobbyStatisticsUpdate().</summary>
        private readonly List<TypedLobbyInfo> lobbyStatistics = new List<TypedLobbyInfo>();


        /// <summary>The local player is never null but not valid unless the client is in a room, too. The ID will be -1 outside of rooms.</summary>
        public readonly Player LocalPlayer = new Player(string.Empty, -1, true, null);

        /// <summary>
        /// The nickname of the player (synced with others). Same as client.LocalPlayer.NickName.
        /// </summary>
        public string NickName
        {
            get
            {
                return this.LocalPlayer.NickName;
            }

            set
            {
                if (this.LocalPlayer == null)
                {
                    return;
                }

                this.LocalPlayer.NickName = value;
            }
        }


        /// <summary>Access for AuthValues.UserId. Identifier for the player / user.</summary>
        /// <remarks>
        /// In best case unique and authenticated via Authentication Provider.
        /// If the UserId is not set before connect, the server applies a temporary ID.
        ///
        /// The UserId is used in FindFriends and for fetching data for your account (with WebHooks e.g.).
        ///
        /// By convention, set this ID before you connect, not while being connected.
        /// There is no error but the ID won't change while being connected.
        /// </remarks>
        public string UserId
        {
            get
            {
                if (this.AuthValues != null)
                {
                    return this.AuthValues.UserId;
                }
                return null;
            }
            set
            {
                if (this.AuthValues == null)
                {
                    this.AuthValues = new AuthenticationValues();
                }
                this.AuthValues.UserId = value;
            }
        }

        /// <summary>The current room this client is connected to (null if none available).</summary>
        public Room CurrentRoom { get; set; }


        /// <summary>Is true while being in a room (this.state == ClientState.Joined).</summary>
        /// <remarks>
        /// Aside from polling this value, game logic should implement IMatchmakingCallbacks in some class
        /// and react when that gets called.<br/>
        /// OpRaiseEvent, OpLeave and some other operations can only be used (successfully) when the client is in a room..
        /// </remarks>
        public bool InRoom
        {
            get
            {
                return this.state == ClientState.Joined && this.CurrentRoom != null;
            }
        }

        /// <summary>Statistic value available on master server: Players on master (looking for games).</summary>
        public int PlayersOnMasterCount { get; internal set; }

        /// <summary>Statistic value available on master server: Players in rooms (playing).</summary>
        public int PlayersInRoomsCount { get; internal set; }

        /// <summary>Statistic value available on master server: Rooms currently created.</summary>
        public int RoomsCount { get; internal set; }


        /// <summary>Internally used to decide if a room must be created or joined on game server.</summary>
        private JoinType lastJoinType;

        /// <summary>Used when the client arrives on the GS, to join the room with the correct values.</summary>
        private EnterRoomArgs enterRoomArgumentsCache;

        /// <summary>Used to cache a failed "enter room" operation on the Game Server, to return to the Master Server before calling a fail-callback.</summary>
        private OperationResponse failedRoomEntryOperation;


        /// <summary>Maximum of userIDs that can be sent in one friend list request.</summary>
        private const int FriendRequestListMax = 512;

        /// <summary>Contains the list of names of friends to look up their state on the server.</summary>
        private string[] friendListRequested;

        /// <summary>Internal flag to know if the client currently fetches a friend list.</summary>
        public bool IsFetchingFriendList { get { return this.friendListRequested != null; } }

        /// <summary>The cluster name provided by the Name Server.</summary>
        /// <remarks>
        /// The value is provided by the OpResponse for OpAuthenticate/OpAuthenticateOnce.
        /// Default: null. This value only ever updates from the Name Server authenticate response.
        /// </remarks>
        public string CurrentCluster { get; private set; }

        /// <summary>String code of the Region the client is connected to. Null if none. </summary>
        public string CurrentRegion { get; private set; }

        /// <summary>While online, this is the region the client connected to.</summary>
        [Obsolete("Use CurrentRegion instead.")]
        public string CloudRegion
        {
            get { return this.CurrentRegion; }
        }


        /// <summary>Contains the list if enabled regions this client may use. Null, unless the client got a response to OpGetRegions.</summary>
        /// <remarks>Gets reset to null by ConnectUsingSettings and GetRegions, so a previous run can't affect the new one. Read SummaryToCache in OnRegionListReceived or once connected.</remarks>
        public RegionHandler RegionHandler;

        /// <summary>Accesses this.RegionHandler?.SummaryToCache. May be null.</summary>
        public string SummaryToCache { get { return this.RegionHandler?.SummaryToCache; } }



        private readonly Queue<CallbackTargetChange> callbackTargetChanges = new Queue<CallbackTargetChange>();
        private readonly HashSet<object> callbackTargets = new HashSet<object>();


        /// <summary>Options for a "workflow". Default is to connect and get on the Master Server.</summary>
        private enum ClientWorkflowOption { Default, GetRegionsAndPing, GetRegionsOnly }

        /// <summary>Can be used to run a "workflow", aside from the usual connecting and calling operations. Used for GetRegions.</summary>
        private ClientWorkflowOption clientWorkflow;

        /// <summary>Set while this client's own connect-workflow is pinging regions (PingMinimumOfRegions with OnRegionPingCompleted).</summary>
        /// <remarks>
        /// Helps abort region pinging only if this client's connect-workflow started it. Used by the disconnect paths.
        /// Region pinging which was started by the game logic (e.g. calling RegionHandler.PingAvailableRegions in OnRegionListReceived) must keep running.
        /// </remarks>
        private bool workflowRegionPinging;


        /// <summary>Creates a RealtimeClient with UDP protocol or the one specified.</summary>
        /// <param name="protocol">Specifies the network protocol to use for connections.</param>
        public RealtimeClient(ConnectionProtocol protocol = ConnectionProtocol.Udp)
        {
            this.AppSettings = new AppSettings();
            this.RealtimePeer = new PhotonPeer(this, protocol);

            this.ConnectionCallbackTargets = new ConnectionCallbacksContainer(this);
            this.MatchMakingCallbackTargets = new MatchMakingCallbacksContainer(this);
            this.InRoomCallbackTargets = new InRoomCallbacksContainer(this);
            this.LobbyCallbackTargets = new LobbyCallbacksContainer(this);
            this.ErrorInfoCallbackTargets = new ErrorInfoCallbacksContainer(this);

            this.SerializationProtocol = SerializationProtocol.GpBinaryV18;

            #if SUPPORTED_UNITY
            CustomTypesUnity.Register();
            ConfigUnitySockets();
            #endif

            this.State = ClientState.PeerCreated;
        }


        #region Operations and Commands


        // Connecting to the Photon Cloud might fail due to:
        // - Network issues (OnStatusChanged() StatusCode.ExceptionOnConnect)
        // - Region not available (OnOperationResponse() for OpAuthenticate with ReturnCode == ErrorCode.InvalidRegion)
        // - Subscription CCU limit reached (OnOperationResponse() for OpAuthenticate with ReturnCode == ErrorCode.MaxCcuReached)


        /// <summary>Starts the "process" to connect as defined by the appSettings (AppId, AppVersion, Transport Protocol, Port and more).</summary>
        /// <remarks>
        /// A typical connection process wraps up these steps:<br/>
        /// - Low level connect and init (which establishes a connection that enables operations and responses for the Realtime API).<br/>
        /// - GetRegions and select best (unless FixedRegion is being used).<br/>
        /// - Authenticate user for a specific region (this provides a Master Server address to go to and a token).<br/>
        /// - Disconnect Name Server and connect to Master Server (using the token).<br/>
        /// - The callback OnConnectedToMaster gets called.<br/>
        /// <br/>
        /// Connecting to the servers is a process and this is a non-blocking method.<br/>
        /// Implement and register the IConnectionCallbacks interface to get callbacks about success or failing connects.<br/>
        /// <br/>
        /// Basically all settings for the connection, AppId and servers can be done via the provided parameter.<br/>
        /// <br/>
        /// Connecting to the Photon Cloud might fail due to:<br/>
        /// - Network issues<br/>
        /// - Region not available<br/>
        /// - Subscription CCU limit<br/>
        /// </remarks>
        /// <see cref="IConnectionCallbacks"/>
        /// <see cref="AuthValues"/>
        /// <param name="appSettings">Collection of settings defining this app and how to connect.</param>
        /// <returns>True if the client can attempt to connect.</returns>
        public virtual bool ConnectUsingSettings(AppSettings appSettings)
        {
            if (this.RealtimePeer.PeerState != PeerStateValue.Disconnected && this.State != ClientState.ConnectedToNameServer)
            {
                Log.Warn("ConnectUsingSettings() failed. Can only connect while in state 'Disconnected'. Current state: " + this.RealtimePeer.PeerState, this.LogLevel, this.LogPrefix);
                return false;
            }

            if (appSettings == null)
            {
                Log.Error("ConnectUsingSettings() failed. The appSettings can't be null.'", this.LogLevel, this.LogPrefix);
                return false;
            }


            this.AppSettings = new AppSettings(appSettings);

            if (!this.ClientTypeChecks())
            {
                Log.Error("Can not connect. AppId or ClientType not set correctly.", this.LogLevel, this.LogPrefix);
                return false;
            }

            this.GameServerAddress = String.Empty;
            this.MasterServerAddress = String.Empty;
            this.LogLevel = this.AppSettings.ClientLogging;
            this.RealtimePeer.LogLevel = this.AppSettings.NetworkLogging;
            this.CurrentRegion = null;
            this.clientWorkflow = ClientWorkflowOption.Default;
            this.DiscardRegionHandler();    // a previous GetRegions/ping run must not influence this connect. a new RegionHandler is created on the next GetRegions response.
            this.DisconnectedCause = DisconnectCause.None;
            this.DisconnectMessage = null;
            this.SystemConnectionSummary = null;

            if (this.AuthValues != null)
            {
                this.AuthValues.Token = null;
            }

            this.CheckConnectSetupWebGl();

            if (this.State == ClientState.ConnectedToNameServer)
            {
                return this.CallAuthenticate();
            }

            if (IPAddress.TryParse(this.AppSettings.Server, out IPAddress address))
            {
                // note: this check must be done after the protocol is assigned and after CheckConnectSetupWebGl()
                if (this.AppSettings.Protocol == ConnectionProtocol.WebSocket || this.AppSettings.Protocol == ConnectionProtocol.WebSocketSecure)
                {
                    Log.Error("AppSettings.Server is an IP address. Can not use WS or WSS protocols with IP addresses.", this.LogLevel, this.LogPrefix);
                    return false;
                }
                if (this.AppSettings.AuthMode == AuthModeOption.AuthOnceWss)
                {
                    Log.Warn("AppSettings.Server is an IP address. Changing this client's AuthMode to AuthOnce.", this.LogLevel, this.LogPrefix);
                    this.AppSettings.AuthMode = AuthModeOption.AuthOnce;
                }
            }

            if (this.AppSettings.AuthMode == AuthModeOption.AuthOnceWss)
            {
                this.RealtimePeer.TransportProtocol = ConnectionProtocol.WebSocketSecure;
            }
            else
            {
                this.RealtimePeer.TransportProtocol = this.AppSettings.Protocol;
            }



            if (this.Handler == null)
            {
                this.Handler = ConnectionHandler.BuildInstance(this, this.ClientType.ToString());
            }
            this.Handler.StartFallbackSendAckThread();


            if (this.AppSettings.UseNameServer)
            {
                this.Server = ServerConnection.NameServer;
                if (!appSettings.IsDefaultNameServer)
                {
                    this.NameServerHost = appSettings.Server;
                }

                if (!this.RealtimePeer.Connect(this.NameServerAddress, this.AppSettings.GetAppId(this.ClientType), photonToken: this.TokenForInit, proxyServerAddress: this.AppSettings.ProxyServer))
                {
                    return false;
                }

                this.State = ClientState.ConnectingToNameServer;
                Log.Info(this.ConnectLog($"ConnectUsingSettings() {DateTime.UtcNow.ToString(CultureInfo.InvariantCulture)} UTC"),  this.LogLevel, this.LogPrefix);
            }
            else
            {
                this.Server = ServerConnection.MasterServer;
                int portToUse = appSettings.IsDefaultPort ? this.ProtocolPorts.Get(this.RealtimePeer.TransportProtocol, ServerConnection.MasterServer) : appSettings.Port;
                this.MasterServerAddress = this.ToProtocolAddress(appSettings.Server, portToUse, this.RealtimePeer.TransportProtocol);

                if (!this.RealtimePeer.Connect(this.MasterServerAddress, this.AppSettings.GetAppId(this.ClientType), photonToken: this.TokenForInit, proxyServerAddress: this.AppSettings.ProxyServer))
                {
                    return false;
                }

                this.State = ClientState.ConnectingToMasterServer;
                Log.Info(this.ConnectLog($"ConnectUsingSettings() {DateTime.UtcNow.ToString(CultureInfo.InvariantCulture)} UTC"),  this.LogLevel, this.LogPrefix);
            }

            return true;
        }


        private bool ClientTypeChecks()
        {
            if (this.ClientType == ClientAppType.Detect)
            {
                ClientAppType result = this.AppSettings.ClientTypeDetect();

                if (result == ClientAppType.Detect)
                {
                    Log.Error("ConnectUsingSettings requires that the AppSettings contain exactly one value set out of AppIdRealtime, AppIdFusion or AppIdQuantum.");
                    return false;
                }

                this.ClientType = result;
            }

            // TODO: add more checks and or log something in this case?
            return true;
        }

        /// <summary>Gets the region list for the app (by AppId) pings them. Will callback: OnRegionListReceived.</summary>
        /// <remarks>
        /// This uses ConnectUsingSettings, which will copy the appSettings before modifications to the copy.
        /// Needs to be offline. The client will disconnect before calling the callback.
        ///
        /// If the AppId is null or unknown OnCustomAuthenticationFailed gets called before the client disconnects.
        /// </remarks>
        /// <param name="appSettings">AppSettings to fetch the region list for.</param>
        /// <param name="ping">Optionally disables pinging the available regions. OnRegionListReceived gets called without pinging the regions. </param>
        public void GetRegions(AppSettings appSettings, bool ping = true)
        {
            if (this.State != ClientState.Disconnected && this.State != ClientState.PeerCreated)
            {
                Log.Warn("Can not GetRegions() while connected. Disconnect first.");
                return;
            }

            this.ConnectUsingSettings(appSettings);                 // resets workflow to Default internally
            this.clientWorkflow = ping ? ClientWorkflowOption.GetRegionsAndPing : ClientWorkflowOption.GetRegionsOnly;
            this.AppSettings.BestRegionSummaryFromStorage = null;   // appSettings are COPIED from parameter to internal variable, so we can change this now without side-effects
        }



        [Conditional("UNITY_WEBGL")]
        private void CheckConnectSetupWebGl()
        {
            #if UNITY_WEBGL
            if (this.AppSettings.Protocol != ConnectionProtocol.WebSocket && this.AppSettings.Protocol != ConnectionProtocol.WebSocketSecure)
            {
                Log.Warn("WebGL requires WebSockets. Switching TransportProtocol to WebSocketSecure.", this.LogLevel, this.LogPrefix);
                this.AppSettings.Protocol = ConnectionProtocol.WebSocketSecure;
            }

            this.AppSettings.EnableProtocolFallback = false; // no fallback on WebGL
            #endif
        }


        /// <summary>
        /// Privately used only for reconnecting.
        /// </summary>
        private bool CallConnect(ServerConnection serverType)
        {
            #if SUPPORTED_UNITY
            if (ConnectionHandler.AppQuits)
            {
                return false;
            }
            #endif

            if (this.State == ClientState.Disconnecting)
            {
                Log.Error("CallConnect() failed. Can't connect while disconnecting (still). Current state: " + this.State, this.LogLevel, this.LogPrefix);
                return false;
            }


            if (serverType != ServerConnection.NameServer)
            {
                // when using authMode AuthOnce or AuthOnceWSS, the token must be available for the init request. if it's null in that case, don't connect
                if (this.AppSettings.AuthMode != AuthModeOption.Auth && this.TokenForInit == null)
                {
                    Log.Error("Connect() failed. Can't connect to " + serverType + " with Token == null in AuthMode: " + this.AppSettings.AuthMode, this.LogLevel, this.LogPrefix);
                    return false;
                }

                // especially when coming from the Name Server, switch the protocol back to whatever was selected via AppSettings.Protocol
                this.RealtimePeer.TransportProtocol = this.AppSettings.Protocol;
            }


            string serverAddress = null;
            ClientState stateOnSuccess = ClientState.Disconnected;

            switch (serverType)
            {
                case ServerConnection.NameServer:
                    // use WSS as transport on NameServer for AuthOnceWss
                    if (this.AppSettings.AuthMode == AuthModeOption.AuthOnceWss)
                    {
                        this.RealtimePeer.TransportProtocol = ConnectionProtocol.WebSocketSecure;
                    }

                    serverAddress = this.GetNameServerAddress();
                    stateOnSuccess = ClientState.ConnectingToNameServer;

                    // on the NameServer never re-use an existing AuthToken
                    if (this.AuthValues != null)
                    {
                        this.AuthValues.Token = null;
                    }
                    break;

                case ServerConnection.MasterServer:
                    serverAddress = this.MasterServerAddress;
                    stateOnSuccess = ClientState.ConnectingToMasterServer;
                    break;

                case ServerConnection.GameServer:
                    serverAddress = this.GameServerAddress;
                    stateOnSuccess = ClientState.ConnectingToGameServer;
                    break;
            }


            // connect might fail, if the DNS name can't be resolved or if no network connection is available, etc.
            bool connecting = this.RealtimePeer.Connect(serverAddress, this.AppSettings.GetAppId(this.ClientType), photonToken: this.TokenForInit, proxyServerAddress: this.AppSettings.ProxyServer);

            if (connecting)
            {
                this.DisconnectedCause = DisconnectCause.None;
                this.DisconnectMessage = null;
                this.SystemConnectionSummary = null;
                this.Server = serverType;
                this.State = stateOnSuccess;
            }

            return connecting;
        }


        /// <summary>Can be used to reconnect to the master server after a disconnect.</summary>
        /// <remarks>Common use case: Press the Lock Button on a iOS device and you get disconnected immediately.</remarks>
        public bool ReconnectToMaster()
        {
            if (this.RealtimePeer.PeerState != PeerStateValue.Disconnected)
            {
                Log.Warn("ReconnectToMaster() failed. Can only connect while in state 'Disconnected'. Current state: " + this.RealtimePeer.PeerState, this.LogLevel, this.LogPrefix);
                return false;
            }
            if (string.IsNullOrEmpty(this.MasterServerAddress))
            {
                Log.Warn("ReconnectToMaster() failed. MasterServerAddress is null or empty.", this.LogLevel, this.LogPrefix);
                return false;
            }
            if (this.AuthValues == null || this.AuthValues.Token == null)
            {
                Log.Warn("ReconnectToMaster() failed. It seems the client doesn't have any previous authentication-token to re-connect.", this.LogLevel, this.LogPrefix);
                return false;
            }

            return this.CallConnect(ServerConnection.MasterServer);
        }


        /// <summary>Directly return to a room by reconnecting to a game server to attempt a rejoin. This is allowed until the PlayerTtl expired.</summary>
        /// <remarks>
        /// Callbacks: OnJoinedRoom in case of success. OnJoinRoomFailed in case of errors.
        ///
        /// Even if the Game Server and room to rejoin are known, the operation can fail on the Game Server for
        /// several reasons:
        ///
        /// The server did not realize yet that this user is no longer connected (ErrorCode.JoinFailedFoundActiveJoiner).
        ///
        /// Server side, the player (identified by userID) is no longer in the room's player list (ErrorCode.JoinFailedWithRejoinerNotFound).
        /// This is when the PlayerTtl expired.
        ///
        /// Server side, the room is no longer existing (ErrorCode.GameDoesNotExist).
        ///
        /// Rejoining a room will not send any player properties.
        /// Those are received from server instead (so the client knows the player properties as set on server).
        /// If you want to set new player properties, do it once rejoined.
        ///
        /// Depending on the server settings, a matchmaking ticket might be required.
        /// In that case, make sure the ticket's expiry time covers the whole session time to allow a rejoin.
        /// Alternatively, a new ticket can be written by a server plugin, to allow a rejoin if needs be.
        /// </remarks>
        /// <param name="ticket">Optionally set a matchmaking ticket. Defaults to null, so none is sent to the Game Server on rejoin.</param>
        /// <returns>False, if the conditions are not met (check logged warnings). Then, this client does not attempt the ReconnectAndRejoin and there is no callback.</returns>
        public bool ReconnectAndRejoin(object ticket = null)
        {
            if (this.RealtimePeer.PeerState != PeerStateValue.Disconnected)
            {
                Log.Warn("ReconnectAndRejoin() failed. Can only connect while in state 'Disconnected'. Current state: " + this.RealtimePeer.PeerState, this.LogLevel, this.LogPrefix);
                return false;
            }
            if (string.IsNullOrEmpty(this.GameServerAddress))
            {
                Log.Warn("ReconnectAndRejoin() failed. It seems the client wasn't connected to a game server before (no address).", this.LogLevel, this.LogPrefix);
                return false;
            }
            if (this.enterRoomArgumentsCache == null)
            {
                Log.Warn("ReconnectAndRejoin() failed. It seems the client doesn't have any previous room to re-join.", this.LogLevel, this.LogPrefix);
                return false;
            }
            if (this.AuthValues == null || this.AuthValues.Token == null)
            {
                Log.Warn("ReconnectAndRejoin() failed. It seems the client doesn't have any previous authentication token to re-connect.", this.LogLevel, this.LogPrefix);
                return false;
            }

            this.lastJoinType = JoinType.JoinRoom;
            this.enterRoomArgumentsCache.JoinMode = JoinMode.RejoinOnly;
            this.enterRoomArgumentsCache.Ticket = ticket;
            return this.CallConnect(ServerConnection.GameServer);
        }


        /// <summary>Disconnects the client from a server or stays disconnected. If the client was connected, a callback will be triggered (via DispatchIncomingCommands calls).</summary>
        /// <remarks>
        /// Disconnect will attempt to notify the server of the client closing the connection.
        ///
        /// Clients that are in a room, will leave the room. If the room's playerTTL &gt; 0, the player will just become inactive (and may rejoin).
        ///
        /// This method will not change the current State, if this client State is PeerCreated, Disconnecting or Disconnected.
        /// In those cases, there is also no callback for the disconnect. The DisconnectedCause will only change if the client was connected.
        /// </remarks>
        public void Disconnect()
        {
            this.Disconnect(DisconnectCause.DisconnectByClientLogic);
        }

        /// <summary>Disconnects the client / peer from a server or stays disconnected. Internal method that sets the DisconnectedCause as well.</summary>
        /// <remarks>Region pinging started by the connect workflow gets aborted (which suppresses the ping-completed callback), no matter which cause led here. Pinging that the app started itself keeps running.</remarks>
        internal void Disconnect(DisconnectCause cause = DisconnectCause.DisconnectByClientLogic)
        {
            this.AbortWorkflowRegionPinging();

            if (this.State == ClientState.Disconnecting || this.State == ClientState.Disconnected || this.State == ClientState.PeerCreated)
            {
                Log.Info($"Disconnect() skipped because State is: {this.State}. Called for cause: {cause}. Current DisconnectedCause: {this.DisconnectedCause}.", this.LogLevel, this.LogPrefix);
                return;
            }

            this.State = ClientState.Disconnecting;
            this.DisconnectedCause = cause;
            this.RealtimePeer.Disconnect();
        }

        /// <summary>Set when the ConnectionHandler's fallback thread initiated a disconnect. Consumed when the resulting StatusCode.Disconnect gets dispatched.</summary>
        private volatile bool fallbackDisconnectPending;

        /// <summary>Disconnects the client from the ConnectionHandler's fallback thread (after KeepAliveInBackground passed without Service calls).</summary>
        /// <remarks>
        /// Unlike Disconnect(), this method is safe to call from a thread other than the one calling Service() / DispatchIncomingCommands().
        /// It only does a thread-safe subset of a disconnect: it sets the DisconnectedCause and calls the peer's Disconnect(), which
        /// sends a disconnect command to the server right away (so the server registers a clean disconnect instead of a timeout).
        ///
        /// The client-side State changes, the region-ping abort and the callbacks must not run on the calling (timer) thread (may touch Unity objects).
        /// They are deferred to the dispatch of the resulting StatusCode.Disconnect (see OnStatusChanged).
        /// Until a regular dispatch runs (e.g. while a Unity app stays in background), this client's State remains unchanged.
        /// </remarks>
        internal void DisconnectFromFallbackThread()
        {
            if (this.State == ClientState.Disconnecting || this.State == ClientState.Disconnected || this.State == ClientState.PeerCreated)
            {
                return;
            }

            this.DisconnectedCause = DisconnectCause.ClientServiceInactivity;
            this.fallbackDisconnectPending = true;
            this.RealtimePeer.Disconnect();
        }

        /// <summary>Aborts region pinging, if the RegionHandler is currently pinging. Aborting suppresses the OnRegionPingCompleted callback.</summary>
        private void AbortRegionPinging()
        {
            if (this.RegionHandler != null && this.RegionHandler.IsPinging)
            {
                this.RegionHandler.Abort();
            }

            this.workflowRegionPinging = false;
        }

        /// <summary>Aborts region pinging only if this client's connect-workflow started it. Used by the disconnect paths.</summary>
        /// <remarks>
        /// The conditional abort keeps pings running, which were started via (e.g.) ConnectToNameserverAndWaitForRegionsAsync.
        /// If the client internally started the region-pinging, then a disconnect ends these pings (preventing late callbacks on a
        /// client which was told to disconnect).
        /// </remarks>
        private void AbortWorkflowRegionPinging()
        {
            if (this.workflowRegionPinging)
            {
                this.AbortRegionPinging();
            }
        }

        /// <summary>Aborts any region pinging and drops the RegionHandler. A new one gets created when the next GetRegions response arrives.</summary>
        /// <remarks>
        /// Used when a new connect-workflow starts. A RegionHandler from a previous run must not be reused: it may still be pinging
        /// (its OnRegionPingCompleted callback would interfere with the new workflow) and while IsPinging, incoming GetRegions responses get skipped.
        /// </remarks>
        private void DiscardRegionHandler()
        {
            this.AbortRegionPinging();
            this.RegionHandler = null;
        }


        /// <summary>
        /// Private Disconnect variant that sets the state, too.
        /// </summary>
        private void DisconnectToReconnect()
        {
            switch (this.Server)
            {
                case ServerConnection.NameServer:
                    this.State = ClientState.DisconnectingFromNameServer;
                    break;
                case ServerConnection.MasterServer:
                    this.State = ClientState.DisconnectingFromMasterServer;
                    break;
                case ServerConnection.GameServer:
                    this.State = ClientState.DisconnectingFromGameServer;
                    break;
            }

            this.RealtimePeer.Disconnect();
        }

        /// <summary>
        /// Useful to test loss of connection which will end in a client timeout. This modifies RealtimePeer.NetworkSimulationSettings. Read remarks.
        /// </summary>
        /// <remarks>
        /// Use with care as this sets RealtimePeer.IsSimulationEnabled.<br/>
        /// Read RealtimePeer.IsSimulationEnabled to check if this is on or off, if needed.<br/>
        ///
        /// If simulateTimeout is true, RealtimePeer.NetworkSimulationSettings.IncomingLossPercentage and
        /// RealtimePeer.NetworkSimulationSettings.OutgoingLossPercentage will be set to 100.<br/>
        /// Obviously, this overrides any network simulation settings done before.<br/>
        ///
        /// If you want fine-grained network simulation control, use the NetworkSimulationSettings.<br/>
        ///
        /// The timeout will lead to a call to <see cref="IConnectionCallbacks.OnDisconnected"/>, as usual in a client timeout.
        ///
        /// You could modify this method (or use NetworkSimulationSettings) to deliberately run into a server timeout by
        /// just setting the OutgoingLossPercentage = 100 and the IncomingLossPercentage = 0.
        /// </remarks>
        /// <param name="simulateTimeout">If true, a connection loss is simulated. If false, the simulation ends.</param>
        public void SimulateConnectionLoss(bool simulateTimeout)
        {
            Log.Warn("SimulateConnectionLoss() set to: " + simulateTimeout, this.LogLevel, this.LogPrefix);

            if (simulateTimeout)
            {
                this.RealtimePeer.NetworkSimulationSettings.IncomingLossPercentage = 100;
                this.RealtimePeer.NetworkSimulationSettings.OutgoingLossPercentage = 100;
            }

            this.RealtimePeer.IsSimulationEnabled = simulateTimeout;
        }

        /// <summary>
        /// Authenticates user and sends this.CurrentRegion as target region, unless this.AppSettings.FixedRegion overrides it.
        /// </summary>
        /// <returns></returns>
        private bool CallAuthenticate()
        {
            if (this.AppSettings.UseNameServer && this.Server != ServerConnection.NameServer && (this.AuthValues == null || this.AuthValues.Token == null))
            {
                Log.Error(string.Format("Authenticate without Token is only allowed on Name Server. Will not authenticate on {0}: {1}. State: {2}", this.Server, this.CurrentServerAddress, this.State), this.LogLevel, this.LogPrefix);
                return false;
            }

            if (this.AuthValues != null && !this.AuthValues.AreValid())
            {
                Log.Warn($"AuthValues.AuthType is {this.AuthValues.AuthType} but not all mandatory parameters are set. Current GET parameters: {this.AuthValues.AuthGetParameters}", this.LogLevel, this.LogPrefix);
            }

            if (!string.IsNullOrEmpty(this.AppSettings.FixedRegion) && this.Server == ServerConnection.NameServer)
            {
                this.CurrentRegion = this.AppSettings.FixedRegion;
            }

            if (this.AppSettings.AuthMode == AuthModeOption.Auth)
            {
                if (!this.CheckIfOpCanBeSent(OperationCode.Authenticate, this.Server, "Authenticate"))
                {
                    return false;
                }
                return this.OpAuthenticate(this.AppSettings.GetAppId(this.ClientType), this.AppSettings.AppVersion, this.AuthValues, this.CurrentRegion, (this.AppSettings.EnableLobbyStatistics && this.Server == ServerConnection.MasterServer));
            }
            else
            {
                if (!this.CheckIfOpCanBeSent(OperationCode.AuthenticateOnce, this.Server, "AuthenticateOnce"))
                {
                    return false;
                }

                ConnectionProtocol targetProtocolPastNameServer = this.AppSettings.Protocol;    // no matter the current protocol, authenticate should aim for the definition in AppSettings.Protocol
                return this.OpAuthenticateOnce(this.AppSettings.GetAppId(this.ClientType), this.AppSettings.AppVersion, this.AuthValues, this.CurrentRegion, this.EncryptionMode, targetProtocolPastNameServer);
            }
        }


        /// <summary>
        /// This method dispatches all available incoming commands and then sends this client's outgoing commands.
        /// It uses DispatchIncomingCommands and SendOutgoingCommands to do that.
        /// </summary>
        /// <remarks>
        /// The Photon client libraries are designed to fit easily into a game or application. The application
        /// is in control of the context (thread) in which incoming events and responses are executed and has
        /// full control of the creation of UDP/TCP packages.
        ///
        /// Sending packages and dispatching received messages are two separate tasks. Service combines them
        /// into one method at the cost of control. It calls DispatchIncomingCommands and SendOutgoingCommands.
        ///
        /// Call this method regularly (10..50 times a second).
        ///
        /// This will Dispatch ANY received commands (unless a reliable command in-order is still missing) and
        /// events AND will send queued outgoing commands. Fewer calls might be more effective if a device
        /// cannot send many packets per second, as multiple operations might be combined into one package.
        /// </remarks>
        /// <example>
        /// You could replace Service by:
        ///
        ///     while (DispatchIncomingCommands()); //Dispatch until everything is Dispatched...
        ///     SendOutgoingCommands(); //Send a UDP/TCP package with outgoing messages
        /// </example>
        /// <seealso cref="PhotonPeer.DispatchIncomingCommands"/>
        /// <seealso cref="PhotonPeer.SendOutgoingCommands"/>
        public void Service()
        {
            this.RealtimePeer.Service();

            this.LogStats();
        }

        /// <summary>Dispatches a received message (operation response, event, etc) from the queue.</summary>
        /// <returns>If there is anything else queued, so you could call again.</returns>
        public bool DispatchIncomingCommands()
        {
            return this.RealtimePeer.DispatchIncomingCommands();
        }

        /// <summary>Sends messages or a datagram with multiple commands (operations, acks, etc.) from the outgoing queue.</summary>
        /// <returns>If there is anything else queued, so you could call again.</returns>
        public bool SendOutgoingCommands()
        {
            bool res = this.RealtimePeer.SendOutgoingCommands();

            this.LogStats();

            return res;
        }

        /// <summary>Logs vital stats in interval.</summary>
        private void LogStats()
        {
            if (this.LogLevel >= LogLevel.Info && this.LogStatsInterval > 0 && this.State != ClientState.Disconnected)
            {
                int delta = this.RealtimePeer.ConnectionTime - this.lastStatsLogTime;
                if (delta >= this.LogStatsInterval)
                {
                    this.lastStatsLogTime = this.RealtimePeer.ConnectionTime;
                    Log.Info(this.RealtimePeer.VitalStatsToString(false), this.LogLevel, this.LogPrefix);
                }
            }
        }

        #endregion


        #region Helpers


        /// <summary>Logs most important values we need to know for support.</summary>
        /// <param name="prefix">Prefix for this log (method calling this). There are several which will connect.</param>
        /// <returns>String to log.</returns>
        private string ConnectLog(string prefix)
        {
            StringBuilder sb = new StringBuilder();
            string appid = this.AppSettings.GetAppId(this.ClientType);

            string appIdShort = (!string.IsNullOrEmpty(appid) && appid.Length > 8) ? appid.Substring(0, 8) : appid;
            string authType = AuthValues != null ? AuthValues.AuthType.ToString() : "N/A";
            string region = string.IsNullOrEmpty(this.CurrentRegion) ? "" : $"({this.CurrentRegion})";
            string time = DateTime.UtcNow.ToShortTimeString();
            sb.Append($"{prefix} UTC: {time} AppID: \"{appIdShort}***\" AppVersion: \"{this.AppSettings.AppVersion}\" Auth: {authType} Client: v{PhotonPeer.Version} ({this.RealtimePeer.TargetFramework}, {this.RealtimePeer.SocketImplementation.Name}, {this.EncryptionMode}) Server: {this.CurrentServerAddress} {region}");

            return sb.ToString();
        }

        // Sets up the socket implementations to use, depending on platform
        [System.Diagnostics.Conditional("SUPPORTED_UNITY")]
        private void ConfigUnitySockets()
        {
            Type websocketType = null;
            #if (UNITY_XBOXONE || UNITY_GAMECORE || UNITY_SWITCH2) && !UNITY_EDITOR
            websocketType = Type.GetType("Photon.Client.SocketNativeSource, Assembly-CSharp", false);
            if (websocketType == null)
            {
                websocketType = Type.GetType("Photon.Client.SocketNativeSource, Assembly-CSharp-firstpass", false);
            }
            if (websocketType == null)
            {
                websocketType = Type.GetType("Photon.Client.SocketNativeSource, PhotonRealtime", false);
            }
            if (websocketType != null)
            {
                this.RealtimePeer.SocketImplementationConfig[ConnectionProtocol.Udp] = websocketType;    // the native socket plugin supports UDP as well
            }
            #else
            // to support WebGL export in Unity, we find and assign the SocketWebTcp class (if it's in the project).
            // alternatively class SocketWebTcp might be in the Photon3Unity3D.dll
            websocketType = Type.GetType("Photon.Client.SocketWebTcp, PhotonWebSocket", false);
            if (websocketType == null)
            {
                websocketType = Type.GetType("Photon.Client.SocketWebTcp, Quantum.Realtime.WebSocket", false);
            }
            if (websocketType == null)
            {
                websocketType = Type.GetType("Photon.Client.SocketWebTcp, Assembly-CSharp-firstpass", false);
            }
            if (websocketType == null)
            {
                websocketType = Type.GetType("Photon.Client.SocketWebTcp, Assembly-CSharp", false);
            }
            #if UNITY_WEBGL && !UNITY_EDITOR
            if (websocketType == null && this.LogLevel >= LogLevel.Error)
            {
                Log.Error("WebSocket implementation for WebGL could not be found! Your project should have the folder PhotonLibs\\WebSocket available.", this.LogLevel, this.LogPrefix);
            }
            #endif
            #endif

            if (websocketType != null)
            {
                this.RealtimePeer.SocketImplementationConfig[ConnectionProtocol.WebSocket] = websocketType;
                this.RealtimePeer.SocketImplementationConfig[ConnectionProtocol.WebSocketSecure] = websocketType;
            }

            //#if NET_4_6 && (UNITY_EDITOR || !ENABLE_IL2CPP)
            //this.RealtimePeer.SocketImplementationConfig[ConnectionProtocol.Udp] = typeof(SocketUdpAsync);
            //this.RealtimePeer.SocketImplementationConfig[ConnectionProtocol.Tcp] = typeof(SocketTcpAsync);
            //#endif
        }


        /// <summary>
        /// Gets the NameServer Address (with prefix and port), based on the set protocol (this.RealtimePeer.UsedProtocol).
        /// </summary>
        /// <returns>NameServer Address (with prefix and port).</returns>
        private string GetNameServerAddress()
        {
            var protocolPort = this.ProtocolPorts.Get(this.RealtimePeer.TransportProtocol, ServerConnection.NameServer);

            if (this.AppSettings.UseNameServer && this.AppSettings.Port != 0)
            {
                Log.Info($"NameServer port becomes AppSettings.Port: {this.AppSettings.Port} with protocol: {this.RealtimePeer.TransportProtocol}", this.LogLevel, this.LogPrefix);
                protocolPort = this.AppSettings.Port;
            }

            return this.ToProtocolAddress(this.NameServerHost, protocolPort, this.RealtimePeer.TransportProtocol);

        }


        /// <summary>Build URI from address, use Scheme, Host and Path but set the port as defined by port-field or default port. Calls AddressRewriter if set.</summary>
        /// <exception cref="ArgumentException"></exception>
        private string ToProtocolAddress(string address, int port, ConnectionProtocol protocol)
        {
            string protocolScheme = String.Empty;

            switch (protocol)
            {
                case ConnectionProtocol.Udp:
                case ConnectionProtocol.Tcp:
                    return string.Format("{0}:{1}", address, port);

                case ConnectionProtocol.WebSocket:
                    protocolScheme = "ws://";
                    break;
                case ConnectionProtocol.WebSocketSecure:
                    protocolScheme = "wss://";
                    break;

                default:
                    throw new ArgumentOutOfRangeException($"Can not handle protocol: {protocol}.");
            }

            Uri uri = new Uri(protocolScheme + address);
            string result = $"{uri.Scheme}://{uri.Host}:{port}{uri.AbsolutePath}".TrimEnd('/');

            if (this.AddressRewriter != null)
            {
                result = this.AddressRewriter(result, ServerConnection.NameServer);
            }

            return result;
        }


        /// <summary>Internally used to replace a port value in an address with an alternative port (overriding the provided one).</summary>
        protected internal static string ReplacePortWithAlternative(string address, ushort replacementPort)
        {
            if (string.IsNullOrEmpty(address) || replacementPort == 0)
            {
                return address;
            }

            bool webSocket = address.StartsWith("ws");
            if (webSocket)
            {
                UriBuilder urib = new UriBuilder(address);
                urib.Port = replacementPort;
                return urib.ToString();
            }
            else
            {
                UriBuilder urib = new UriBuilder($"scheme://{address}");
                return string.Format("{0}:{1}", urib.Host, replacementPort);
            }
        }


        /// <summary>Creates a string useful to debug matchmaking. Includes a matchmaking hashcode ("MMH") and the lobby in use.</summary>
        /// <remarks>The matchmaking hashcode is generated from: AppId, AppVersion, CurrentRegion and CurrentCluster.</remarks>
        /// <param name="lobbyInArgs">TypedLobby set in the join/create options of an operation.</param>
        /// <returns>Compact debug string for matchmaking.</returns>
        string GetMatchmakingHash(TypedLobby lobbyInArgs)
        {
            string lobbyString = "";
            if (lobbyInArgs != null)
            {
                lobbyString = lobbyInArgs.ToString();
            }
            else if (this.CurrentLobby != null)
            {
                lobbyString = this.CurrentLobby.ToString();
            }
            else
            {
                lobbyString = TypedLobby.Default.ToString();
            }

            string matchmakingHash = $"{this.AppSettings.GetAppId(this.ClientType)}{this.AppSettings.AppVersion}{this.CurrentRegion}{this.CurrentCluster}".GetStableHashCode().ToString("x");
            return $"MMH: {matchmakingHash} {lobbyString}";
        }


        /// <summary>
        /// Privately used to read-out properties coming from the server in events and operation responses (which might be a bit tricky).
        /// </summary>
        private void ReadoutProperties(PhotonHashtable gameProperties, PhotonHashtable actorProperties, int targetActorNr)
        {
            if (this.CurrentRoom == null)
            {
                // can't read properties of players or room without a CurrentRoom
                Log.Error("Reading properties requires a CurrentRoom.", this.LogLevel, this.LogPrefix);
                return;
            }

            // read game properties and cache them locally
            if (gameProperties != null)
            {
                this.CurrentRoom.InternalCacheProperties(gameProperties);
                if (this.InRoom)
                {
                    this.InRoomCallbackTargets.OnRoomPropertiesUpdate(gameProperties);
                }
            }

            if (actorProperties == null || actorProperties.Count <= 0)
            {
                return;
            }

            if (targetActorNr > 0)
            {
                // we have a single entry in the actorProperties with one user's name
                // targets MUST exist before you set properties
                Player target = this.CurrentRoom.GetPlayer(targetActorNr);
                if (target != null)
                {
                    PhotonHashtable props = this.ReadoutPropertiesForActorNr(actorProperties, targetActorNr);
                    target.InternalCacheProperties(props);
                    this.InRoomCallbackTargets.OnPlayerPropertiesUpdate(target, props);
                }
            }
            else
            {
                // in this case, we've got a key-value pair per actor (each
                // value is a hashtable with the actor's properties then)
                int actorNr;
                Player target;
                string targetNick;
                PhotonHashtable targetProps;

                foreach (object key in actorProperties.Keys)
                {
                    actorNr = (int)key;
                    if (actorNr == 0)
                    {
                        continue;
                    }

                    targetProps = (PhotonHashtable)actorProperties[key];
                    targetNick = (string)targetProps[ActorProperties.NickName];

                    target = this.CurrentRoom.GetPlayer(actorNr);
                    if (target == null)
                    {
                        target = new Player(targetNick, actorNr, false, targetProps);
                        this.CurrentRoom.StorePlayer(target);
                    }
                    target.InternalCacheProperties(targetProps);
                }
            }
        }


        /// <summary>
        /// Privately used only to read properties for a distinct actor (which might be the hashtable OR a key-pair value IN the actorProperties).
        /// </summary>
        private PhotonHashtable ReadoutPropertiesForActorNr(PhotonHashtable actorProperties, int actorNr)
        {
            if (actorProperties.ContainsKey(actorNr))
            {
                return (PhotonHashtable)actorProperties[actorNr];
            }

            return actorProperties;
        }

        /// <summary>
        /// Internally used to set the LocalPlayer's ID (from -1 to the actual in-room ID).
        /// </summary>
        /// <param name="newID">New actor ID (a.k.a actorNr) assigned when joining a room.</param>
        public void ChangeLocalID(int newID)
        {
            if (this.LocalPlayer == null)
            {
                Log.Warn(string.Format("Local actor is null. CurrentRoom: {0} CurrentRoom.Players: {1} newID: {2}", this.CurrentRoom, this.CurrentRoom?.Players == null, newID), this.LogLevel, this.LogPrefix);
                return;
            }

            if (this.CurrentRoom == null)
            {
                // change to new actor/player ID and make sure the player does not have a room reference left
                this.LocalPlayer.ChangeLocalID(newID);
                this.LocalPlayer.RoomReference = null;
            }
            else
            {
                // remove old actorId from actor list
                this.CurrentRoom.RemovePlayer(this.LocalPlayer);

                // change to new actor/player ID
                this.LocalPlayer.ChangeLocalID(newID);

                // update the room's list with the new reference
                this.CurrentRoom.StorePlayer(this.LocalPlayer);
            }
        }


        /// <summary>
        /// Called internally, when a game was joined or created on the game server successfully.
        /// </summary>
        /// <remarks>
        /// This reads the response, finds out the local player's actorNumber (a.k.a. Player.ID) and applies properties of the room and players.
        /// Errors for these operations are to be handled before this method is called.
        /// </remarks>
        /// <param name="operationResponse">Contains the server's response for an operation called by this peer.</param>
        private void GameEnteredOnGameServer(OperationResponse operationResponse)
        {
            this.CurrentRoom = this.CreateRoom(this.enterRoomArgumentsCache.RoomName, this.enterRoomArgumentsCache.RoomOptions);
            this.CurrentRoom.RealtimeClient = this;
            this.CurrentRoom.Lobby = this.enterRoomArgumentsCache.Lobby;

            // first change the local id, instead of first updating the actorList since actorList uses ID to update itself

            // the local player's actor-properties are not returned in join-result. add this player to the list
            int localActorNr = (int)operationResponse[ParameterCode.ActorNr];
            this.ChangeLocalID(localActorNr);

            if (operationResponse.Parameters.ContainsKey(ParameterCode.ActorList))
            {
                int[] actorsInRoom = (int[])operationResponse.Parameters[ParameterCode.ActorList];
                this.UpdatedActorList(actorsInRoom);
            }

            if (operationResponse.Parameters.ContainsKey(ParameterCode.PluginName))
            {
                string plugin = (string)operationResponse.Parameters[ParameterCode.PluginName];
                if (!string.IsNullOrEmpty(plugin) && !string.Equals(plugin, "webhooks", StringComparison.InvariantCultureIgnoreCase))
                {
                    Log.Info($"GameEnteredOnGameServer() plugin: {plugin}", this.LogLevel, this.LogPrefix);
                }
            }

            PhotonHashtable actorProperties = (PhotonHashtable)operationResponse[ParameterCode.PlayerProperties];
            PhotonHashtable gameProperties = (PhotonHashtable)operationResponse[ParameterCode.GameProperties];
            this.ReadoutProperties(gameProperties, actorProperties, 0);

            object temp;
            if (operationResponse.Parameters.TryGetValue(ParameterCode.RoomOptionFlags, out temp))
            {
                this.CurrentRoom.InternalCacheRoomFlags((int)temp);
            }


            // the callbacks OnCreatedRoom and OnJoinedRoom are called in the event join. it contains important info about the room and players.
            // unless there will be no room events (RoomOptions.SuppressRoomEvents = true)
            if (this.CurrentRoom.SuppressRoomEvents)
            {
                // ClientState.Joined might be set here or by an Event Join
                this.State = ClientState.Joined;
                this.LocalPlayer.UpdateNickNameOnJoined();

                if (this.lastJoinType == JoinType.CreateRoom || (this.lastJoinType == JoinType.JoinOrCreateRoom && this.LocalPlayer.ActorNumber == 1))
                {
                    this.MatchMakingCallbackTargets.OnCreatedRoom();
                }

                this.MatchMakingCallbackTargets.OnJoinedRoom();
            }
        }


        private void UpdatedActorList(int[] actorsInGame)
        {
            if (actorsInGame != null)
            {
                foreach (int actorNumber in actorsInGame)
                {
                    if (actorNumber == 0)
                    {
                        continue;
                    }

                    Player target = this.CurrentRoom.GetPlayer(actorNumber);
                    if (target == null)
                    {
                        this.CurrentRoom.StorePlayer(new Player(string.Empty, actorNumber, false, null));
                    }
                }
            }
        }

        /// <summary>Internal "factory" method to create a room-instance.</summary>
        protected internal virtual Room CreateRoom(string roomName, RoomOptions opt)
        {
            Room r = new Room(roomName, opt);
            return r;
        }

        private bool CheckIfOpAllowedOnServer(byte opCode, ServerConnection serverConnection)
        {
            switch (serverConnection)
            {
                case ServerConnection.MasterServer:
                    switch (opCode)
                    {
                        case OperationCode.CreateGame:
                        case OperationCode.Authenticate:
                        case OperationCode.AuthenticateOnce:
                        case OperationCode.FindFriends:
                        case OperationCode.GetGameList:
                        case OperationCode.GetLobbyStats:
                        case OperationCode.JoinGame:
                        case OperationCode.JoinLobby:
                        case OperationCode.LeaveLobby:
                        case OperationCode.ServerSettings:
                        case OperationCode.JoinRandomGame:
                            return true;
                    }
                    break;
                case ServerConnection.GameServer:
                    switch (opCode)
                    {
                        case OperationCode.CreateGame:
                        case OperationCode.Authenticate:
                        case OperationCode.AuthenticateOnce:
                        case OperationCode.ChangeGroups:
                        case OperationCode.GetProperties:
                        case OperationCode.JoinGame:
                        case OperationCode.Leave:
                        case OperationCode.ServerSettings:
                        case OperationCode.SetProperties:
                        case OperationCode.RaiseEvent:
                            return true;
                    }
                    break;
                case ServerConnection.NameServer:
                    switch (opCode)
                    {
                        case OperationCode.Authenticate:
                        case OperationCode.AuthenticateOnce:
                        case OperationCode.GetRegions:
                        case OperationCode.ServerSettings:
                            return true;
                    }
                    break;
                default:
                    throw new ArgumentOutOfRangeException($"ServerConnection value unknown: {((int)serverConnection).ToString()}");
            }
            return false;
        }

        private bool CheckIfOpCanBeSent(byte opCode, ServerConnection serverConnection, string opName)
        {
            if (!this.CheckIfOpAllowedOnServer(opCode, serverConnection))
            {
                Log.Error($"Operation {opName} ({opCode.ToString()}) not allowed on current server {serverConnection.ToString()})", this.LogLevel, this.LogPrefix);
                return false;
            }

            if (!this.CheckIfClientIsReadyToCallOperation(opCode))
            {
                if (opCode == OperationCode.RaiseEvent && (this.State == ClientState.Leaving || this.State == ClientState.Disconnecting || this.State == ClientState.DisconnectingFromGameServer))
                {
                    Log.Info($"Operation {opName} ({opCode.ToString()}) not called while leaving the room or game server. Client state: {this.State.ToString()}", this.LogLevel, this.LogPrefix);
                    return false;
                }

                // as alloc-free as it can be (also in unity):
                Log.Error(string.Concat("Operation ", opName, " (", opCode.ToString(), ") not called because client is not connected or not ready yet. Client state: ", this.State.ToString()), this.LogLevel, this.LogPrefix);
                return false;
            }

            if (this.RealtimePeer.PeerState != PeerStateValue.Connected)
            {
                Log.Error($"Operation {opName} ({opCode.ToString()}) can't be sent because peer is not connected. Peer state: {this.RealtimePeer.PeerState.ToString()}", this.LogLevel, this.LogPrefix);
                return false;
            }
            return true;
        }

        private bool CheckIfClientIsReadyToCallOperation(byte opCode)
        {
            switch (opCode)
            {
                //case OperationCode.ServerSettings: // ??

                case OperationCode.Authenticate:
                case OperationCode.AuthenticateOnce:
                    return this.IsConnectedAndReady ||
                        this.State == ClientState.ConnectingToNameServer || // this is required since we do not set state to ConnectedToNameServer before authentication
                        this.State == ClientState.ConnectingToMasterServer || // this is required since we do not set state to ConnectedToMasterServer before authentication
                        this.State == ClientState.ConnectingToGameServer; // this is required since we do not set state to ConnectedToGameServer before authentication

                case OperationCode.ChangeGroups:
                case OperationCode.GetProperties:
                case OperationCode.SetProperties:
                case OperationCode.RaiseEvent:
                case OperationCode.Leave:
                    return this.InRoom;

                case OperationCode.JoinGame:
                case OperationCode.CreateGame:
                    return this.State == ClientState.ConnectedToMasterServer || this.InLobby || this.State == ClientState.ConnectedToGameServer; // CurrentRoom can be not null in case of quick rejoin

                case OperationCode.LeaveLobby:
                    return this.InLobby;

                case OperationCode.JoinRandomGame:
                case OperationCode.FindFriends:
                case OperationCode.GetGameList:
                case OperationCode.GetLobbyStats:
                case OperationCode.JoinLobby: // You don't have to explicitly leave a lobby to join another (client can be in one max, at any time)
                    return this.State == ClientState.ConnectedToMasterServer || this.InLobby;
                case OperationCode.GetRegions:
                    return this.State == ClientState.ConnectedToNameServer;
            }
            return this.IsConnected;
        }

        #endregion

        #region Implementation of IPhotonPeerListener

        /// <summary>Debug output handling for the PhotonPeer. Use LogLevelPeer if you want to check if a message should get logged.</summary>
        /// <remarks>The RealtimePeer will internally check its log level before writing any messages, so likely this just logs anything that comes through.</remarks>
        public virtual void DebugReturn(LogLevel level, string message)
        {
            switch (level)
            {
                case LogLevel.Off:
                    break;
                case LogLevel.Error:
                    Log.Error(message, this.RealtimePeer.LogLevel, this.LogPrefix);
                    break;
                case LogLevel.Warning:
                    Log.Warn(message, this.RealtimePeer.LogLevel, this.LogPrefix);
                    break;
                case LogLevel.Info:
                    Log.Info(message, this.RealtimePeer.LogLevel, this.LogPrefix);
                    break;
                case LogLevel.Debug:
                default:
                    Log.Debug(message, this.RealtimePeer.LogLevel, this.LogPrefix);
                    break;
            }
        }


        private void CallbackRoomEnterFailed(OperationResponse operationResponse)
        {
            if (operationResponse.ReturnCode != 0)
            {
                if (operationResponse.OperationCode == OperationCode.JoinGame)
                {
                    this.MatchMakingCallbackTargets.OnJoinRoomFailed(operationResponse.ReturnCode, operationResponse.DebugMessage);
                }
                else if (operationResponse.OperationCode == OperationCode.CreateGame)
                {
                    this.MatchMakingCallbackTargets.OnCreateRoomFailed(operationResponse.ReturnCode, operationResponse.DebugMessage);
                }
                else if (operationResponse.OperationCode == OperationCode.JoinRandomGame)
                {
                    this.MatchMakingCallbackTargets.OnJoinRandomFailed(operationResponse.ReturnCode, operationResponse.DebugMessage);
                }
            }
        }

        /// <summary>
        /// Uses the OperationResponses provided by the server to advance the internal state and call ops as needed.
        /// </summary>
        /// <remarks>
        /// When this method finishes, it will call your OnOpResponseAction (if any). This way, you can get any
        /// operation response without overriding this class.
        ///
        /// To implement a more complex game/app logic, you should implement your own class that inherits the
        /// RealtimeClient. Override this method to use your own operation-responses easily.
        ///
        /// This method is essential to update the internal state of a RealtimeClient, so overriding methods
        /// must call base.OnOperationResponse().
        /// </remarks>
        /// <param name="operationResponse">Contains the server's response for an operation called by this peer.</param>
        public virtual void OnOperationResponse(OperationResponse operationResponse)
        {
            // if (operationResponse.ReturnCode != 0) this.DebugReturn(LogLevel.Error, operationResponse.ToStringFull());

            // use the "secret" or "token" whenever we get it. doesn't really matter if it's in AuthResponse.
            if (operationResponse.Parameters.ContainsKey(ParameterCode.Token))
            {
                if (this.AuthValues == null)
                {
                    this.AuthValues = new AuthenticationValues();
                }

                this.AuthValues.Token = operationResponse.Parameters[ParameterCode.Token];
            }

            // if the operation limit was reached, disconnect (but still execute the operation response).
            if (operationResponse.ReturnCode == ErrorCode.OperationLimitReached)
            {
                this.Disconnect(DisconnectCause.DisconnectByOperationLimit);
            }

            switch (operationResponse.OperationCode)
            {
                //case OperationCode.SetProperties:
                //    Log.Info($"OnOperationResponse case SetProperties {operationResponse.ToStringFull()}", this.LogLevel, this.LogPrefix);
                //    break;
                case OperationCode.Authenticate:
                case OperationCode.AuthenticateOnce:
                    {
                        if (operationResponse.ReturnCode != 0)
                        {
                            Log.Error(string.Format("{0} Server: {1} Address: {2}", operationResponse.ToStringFull(), this.Server, this.RealtimePeer.ServerAddress), this.LogLevel, this.LogPrefix);

                            switch (operationResponse.ReturnCode)
                            {
                                case ErrorCode.InvalidAuthentication:
                                    this.DisconnectedCause = DisconnectCause.InvalidAuthentication;
                                    break;
                                case ErrorCode.CustomAuthenticationFailed:
                                    this.DisconnectedCause = DisconnectCause.CustomAuthenticationFailed;
                                    this.ConnectionCallbackTargets.OnCustomAuthenticationFailed(operationResponse.DebugMessage);
                                    break;
                                case ErrorCode.InvalidRegion:
                                    this.DisconnectedCause = DisconnectCause.InvalidRegion;
                                    break;
                                case ErrorCode.MaxCcuReached:
                                    this.DisconnectedCause = DisconnectCause.MaxCcuReached;
                                    break;
                                case ErrorCode.InvalidOperation:
                                case ErrorCode.OperationNotAllowedInCurrentState:
                                    this.DisconnectedCause = DisconnectCause.OperationNotAllowedInCurrentState;
                                    break;
                                case ErrorCode.AuthenticationTicketExpired:
                                    this.DisconnectedCause = DisconnectCause.AuthenticationTicketExpired;
                                    break;
                            }

                            this.DisconnectMessage = $"Op: {operationResponse.OperationCode} ReturnCode: {operationResponse.ReturnCode} '{operationResponse.DebugMessage}'";
                            this.Disconnect(this.DisconnectedCause);
                            break;  // if auth didn't succeed, we disconnect (above) and exit this operation's handling
                        }

                        if (this.Server == ServerConnection.NameServer || this.Server == ServerConnection.MasterServer)
                        {
                            if (operationResponse.Parameters.ContainsKey(ParameterCode.UserId))
                            {
                                string incomingId = (string)operationResponse.Parameters[ParameterCode.UserId];
                                if (!string.IsNullOrEmpty(incomingId))
                                {
                                    this.UserId = incomingId;
                                    this.LocalPlayer.UserId = incomingId;
                                    Log.Info($"Server sets UserID: {this.UserId}", this.LogLevel, this.LogPrefix);
                                }
                            }
                            if (operationResponse.Parameters.ContainsKey(ParameterCode.NickName))
                            {
                                this.NickName = (string)operationResponse.Parameters[ParameterCode.NickName];
                                Log.Info($"Server sets NickName: {this.NickName}", this.LogLevel, this.LogPrefix);
                            }

                            if (operationResponse.Parameters.ContainsKey(ParameterCode.EncryptionData))
                            {
                                this.SetupEncryption((Dictionary<byte, object>)operationResponse.Parameters[ParameterCode.EncryptionData]);
                            }
                        }

                        if (this.Server == ServerConnection.NameServer)
                        {
                            if (this.AppSettings.AuthMode == AuthModeOption.AuthOnceWss && this.RealtimePeer.TransportProtocol != this.AppSettings.Protocol)
                            {
                                Log.Debug($"AuthOnceWss response switches TransportProtocol to: {this.AppSettings.Protocol}.", this.LogLevel, this.LogPrefix);
                                this.RealtimePeer.TransportProtocol = this.AppSettings.Protocol;
                            }

                            string receivedCluster = operationResponse[ParameterCode.Cluster] as string;
                            if (!string.IsNullOrEmpty(receivedCluster))
                            {
                                this.CurrentCluster = receivedCluster;
                            }

                            // on the NameServer, authenticate returns the MasterServer address for a region and we hop off to there
                            this.MasterServerAddress = operationResponse[ParameterCode.Address] as string;


                            ushort replacementPort = this.ProtocolPorts.Get(this.RealtimePeer.TransportProtocol, ServerConnection.MasterServer);
                            if (replacementPort != 0)
                            {
                                this.MasterServerAddress = ReplacePortWithAlternative(this.MasterServerAddress, replacementPort);
                            }
                            if (this.AddressRewriter != null)
                            {
                                this.MasterServerAddress = this.AddressRewriter(this.MasterServerAddress, ServerConnection.MasterServer);
                            }

                            this.DisconnectToReconnect();
                        }
                        else if (this.Server == ServerConnection.MasterServer)
                        {
                            this.State = ClientState.ConnectedToMasterServer;
                            if (this.failedRoomEntryOperation == null)
                            {
                                this.ConnectionCallbackTargets.OnConnectedToMaster();
                            }
                            else
                            {
                                this.CallbackRoomEnterFailed(this.failedRoomEntryOperation);
                                this.failedRoomEntryOperation = null;
                            }

                            if (this.AppSettings.AuthMode != AuthModeOption.Auth)
                            {
                                this.OpSettings(this.AppSettings.EnableLobbyStatistics);
                            }
                        }
                        else if (this.Server == ServerConnection.GameServer)
                        {
                            this.State = ClientState.Joining;
                            this.enterRoomArgumentsCache.OnGameServer = true;

                            if (this.lastJoinType == JoinType.JoinRoom || this.lastJoinType == JoinType.JoinRandomRoom  || this.lastJoinType == JoinType.JoinRandomOrCreateRoom || this.lastJoinType == JoinType.JoinOrCreateRoom)
                            {
                                this.OpJoinRoomIntern(this.enterRoomArgumentsCache);
                            }
                            else if (this.lastJoinType == JoinType.CreateRoom)
                            {
                                this.OpCreateRoomIntern(this.enterRoomArgumentsCache);
                            }
                            break;
                        }

                        // optionally, OpAuth may return some data for the client to use. if it's available, call OnCustomAuthenticationResponse
                        Dictionary<string, object> data = (Dictionary<string, object>)operationResponse[ParameterCode.Data];
                        if (data != null)
                        {
                            this.ConnectionCallbackTargets.OnCustomAuthenticationResponse(data);
                        }
                        break;
                    }

                case OperationCode.GetRegions:
                    if (operationResponse.ReturnCode == ErrorCode.InvalidAuthentication)
                    {
                        Log.Error(string.Format("GetRegions failed. AppId is unknown on the (cloud) server. "+operationResponse.DebugMessage), this.LogLevel, this.LogPrefix);
                        this.Disconnect(DisconnectCause.InvalidAuthentication);
                        break;
                    }
                    if (operationResponse.ReturnCode != ErrorCode.Ok)
                    {
                        Log.Error(string.Format("GetRegions failed. Can't provide regions list. ReturnCode: {0}: {1}", operationResponse.ReturnCode, operationResponse.DebugMessage), this.LogLevel, this.LogPrefix);
                        this.Disconnect(DisconnectCause.InvalidAuthentication);
                        break;
                    }
                    if (this.RegionHandler == null)
                    {
                        this.RegionHandler = new RegionHandler(this.ProtocolPorts.Get(ConnectionProtocol.Udp, ServerConnection.MasterServer));
                    }

                    if (this.RegionHandler.IsPinging)
                    {
                        // in this particular case, we suppress the duplicate GetRegion response. we don't want a callback for this, cause there is a warning already.
                        Log.Warn("Received response for OpGetRegions while the RegionHandler is pinging regions already. Skipping this response in favor of completing the current region-pinging.", this.LogLevel, this.LogPrefix);
                        return;
                    }

                    this.RegionHandler.SetRegions(operationResponse, this);

                    if (this.clientWorkflow == ClientWorkflowOption.GetRegionsOnly)
                    {
                        this.Disconnect();
                        this.ConnectionCallbackTargets.OnRegionListReceived(this.RegionHandler);
                        return;
                    }

                    if (this.clientWorkflow == ClientWorkflowOption.Default)
                    {
                        this.ConnectionCallbackTargets.OnRegionListReceived(this.RegionHandler);
                    }

                    // unless the client got disconnected (e.g. in OnRegionListReceived) it should ping the relevant regions (it should have no FixedRegion, as it got the regions in the first place)
                    if (this.State == ClientState.ConnectedToNameServer)
                    {
                        // ping minimal regions (if one is known) and connect
                        this.workflowRegionPinging = this.RegionHandler.PingMinimumOfRegions(this.OnRegionPingCompleted, this.AppSettings.BestRegionSummaryFromStorage);
                    }
                    break;

                case OperationCode.JoinRandomGame:  // this happens only on the master server. on gameserver this is a "regular" join
                case OperationCode.CreateGame:
                case OperationCode.JoinGame:

                    if (operationResponse.ReturnCode != 0)
                    {
                        if (this.Server == ServerConnection.GameServer)
                        {
                            this.failedRoomEntryOperation = operationResponse;
                            this.DisconnectToReconnect();
                        }
                        else
                        {
                            this.State = (this.InLobby) ? ClientState.JoinedLobby : ClientState.ConnectedToMasterServer;    // TODO: JoinedLobby state is immediately lost when joining / creating rooms. This won't restore it.
                            this.CallbackRoomEnterFailed(operationResponse);
                        }
                    }
                    else
                    {
                        if (this.Server == ServerConnection.GameServer)
                        {
                            this.GameEnteredOnGameServer(operationResponse);
                        }
                        else
                        {
                            this.GameServerAddress = (string)operationResponse[ParameterCode.Address];

                            ushort replacementPort = this.ProtocolPorts.Get(this.RealtimePeer.TransportProtocol, ServerConnection.GameServer);
                            if (replacementPort != 0)
                            {
                                this.GameServerAddress = ReplacePortWithAlternative(this.GameServerAddress, replacementPort);
                            }
                            if (this.AddressRewriter != null)
                            {
                                this.GameServerAddress = this.AddressRewriter(this.GameServerAddress, ServerConnection.GameServer);
                            }

                            string roomName = operationResponse[ParameterCode.RoomName] as string;
                            if (!string.IsNullOrEmpty(roomName))
                            {
                                this.enterRoomArgumentsCache.RoomName = roomName;
                            }

                            this.DisconnectToReconnect();
                        }
                    }
                    break;

                case OperationCode.GetGameList:
                    if (operationResponse.ReturnCode != 0)
                    {
                        Log.Error("GetGameList failed: " + operationResponse.ToStringFull(), this.LogLevel, this.LogPrefix);
                        break;
                    }

                    List<RoomInfo> _RoomInfoList = new List<RoomInfo>();

                    PhotonHashtable games = (PhotonHashtable)operationResponse[ParameterCode.GameList];
                    foreach (string gameName in games.Keys)
                    {
                        _RoomInfoList.Add(new RoomInfo(gameName, (PhotonHashtable)games[gameName]));
                    }

                    this.LobbyCallbackTargets.OnRoomListUpdate(_RoomInfoList);
                    break;

                case OperationCode.JoinLobby:
                    this.CurrentLobby = this.targetLobbyCache;
                    this.targetLobbyCache = null;
                    this.State = ClientState.JoinedLobby;
                    this.LobbyCallbackTargets.OnJoinedLobby();
                    break;

                case OperationCode.LeaveLobby:
                    this.CurrentLobby = null;
                    this.targetLobbyCache = null;
                    this.State = ClientState.ConnectedToMasterServer;
                    this.LobbyCallbackTargets.OnLeftLobby();
                    break;

                case OperationCode.Leave:
                    this.DisconnectToReconnect();
                    break;

                case OperationCode.FindFriends:
                    if (operationResponse.ReturnCode != 0)
                    {
                        Log.Error("OpFindFriends failed: " + operationResponse.ToStringFull(), this.LogLevel, this.LogPrefix);
                        this.friendListRequested = null;
                        break;
                    }

                    bool[] onlineList = operationResponse[ParameterCode.FindFriendsResponseOnlineList] as bool[];
                    string[] roomList = operationResponse[ParameterCode.FindFriendsResponseRoomIdList] as string[];

                    List<FriendInfo> friendList = new List<FriendInfo>(this.friendListRequested.Length);
                    for (int index = 0; index < this.friendListRequested.Length; index++)
                    {
                        FriendInfo friend = new FriendInfo();
                        friend.UserId = this.friendListRequested[index];
                        friend.Room = roomList[index];
                        friend.IsOnline = onlineList[index];
                        friendList.Insert(index, friend);
                    }

                    this.friendListRequested = null;

                    this.MatchMakingCallbackTargets.OnFriendListUpdate(friendList);
                    break;
            }

            var opResponseReceived = this.OpResponseReceived;
            opResponseReceived?.Invoke(operationResponse);
        }

        /// <summary>
        /// Uses the connection's statusCodes to advance the internal state and call operations as needed.
        /// </summary>
        /// <remarks>This method is essential to update the internal state of a RealtimeClient. Overriding methods must call base.OnStatusChanged.</remarks>
        public virtual void OnStatusChanged(StatusCode statusCode)
        {
            switch (statusCode)
            {
                case StatusCode.Connect:

                    if (this.State == ClientState.ConnectingToNameServer)
                    {
                        this.Server = ServerConnection.NameServer;
                    }

                    if (this.State == ClientState.ConnectingToGameServer)
                    {
                        this.Server = ServerConnection.GameServer;
                    }

                    if (this.State == ClientState.ConnectingToMasterServer)
                    {
                        this.Server = ServerConnection.MasterServer;
                        this.AppSettings.EnableProtocolFallback = false;    // after reaching the Master Server, automatic protocol fallback should not be happen anymore
                    }


                    if (this.LogLevel >= LogLevel.Info)
                    {
                        this.lastStatsLogTime = this.RealtimePeer.ConnectionTime;
                        Log.Info($"Connected to {this.Server}: {this.CurrentServerAddress} ({this.CurrentRegion}) PeerID: {this.RealtimePeer.PeerID}", this.LogLevel, this.LogPrefix);
                    }


                    if (this.RealtimePeer.TransportProtocol != ConnectionProtocol.WebSocketSecure)
                    {
                        if (this.Server == ServerConnection.NameServer || this.AppSettings.AuthMode == AuthModeOption.Auth)
                        {
                            this.RealtimePeer.EstablishEncryption();
                        }
                    }
                    else
                    {
                        goto case StatusCode.EncryptionEstablished;
                    }

                    break;

                case StatusCode.EncryptionEstablished:
                    if (this.Server == ServerConnection.NameServer)
                    {
                        this.State = ClientState.ConnectedToNameServer;

                        // if there is no specific region to connect to, get available regions from the Name Server. the result triggers next actions in workflow
                        // GetRegions never has a FixedRegion in the AppSettings copy, so this also gets the regions
                        if (string.IsNullOrEmpty(this.AppSettings.FixedRegion))
                        {
                            this.OpGetRegions();
                            break;
                        }
                    }
                    else
                    {
                        // auth AuthOnce, no explicit authentication is needed on Master Server and Game Server. this is done via token, so: break
                        if (this.AppSettings.AuthMode == AuthModeOption.AuthOnce || this.AppSettings.AuthMode == AuthModeOption.AuthOnceWss)
                        {
                            break;
                        }
                    }

                    // authenticate in all other cases (using the CloudRegion, if available)
                    bool authenticating = this.CallAuthenticate();
                    if (authenticating)
                    {
                        this.State = ClientState.Authenticating;
                    }
                    else
                    {
                        Log.Error($"OpAuthenticate failed. Check log output and AuthValues. State: {this.State}", this.LogLevel, this.LogPrefix);
                    }
                    break;

                case StatusCode.Disconnect:
                    // disconnect due to connection exception is handled below (don't connect to GS or master in that case)
                    this.AbortWorkflowRegionPinging();  // covers server-side and timeout disconnects, which don't go through this.Disconnect(cause)
                    this.friendListRequested = null;

                    bool wasInRoom = this.CurrentRoom != null;
                    this.CurrentRoom = null;    // players get cleaned up inside this, too, except LocalPlayer (which we keep)
                    this.ChangeLocalID(-1);     // depends on this.CurrentRoom, so it must be called after updating that

                    this.CurrentLobby = null;
                    this.targetLobbyCache = null;

                    if (this.Server == ServerConnection.GameServer && wasInRoom)
                    {
                        this.MatchMakingCallbackTargets.OnLeftRoom();
                    }

                    if (this.RealtimePeer.TransportProtocol != this.AppSettings.Protocol)
                    {
                        Log.Info($"Disconnect switches TransportProtocol to: {this.AppSettings.Protocol}.", this.LogLevel, this.LogPrefix);
                        this.RealtimePeer.TransportProtocol = this.AppSettings.Protocol;
                    }

                    if (this.fallbackDisconnectPending)
                    {
                        // this disconnect was initiated by the ConnectionHandler's fallback thread (due to ClientServiceInactivity).
                        // that thread should not change the State on its timer thread. DisconnectFromFallbackThread delayed the transition
                        // to here (on the dispatching thread), and let the Disconnecting case below finish up (region pinging was already aborted above).
                        this.fallbackDisconnectPending = false;
                        this.State = ClientState.Disconnecting;
                    }

                    switch (this.State)
                    {
                        case ClientState.ConnectWithFallbackProtocol:
                            this.AppSettings.EnableProtocolFallback = false;        // the client does a fallback only one time
                            this.AppSettings.Protocol = ConnectionProtocol.WebSocketSecure;
                            this.RealtimePeer.TransportProtocol = ConnectionProtocol.WebSocketSecure;
                            this.AppSettings.UseNameServer = true;                 // this does not affect the ServerSettings file, just this RealtimeClient
                            this.AppSettings.Port = 0;                             // this does not affect the ServerSettings file, just this RealtimeClient
                            if (this.AuthValues != null)
                            {
                                this.AuthValues.Token = null;
                            }

                            if (!this.RealtimePeer.Connect(this.NameServerAddress, this.AppSettings.GetAppId(this.ClientType), photonToken: this.TokenForInit, proxyServerAddress: this.AppSettings.ProxyServer))
                            {
                                return;
                            }
                            this.State = ClientState.ConnectingToNameServer;
                            break;
                        case ClientState.PeerCreated:
                        case ClientState.Disconnecting:
                            this.Handler.StopFallbackSendAckThread();
                            this.State = ClientState.Disconnected;
                            this.ConnectionCallbackTargets.OnDisconnected(this.DisconnectedCause);
                            break;

                        case ClientState.DisconnectingFromNameServer:
                        case ClientState.DisconnectingFromGameServer:
                            this.CallConnect(ServerConnection.MasterServer);    // gets the client to the Master Server
                            break;

                        case ClientState.DisconnectingFromMasterServer:
                            this.CallConnect(ServerConnection.GameServer);      // connects the client with the Game Server (when joining/creating a room)
                            break;

                        case ClientState.Disconnected:
                            // this client is already Disconnected, so no further action is needed.
                            // this.DebugReturn(LogLevel.Info, "LBC.OnStatusChanged(Disconnect) this.State: " + this.State + ". Server: " + this.Server);
                            break;

                        default:
                            string stacktrace = "";
                            #if DEBUG
                            stacktrace = new System.Diagnostics.StackTrace(true).ToString();
                            #endif
                            Log.Warn(string.Format("Unexpected Disconnect. State: {0}. {1}: {2} Trace: {3}", this.State, this.Server, this.CurrentServerAddress, stacktrace), this.LogLevel, this.LogPrefix);

                            this.Handler.StopFallbackSendAckThread();
                            this.State = ClientState.Disconnected;
                            this.ConnectionCallbackTargets.OnDisconnected(this.DisconnectedCause);
                            break;
                    }
                    break;

                case StatusCode.DisconnectByServerUserLimit:
                    Log.Error("MaxCcuReached. Connection rejected due to the AppId CCU limit.", this.LogLevel, this.LogPrefix);
                    this.DisconnectedCause = DisconnectCause.MaxCcuReached;
                    this.State = ClientState.Disconnecting;
                    break;
                case StatusCode.DnsExceptionOnConnect:
                    this.DisconnectedCause = DisconnectCause.DnsExceptionOnConnect;
                    this.State = ClientState.Disconnecting;
                    break;
                case StatusCode.ServerAddressInvalid:
                    this.DisconnectedCause = DisconnectCause.ServerAddressInvalid;
                    this.State = ClientState.Disconnecting;
                    break;
                case StatusCode.ExceptionOnConnect:
                case StatusCode.SecurityExceptionOnConnect:
                case StatusCode.EncryptionFailedToEstablish:
                    this.SystemConnectionSummary = new SystemConnectionSummary(this);
                    this.DisconnectedCause = DisconnectCause.ExceptionOnConnect;

                    // if enabled, the client can attempt to connect with another networking-protocol to check if that connects
                    if (this.AppSettings.EnableProtocolFallback && (this.State == ClientState.ConnectingToNameServer || this.State == ClientState.ConnectingToMasterServer) && this.RealtimePeer.UsedProtocol != ConnectionProtocol.WebSocketSecure)
                    {
                        this.State = ClientState.ConnectWithFallbackProtocol;
                    }
                    else
                    {
                        this.State = ClientState.Disconnecting;
                    }
                    break;
                case StatusCode.Exception:
                case StatusCode.ExceptionOnReceive:
                case StatusCode.SendError:
                    this.SystemConnectionSummary = new SystemConnectionSummary(this);
                    this.DisconnectedCause = DisconnectCause.Exception;
                    this.State = ClientState.Disconnecting;
                    break;
                case StatusCode.DisconnectByServerTimeout:
                    this.SystemConnectionSummary = new SystemConnectionSummary(this);
                    this.DisconnectedCause = DisconnectCause.ServerTimeout;
                    this.State = ClientState.Disconnecting;
                    break;
                case StatusCode.DisconnectByServerLogic:
                    this.DisconnectedCause = DisconnectCause.DisconnectByServerLogic;
                    this.State = ClientState.Disconnecting;
                    break;
                case StatusCode.DisconnectByServerReasonUnknown:
                    this.DisconnectedCause = DisconnectCause.DisconnectByServerReasonUnknown;
                    this.State = ClientState.Disconnecting;
                    break;
                case StatusCode.TimeoutDisconnect:
                    this.SystemConnectionSummary = new SystemConnectionSummary(this);
                    this.DisconnectedCause = DisconnectCause.ClientTimeout;

                    // if enabled, the client can attempt to connect with another networking-protocol to check if that connects
                    if (this.AppSettings.EnableProtocolFallback && (this.State == ClientState.ConnectingToNameServer || this.State == ClientState.ConnectingToMasterServer) && this.RealtimePeer.UsedProtocol != ConnectionProtocol.WebSocketSecure)
                    {
                        this.State = ClientState.ConnectWithFallbackProtocol;
                    }
                    else
                    {
                        this.State = ClientState.Disconnecting;
                    }
                    break;
            }
        }


        /// <summary>
        /// Uses the photonEvent's provided by the server to advance the internal state and call ops as needed.
        /// </summary>
        /// <remarks>This method is essential to update the internal state of a RealtimeClient. Overriding methods must call base.OnEvent.</remarks>
        public virtual void OnEvent(EventData photonEvent)
        {
            int actorNr = photonEvent.Sender;
            Player originatingPlayer = (this.CurrentRoom != null) ? this.CurrentRoom.GetPlayer(actorNr) : null;

            switch (photonEvent.Code)
            {
                case EventCode.GameList:
                case EventCode.GameListUpdate:
                    List<RoomInfo> _RoomInfoList = new List<RoomInfo>();

                    PhotonHashtable games = (PhotonHashtable)photonEvent[ParameterCode.GameList];
                    foreach (string gameName in games.Keys)
                    {
                        _RoomInfoList.Add(new RoomInfo(gameName, (PhotonHashtable)games[gameName]));
                    }

                    this.LobbyCallbackTargets.OnRoomListUpdate(_RoomInfoList);

                    break;

                case EventCode.Join:
                    PhotonHashtable actorProperties = (PhotonHashtable)photonEvent[ParameterCode.PlayerProperties];

                    if (originatingPlayer == null)
                    {
                        if (actorNr > 0)
                        {
                            originatingPlayer = new Player(string.Empty, actorNr, false, actorProperties);
                            this.CurrentRoom.StorePlayer(originatingPlayer);
                        }
                    }
                    else
                    {
                        originatingPlayer.InternalCacheProperties(actorProperties);
                        originatingPlayer.IsInactive = false;
                        originatingPlayer.HasRejoined = actorNr != this.LocalPlayer.ActorNumber;    // event is for non-local player, who is known (by ActorNumber), so it's a returning player
                    }

                    if (actorNr == this.LocalPlayer.ActorNumber)
                    {
                        // in this player's own join event, we get a complete list of players in the room, so check if we know each of the
                        int[] actorsInRoom = (int[])photonEvent[ParameterCode.ActorList];
                        this.UpdatedActorList(actorsInRoom);

                        // any operation that does a "rejoin" will set this value to true. this can indicate if the local player returns to a room.
                        originatingPlayer.HasRejoined = this.enterRoomArgumentsCache.JoinMode == JoinMode.RejoinOnly;

                        // ClientState.Joined might be set here or by the operation response for Join or Create room
                        this.State = ClientState.Joined;
                        this.LocalPlayer.UpdateNickNameOnJoined();

                        // joinWithCreateOnDemand can turn an OpJoin into creating the room. Then actorNumber is 1 and callback: OnCreatedRoom()
                        if (this.lastJoinType == JoinType.CreateRoom || (this.lastJoinType == JoinType.JoinOrCreateRoom && this.LocalPlayer.ActorNumber == 1))
                        {
                            this.MatchMakingCallbackTargets.OnCreatedRoom();
                        }

                        this.MatchMakingCallbackTargets.OnJoinedRoom();
                    }
                    else
                    {
                        this.InRoomCallbackTargets.OnPlayerEnteredRoom(originatingPlayer);
                    }
                    break;

                case EventCode.Leave:
                    if (originatingPlayer != null)
                    {
                        bool isInactive = false;
                        if (photonEvent.Parameters.ContainsKey(ParameterCode.IsInactive))
                        {
                            isInactive = (bool)photonEvent.Parameters[ParameterCode.IsInactive];
                        }

                        originatingPlayer.IsInactive = isInactive;
                        originatingPlayer.HasRejoined = false;

                        if (!isInactive)
                        {
                            this.CurrentRoom.RemovePlayer(actorNr);
                        }
                    }

                    if (photonEvent.Parameters.ContainsKey(ParameterCode.MasterClientId))
                    {
                        int newMaster = (int)photonEvent[ParameterCode.MasterClientId];
                        if (newMaster != 0)
                        {
                            this.CurrentRoom.MasterClientId = newMaster;
                            this.InRoomCallbackTargets.OnMasterClientSwitched(this.CurrentRoom.GetPlayer(newMaster));
                        }
                    }
                    // finally, send notification that a player left
                    this.InRoomCallbackTargets.OnPlayerLeftRoom(originatingPlayer);
                    break;

                case EventCode.PropertiesChanged:
                    // whenever properties are sent in-room, they can be broadcast as event (which we handle here)
                    // we get PLAYERproperties if actorNr > 0 or ROOMproperties if actorNumber is not set or 0
                    int targetActorNr = 0;
                    if (photonEvent.Parameters.ContainsKey(ParameterCode.TargetActorNr))
                    {
                        targetActorNr = (int)photonEvent[ParameterCode.TargetActorNr];
                    }

                    PhotonHashtable gameProperties = null;
                    PhotonHashtable actorProps = null;
                    if (targetActorNr == 0)
                    {
                        gameProperties = (PhotonHashtable)photonEvent[ParameterCode.Properties];
                    }
                    else
                    {
                        actorProps = (PhotonHashtable)photonEvent[ParameterCode.Properties];
                    }

                    this.ReadoutProperties(gameProperties, actorProps, targetActorNr);
                    break;

                case EventCode.AppStats:
                    // only the master server sends these in (1 minute) intervals
                    this.PlayersInRoomsCount = (int)photonEvent[ParameterCode.PeerCount];
                    this.RoomsCount = (int)photonEvent[ParameterCode.GameCount];
                    this.PlayersOnMasterCount = (int)photonEvent[ParameterCode.MasterPeerCount];
                    break;

                case EventCode.LobbyStats:
                    string[] names = photonEvent[ParameterCode.LobbyName] as string[];
                    int[] peers = photonEvent[ParameterCode.PeerCount] as int[];
                    int[] rooms = photonEvent[ParameterCode.GameCount] as int[];

                    byte[] types;
                    ByteArraySlice slice = photonEvent[ParameterCode.LobbyType] as ByteArraySlice;
                    bool useByteArraySlice = slice != null;

                    if (useByteArraySlice)
                    {
                        types = slice.Buffer;
                    }
                    else
                    {
                        types = photonEvent[ParameterCode.LobbyType] as byte[];
                    }

                    this.lobbyStatistics.Clear();
                    for (int i = 0; i < names.Length; i++)
                    {
                        TypedLobbyInfo info = new TypedLobbyInfo(names[i], (LobbyType)types[i], peers[i], rooms[i]);
                        this.lobbyStatistics.Add(info);
                    }

                    if (useByteArraySlice)
                    {
                        slice.Release();
                    }

                    this.LobbyCallbackTargets.OnLobbyStatisticsUpdate(this.lobbyStatistics);
                    break;

                case EventCode.ErrorInfo:
                    this.ErrorInfoCallbackTargets.OnErrorInfo(new ErrorInfo(photonEvent));
                    break;

                case EventCode.AuthEvent:
                    if (this.AuthValues == null)
                    {
                        this.AuthValues = new AuthenticationValues();
                    }

                    this.AuthValues.Token = photonEvent[ParameterCode.Token];
                    break;

            }

            this.UpdateCallbackTargets();
            var eventReceived = this.EventReceived;
            eventReceived?.Invoke(photonEvent);
        }


        /// <summary>Callback for messages.  Check documentation in interface. Raw messages are always provided as ArraySegment&lt;byte&gt;.</summary>
        public virtual void OnMessage(bool isRawMessage, object message)
        {
            this.UpdateCallbackTargets();
            var messageReceived = this.MessageReceived;
            messageReceived?.Invoke(isRawMessage, message);
        }


        /// <summary>Called when the client received a Disconnect Message from the server. Signals an error and provides a message to debug the case.</summary>
        public void OnDisconnectMessage(DisconnectMessage obj)
        {
            Log.Warn(string.Format("OnDisconnectMessage. Code: {0} Msg: \"{1}\". Debug Info: {2}", obj.Code, obj.DebugMessage, obj.Parameters.ToStringFull(false)), this.LogLevel, this.LogPrefix);
            this.DisconnectMessage = $"DisconnectMessage {obj.Code}: {obj.DebugMessage}";
            this.Disconnect(DisconnectCause.DisconnectByDisconnectMessage);
        }

        #endregion



        /// <summary>A callback of the RegionHandler, provided in OnRegionListReceived.</summary>
        /// <param name="regionHandler">The regionHandler wraps up best region and other region relevant info.</param>
        private void OnRegionPingCompleted(RegionHandler regionHandler)
        {
            this.workflowRegionPinging = false;

            if (regionHandler != this.RegionHandler || regionHandler.Aborted)
            {
                // a RegionHandler that got discarded or aborted (e.g. by a new ConnectUsingSettings or a disconnect) must not affect the current workflow
                Log.Info("OnRegionPingCompleted() ignored: the RegionHandler is not the current one or was aborted.", this.LogLevel, this.LogPrefix);
                return;
            }

            if (this.LogLevel == LogLevel.Info)
            {
                Log.Info($"Region pinging summary: {SummaryToCache}", this.LogLevel, this.LogPrefix);
            }
            else if (this.LogLevel == LogLevel.Debug)
            {
                Log.Info($"Region pinging results: {regionHandler.GetResults()}", this.LogLevel, this.LogPrefix);
            }

            if (this.clientWorkflow == ClientWorkflowOption.GetRegionsAndPing)
            {
                this.Disconnect();
                this.ConnectionCallbackTargets.OnRegionListReceived(regionHandler);
                return;
            }

            if (regionHandler.BestRegion != null)
            {
                this.CurrentRegion = regionHandler.BestRegion.Code;
            }

            if (State == ClientState.ConnectedToNameServer)
            {
                this.CallAuthenticate();
            }
            else
            {
                // if not on the Name Server, connect to it with a CurrentRegion being set. this will authenticate for that region (or the FixedRegion if set)
                this.CallConnect(ServerConnection.NameServer);
            }
        }


        private void SetupEncryption(Dictionary<byte, object> encryptionData)
        {
            var mode = (EncryptionMode)(byte)encryptionData[EncryptionDataParameters.Mode];
            switch (mode)
            {
                case EncryptionMode.PayloadEncryption:
                    byte[] encryptionSecret = (byte[])encryptionData[EncryptionDataParameters.Secret1];
                    this.RealtimePeer.InitPayloadEncryption(encryptionSecret);
                    break;
                case EncryptionMode.DatagramEncryptionGCM:
                    {
                        byte[] secret1 = (byte[])encryptionData[EncryptionDataParameters.Secret1];
                        this.RealtimePeer.InitDatagramEncryption(secret1, null);
                    }
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }



        /// <summary>
        /// Provides callbacks via messages, which can be subscribed to individually.
        /// </summary>
        public EventBetter CallbackMessage = new EventBetter();

        /// <summary>
        /// Registers an object for callbacks for the implemented callback-interfaces.
        /// </summary>
        /// <remarks>
        /// Adding and removing callback targets is queued to not mess with callbacks in execution.
        /// Internally, this means that the addition/removal is done before the RealtimeClient
        /// calls the next callbacks. This detail should not affect a game's workflow.
        ///
        /// The covered callback interfaces are: IConnectionCallbacks, IMatchmakingCallbacks,
        /// ILobbyCallbacks, IInRoomCallbacks and IOnEventCallback.
        ///
        /// See: <a href="https://doc.photonengine.com/en-us/realtime/current/reference/dotnet-callbacks" target="_blank">.Net Callbacks</a>
        /// </remarks>
        /// <param name="target">The object that registers to get callbacks from this client.</param>
        public void AddCallbackTarget(object target)
        {
            this.callbackTargetChanges.Enqueue(new CallbackTargetChange(target, true));
        }

        /// <summary>
        /// Unregisters an object from callbacks for the implemented callback-interfaces.
        /// </summary>
        /// <remarks>
        /// Adding and removing callback targets is queued to not mess with callbacks in execution.
        /// Internally, this means that the addition/removal is done before the RealtimeClient
        /// calls the next callbacks. This detail should not affect a game's workflow.
        ///
        /// The covered callback interfaces are: IConnectionCallbacks, IMatchmakingCallbacks,
        /// ILobbyCallbacks, IInRoomCallbacks and IOnEventCallback.
        ///
        /// See: <a href="https://doc.photonengine.com/en-us/realtime/current/reference/dotnet-callbacks" target="_target">Callbacks</a>
        /// </remarks>
        /// <param name="target">The object that unregisters from getting callbacks.</param>
        public void RemoveCallbackTarget(object target)
        {
            this.callbackTargetChanges.Enqueue(new CallbackTargetChange(target, false));
        }


        /// <summary>
        /// Applies queued callback changes from a queue to the actual containers. Will cause exceptions if used while callbacks execute.
        /// </summary>
        /// <remarks>
        /// There is no explicit check that this is not called during callbacks, however the implemented, private logic takes care of this.
        /// </remarks>
        protected internal void UpdateCallbackTargets()
        {
            while (this.callbackTargetChanges.Count > 0)
            {
                CallbackTargetChange change = this.callbackTargetChanges.Dequeue();

                if (change.AddTarget)
                {
                    if (this.callbackTargets.Contains(change.Target))
                    {
                        //Debug.Log("UpdateCallbackTargets skipped adding a target, as the object is already registered. Target: " + change.Target);
                        continue;
                    }

                    this.callbackTargets.Add(change.Target);
                }
                else
                {
                    if (!this.callbackTargets.Contains(change.Target))
                    {
                        //Debug.Log("UpdateCallbackTargets skipped removing a target, as the object is not registered. Target: " + change.Target);
                        continue;
                    }

                    this.callbackTargets.Remove(change.Target);
                }

                this.UpdateCallbackTarget<IInRoomCallbacks>(change, this.InRoomCallbackTargets);
                this.UpdateCallbackTarget<IConnectionCallbacks>(change, this.ConnectionCallbackTargets);
                this.UpdateCallbackTarget<IMatchmakingCallbacks>(change, this.MatchMakingCallbackTargets);
                this.UpdateCallbackTarget<ILobbyCallbacks>(change, this.LobbyCallbackTargets);
                this.UpdateCallbackTarget<IErrorInfoCallback>(change, this.ErrorInfoCallbackTargets);

                IOnEventCallback onEventCallback = change.Target as IOnEventCallback;
                if (onEventCallback != null)
                {
                    if (change.AddTarget)
                    {
                        EventReceived += onEventCallback.OnEvent;
                    }
                    else
                    {
                        EventReceived -= onEventCallback.OnEvent;
                    }
                }
                IOnMessageCallback onMessageCallback = change.Target as IOnMessageCallback;
                if (onMessageCallback != null)
                {
                    if (change.AddTarget)
                    {
                        MessageReceived += onMessageCallback.OnMessage;
                    }
                    else
                    {
                        MessageReceived -= onMessageCallback.OnMessage;
                    }
                }
            }
        }

        /// <summary>Helper method to cast and apply a target per (interface) type.</summary>
        /// <typeparam name="T">Either of the interfaces for callbacks.</typeparam>
        /// <param name="change">The queued change to apply (add or remove) some target.</param>
        /// <param name="container">The container that calls callbacks on it's list of targets.</param>
        private void UpdateCallbackTarget<T>(CallbackTargetChange change, List<T> container) where T : class
        {
            T target = change.Target as T;
            if (target != null)
            {
                if (change.AddTarget)
                {
                    container.Add(target);
                }
                else
                {
                    container.Remove(target);
                }
            }
        }
    }
}


namespace ExitGames.Client.Photon
{
    /// <summary>Replace by RealtimeClient.</summary>
    [System.Obsolete("Use the RealtimeClient class instead. This was just renamed.")]
    public class LoadBalancingClient : global::Photon.Realtime.RealtimeClient
    {
        /// <summary>Replace by RealtimeClient.</summary>
        [System.Obsolete("Use the RealtimeClient class instead. This was just renamed.")]
        public LoadBalancingClient(global::Photon.Client.ConnectionProtocol protocol = global::Photon.Client.ConnectionProtocol.Udp) : base(protocol) { }
    }

    /// <summary>Replace by PhotonHashtable.</summary>
    [System.Obsolete("Use the PhotonHashtable class instead. This was just renamed.")]
    public class Hashtable : global::Photon.Client.PhotonHashtable
    {
    }
}



#endregion


#region Assets/Photon/Quantum/Runtime/Realtime/Code/RealtimeClientOps.cs

// ----------------------------------------------------------------------------
// <copyright file="RealtimeClientOps.cs" company="Exit Games GmbH">
// Photon Realtime API - Copyright (C) 2022 Exit Games GmbH
// </copyright>
// <summary>
// Provides operations implemented by Photon "Realtime" servers.
// </summary>
// <author>developer@photonengine.com</author>
// ----------------------------------------------------------------------------



namespace Photon.Realtime
{
    using System;
    using Photon.Client;
    using System.Collections.Generic;

    #if SUPPORTED_UNITY
    using UnityEngine;
    using Debug = UnityEngine.Debug;
    using SupportClass = Photon.Client.SupportClass;
    #endif


    /// <summary>
    /// Provides the operations for the RealtimeClient.
    /// </summary>
    public partial class RealtimeClient
    {
        private readonly Pool<ParameterDictionary> paramDictionaryPool = new Pool<ParameterDictionary>(
            () => new ParameterDictionary(),
            x => x.Clear(),
            1);



        /// <summary>Operation to get the list of available regions (short names and their IPs to ping them) for the set AppId. Results via OnRegionListReceived. Only available on Name Server.</summary>
        /// <remarks>This operation is usually called automatically by the API workflow. Use ConnectUsingSettings.</remarks>
        /// <seealso cref="IConnectionCallbacks.OnRegionListReceived"/>
        /// <returns>If the operation will get sent.</returns>
        public virtual bool OpGetRegions()
        {
            if (!this.CheckIfOpCanBeSent(OperationCode.GetRegions, this.Server, "GetRegions"))
            {
                return false;
            }

            Log.Info("OpGetRegions()", this.LogLevel, this.LogPrefix);

            ParameterDictionary opParameters = this.paramDictionaryPool.Acquire();
            opParameters[(byte)ParameterCode.ApplicationId] = this.AppSettings.GetAppId(this.ClientType);


            bool sending = this.RealtimePeer.SendOperation(OperationCode.GetRegions, opParameters, new SendOptions() { Reliability = true, Encrypt = true });
            this.paramDictionaryPool.Release(opParameters);

            return sending;
        }


        /// <summary>
        /// Request the rooms and online status for a list of friends. All clients should set a unique UserId before connecting. The result is available in this.FriendList.
        /// </summary>
        /// <remarks>
        /// Used on Master Server to find the rooms played by a selected list of users.
        /// The result will be stored in RealtimeClient.FriendList, which is null before the first server response.
        ///
        /// Users identify themselves by setting a UserId in the RealtimeClient instance.
        /// This will send the ID in OpAuthenticate during connect (to master and game servers).
        /// Note: Changing a player's name doesn't make sense when using a friend list.
        ///
        /// The list of usernames must be fetched from some other source (not provided by Photon).
        ///
        ///
        /// Internal:<br/>
        /// The server response includes 2 arrays of info (each index matching a friend from the request):<br/>
        /// ParameterCode.FindFriendsResponseOnlineList = bool[] of online states<br/>
        /// ParameterCode.FindFriendsResponseRoomIdList = string[] of room names (empty string if not in a room)<br/>
        /// <br/>
        /// The args may be used to define which state a room must match to be returned.
        /// </remarks>
        /// <param name="friendsToFind">Array of friend's names (make sure they are unique).</param>
        /// <param name="args">Options that affect the result of the FindFriends operation.</param>
        /// <returns>If the operation could be sent (requires connection).</returns>
        public bool OpFindFriends(string[] friendsToFind, FindFriendsArgs args = null)
        {
            if (!this.CheckIfOpCanBeSent(OperationCode.FindFriends, this.Server, "FindFriends"))
            {
                return false;
            }
            if (this.IsFetchingFriendList)
            {
                Log.Warn("OpFindFriends skipped: already fetching friends list.", this.LogLevel, this.LogPrefix);
                return false;   // fetching friends currently, so don't do it again (avoid changing the list while fetching friends)
            }
            if (friendsToFind == null || friendsToFind.Length == 0)
            {
                Log.Error("OpFindFriends skipped: friendsToFind array is null or empty.", this.LogLevel, this.LogPrefix);
                return false;
            }
            if (friendsToFind.Length > FriendRequestListMax)
            {
                Log.Error(string.Format("OpFindFriends skipped: friendsToFind array exceeds allowed length of {0}.", FriendRequestListMax), this.LogLevel, this.LogPrefix);
                return false;
            }


            List<string> friendsList = new List<string>(friendsToFind.Length);
            for (int i = 0; i < friendsToFind.Length; i++)
            {
                string friendUserId = friendsToFind[i];
                if (string.IsNullOrEmpty(friendUserId))
                {
                    Log.Warn(string.Format("friendsToFind array contains a null or empty UserId, element at position {0} skipped.", i), this.LogLevel, this.LogPrefix);
                }
                else if (friendUserId.Equals(UserId))
                {
                    Log.Warn($"friendsToFind array contains local player's UserId \"{friendUserId}\", element at position {i} skipped.", this.LogLevel, this.LogPrefix);
                }
                else if (friendsList.Contains(friendUserId))
                {
                    Log.Warn($"friendsToFind array contains duplicate UserId \"{friendUserId}\", element at position {i} skipped.", this.LogLevel, this.LogPrefix);
                }
                else
                {
                    friendsList.Add(friendUserId);
                }
            }

            if (friendsList.Count == 0)
            {
                Log.Error("OpFindFriends failed. No friends to find (check warnings).", this.LogLevel, this.LogPrefix);
                return false;
            }


            Log.Info("OpFindFriends()", this.LogLevel, this.LogPrefix);

            string[] filteredArray = friendsList.ToArray();
            ParameterDictionary opParameters = this.paramDictionaryPool.Acquire();
            if (filteredArray != null && filteredArray.Length > 0)
            {
                opParameters[ParameterCode.FindFriendsRequestList] = filteredArray;
            }

            if (args != null)
            {
                opParameters[ParameterCode.FindFriendsOptions] = args.ToIntFlags();
            }


            SendOptions sendOptions = new SendOptions() { Reliability = true, Encrypt = true };
            bool sending = this.RealtimePeer.SendOperation(OperationCode.FindFriends, opParameters, sendOptions);
            this.paramDictionaryPool.Release(opParameters);

            this.friendListRequested = sending ? filteredArray : null;

            return sending;
        }


        /// <summary>
        /// Joins the lobby on the Master Server, where you get a list of RoomInfos of currently open rooms. This is an async request triggers an OnOperationResponse() call and the callback OnJoinedLobby().
        /// </summary>
        /// <remarks>
        /// Joining a lobby is not required for random matchmaking — OpJoinRandomRoom and OpJoinRandomOrCreateRoom
        /// work without an active lobby. Use this only when you actually need the room list (e.g. for a custom
        /// server browser).
        ///
        /// The room list the server sends is capped, so on busy titles clients will not see every open room.
        /// </remarks>
        /// <param name="lobby">The lobby to join. If null, TypedLobby.Default is used.</param>
        /// <returns>If the operation could be sent (has to be connected).</returns>
        public virtual bool OpJoinLobby(TypedLobby lobby = null)
        {
            if (!this.CheckIfOpCanBeSent(OperationCode.JoinLobby, this.Server, "JoinLobby"))
            {
                return false;
            }
            if (lobby == null)
            {
                lobby = TypedLobby.Default;
            }

            Log.Info($"OpJoinLobby() {lobby}", this.LogLevel, this.LogPrefix);


            ParameterDictionary opParameters = this.paramDictionaryPool.Acquire();
            if (lobby != null && !lobby.IsDefault)
            {
                opParameters[(byte)ParameterCode.LobbyName] = lobby.Name;
                opParameters[(byte)ParameterCode.LobbyType] = (byte)lobby.Type;
            }


            bool sending = this.RealtimePeer.SendOperation(OperationCode.JoinLobby, opParameters, SendOptions.SendReliable);
            this.paramDictionaryPool.Release(opParameters);

            if (sending)
            {
                this.targetLobbyCache = lobby;
                this.State = ClientState.JoiningLobby;
            }

            return sending;
        }


        /// <summary>Opposite of joining a lobby. You don't have to explicitly leave a lobby to join another (client can be in one max, at any time).</summary>
        /// <returns>If the operation could be sent (has to be connected).</returns>
        public bool OpLeaveLobby()
        {
            if (!this.CheckIfOpCanBeSent(OperationCode.LeaveLobby, this.Server, "LeaveLobby"))
            {
                return false;
            }

            Log.Info("OpLeaveLobby()", this.LogLevel, this.LogPrefix);

            return this.RealtimePeer.SendOperation(OperationCode.LeaveLobby, null, SendOptions.SendReliable);
        }


        /// <summary>Used by OpJoinRoom and by OpCreateRoom alike.</summary>
        private void RoomOptionsToOpParameters(ParameterDictionary op, RoomOptions roomOptions, bool usePropertiesKey = false)
        {
            if (roomOptions == null)
            {
                roomOptions = new RoomOptions();
            }

            PhotonHashtable gameProperties = new PhotonHashtable();
            gameProperties[GamePropertyKey.IsOpen] = roomOptions.IsOpen;
            gameProperties[GamePropertyKey.IsVisible] = roomOptions.IsVisible;
            gameProperties[GamePropertyKey.PropsListedInLobby] = (roomOptions.CustomRoomPropertiesForLobby == null) ? new object[0] : roomOptions.CustomRoomPropertiesForLobby;
            gameProperties.MergeValidCustomProperties(roomOptions.CustomRoomProperties);


            if (roomOptions.MaxPlayers > 0)
            {
                // the following code is for compatibility with old and new servers. old use MaxPlayers, which has to be byte typed. MaxPlayersInt is available on new servers to allow int typed MaxPlayer values.
                // added to server 5.0.19.xyz / 6.0.19.xyz respectively
                byte maxPlayersAsByte = roomOptions.MaxPlayers <= byte.MaxValue ? (byte)roomOptions.MaxPlayers : (byte)0;

                gameProperties[GamePropertyKey.MaxPlayers] = maxPlayersAsByte;
                gameProperties[GamePropertyKey.MaxPlayersInt] = roomOptions.MaxPlayers;
            }

            if (!usePropertiesKey)
            {
                op[ParameterCode.GameProperties] = gameProperties;  // typically, the key for game props is 248
            }
            else
            {
                op[ParameterCode.Properties] = gameProperties;      // when an op uses 248 as filter, the "create room" props can be set as 251
            }


            int flags = 0;  // a new way to send the room args as bitwise-flags

            if (roomOptions.CleanupCacheOnLeave)
            {
                op[ParameterCode.CleanupCacheOnLeave] = true;	                // this defines the server's room settings and logic
                flags = flags | (int)RoomOptionBit.DeleteCacheOnLeave;          // this defines the server's room settings and logic (for servers that support flags)
            }
            else
            {
                op[ParameterCode.CleanupCacheOnLeave] = false;	                // this defines the server's room settings and logic
                gameProperties[GamePropertyKey.CleanupCacheOnLeave] = false;    // this is only informational for the clients which join
            }

            #if SERVERSDK
            op[ParameterCode.CheckUserOnJoin] = roomOptions.CheckUserOnJoin;
            if (roomOptions.CheckUserOnJoin)
            {
                flags = flags | (int) RoomOptionBit.CheckUserOnJoin;
            }
            #else
            // in PUN v1.88 and PUN 2, CheckUserOnJoin is set by default:
            flags = flags | (int) RoomOptionBit.CheckUserOnJoin;
            op[ParameterCode.CheckUserOnJoin] = true;
            #endif

            if (roomOptions.PlayerTtl > 0 || roomOptions.PlayerTtl == -1)
            {
                op[ParameterCode.PlayerTTL] = roomOptions.PlayerTtl;    // TURNBASED
            }

            if (roomOptions.EmptyRoomTtl > 0)
            {
                op[ParameterCode.EmptyRoomTTL] = roomOptions.EmptyRoomTtl;   //TURNBASED
            }

            if (roomOptions.SuppressRoomEvents)
            {
                flags = flags | (int)RoomOptionBit.SuppressRoomEvents;
                op[ParameterCode.SuppressRoomEvents] = true;
            }
            if (roomOptions.SuppressPlayerInfo)
            {
                flags = flags | (int)RoomOptionBit.SuppressPlayerInfo;
            }

            if (roomOptions.Plugins != null)
            {
                op[ParameterCode.Plugins] = roomOptions.Plugins;
            }
            if (roomOptions.PublishUserId)
            {
                flags = flags | (int)RoomOptionBit.PublishUserId;
                op[ParameterCode.PublishUserId] = true;
            }
            if (roomOptions.DeleteNullProperties)
            {
                flags = flags | (int)RoomOptionBit.DeleteNullProps; // this is only settable as flag
            }
            if (roomOptions.BroadcastPropsChangeToAll)
            {
                flags = flags | (int)RoomOptionBit.BroadcastPropsChangeToAll; // this is only settable as flag
            }

            op[ParameterCode.RoomOptionFlags] = flags;
        }


        /// <summary>
        /// Joins a random room that matches the filter. Will callback: OnJoinedRoom or OnJoinRandomFailed.
        /// </summary>
        /// <remarks>
        /// Used for random matchmaking. You can join any room or one with specific properties defined in joinRandomRoomArgs.
        ///
        /// You can use expectedCustomRoomProperties and expectedMaxPlayers as filters for accepting rooms.
        /// If you set expectedCustomRoomProperties, a room must have the exact same key values set at Custom Properties.
        /// You need to define which Custom Room Properties will be available for matchmaking when you create a room.
        /// See: OpCreateRoom(string roomName, RoomOptions roomOptions, TypedLobby lobby)
        ///
        /// This operation fails if no rooms are fitting or available (all full, closed or not visible).
        /// It may also fail when actually joining the room which was found. Rooms may close, become full or empty anytime.
        ///
        /// This method can only be called while the client is connected to a Master Server so you should
        /// implement the callback OnConnectedToMaster.
        /// Check the return value to make sure the operation will be called on the server.
        /// Note: There will be no callbacks if this method returned false.
        ///
        ///
        /// This client's State is set to ClientState.Joining immediately, when the operation could
        /// be called. In the background, the client will switch servers and call various related operations.
        ///
        /// When you're in the room, this client's State will become ClientState.Joined.
        ///
        /// The lobby is only left when the client leaves the Master Server to enter a room on a Game Server
        /// (InLobby becomes false). An op that fails on the Master Server keeps the client in the lobby.
        /// The lobby is never re-joined automatically: call OpJoinLobby again if needed, e.g. from
        /// OnJoinRoomFailed / OnCreateRoomFailed / OnJoinRandomFailed, which get called when the client is
        /// back on the Master Server.
        ///
        ///
        /// When entering a room, this client's Player Custom Properties will be sent to the room.
        /// Use LocalPlayer.SetCustomProperties to set them, even while not yet in the room.
        /// Note that the player properties will be cached locally and are not wiped when leaving a room.
        ///
        /// More about matchmaking:
        /// https://doc.photonengine.com/en-us/realtime/current/reference/matchmaking-and-lobby
        ///
        /// You can define an array of expectedUsers, to block player slots in the room for these users.
        /// The corresponding feature in Photon is called "Slot Reservation" and can be found in the doc pages.
        /// </remarks>
        /// <param name="joinRandomRoomArgs">Optional definition of properties to filter rooms in random matchmaking.</param>
        /// <returns>If the operation could be sent currently (requires connection to Master Server).</returns>
        public bool OpJoinRandomRoom(JoinRandomRoomArgs joinRandomRoomArgs = null)
        {
            if (!this.CheckIfOpCanBeSent(OperationCode.JoinRandomGame, this.Server, "JoinRandomGame"))
            {
                return false;
            }
            if (joinRandomRoomArgs == null)
            {
                joinRandomRoomArgs = new JoinRandomRoomArgs();
            }
            if (!joinRandomRoomArgs.ExpectedCustomRoomProperties.CustomPropKeyTypesValid(true))
            {
                Log.Error("OpJoinRandomRoom() expected properties must use key type of string or int.", this.LogLevel, this.LogPrefix);
                return false;
            }

            Log.Info($"OpJoinRandomRoom() {this.GetMatchmakingHash(joinRandomRoomArgs.Lobby)}", this.LogLevel, this.LogPrefix);


            PhotonHashtable expectedRoomProperties = new PhotonHashtable();
            expectedRoomProperties.MergeValidCustomProperties(joinRandomRoomArgs.ExpectedCustomRoomProperties);

            if (joinRandomRoomArgs.ExpectedMaxPlayers > 0)
            {
                // the following code is for compatibility with old and new servers. old use MaxPlayers, which has to be byte typed. MaxPlayersInt is available on new servers to allow int typed MaxPlayer values.
                // added to server 5.0.19.xyz / 6.0.19.xyz respectively
                byte maxPlayersAsByte = joinRandomRoomArgs.ExpectedMaxPlayers <= byte.MaxValue ? (byte)joinRandomRoomArgs.ExpectedMaxPlayers : (byte)0;

                expectedRoomProperties[GamePropertyKey.MaxPlayers] = maxPlayersAsByte;
                if (joinRandomRoomArgs.ExpectedMaxPlayers > byte.MaxValue)
                {
                    expectedRoomProperties[GamePropertyKey.MaxPlayersInt] = joinRandomRoomArgs.ExpectedMaxPlayers;
                }
            }

            ParameterDictionary opParameters = this.paramDictionaryPool.Acquire();
            SendOptions sendOptions = new SendOptions() { Reliability = true };
            if (expectedRoomProperties.Count > 0)
            {
                opParameters[ParameterCode.GameProperties] = expectedRoomProperties;
            }

            if (joinRandomRoomArgs.MatchingType != MatchmakingMode.FillRoom)
            {
                opParameters[ParameterCode.MatchMakingType] = (byte)joinRandomRoomArgs.MatchingType;
            }

            if (joinRandomRoomArgs.Lobby != null && !joinRandomRoomArgs.Lobby.IsDefault)
            {
                opParameters[ParameterCode.LobbyName] = joinRandomRoomArgs.Lobby.Name;
                opParameters[ParameterCode.LobbyType] = (byte)joinRandomRoomArgs.Lobby.Type;
            }

            if (!string.IsNullOrEmpty(joinRandomRoomArgs.SqlLobbyFilter))
            {
                opParameters[ParameterCode.Data] = joinRandomRoomArgs.SqlLobbyFilter;
            }

            if (joinRandomRoomArgs.ExpectedUsers != null && joinRandomRoomArgs.ExpectedUsers.Length > 0)
            {
                opParameters[ParameterCode.Add] = joinRandomRoomArgs.ExpectedUsers;
                sendOptions.Encrypt = true;
            }

            if (joinRandomRoomArgs.Ticket != null)
            {
                opParameters[ParameterCode.Ticket] = joinRandomRoomArgs.Ticket;
            }

            opParameters[ParameterCode.AllowRepeats] = true; // enables temporary queueing for low ccu matchmaking situations


            //this.Listener.DebugReturn(LogLevel.Info, "OpJoinRandomRoom: " + SupportClass.DictionaryToString(opParameters));
            bool sending = this.RealtimePeer.SendOperation(OperationCode.JoinRandomGame, opParameters, sendOptions);
            this.paramDictionaryPool.Release(opParameters);

            if (sending)
            {
                this.State = ClientState.Joining;
                this.lastJoinType = JoinType.JoinRandomRoom;

                this.enterRoomArgumentsCache = new EnterRoomArgs();
                this.enterRoomArgumentsCache.Lobby = this.CurrentLobby != null && !this.CurrentLobby.IsDefault && joinRandomRoomArgs.Lobby == null ? this.CurrentLobby : joinRandomRoomArgs.Lobby;
                this.enterRoomArgumentsCache.ExpectedUsers = joinRandomRoomArgs.ExpectedUsers;
                if (joinRandomRoomArgs.Ticket != null)
                {
                    this.enterRoomArgumentsCache.Ticket = joinRandomRoomArgs.Ticket;
                }
            }

            return sending;
        }


        /// <summary>
        /// Attempts to join a room that matches the specified filter and creates a room if none found.
        /// </summary>
        /// <remarks>
        /// This operation is a combination of filter-based random matchmaking with the option to create a new room,
        /// if no fitting room exists.
        /// The benefit of that is that the room creation is done by the same operation and the room can be found
        /// by the very next client, looking for similar rooms.
        ///
        /// There are separate parameters for joining and creating a room.
        ///
        /// Tickets: Both parameter types have a Ticket value. It is enough to set the joinRandomRoomArgs.Ticket.
        /// The createRoomArgs.Ticket will not be used.
        ///
        /// This method can only be called while connected to a Master Server.
        /// This client's State is set to ClientState.Joining immediately.
        ///
        /// Either IMatchmakingCallbacks.OnJoinedRoom or IMatchmakingCallbacks.OnCreatedRoom get called.
        ///
        /// The lobby is only left when the client leaves the Master Server to enter a room on a Game Server
        /// (InLobby becomes false). An op that fails on the Master Server keeps the client in the lobby.
        /// The lobby is never re-joined automatically: call OpJoinLobby again if needed, e.g. from
        /// OnJoinRoomFailed / OnCreateRoomFailed / OnJoinRandomFailed, which get called when the client is
        /// back on the Master Server.
        ///
        /// More about matchmaking:
        /// https://doc.photonengine.com/en-us/realtime/current/reference/matchmaking-and-lobby
        ///
        /// Check the return value to make sure the operation will be called on the server.
        /// Note: There will be no callbacks if this method returned false.
        /// </remarks>
        /// <returns>If the operation will be sent (requires connection to Master Server).</returns>
        public bool OpJoinRandomOrCreateRoom(JoinRandomRoomArgs joinRandomRoomArgs = null, EnterRoomArgs createRoomArgs = null)
        {
            if (!this.CheckIfOpCanBeSent(OperationCode.JoinRandomGame, this.Server, "OpJoinRandomOrCreateRoom"))
            {
                return false;
            }
            if (joinRandomRoomArgs == null)
            {
                joinRandomRoomArgs = new JoinRandomRoomArgs();
            }
            if (createRoomArgs == null)
            {
                createRoomArgs = new EnterRoomArgs();
            }
            if (!joinRandomRoomArgs.ExpectedCustomRoomProperties.CustomPropKeyTypesValid(true))
            {
                Log.Error("OpJoinRandomOrCreateRoom() expected properties must use key type of string or int.", this.LogLevel, this.LogPrefix);
                return false;
            }


            Log.Info($"OpJoinRandomOrCreateRoom() {this.GetMatchmakingHash(joinRandomRoomArgs.Lobby)}", this.LogLevel, this.LogPrefix);



            createRoomArgs.JoinMode = JoinMode.CreateIfNotExists;


            // join random room parameters:

            PhotonHashtable expectedRoomProperties = new PhotonHashtable();
            expectedRoomProperties.MergeValidCustomProperties(joinRandomRoomArgs.ExpectedCustomRoomProperties);

            if (joinRandomRoomArgs.ExpectedMaxPlayers > 0)
            {
                // the following code is for compatibility with old and new servers. old use MaxPlayers, which has to be byte typed. MaxPlayersInt is available on new servers to allow int typed MaxPlayer values.
                // added to server 5.0.19.xyz / 6.0.19.xyz respectively
                byte maxPlayersAsByte = joinRandomRoomArgs.ExpectedMaxPlayers <= byte.MaxValue ? (byte)joinRandomRoomArgs.ExpectedMaxPlayers : (byte)0;

                expectedRoomProperties[GamePropertyKey.MaxPlayers] = maxPlayersAsByte;
                if (joinRandomRoomArgs.ExpectedMaxPlayers > byte.MaxValue)
                {
                    expectedRoomProperties[GamePropertyKey.MaxPlayersInt] = joinRandomRoomArgs.ExpectedMaxPlayers;
                }
            }

            ParameterDictionary opParameters = this.paramDictionaryPool.Acquire();
            SendOptions sendOptions = new SendOptions() { Reliability = true };
            if (expectedRoomProperties.Count > 0)
            {
                opParameters[ParameterCode.GameProperties] = expectedRoomProperties; // used as filter. below, RoomOptionsToOpParameters has usePropertiesKey = true
            }

            if (joinRandomRoomArgs.MatchingType != MatchmakingMode.FillRoom)
            {
                opParameters[ParameterCode.MatchMakingType] = (byte)joinRandomRoomArgs.MatchingType;
            }

            if (joinRandomRoomArgs.Lobby != null && !joinRandomRoomArgs.Lobby.IsDefault)
            {
                opParameters[ParameterCode.LobbyName] = joinRandomRoomArgs.Lobby.Name;
                opParameters[ParameterCode.LobbyType] = (byte)joinRandomRoomArgs.Lobby.Type;
            }

            if (!string.IsNullOrEmpty(joinRandomRoomArgs.SqlLobbyFilter))
            {
                opParameters[ParameterCode.Data] = joinRandomRoomArgs.SqlLobbyFilter;
            }

            if (joinRandomRoomArgs.ExpectedUsers != null && joinRandomRoomArgs.ExpectedUsers.Length > 0)
            {
                opParameters[ParameterCode.Add] = joinRandomRoomArgs.ExpectedUsers;
                sendOptions.Encrypt = true;
            }

            if (joinRandomRoomArgs.Ticket != null)
            {
                opParameters[ParameterCode.Ticket] = joinRandomRoomArgs.Ticket;
            }


            // parameters for creating a room if needed ("or create" part of the operation)
            // partial copy of OpCreateRoom

            opParameters[ParameterCode.JoinMode] = (byte)JoinMode.CreateIfNotExists;
            opParameters[ParameterCode.AllowRepeats] = true;    // enables temporary queueing for low ccu matchmaking situations


            if (!string.IsNullOrEmpty(createRoomArgs.RoomName))
            {
                opParameters[ParameterCode.RoomName] = createRoomArgs.RoomName;
            }


            //Log.Info("OpJoinRandomOrCreateRoom: " + SupportClass.DictionaryToString(opParameters, false), this.LogLevel, this.LogPrefix);
            bool sending = this.RealtimePeer.SendOperation(OperationCode.JoinRandomGame, opParameters, sendOptions);
            this.paramDictionaryPool.Release(opParameters);

            if (sending)
            {
                this.State = ClientState.Joining;
                this.lastJoinType = JoinType.JoinRandomOrCreateRoom;

                this.enterRoomArgumentsCache = EnterRoomArgs.ShallowCopyToNewArgs(createRoomArgs);
                this.enterRoomArgumentsCache.Lobby = this.CurrentLobby != null && !this.CurrentLobby.IsDefault && joinRandomRoomArgs.Lobby == null ? this.CurrentLobby : joinRandomRoomArgs.Lobby;
                this.enterRoomArgumentsCache.ExpectedUsers = joinRandomRoomArgs.ExpectedUsers;
                if (joinRandomRoomArgs.Ticket != null)
                {
                    this.enterRoomArgumentsCache.Ticket = joinRandomRoomArgs.Ticket;
                }
            }
            return sending;
        }


        /// <summary>
        /// Creates a new room. Will callback: OnCreatedRoom and OnJoinedRoom or OnCreateRoomFailed.
        /// </summary>
        /// <remarks>
        /// When successful, the client will enter the specified room and callback both OnCreatedRoom and OnJoinedRoom.
        /// In all error cases, OnCreateRoomFailed gets called.
        ///
        /// Creating a room will fail if the room name is already in use or when the RoomOptions clashing
        /// with one another. Check the EnterRoomArgs reference for the various room creation args.
        ///
        ///
        /// This method can only be called while the client is connected to a Master Server so you should
        /// implement the callback OnConnectedToMaster.
        /// Check the return value to make sure the operation will be called on the server.
        /// Note: There will be no callbacks if this method returned false.
        ///
        ///
        /// When you're in the room, this client's State will become ClientState.Joined.
        ///
        /// The lobby is only left when the client leaves the Master Server to enter a room on a Game Server
        /// (InLobby becomes false). An op that fails on the Master Server keeps the client in the lobby.
        /// The lobby is never re-joined automatically: call OpJoinLobby again if needed, e.g. from
        /// OnJoinRoomFailed / OnCreateRoomFailed / OnJoinRandomFailed, which get called when the client is
        /// back on the Master Server.
        ///
        ///
        /// When entering a room, this client's Player Custom Properties will be sent to the room.
        /// Use LocalPlayer.SetCustomProperties to set them, even while not yet in the room.
        /// Note that the player properties will be cached locally and are not wiped when leaving a room.
        ///
        /// You can define an array of expectedUsers, to block player slots in the room for these users.
        /// The corresponding feature in Photon is called "Slot Reservation" and can be found in the doc pages.
        /// </remarks>
        /// <param name="enterRoomArgs">Definition of properties for the room to create.</param>
        /// <returns>If the operation could be sent currently (requires connection to Master Server).</returns>
        public bool OpCreateRoom(EnterRoomArgs enterRoomArgs)
        {
            if (!this.CheckIfOpCanBeSent(OperationCode.CreateGame, this.Server, "CreateGame"))
            {
                return false;
            }
            if (enterRoomArgs == null)
            {
                Log.Error("OpCreateRoom() failed. Parameter enterRoomArgs can not be null.", this.LogLevel, this.LogPrefix);
                return false;
            }

            bool onGameServer = this.Server == ServerConnection.GameServer;
            enterRoomArgs.OnGameServer = onGameServer;
            if (!onGameServer)
            {
                this.enterRoomArgumentsCache = enterRoomArgs;
                this.enterRoomArgumentsCache.Lobby = this.CurrentLobby != null && !this.CurrentLobby.IsDefault && enterRoomArgs.Lobby == null ? this.CurrentLobby : enterRoomArgs.Lobby;
            }

            Log.Info($"OpCreateRoom() {this.GetMatchmakingHash(enterRoomArgs.Lobby)}", this.LogLevel, this.LogPrefix);
            bool sending = this.OpCreateRoomIntern(enterRoomArgs);
            if (sending)
            {
                this.lastJoinType = JoinType.CreateRoom;
                this.State = ClientState.Joining;
            }
            return sending;
        }


        /// <summary>
        /// Joins a specific room by name and creates it on demand. Will callback: OnJoinedRoom or OnJoinRoomFailed.
        /// </summary>
        /// <remarks>
        /// Useful when players make up a room name to meet in:
        /// All involved clients call the same method and whoever is first, also creates the room.
        ///
        /// When successful, the client will enter the specified room.
        /// The client which creates the room, will callback both OnCreatedRoom and OnJoinedRoom.
        /// Clients that join an existing room will only callback OnJoinedRoom.
        /// In all error cases, OnJoinRoomFailed gets called.
        ///
        /// Joining a room will fail, if the room is full, closed or when the user
        /// already is present in the room (checked by userId).
        ///
        /// To return to a room, use OpRejoinRoom.
        ///
        /// This method can only be called while the client is connected to a Master Server so you should
        /// implement the callback OnConnectedToMaster.
        /// Check the return value to make sure the operation will be called on the server.
        /// Note: There will be no callbacks if this method returned false.
        ///
        /// This client's State is set to ClientState.Joining immediately, when the operation could
        /// be called. In the background, the client will switch servers and call various related operations.
        ///
        /// When you're in the room, this client's State will become ClientState.Joined.
        ///
        /// The lobby is only left when the client leaves the Master Server to enter a room on a Game Server
        /// (InLobby becomes false). An op that fails on the Master Server keeps the client in the lobby.
        /// The lobby is never re-joined automatically: call OpJoinLobby again if needed, e.g. from
        /// OnJoinRoomFailed / OnCreateRoomFailed / OnJoinRandomFailed, which get called when the client is
        /// back on the Master Server.
        ///
        ///
        /// If you set room properties in roomOptions, they get ignored when the room is existing already.
        /// This avoids changing the room properties by late joining players.
        ///
        /// When entering a room, this client's Player Custom Properties will be sent to the room.
        /// Use LocalPlayer.SetCustomProperties to set them, even while not yet in the room.
        /// Note that the player properties will be cached locally and are not wiped when leaving a room.
        ///
        /// You can define an array of expectedUsers, to block player slots in the room for these users.
        /// The corresponding feature in Photon is called "Slot Reservation" and can be found in the doc pages.
        /// </remarks>
        /// <param name="enterRoomArgs">Definition of properties for the room to create or join.</param>
        /// <returns>If the operation could be sent currently (requires connection to Master Server).</returns>
        public bool OpJoinOrCreateRoom(EnterRoomArgs enterRoomArgs)
        {
            if (!this.CheckIfOpCanBeSent(OperationCode.JoinGame, this.Server, "JoinOrCreateRoom"))
            {
                return false;
            }
            if (enterRoomArgs == null)
            {
                Log.Error("OpJoinOrCreateRoom() failed. Parameter enterRoomArgs can not be null.", this.LogLevel, this.LogPrefix);
                return false;
            }

            bool onGameServer = this.Server == ServerConnection.GameServer;
            enterRoomArgs.JoinMode = JoinMode.CreateIfNotExists;
            enterRoomArgs.OnGameServer = onGameServer;
            if (!onGameServer)
            {
                Log.Info($"OpJoinOrCreateRoom({enterRoomArgs.RoomName}) {this.GetMatchmakingHash(enterRoomArgs.Lobby)}", this.LogLevel, this.LogPrefix);
                this.enterRoomArgumentsCache = enterRoomArgs;
                this.enterRoomArgumentsCache.Lobby = this.CurrentLobby != null && !this.CurrentLobby.IsDefault && enterRoomArgs.Lobby == null ? this.CurrentLobby : enterRoomArgs.Lobby;
                if (enterRoomArgs.Ticket != null)
                {
                    this.enterRoomArgumentsCache.Ticket = enterRoomArgs.Ticket;
                }
            }

            bool sending = this.OpJoinRoomIntern(enterRoomArgs);
            if (sending)
            {
                this.lastJoinType = JoinType.JoinOrCreateRoom;
                this.State = ClientState.Joining;
            }
            return sending;
        }


        /// <summary>
        /// Joins a room by name. Will callback: OnJoinedRoom or OnJoinRoomFailed.
        /// </summary>
        /// <remarks>
        /// Useful when using lobbies or when players follow friends or invite each other.
        ///
        /// When successful, the client will enter the specified room and callback via OnJoinedRoom.
        /// In all error cases, OnJoinRoomFailed gets called.
        ///
        /// Joining a room will fail if the room is full, closed, not existing or when the user
        /// already is present in the room (checked by userId).
        ///
        /// To return to a room, use OpRejoinRoom.
        /// When players invite each other and it's unclear who's first to respond, use OpJoinOrCreateRoom instead.
        ///
        /// This method can only be called while the client is connected to a Master Server so you should
        /// implement the callback OnConnectedToMaster.
        /// Check the return value to make sure the operation will be called on the server.
        /// Note: There will be no callbacks if this method returned false.
        ///
        /// A room's name has to be unique (per region, appid and gameversion).
        /// When your title uses a global matchmaking or invitations (e.g. an external solution),
        /// keep regions and the game versions in mind to join a room.
        ///
        ///
        /// This client's State is set to ClientState.Joining immediately, when the operation could
        /// be called. In the background, the client will switch servers and call various related operations.
        ///
        /// When you're in the room, this client's State will become ClientState.Joined.
        ///
        /// The lobby is only left when the client leaves the Master Server to enter a room on a Game Server
        /// (InLobby becomes false). An op that fails on the Master Server keeps the client in the lobby.
        /// The lobby is never re-joined automatically: call OpJoinLobby again if needed, e.g. from
        /// OnJoinRoomFailed / OnCreateRoomFailed / OnJoinRandomFailed, which get called when the client is
        /// back on the Master Server.
        ///
        ///
        /// When entering a room, this client's Player Custom Properties will be sent to the room.
        /// Use LocalPlayer.SetCustomProperties to set them, even while not yet in the room.
        /// Note that the player properties will be cached locally and are not wiped when leaving a room.
        ///
        /// You can define an array of expectedUsers, to reserve player slots in the room for friends or party members.
        /// The corresponding feature in Photon is called "Slot Reservation" and can be found in the doc pages.
        /// </remarks>
        /// <param name="enterRoomArgs">Definition of properties for the room to join.</param>
        /// <returns>If the operation could be sent currently (requires connection to Master Server).</returns>
        public bool OpJoinRoom(EnterRoomArgs enterRoomArgs)
        {
            if (!this.CheckIfOpCanBeSent(OperationCode.JoinGame, this.Server, "JoinRoom"))
            {
                return false;
            }
            if (enterRoomArgs == null)
            {
                Log.Error("OpJoinRoom() failed. Parameter enterRoomArgs can not be null.", this.LogLevel, this.LogPrefix);
                return false;
            }

            bool onGameServer = this.Server == ServerConnection.GameServer;
            enterRoomArgs.OnGameServer = onGameServer;
            if (!onGameServer)
            {
                this.enterRoomArgumentsCache = enterRoomArgs;
                this.enterRoomArgumentsCache.Lobby = null;
            }

            Log.Info($"OpJoinRoom() {this.GetMatchmakingHash(null)}", this.LogLevel, this.LogPrefix);
            bool sending = this.OpJoinRoomIntern(enterRoomArgs);
            if (sending)
            {
                this.lastJoinType = enterRoomArgs.JoinMode == JoinMode.CreateIfNotExists ? JoinType.JoinOrCreateRoom : JoinType.JoinRoom;
                this.State = ClientState.Joining;
            }
            return sending;
        }


        /// <summary>
        /// Creates a room (on either Master or Game Server).
        /// The OperationResponse depends on the server the peer is connected to:
        /// Master will return a Game Server to connect to.
        /// Game Server will return the joined Room's data.
        /// This is an async request which triggers a OnOperationResponse() call.
        /// </summary>
        /// <remarks>
        /// If the room is already existing, the OperationResponse will have a returnCode of ErrorCode.GameAlreadyExists.
        /// </remarks>
        private bool OpCreateRoomIntern(EnterRoomArgs opArgs)
        {
            if (opArgs == null)
            {
                Log.Error("OpCreateRoom() failed. Parameter opArgs must be non null.", this.LogLevel, this.LogPrefix);
                return false;
            }

            if (opArgs.RoomOptions == null)
            {
                opArgs.RoomOptions = new RoomOptions();
            }

            if (!opArgs.RoomOptions.CustomRoomProperties.CustomPropKeyTypesValid(true))
            {
                Log.Error("OpCreateRoom() failed. Custom Room Properties contains key which is not string nor int.", this.LogLevel, this.LogPrefix);
                return false;
            }

            if (!opArgs.RoomOptions.CustomRoomPropertiesForLobby.CustomPropKeyTypesValid(true))
            {
                Log.Error("OpCreateRoom() failed. RoomOptions.CustomRoomPropertiesForLobby can be null, have zero items or all items must be int or string.", this.LogLevel, this.LogPrefix);
                return false;
            }


            Log.Info("OpCreateRoom()", this.LogLevel, this.LogPrefix);


            ParameterDictionary opParameters = this.paramDictionaryPool.Acquire();
            SendOptions sendOptions = new SendOptions() { Reliability = true };

            if (!string.IsNullOrEmpty(opArgs.RoomName))
            {
                opParameters[ParameterCode.RoomName] = opArgs.RoomName;
            }
            if (opArgs.Lobby != null && !opArgs.Lobby.IsDefault)
            {
                opParameters[ParameterCode.LobbyName] = opArgs.Lobby.Name;
                opParameters[ParameterCode.LobbyType] = (byte)opArgs.Lobby.Type;
            }

            if (opArgs.ExpectedUsers != null && opArgs.ExpectedUsers.Length > 0)
            {
                opParameters[ParameterCode.Add] = opArgs.ExpectedUsers;
                sendOptions.Encrypt = true;
            }
            if (opArgs.Ticket != null)
            {
                opParameters[ParameterCode.Ticket] = opArgs.Ticket;
            }


            if (opArgs.OnGameServer)
            {
                // send player props for GS if available
                if (this.LocalPlayer != null)
                {
                    if (!string.IsNullOrEmpty(this.LocalPlayer.NickName))
                    {
                        if (this.LocalPlayer.CustomProperties == null)
                        {
                            this.LocalPlayer.CustomProperties = new PhotonHashtable();
                        }
                        this.LocalPlayer.CustomProperties[ActorProperties.NickName] = this.LocalPlayer.NickName;
                    }

                    if (this.LocalPlayer.CustomProperties != null && this.LocalPlayer.CustomProperties.Count > 0)
                    {
                        opParameters[ParameterCode.PlayerProperties] = this.LocalPlayer.CustomProperties;
                    }
                }
                // ask GS to broadcast actor properties
                opParameters[ParameterCode.Broadcast] = true;

                // write the room properties / options
                this.RoomOptionsToOpParameters(opParameters, opArgs.RoomOptions);
            }


            //this.Listener.DebugReturn(LogLevel.Info, "OpCreateRoom: " + SupportClass.DictionaryToString(op));
            bool sending = this.RealtimePeer.SendOperation(OperationCode.CreateGame, opParameters, sendOptions);
            this.paramDictionaryPool.Release(opParameters);

            return sending;
        }


        /// <summary>
        /// Joins a room by name or creates new room if room with given name not exists.
        /// The OperationResponse depends on the server the peer is connected to:
        /// Master will return a Game Server to connect to.
        /// Game Server will return the joined Room's data.
        /// This is an async request which triggers a OnOperationResponse() call.
        /// </summary>
        /// <remarks>
        /// If the room is not existing (anymore), the OperationResponse will have a returnCode of ErrorCode.GameDoesNotExist.
        /// Other possible ErrorCodes are: GameClosed, GameFull.
        /// </remarks>
        /// <returns>If the operation could be sent (requires connection).</returns>
        private bool OpJoinRoomIntern(EnterRoomArgs opArgs)
        {
            if (opArgs == null)
            {
                Log.Error("OpJoinRoom() failed. Parameter opArgs must be non null.", this.LogLevel, this.LogPrefix);
                return false;
            }

            //Log.Info("OpJoinRoom()", this.LogLevel, this.LogPrefix);


            ParameterDictionary opParameters = this.paramDictionaryPool.Acquire();
            SendOptions sendOptions = new SendOptions() { Reliability = true };
            if (!string.IsNullOrEmpty(opArgs.RoomName))
            {
                opParameters[ParameterCode.RoomName] = opArgs.RoomName;
            }

            if (opArgs.JoinMode == JoinMode.CreateIfNotExists)
            {
                opParameters[ParameterCode.JoinMode] = (byte)JoinMode.CreateIfNotExists;
                if (opArgs.Lobby != null && !opArgs.Lobby.IsDefault)
                {
                    opParameters[ParameterCode.LobbyName] = opArgs.Lobby.Name;
                    opParameters[ParameterCode.LobbyType] = (byte)opArgs.Lobby.Type;
                }
            }
            else if (opArgs.JoinMode == JoinMode.RejoinOnly)
            {
                opParameters[ParameterCode.JoinMode] = (byte)JoinMode.RejoinOnly; // changed from JoinMode.JoinOrRejoin
            }

            if (opArgs.ExpectedUsers != null && opArgs.ExpectedUsers.Length > 0)
            {
                opParameters[ParameterCode.Add] = opArgs.ExpectedUsers;
                sendOptions.Encrypt = true;
            }
            if (opArgs.Ticket != null)
            {
                opParameters[ParameterCode.Ticket] = opArgs.Ticket;
            }

            if (opArgs.OnGameServer)
            {
                // send no player properties when rejoining!
                if (this.LocalPlayer != null && opArgs.JoinMode != JoinMode.RejoinOnly)
                {
                    if (!string.IsNullOrEmpty(this.LocalPlayer.NickName))
                    {
                        if (this.LocalPlayer.CustomProperties == null)
                        {
                            this.LocalPlayer.CustomProperties = new PhotonHashtable();
                        }
                        this.LocalPlayer.CustomProperties[ActorProperties.NickName] = this.LocalPlayer.NickName;
                    }

                    if (this.LocalPlayer.CustomProperties != null && this.LocalPlayer.CustomProperties.Count > 0)
                    {
                        opParameters[ParameterCode.PlayerProperties] = this.LocalPlayer.CustomProperties;
                    }
                }
                // ask GS to broadcast actor properties
                opParameters[ParameterCode.Broadcast] = true;

                // write the room properties / options
                this.RoomOptionsToOpParameters(opParameters, opArgs.RoomOptions);
            }

            //Log.Info("OpJoinRoomIntern: " + SupportClass.DictionaryToString(opParameters), this.LogLevel, this.LogPrefix);
            bool sending = this.RealtimePeer.SendOperation(OperationCode.JoinGame, opParameters, sendOptions);
            this.paramDictionaryPool.Release(opParameters);

            return sending;
        }


        /// <summary>
        /// Leaves the current room, optionally telling the server that the user is just becoming inactive. Will callback: OnLeftRoom.
        /// </summary>
        ///
        /// <remarks>
        /// OpLeaveRoom skips execution when the room is null or the server is not GameServer or the client is disconnecting from GS already.
        /// OpLeaveRoom returns false in those cases and won't change the state, so check return of this method.
        ///
        /// In some cases, this method will skip the OpLeave call and just call Disconnect(),
        /// which not only leaves the room but also the server. Disconnect also triggers a leave and so that workflow is quicker.
        /// </remarks>
        /// <param name="becomeInactive">If true, this player becomes inactive in the game and can return later (if PlayerTTL of the room is != 0).</param>
        /// <returns>If the current room could be left (impossible while not in a room).</returns>
        public virtual bool OpLeaveRoom(bool becomeInactive)
        {
            if (!this.CheckIfOpCanBeSent(OperationCode.Leave, this.Server, "LeaveRoom"))
            {
                return false;
            }

            Log.Info(string.Format("OpLeaveRoom({0})", becomeInactive ? "inactive=true" : ""), this.LogLevel, this.LogPrefix);

            ParameterDictionary opParameters = this.paramDictionaryPool.Acquire();
            if (becomeInactive)
            {
                opParameters[ParameterCode.IsInactive] = true;
            }

            bool sending = this.RealtimePeer.SendOperation(OperationCode.Leave, opParameters, SendOptions.SendReliable);
            this.paramDictionaryPool.Release(opParameters);

            if (sending)
            {
                this.State = ClientState.Leaving;
                this.GameServerAddress = String.Empty;
                this.enterRoomArgumentsCache = null;
            }

            return sending;
        }


        /// <summary>
        /// Rejoins a room by roomName (using the userID internally to return).  Will callback: OnJoinedRoom or OnJoinRoomFailed.
        /// </summary>
        /// <remarks>
        /// Used to return to a room, before this user was removed from the players list.
        /// Internally, the userID will be checked by the server, to make sure this user is in the room (active or inactive).
        ///
        /// In contrast to join, this operation never adds a players to a room. It will attempt to retake an existing
        /// spot in the playerlist or fail. This makes sure the client does not accidentally join a room when the
        /// game logic meant to re-activate an existing actor in an existing room.
        ///
        /// This method will fail on the server, when the room does not exist, can't be loaded (persistent rooms) or
        /// when the userId is not in the player list of this room. This will lead to a callback OnJoinRoomFailed.
        ///
        /// The lobby is only left when the client leaves the Master Server to enter a room on a Game Server
        /// (InLobby becomes false). An op that fails on the Master Server keeps the client in the lobby.
        /// The lobby is never re-joined automatically: call OpJoinLobby again if needed, e.g. from
        /// OnJoinRoomFailed / OnCreateRoomFailed / OnJoinRandomFailed, which get called when the client is
        /// back on the Master Server.
        ///
        /// Rejoining room will not send any player properties. Instead client will receive up-to-date ones from server.
        /// If you want to set new player properties, do it once rejoined.
        ///
        /// Tickets: If the server requires use of Tickets or if the room was entered with a Ticket initially,
        /// you will have to provide a fitting ticket. Ticket have an internal expiry date time, so they
        /// may become unusable for a rejoin.
        /// </remarks>
        /// <param name="roomName">Name of the room to rejoin. The same name must have been used when this client originally entered the room.</param>
        /// <param name="ticket">Optional matchmaking ticket. Required if the original join used a ticket or the server enforces tickets; otherwise leave null.</param>
        /// <returns>True if the rejoin op was queued. The actual rejoin result arrives via OnJoinedRoom or OnJoinRoomFailed.</returns>
        public bool OpRejoinRoom(string roomName, object ticket = null)
        {
            if (!this.CheckIfOpCanBeSent(OperationCode.JoinGame, this.Server, "RejoinRoom"))
            {
                return false;
            }

            Log.Info(string.Format("OpRejoinRoom({0})", roomName), this.LogLevel, this.LogPrefix);


            bool onGameServer = this.Server == ServerConnection.GameServer;

            EnterRoomArgs opArgs = new EnterRoomArgs();
            opArgs.RoomName = roomName;
            opArgs.OnGameServer = onGameServer;
            opArgs.JoinMode = JoinMode.RejoinOnly;
            opArgs.Ticket = ticket;
            this.enterRoomArgumentsCache = opArgs;

            bool sending = this.OpJoinRoomIntern(opArgs);
            if (sending)
            {
                this.lastJoinType = JoinType.JoinRoom;
                this.State = ClientState.Joining;
            }
            return sending;
        }


        ///  <summary>
        ///  Updates and synchronizes a Player's Custom Properties. Optionally, expectedProperties can be provided as condition.
        ///  </summary>
        ///  <remarks>
        ///  Custom Properties are a set of string keys and arbitrary values which is synchronized
        ///  for the players in a Room. They are available when the client enters the room, as
        ///  they are in the response of OpJoin and OpCreate.
        ///
        ///  Custom Properties either relate to the (current) Room or a Player (in that Room).
        ///
        ///  Both classes locally cache the current key/values and make them available as
        ///  property: CustomProperties. This is provided only to read them.
        ///  You must use the method SetCustomProperties to set/modify them.
        ///
        ///  Any client can set any Custom Properties anytime (when in a room).
        ///  It's up to the game logic to organize how they are best used.
        ///
        ///  You should call SetCustomProperties only with key/values that are new or changed. This reduces
        ///  traffic and performance.
        ///
        ///  Unless you define some expectedProperties, setting key/values is always permitted.
        ///  In this case, the property-setting client will not receive the new values from the server but
        ///  instead update its local cache in SetCustomProperties.
        ///
        ///  If you define expectedProperties, the server will skip updates if the server property-cache
        ///  does not contain all expectedProperties with the same values.
        ///  In this case, the property-setting client will get an update from the server and update it's
        ///  cached key/values at about the same time as everyone else.
        ///
        ///  The benefit of using expectedProperties can be only one client successfully sets a key from
        ///  one known value to another.
        ///  As example: Store who owns an item in a Custom Property "ownedBy". It's 0 initally.
        ///  When multiple players reach the item, they all attempt to change "ownedBy" from 0 to their
        ///  actorNumber. If you use expectedProperties {"ownedBy", 0} as condition, the first player to
        ///  take the item will have it (and the others fail to set the ownership).
        ///
        ///  Properties get saved with the game state for Turnbased games (which use IsPersistent = true).
        ///  </remarks>
        /// <param name="actorNr">Defines which player the Custom Properties belong to. ActorID of a player.</param>
        /// <param name="propertiesToSet">PhotonHashtable of Custom Properties that changes.</param>
        /// <param name="expectedProperties">Provide some keys/values to use as condition for setting the new values. Client must be in room.</param>
        /// <returns>
        /// False if propertiesToSet is null or empty or have no keys (of allowed types).
        /// If not in a room, returns true if local player and expectedProperties are null.
        /// False if actorNr is lower than or equal to zero.
        /// Otherwise, returns if the operation could be sent to the server.
        /// </returns>
        public bool OpSetCustomPropertiesOfActor(int actorNr, PhotonHashtable propertiesToSet, PhotonHashtable expectedProperties = null)
        {
            if (!propertiesToSet.CustomPropKeyTypesValid())
            {
                Log.Error("OpSetCustomPropertiesOfActor() failed. Parameter propertiesToSet must be non-null, not empty and contain only int or string keys.", this.LogLevel, this.LogPrefix);
                return false;
            }

            if (this.CurrentRoom == null)
            {
                Log.Error("OpSetCustomPropertiesOfActor() failed because the client is not in a room. Use LocalPlayer.SetCustomProperties() to change this player's properties even while not in a room.", this.LogLevel, this.LogPrefix);
                return false;
            }

            return this.OpSetPropertiesOfActor(actorNr, propertiesToSet, expectedProperties);
        }


        /// <summary>Internally used to cache and set properties (including well known properties).</summary>
        /// <remarks>Requires being in a room (because this attempts to send an operation which will fail otherwise).</remarks>
        protected internal bool OpSetPropertiesOfActor(int actorNr, PhotonHashtable actorProperties, PhotonHashtable expectedProperties = null)
        {
            if (!this.CheckIfOpCanBeSent(OperationCode.SetProperties, this.Server, "SetProperties"))
            {
                return false;
            }
            if (actorNr <= 0 || actorProperties == null || actorProperties.Count == 0)
            {
                Log.Error("OpSetPropertiesOfActor() failed. Parameter actorProperties must be non-null and not empty.", this.LogLevel, this.LogPrefix);
                return false;
            }

            Log.Info("OpSetPropertiesOfActor()", this.LogLevel, this.LogPrefix);


            ParameterDictionary opParameters = this.paramDictionaryPool.Acquire();
            opParameters.Add(ParameterCode.Properties, actorProperties);
            opParameters.Add(ParameterCode.ActorNr, actorNr);
            opParameters.Add(ParameterCode.Broadcast, true);
            if (expectedProperties != null && expectedProperties.Count != 0)
            {
                opParameters.Add(ParameterCode.ExpectedValues, expectedProperties);
            }

            bool sending = this.RealtimePeer.SendOperation(OperationCode.SetProperties, opParameters, SendOptions.SendReliable);
            this.paramDictionaryPool.Release(opParameters);


            if (sending && !this.CurrentRoom.BroadcastPropertiesChangeToAll && (expectedProperties == null || expectedProperties.Count == 0))
            {
                Player target = this.CurrentRoom.GetPlayer(actorNr);
                if (target != null)
                {
                    target.InternalCacheProperties(actorProperties);
                    this.InRoomCallbackTargets.OnPlayerPropertiesUpdate(target, actorProperties);
                }
            }
            return sending;
        }


        ///  <summary>
        ///  Updates and synchronizes this Room's Custom Properties. Optionally, expectedProperties can be provided as condition.
        ///  </summary>
        ///  <remarks>
        ///  Custom Properties are a set of string keys and arbitrary values which is synchronized
        ///  for the players in a Room. They are available when the client enters the room, as
        ///  they are in the response of OpJoin and OpCreate.
        ///
        ///  Custom Properties either relate to the (current) Room or a Player (in that Room).
        ///
        ///  Both classes locally cache the current key/values and make them available as
        ///  property: CustomProperties. This is provided only to read them.
        ///  You must use the method SetCustomProperties to set/modify them.
        ///
        ///  Any client can set any Custom Properties anytime (when in a room).
        ///  It's up to the game logic to organize how they are best used.
        ///
        ///  You should call SetCustomProperties only with key/values that are new or changed. This reduces
        ///  traffic and performance.
        ///
        ///  Unless you define some expectedProperties, setting key/values is always permitted.
        ///  In this case, the property-setting client will not receive the new values from the server but
        ///  instead update its local cache in SetCustomProperties.
        ///
        ///  If you define expectedProperties, the server will skip updates if the server property-cache
        ///  does not contain all expectedProperties with the same values.
        ///  In this case, the property-setting client will get an update from the server and update it's
        ///  cached key/values at about the same time as everyone else.
        ///
        ///  The benefit of using expectedProperties can be only one client successfully sets a key from
        ///  one known value to another.
        ///  As example: Store who owns an item in a Custom Property "ownedBy". It's 0 initially.
        ///  When multiple players reach the item, they all attempt to change "ownedBy" from 0 to their
        ///  actorNumber. If you use expectedProperties {"ownedBy", 0} as condition, the first player to
        ///  take the item will have it (and the others fail to set the ownership).
        ///
        ///  Properties get saved with the game state for Turnbased games (which use IsPersistent = true).
        ///  </remarks>
        /// <param name="propertiesToSet">PhotonHashtable of Custom Properties to apply.</param>
        /// <param name="expectedProperties">Provide some keys/values to use as condition for setting the new values.</param>
        /// <returns>
        /// False if propertiesToSet is null or empty or have zero string keys.
        /// Otherwise, returns if the operation could be sent to the server.
        /// </returns>
        public bool OpSetCustomPropertiesOfRoom(PhotonHashtable propertiesToSet, PhotonHashtable expectedProperties = null)
        {
            if (!propertiesToSet.CustomPropKeyTypesValid())
            {
                Log.Error("OpSetCustomPropertiesOfRoom() failed. Parameter propertiesToSet must be non-null, not empty and contain only int or string keys.", this.LogLevel, this.LogPrefix);
                return false;
            }

            return this.OpSetPropertiesOfRoom(propertiesToSet, expectedProperties);
        }


        /// <summary>Internally used to set a single Well Known Property (e.g. MaxPlayers, IsVisible) of the room.</summary>
        /// <param name="propCode">Code of the Well Known Property.</param>
        /// <param name="value">Value to set (must meet typing of property.</param>
        /// <returns></returns>
        protected internal bool OpSetPropertyOfRoom(byte propCode, object value)
        {
            PhotonHashtable properties = new PhotonHashtable();
            properties[propCode] = value;
            return this.OpSetPropertiesOfRoom(properties);
        }


        /// <summary>Internally used to cache and set properties (including well known properties).</summary>
        /// <remarks>Requires being in a room (because this attempts to send an operation which will fail otherwise).</remarks>
        protected internal bool OpSetPropertiesOfRoom(PhotonHashtable gameProperties, PhotonHashtable expectedProperties = null)
        {
            if (!this.CheckIfOpCanBeSent(OperationCode.SetProperties, this.Server, "SetProperties"))
            {
                return false;
            }
            if (gameProperties == null || gameProperties.Count == 0)
            {
                Log.Error("OpSetPropertiesOfRoom() failed. Parameter gameProperties must not be null nor empty.", this.LogLevel, this.LogPrefix);
                return false;
            }

            Log.Info("OpSetPropertiesOfRoom()", this.LogLevel, this.LogPrefix);


            ParameterDictionary opParameters = this.paramDictionaryPool.Acquire();
            opParameters.Add(ParameterCode.Properties, gameProperties);
            opParameters.Add(ParameterCode.Broadcast, true);
            if (expectedProperties != null && expectedProperties.Count != 0)
            {
                opParameters.Add(ParameterCode.ExpectedValues, expectedProperties);
            }

            bool sending = this.RealtimePeer.SendOperation(OperationCode.SetProperties, opParameters, SendOptions.SendReliable);
            this.paramDictionaryPool.Release(opParameters);

            if (sending && !this.CurrentRoom.BroadcastPropertiesChangeToAll && (expectedProperties == null || expectedProperties.Count == 0))
            {
                this.CurrentRoom.InternalCacheProperties(gameProperties);
                this.InRoomCallbackTargets.OnRoomPropertiesUpdate(gameProperties);
            }
            return sending;
        }


        /// <summary>
        /// Operation to handle this client's interest groups (for events in room).
        /// </summary>
        /// <remarks>
        /// Note the difference between passing null and byte[0]:
        ///   null won't add/remove any groups.
        ///   byte[0] will add/remove all (existing) groups.
        /// First, removing groups is executed. This way, you could leave all groups and join only the ones provided.
        ///
        /// Changes become active not immediately but when the server executes this operation (approximately RTT/2).
        /// </remarks>
        /// <param name="groupsToRemove">Groups to remove from interest. Null will not remove any. A byte[0] will remove all.</param>
        /// <param name="groupsToAdd">Groups to add to interest. Null will not add any. A byte[0] will add all current.</param>
        /// <returns>If operation could be enqueued for sending. Sent when calling: Service or SendOutgoingCommands.</returns>
        public virtual bool OpChangeGroups(byte[] groupsToRemove, byte[] groupsToAdd)
        {
            if (!this.CheckIfOpCanBeSent(OperationCode.ChangeGroups, this.Server, "ChangeGroups"))
            {
                return false;
            }

            Log.Info("OpChangeGroups()", this.LogLevel, this.LogPrefix);


            ParameterDictionary opParameters = this.paramDictionaryPool.Acquire();
            if (groupsToRemove != null)
            {
                opParameters[(byte)ParameterCode.Remove] = groupsToRemove;
            }
            if (groupsToAdd != null)
            {
                opParameters[(byte)ParameterCode.Add] = groupsToAdd;
            }


            bool sending = this.RealtimePeer.SendOperation(OperationCode.ChangeGroups, opParameters, SendOptions.SendReliable);
            this.paramDictionaryPool.Release(opParameters);

            return sending;
        }




        /// <summary>Gets a list of rooms matching the (non empty) SQL filter for the given SQL-typed lobby.</summary>
        /// <remarks>
        /// Operation is only available for lobbies of type SqlLobby and the filter can not be empty.
        /// It will check those conditions and fail locally, returning false.
        ///
        /// This is an async request which triggers a OnOperationResponse() call.
        /// </remarks>
        /// <a href="https://doc.photonengine.com/en-us/realtime/current/reference/matchmaking-and-lobby" target="_blank">Matchmaking And Lobby</a>
        /// <param name="lobby">The lobby to query. Has to be of type SqlLobby.</param>
        /// <param name="queryData">The sql query statement.</param>
        /// <returns>If the operation could be sent (has to be connected).</returns>
        public virtual bool OpGetGameList(TypedLobby lobby, string queryData)
        {
            if (!this.CheckIfOpCanBeSent(OperationCode.GetGameList, this.Server, "GetGameList"))
            {
                return false;
            }
            if (string.IsNullOrEmpty(queryData))
            {
                Log.Error("Operation GetGameList requires a filter (queryData).", this.LogLevel, this.LogPrefix);
                return false;
            }
            if (lobby == null || lobby.Type != LobbyType.Sql || lobby.IsDefault)
            {
                Log.Error("Operation GetGameList can only be used for named lobbies of type SqlLobby.", this.LogLevel, this.LogPrefix);
                return false;
            }

            Log.Info("OpGetGameList()", this.LogLevel, this.LogPrefix);


            ParameterDictionary opParameters = this.paramDictionaryPool.Acquire();
            opParameters[(byte)ParameterCode.LobbyName] = lobby.Name;
            opParameters[(byte)ParameterCode.LobbyType] = (byte)lobby.Type;
            opParameters[(byte)ParameterCode.Data] = queryData;

            bool sending = this.RealtimePeer.SendOperation(OperationCode.GetGameList, opParameters, SendOptions.SendReliable);
            this.paramDictionaryPool.Release(opParameters);

            return sending;
        }

        /// <summary>Operation to set Custom Properties for a player / actor. Only available in a room on a Game Server.</summary>
        /// <remarks>Note that Custom Properties keys have to be of type string. If actorProperties contain keys of other types, the operation will not be queued.</remarks>
        /// <param name="actorNr">The actorNumber of the target player.</param>
        /// <param name="actorProperties">The properties key/values to set and or update.</param>
        /// <returns>If the operation will get sent. False if the actorProperties is null, empty or contains key types other than string or int.</returns>
        public bool OpSetCustomPropertiesOfActor(int actorNr, PhotonHashtable actorProperties)
        {
            if (!actorProperties.CustomPropKeyTypesValid())
            {
                Log.Error("For OpSetCustomPropertiesOfActor the actorProperties can only contain keys of type string.", this.LogLevel, this.LogPrefix);
                return false;
            }

            return this.OpSetPropertiesOfActor(actorNr, actorProperties, null);
        }


        /// <summary>Operation to set Custom Room Properties. Only available in a room on a Game Server.</summary>
        /// <remarks>Note that Custom Properties keys have to be of type string. If gameProperties contain keys of other types, the operation will not be enqueued.</remarks>
        /// <param name="gameProperties">The properties key/values to set and or update.</param>
        /// <returns>If the operation will get sent. False if the gameProperties contain keys not being string typed.</returns>
        public bool OpSetCustomPropertiesOfRoom(PhotonHashtable gameProperties)
        {
            if (!gameProperties.CustomPropKeyTypesValid())
            {
                Log.Error("For OpSetCustomPropertiesOfRoom the gameProperties can only contain keys of type string.", this.LogLevel, this.LogPrefix);
                return false;
            }

            return this.OpSetPropertiesOfRoom(gameProperties);
        }

        /// <summary>
        /// Sends this app's appId and appVersion to identify this application server side.
        /// This is an async request which triggers a OnOperationResponse() call.
        /// </summary>
        /// <remarks>
        /// This operation makes use of encryption, if that is established before.
        /// See: EstablishEncryption(). Check encryption with IsEncryptionAvailable.
        /// This operation is allowed only once per connection (multiple calls will have ErrorCode != Ok).
        /// </remarks>
        /// <param name="appId">Your application's name or ID to authenticate. This is assigned by Photon Cloud (webpage).</param>
        /// <param name="appVersion">The client's version (clients with differing client appVersions are separated and players don't meet).</param>
        /// <param name="authValues">Contains all values relevant for authentication. Even without account system (external Custom Auth), the clients are allowed to identify themselves.</param>
        /// <param name="regionCode">Optional region code, if the client should connect to a specific Photon Cloud Region.</param>
        /// <param name="getLobbyStatistics">Set to true on Master Server to receive "Lobby Statistics" events.</param>
        /// <returns>If the operation could be sent (has to be connected).</returns>
        public virtual bool OpAuthenticate(string appId, string appVersion, AuthenticationValues authValues, string regionCode, bool getLobbyStatistics)
        {
            Log.Debug("OpAuthenticate()", this.LogLevel, this.LogPrefix);

            ParameterDictionary opParameters = this.paramDictionaryPool.Acquire();
            bool sending;

            if (getLobbyStatistics)
            {
                // must be sent in operation, even if a Token is available
                opParameters[ParameterCode.LobbyStats] = true;
            }

            // shortcut, if we have a Token
            if (authValues != null && authValues.Token != null)
            {
                opParameters[ParameterCode.Token] = authValues.Token;
                sending = this.RealtimePeer.SendOperation(OperationCode.Authenticate, opParameters, SendOptions.SendReliable); // we don't have to encrypt, when we have a token (which is encrypted)

                this.paramDictionaryPool.Release(opParameters);
                return sending;
            }


            // without a token, we send a complete op auth

            opParameters[ParameterCode.AppVersion] = appVersion;
            opParameters[ParameterCode.ApplicationId] = appId;
            opParameters[ParameterCode.Region] = regionCode;

            if (authValues != null)
            {
                if (!string.IsNullOrEmpty(authValues.UserId))
                {
                    opParameters[ParameterCode.UserId] = authValues.UserId;
                }

                if (authValues.AuthType != CustomAuthenticationType.None)
                {
                    opParameters[ParameterCode.ClientAuthenticationType] = (byte)authValues.AuthType;
                    // if we had a token, the code above would use it. here, we send parameters:
                    if (!string.IsNullOrEmpty(authValues.AuthGetParameters))
                    {
                        opParameters[ParameterCode.ClientAuthenticationParams] = authValues.AuthGetParameters;
                    }
                    if (authValues.AuthPostData != null)
                    {
                        opParameters[ParameterCode.ClientAuthenticationData] = authValues.AuthPostData;
                    }
                }
            }

            sending = this.RealtimePeer.SendOperation(OperationCode.Authenticate, opParameters, new SendOptions() { Reliability = true, Encrypt = true });
            this.paramDictionaryPool.Release(opParameters);

            return sending;
        }


        /// <summary>
        /// Sends this app's appId and appVersion to identify this application server side.
        /// This is an async request which triggers a OnOperationResponse() call.
        /// </summary>
        /// <remarks>
        /// This operation makes use of encryption, if that is established before.
        /// See: EstablishEncryption(). Check encryption with IsEncryptionAvailable.
        /// This operation is allowed only once per connection (multiple calls will have ErrorCode != Ok).
        /// </remarks>
        /// <param name="appId">Your application's name or ID to authenticate. This is assigned by Photon Cloud (webpage).</param>
        /// <param name="appVersion">The client's version (clients with differing client appVersions are separated and players don't meet).</param>
        /// <param name="authValues">Optional authentication values. The client can set no values or a UserId or some parameters for Custom Authentication by a server.</param>
        /// <param name="regionCode">Optional region code, if the client should connect to a specific Photon Cloud Region.</param>
        /// <param name="encryptionMode"></param>
        /// <param name="expectedProtocol"></param>
        /// <returns>If the operation could be sent (has to be connected).</returns>
        public virtual bool OpAuthenticateOnce(string appId, string appVersion, AuthenticationValues authValues, string regionCode, EncryptionMode encryptionMode, ConnectionProtocol expectedProtocol)
        {
            if (encryptionMode == EncryptionMode.DatagramEncryptionGCM && expectedProtocol != ConnectionProtocol.Udp)
            {
                Log.Error($"OpAuthenticateOnce() failed. Can not use EncryptionMode '{encryptionMode}' on protocol {expectedProtocol}", this.LogLevel, this.LogPrefix);
                return false;
            }


            Log.Debug(string.Format("OpAuthenticateOnce() authValues = {0}, region = {1}, encryption = {2}", authValues, regionCode, encryptionMode), this.LogLevel, this.LogPrefix);

            ParameterDictionary opParameters = this.paramDictionaryPool.Acquire();
            bool sending;

            // shortcut, if we have a Token
            if (authValues != null && authValues.Token != null)
            {
                opParameters[ParameterCode.Token] = authValues.Token;
                sending = this.RealtimePeer.SendOperation(OperationCode.AuthenticateOnce, opParameters, SendOptions.SendReliable); // we don't have to encrypt, when we have a token (which is encrypted)

                this.paramDictionaryPool.Release(opParameters);
                return sending;
            }


            opParameters[ParameterCode.ExpectedProtocol] = (byte)expectedProtocol;
            opParameters[ParameterCode.EncryptionMode] = (byte)encryptionMode;

            opParameters[ParameterCode.AppVersion] = appVersion;
            opParameters[ParameterCode.ApplicationId] = appId;

            opParameters[ParameterCode.Region] = regionCode;


            if (authValues != null)
            {
                if (!string.IsNullOrEmpty(authValues.UserId))
                {
                    opParameters[ParameterCode.UserId] = authValues.UserId;
                }

                if (authValues.AuthType != CustomAuthenticationType.None)
                {
                    opParameters[ParameterCode.ClientAuthenticationType] = (byte)authValues.AuthType;
                    if (authValues.Token != null)
                    {
                        opParameters[ParameterCode.Token] = authValues.Token;
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(authValues.AuthGetParameters))
                        {
                            opParameters[ParameterCode.ClientAuthenticationParams] = authValues.AuthGetParameters;
                        }
                        if (authValues.AuthPostData != null)
                        {
                            opParameters[ParameterCode.ClientAuthenticationData] = authValues.AuthPostData;
                        }
                    }
                }
            }

            sending = this.RealtimePeer.SendOperation(OperationCode.AuthenticateOnce, opParameters, new SendOptions() { Reliability = true, Encrypt = true });
            this.paramDictionaryPool.Release(opParameters);

            return sending;
        }


        /// <summary>
        /// Send an event with custom code/type and any content to the other players in the same room.
        /// </summary>
        /// <param name="eventCode">Identifies this type of event (and the content). Your game's event codes can start with 0.</param>
        /// <param name="customEventContent">Any serializable datatype (including PhotonHashtable like the other OpRaiseEvent overloads).</param>
        /// <param name="raiseEventArgs">Contains used send args. If you pass null, the default args will be used.</param>
        /// <param name="sendOptions">Send args for reliable, encryption etc</param>
        /// <returns>If operation could be queued for sending. Sent when calling: Service or SendOutgoingCommands.</returns>
        public virtual bool OpRaiseEvent(byte eventCode, object customEventContent, RaiseEventArgs raiseEventArgs, SendOptions sendOptions)
        {
            if (!this.CheckIfOpCanBeSent(OperationCode.RaiseEvent, this.Server, "RaiseEvent"))
            {
                return false;
            }

            ParameterDictionary opParameters = this.paramDictionaryPool.Acquire();
            try
            {
                if (raiseEventArgs.CachingOption != EventCaching.DoNotCache)
                {
                    opParameters.Add(ParameterCode.Cache, (byte)raiseEventArgs.CachingOption);
                }
                switch (raiseEventArgs.CachingOption)
                {
                    case EventCaching.SliceSetIndex:
                    case EventCaching.SlicePurgeIndex:
                    case EventCaching.SlicePurgeUpToIndex:
                        //this.opParameters[(byte) ParameterCode.CacheSliceIndex] =
                        //    (byte) raiseEventArgs.CacheSliceIndex;
                        return this.RealtimePeer.SendOperation(OperationCode.RaiseEvent, opParameters, sendOptions);
                    case EventCaching.SliceIncreaseIndex:
                    case EventCaching.RemoveFromRoomCacheForActorsLeft:
                        return this.RealtimePeer.SendOperation(OperationCode.RaiseEvent, opParameters, sendOptions);
                    case EventCaching.RemoveFromRoomCache:
                        if (raiseEventArgs.TargetActors != null)
                        {
                            opParameters.Add(ParameterCode.ActorList, raiseEventArgs.TargetActors);
                        }
                        break;
                    default:
                        if (raiseEventArgs.TargetActors != null)
                        {
                            opParameters.Add(ParameterCode.ActorList, raiseEventArgs.TargetActors);
                        }
                        else if (raiseEventArgs.InterestGroup != 0)
                        {
                            opParameters.Add(ParameterCode.Group, (byte)raiseEventArgs.InterestGroup);
                        }
                        else if (raiseEventArgs.Receivers != ReceiverGroup.Others)
                        {
                            opParameters.Add(ParameterCode.ReceiverGroup, (byte)raiseEventArgs.Receivers);
                        }
                        break;
                }

                opParameters.Add(ParameterCode.Code, (byte)eventCode);
                if (customEventContent != null)
                {
                    opParameters.Add(ParameterCode.Data, (object)customEventContent);
                }
                return this.RealtimePeer.SendOperation(OperationCode.RaiseEvent, opParameters, sendOptions);
            }
            finally
            {
                this.paramDictionaryPool.Release(opParameters);
            }
        }

        /// <summary>Uses RaiseEvent to communicate with the Party Ticket Plugin.</summary>
        /// <remarks>
        /// This operation asks a plugin to generate a matchmaking ticket for a party of players,
        /// which makes it convenient to find another room as party.
        /// A party of players can each use their ticket for random matchmaking to find a room and
        /// will all join the same room.
        ///
        /// Provided the client is in a room and the Party Ticket Plugin is available, this operation
        /// asks the server to generate a ticket for all players in the room or just those in actorsToInclude.
        ///
        /// Invited clients will receive a EventCode.CommandEvent with an object[] as data.
        /// That object[] contains: (byte)1 as identifier, (int[]) invited players by actorNumber, (string) ticket.
        /// The ticket can be used in JoinRandomOrCreateRoomAsync as JoinRandomRoomArgs.Ticket.
        ///
        /// OpCreateMatchmakingTicket is not a distinct operation.
        /// It uses the operation RaiseEvent to pass a "CommandEvent" (code: 220) to a plugin.
        /// The Party Ticket Plugin handles event code 220 with an object[] as content, if the first item is a (byte) 1.
        ///
        /// If a room does not have the Party Ticket Plugin and no other plugin handles the EventCode.CommandEvent,
        /// no ticket gets generated and the event will only be sent back to this client. The content of said event
        /// will be the object[] as sent. This means, it will not have the third entry, which has the ticket.
        /// </remarks>
        /// <param name="actorsToInclude">Optionally pass the actorNumbers of the players who should are invited to the Matchmaking Party (and get a ticket).</param>
        /// <returns>If the operation could be sent. The client must be in a room.</returns>
        public bool OpCreateMatchmakingTicket(int[] actorsToInclude)
        {
            if (!this.CheckIfOpCanBeSent(OperationCode.RaiseEvent, this.Server, "OpCreateMatchmakingTicket (RaiseEvent())"))
            {
                return false;
            }

            Log.Info("OpCreateMatchmakingTicket()", this.LogLevel, this.LogPrefix);

            int[] targetWithoutPlugin = new int[] { this.LocalPlayer.ActorNumber };
            ParameterDictionary opParameters = this.paramDictionaryPool.Acquire();
            try
            {
                object[] ticketRequest = new object[] { (byte)CommandEventSubcode.GenerateTicket, actorsToInclude };
                opParameters.Add(ParameterCode.Code, (byte)EventCode.CommandEvent);
                opParameters.Add(ParameterCode.ActorList, targetWithoutPlugin);
                opParameters.Add(ParameterCode.Data, ticketRequest);

                return this.RealtimePeer.SendOperation(OperationCode.RaiseEvent, opParameters, SendOptions.SendReliable);
            }
            finally
            {
                this.paramDictionaryPool.Release(opParameters);
            }
        }


        /// <summary>
        /// Internally used operation to set some "per server" settings. This is for the Master Server.
        /// </summary>
        /// <param name="receiveLobbyStats">Set to true, to get Lobby Statistics (lists of existing lobbies).</param>
        /// <returns>False if the operation could not be sent.</returns>
        protected internal bool OpSettings(bool receiveLobbyStats)
        {
            if (!receiveLobbyStats)
            {
                return false;
            }

            if (!this.IsConnectedAndReady || this.Server != ServerConnection.MasterServer)
            {
                //Log.Debug($"OpSettings() skipping because IsConnectedAndReady: {IsConnectedAndReady} / Server: {Server}", this.LogLevel, this.LogPrefix);
                return false;
            }

            Log.Info("OpSettings()", this.LogLevel, this.LogPrefix);

            ParameterDictionary opParameters = this.paramDictionaryPool.Acquire();
            opParameters[(byte)0] = receiveLobbyStats;


            bool sending = this.RealtimePeer.SendOperation(OperationCode.ServerSettings, opParameters, SendOptions.SendReliable);
            this.paramDictionaryPool.Release(opParameters);

            return sending;
        }
    }
}


#endregion


#region Assets/Photon/Quantum/Runtime/Realtime/Code/RealtimeClientVersion.cs

// -----------------------------------------------------------------------
// <copyright file="Version.cs" company="Exit Games GmbH">
// Photon Realtime API - Copyright (C) 2022 Exit Games GmbH
// </copyright>
// <summary>
// Provides a version for the RealtimeClient class.
// </summary>
// <author>developer@photonengine.com</author>
// ----------------------------------------------------------------------------


namespace Photon.Realtime
{
    public partial class RealtimeClient
    {
        /// <summary>RealtimeClient / SDK version as const string.</summary>
        public const string Version = "5.1.21";
    }
}


#endregion


#region Assets/Photon/Quantum/Runtime/Realtime/Code/Region.cs

// ----------------------------------------------------------------------------
// <copyright file="Region.cs" company="Exit Games GmbH">
// Photon Realtime API - Copyright (C) 2022 Exit Games GmbH
// </copyright>
// <summary>
// Represents regions of the Photon Cloud.
// </summary>
// <author>developer@photonengine.com</author>
// ----------------------------------------------------------------------------



namespace Photon.Realtime
{
    using Photon.Client;

    #if SUPPORTED_UNITY
    using SupportClass = Photon.Client.SupportClass;
    #endif

    /// <summary>Summarizes a region's properties for Best Region selection and pinging.</summary>
    /// <remarks>Regions are usually representing geo locations (EU, US, etc) with a code, cluster, address.</remarks>
    /// <a href="https://doc.photonengine.com/en-us/realtime/current/connection-and-authentication/regions" target="_blank">Regions</a>
    public class Region
    {
        /// <summary>A region's code as string (e.g. US, EU).</summary>
        public string Code { get; private set; }

        /// <summary>Unlike the region <see cref="Code"/>, this may contain cluster information.</summary>
        public string Cluster { get; private set; }

        /// <summary>The address of this region.</summary>
        public string HostAndPort { get; protected internal set; }

        /// <summary>Weighted ping time.</summary>
        /// <remarks>
        /// Regions gets pinged 5 times (RegionPinger.Attempts).
        /// Out of those, the worst rtt is discarded and the best will be counted two times for a weighted average.
        /// </remarks>
        public int Ping { get; set; }

        /// <summary>True if the region was pinged and Ping contains a valid value.</summary>
        public bool WasPinged { get { return this.Ping != int.MaxValue; } }

        /// <summary>Constructs a new Region instance from code and address.</summary>
        public Region(string code, string address)
        {
            this.SetCodeAndCluster(code);
            this.HostAndPort = address;
            this.Ping = int.MaxValue;
        }

        /// <summary>Reads code and cluster (combined as "code/cluster") into separate values.</summary>
        private void SetCodeAndCluster(string codeAsString)
        {
            if (codeAsString == null)
            {
                this.Code = "";
                this.Cluster = "";
                return;
            }

            codeAsString = codeAsString.ToLower();
            int slash = codeAsString.IndexOf('/');
            this.Code = slash <= 0 ? codeAsString : codeAsString.Substring(0, slash);
            this.Cluster = slash <= 0 ? "" : codeAsString.Substring(slash+1, codeAsString.Length-slash-1);
        }

        /// <summary>Provides a string representation of the Region.</summary>
        public override string ToString()
        {
            return this.ToString(false);
        }

        /// <summary>Provides a string representation of the Region, optionally including the address.</summary>
        public string ToString(bool compact = false)
        {
            string regionCluster = this.Code;
            if (!string.IsNullOrEmpty(this.Cluster))
            {
                regionCluster += "/" + this.Cluster;
            }

            if (compact)
            {
                return string.Format("{0}:{1}", regionCluster, this.Ping.ToString());
            }
            else
            {
                return string.Format("{0}[{2}]: {1}ms", regionCluster, this.Ping.ToString(), this.HostAndPort);
            }
        }
    }
}

#endregion


#region Assets/Photon/Quantum/Runtime/Realtime/Code/RegionHandler.cs

// ----------------------------------------------------------------------------
// <copyright file="RegionHandler.cs" company="Exit Games GmbH">
// Photon Realtime API - Copyright (C) 2022 Exit Games GmbH
// </copyright>
// <summary>
// Provides methods to ping Photon Cloud regions.
// </summary>
// <author>developer@photonengine.com</author>
// ----------------------------------------------------------------------------





namespace Photon.Realtime
{
    using System;
    using System.Text;
    using System.Threading;
    using System.Net;
    using System.Collections;
    using System.Collections.Generic;
    using System.Diagnostics;
    using Photon.Client;
    using System.Linq;

    #if SUPPORTED_UNITY
    using UnityEngine;
    using Debug = UnityEngine.Debug;
    using SupportClass = Photon.Client.SupportClass;
    #endif


    /// <summary>
    /// Provides methods to work with Photon's regions (Photon Cloud) and can be use to find the one with best ping.
    /// </summary>
    /// <remarks>
    /// When a client uses a Name Server to fetch the list of available regions, the RealtimeClient will create a RegionHandler
    /// and provide it via the OnRegionListReceived callback, as soon as the list is available. No pings were sent for Best Region selection yet.
    ///
    /// Your logic can decide to either connect to one of those regional servers, or it may use PingMinimumOfRegions to test
    /// which region provides the best ping. Alternatively the client may be set to connect to the Best Region (lowest ping), one or
    /// more regions get pinged.
    /// Not all regions will be pinged. As soon as the results are final, the client will connect to the best region,
    /// so you can check the ping results when connected to the Master Server.
    ///
    /// Regions gets pinged 5 times (RegionPinger.Attempts).
    /// Out of those, the worst rtt is discarded and the best will be counted two times for a weighted average.
    ///
    /// Usually UDP will be used to ping the Master Servers. In WebGL, WSS is used instead.
    ///
    /// It makes sense to make clients "sticky" to a region when one gets selected.
    /// This can be achieved by storing the SummaryToCache value, once pinging was done.
    /// When the client connects again, the previous SummaryToCache helps limiting the number of regions to ping.
    /// In best case, only the previously selected region gets re-pinged and if the current ping is not much worse, this one region is used again.
    /// </remarks>
    #if UNITY_6000_5_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]  // see [RuntimeInitializeOnLoadMethod] InitStatic()
    #endif
    public class RegionHandler
    {
        /// <summary>The implementation of PhotonPing to use for region pinging (Best Region detection).</summary>
        /// <remarks>Defaults to null, which means the Type is set automatically.</remarks>
        public static Type PingImplementation;

        /// <summary>A list of region names for the Photon Cloud. Set by the result of OpGetRegions().</summary>
        /// <remarks>
        /// Implement IConnectionCallbacks and register for the callbacks to get OnRegionListReceived callbacks.
        /// You can also put a "case OperationCode.GetRegions:" into your OnOperationResponse method to notice when the result is available.
        /// </remarks>
        public List<Region> EnabledRegions { get; protected internal set; }


        /// <summary>Comma separated string of regions available to this client.</summary>
        public string AvailableRegionCodes
        {
            private set;
            get;
        }

        private Region bestRegionCache;

        /// <summary>
        /// When PingMinimumOfRegions was called and completed, the BestRegion is identified by best ping.
        /// </summary>
        public Region BestRegion
        {
            get
            {
                if (this.EnabledRegions == null)
                {
                    return null;
                }

                if (this.bestRegionCache != null)
                {
                    return this.bestRegionCache;
                }

                this.EnabledRegions.Sort((a, b) => a.Ping.CompareTo(b.Ping));

                // in some locations, clients will get very similar results to various regions.
                // in those places, it is best to select alphabetical from those with very similar ping.
                int similarPingCutoff = (int)(this.EnabledRegions[0].Ping * pingSimilarityFactor);
                Region firstFromSimilar = this.EnabledRegions[0];
                foreach (Region region in this.EnabledRegions)
                {
                    if (region.Ping <= similarPingCutoff && region.Code.CompareTo(firstFromSimilar.Code) < 0)
                    {
                        firstFromSimilar = region;
                    }
                }

                this.bestRegionCache = firstFromSimilar;
                return this.bestRegionCache;
            }
        }

        /// <summary>
        /// This value summarizes the results of pinging currently available regions (after PingMinimumOfRegions finished).
        /// </summary>
        /// <remarks>
        /// This value should be stored in the client by the game logic.
        /// When connecting again, use it as previous summary to speed up pinging regions and to make the best region sticky for the client.
        /// </remarks>
        public string SummaryToCache
        {
            get
            {
                if (this.BestRegion != null && this.BestRegion.Ping < RegionPinger.MaxMillisecondsPerPing)
                {
                    return $"{this.BestRegion.Code};{this.BestRegion.Ping.ToString()};{this.AvailableRegionCodes}";
                }

                return this.AvailableRegionCodes;
            }
        }

        /// <summary>Provides a list of regions and their pings as string.</summary>
        public string GetResults()
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendFormat("Summary: {0}\n", this.SummaryToCache);
            foreach (RegionPinger region in this.pingerList)
            {
                sb.AppendLine(region.GetResults());
            }

            string summaryString = this.previousSummaryProvided ?? "N/A";
            sb.AppendFormat("Previous summary: {0}", summaryString);

            return sb.ToString();
        }

        /// <summary>Initializes the regions of this RegionHandler with values provided from the Name Server (as OperationResponse for OpGetRegions).</summary>
        public void SetRegions(OperationResponse opGetRegions, RealtimeClient client = null)
        {
            if (opGetRegions.OperationCode != OperationCode.GetRegions)
            {
                return;
            }

            if (opGetRegions.ReturnCode != ErrorCode.Ok)
            {
                return;
            }

            string[] regions = opGetRegions[ParameterCode.Region] as string[];
            string[] servers = opGetRegions[ParameterCode.Address] as string[];
            if (regions == null || servers == null || regions.Length != servers.Length)
            {
                if (client != null)
                {
                    Log.Error("RegionHandler.SetRegions() failed. Received regions and servers must be non null and of equal length. Could not read regions.", client.LogLevel, client.LogPrefix);
                }
                return;
            }

            this.bestRegionCache = null;
            this.EnabledRegions = new List<Region>(regions.Length);

            for (int i = 0; i < regions.Length; i++)
            {
                string server = servers[i];
                if (client != null && client.AddressRewriter != null)
                {
                    server = client.AddressRewriter(server, ServerConnection.MasterServer);
                }

                Region tmp = new Region(regions[i], server);
                if (string.IsNullOrEmpty(tmp.Code))
                {
                    continue;
                }

                this.EnabledRegions.Add(tmp);
            }

            Array.Sort(regions);
            this.AvailableRegionCodes = string.Join(",", regions);
        }

        private readonly List<RegionPinger> pingerList = new List<RegionPinger>();
        private Action<RegionHandler> onCompleteCall;
        private int previousPing;
        private string previousSummaryProvided;

        /// <summary>If the previous Best Region's ping is now higher by this much, ping all regions and find a new Best Region.</summary>
        private float rePingFactor = 1.2f;

        /// <summary>How much higher a region's ping can be from the absolute best, to be considered the Best Region (by ping and name).</summary>
        private float pingSimilarityFactor = 1.2f;

        /// <summary>If the region from a previous BestRegionSummary now has a ping higher than this limit, all regions get pinged again to find a better. Default: 90ms.</summary>
        /// <remarks>
        /// Pinging all regions takes time, which is why a BestRegionSummary gets stored.
        /// If that is available, the Best Region becomes sticky and is used again.
        /// This limit introduces an exception: Should the pre-defined best region have a ping worse than this, all regions are considered.
        /// </remarks>
        public int BestRegionSummaryPingLimit = 90;


        /// <summary>If non-zero, this port will be used to ping Master Servers on.</summary>
        protected internal static ushort UdpPortToPing;

        /// <summary>True if the available regions are being pinged currently.</summary>
        public bool IsPinging { get; private set; }

        /// <summary>True if the pinging of regions is being aborted.</summary>
        /// <see cref="Abort"/>
        public bool Aborted { get; private set; }

        #if SUPPORTED_UNITY
        private MonoBehaviourEmpty emptyMonoBehavior;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void InitStatic()
        {
            PingImplementation = null;
            UdpPortToPing = 0;
        }
        #endif

        /// <summary>Creates a new RegionHandler.</summary>
        /// <param name="masterServerUdpPort">If non-zero, this port will be used to ping Master Servers on.</param>
        public RegionHandler(ushort masterServerUdpPort = 0)
        {
            UdpPortToPing = masterServerUdpPort;
        }


        /// <summary>Starts the process of pinging the available regions.</summary>
        /// <remarks>Uses PingMinimumOfRegions without a summary.</remarks>
        /// <param name="onCompleteCallback">Provide a method to call when all ping results are available. Aborting the pings will also cancel the callback.</param>
        /// <returns>If pining the regions gets started now. False if the current state prevent this.</returns>
        public bool PingAvailableRegions(Action<RegionHandler> onCompleteCallback)
        {
            return this.PingMinimumOfRegions(onCompleteCallback, null);
        }

        /// <summary>Starts the process of pinging a subset of the available regions.</summary>
        /// <param name="onCompleteCallback">Provide a method to call when all ping results are available. Aborting the pings will also cancel the callback.</param>
        /// <param name="previousSummary">A BestRegionSummary from an earlier RegionHandler run. This makes a selected best region "sticky" and keeps ping times lower.</param>
        /// <returns>If pining the regions gets started now. False if the current state prevent this.</returns>
        public bool PingMinimumOfRegions(Action<RegionHandler> onCompleteCallback, string previousSummary)
        {
            if (this.EnabledRegions == null || this.EnabledRegions.Count == 0)
            {
                //TODO: log error
                //Debug.LogError("No regions available. Maybe all got filtered out or the AppId is not correctly configured.");
                return false;
            }

            if (this.IsPinging)
            {
                //TODO: log warning
                //Debug.LogWarning("PingMinimumOfRegions() skipped, because this RegionHandler is already pinging some regions.");
                return false;
            }

            this.Aborted = false;
            this.IsPinging = true;
            this.previousSummaryProvided = previousSummary;

            #if SUPPORTED_UNITY
            if (this.emptyMonoBehavior != null)
            {
                this.emptyMonoBehavior.SelfDestroy();
            }
            this.emptyMonoBehavior = MonoBehaviourEmpty.BuildInstance(nameof(RegionHandler));
            this.emptyMonoBehavior.onCompleteCall = onCompleteCallback;
            this.onCompleteCall = emptyMonoBehavior.CompleteOnMainThread;
            #else
            this.onCompleteCall = onCompleteCallback;
            #endif

            if (string.IsNullOrEmpty(previousSummary))
            {
                return this.PingEnabledRegions();
            }

            string[] values = previousSummary.Split(';');
            if (values.Length < 3)
            {
                return this.PingEnabledRegions();
            }

            int prevBestRegionPing;
            bool secondValueIsInt = Int32.TryParse(values[1], out prevBestRegionPing);
            if (!secondValueIsInt)
            {
                return this.PingEnabledRegions();
            }

            string prevBestRegionCode = values[0];
            string prevAvailableRegionCodes = values[2];


            if (string.IsNullOrEmpty(prevBestRegionCode))
            {
                return this.PingEnabledRegions();
            }
            if (string.IsNullOrEmpty(prevAvailableRegionCodes))
            {
                return this.PingEnabledRegions();
            }
            if (!this.AvailableRegionCodes.Equals(prevAvailableRegionCodes) || !this.AvailableRegionCodes.Contains(prevBestRegionCode))
            {
                return this.PingEnabledRegions();
            }
            if (prevBestRegionPing >= RegionPinger.PingWhenFailed)
            {
                return this.PingEnabledRegions();
            }

            // let's check only the preferred region to detect if it's still "good enough"
            this.previousPing = prevBestRegionPing;


            Region preferred = this.EnabledRegions.Find(r => r.Code.Equals(prevBestRegionCode));
            RegionPinger singlePinger = new RegionPinger(preferred, this.OnPreferredRegionPinged);

            lock (this.pingerList)
            {
                this.pingerList.Clear();
                this.pingerList.Add(singlePinger);
            }

            singlePinger.Start();
            return true;
        }

        /// <summary>Calling this will stop pinging the regions and suppress the onComplete callback.</summary>
        /// <remarks>IsPinging becomes false immediately, so a new ping run (or a new RegionHandler) can start right away, even if the aborted pinger threads are still winding down.</remarks>
        public void Abort()
        {
            if (this.Aborted)
            {
                return;
            }

            this.Aborted = true;
            lock (this.pingerList)
            {
                this.IsPinging = false;
                foreach (RegionPinger pinger in this.pingerList)
                {
                    pinger.Abort();
                }
            }

            #if SUPPORTED_UNITY
            if (this.emptyMonoBehavior != null)
            {
                this.emptyMonoBehavior.SelfDestroy();
            }
            #endif
        }

        private void OnPreferredRegionPinged(Region preferredRegion)
        {
            if (this.Aborted)
            {
                // an aborted preferred-region ping reports a bad rtt. don't start pinging all regions because of that and don't call back.
                return;
            }

            if (preferredRegion.Ping > this.BestRegionSummaryPingLimit || preferredRegion.Ping > this.previousPing * this.rePingFactor)
            {
                this.PingEnabledRegions();
            }
            else
            {
                this.IsPinging = false;
                this.onCompleteCall(this);
            }
        }


        /// <summary>Privately used to ping regions if the current best one isn't as fast as earlier.</summary>
        /// <returns>If pinging can be started.</returns>
        private bool PingEnabledRegions()
        {
            if (this.EnabledRegions == null || this.EnabledRegions.Count == 0)
            {
                //TODO: log
                //Debug.LogError("No regions available. Maybe all got filtered out or the AppId is not correctly configured.");
                return false;
            }

            lock (this.pingerList)
            {
                this.pingerList.Clear();
                foreach (Region region in this.EnabledRegions)
                {
                    RegionPinger rp = new RegionPinger(region, this.OnRegionDone);
                    bool started = rp.Start();
                    if (started)
                    {
                        this.pingerList.Add(rp);
                    }
                }
            }

            // TODO: might return pingerList.Count > 0?!
            return true;
        }

        private void OnRegionDone(Region region)
        {
            lock (this.pingerList)
            {
                if (this.IsPinging == false)
                {
                    return;
                }

                this.bestRegionCache = null;
                foreach (RegionPinger pinger in this.pingerList)
                {
                    if (!pinger.Done)
                    {
                        return;
                    }
                }

                this.IsPinging = false;
            }

            if (!this.Aborted)
            {
                this.onCompleteCall(this);
            }
        }
    }

    /// <summary>Wraps the ping attempts and workflow for a single region.</summary>
    #if UNITY_6000_5_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]  // see [RuntimeInitializeOnLoadMethod] InitStatic()
    #endif
    public class RegionPinger
    {
        /// <summary>How often to ping a region.</summary>
        public static int Attempts = 5;
        /// <summary>How long to wait maximum for a response.</summary>
        public static int MaxMillisecondsPerPing = 800; // enter a value you're sure some server can beat (have a lower rtt)
        /// <summary>Ping result when pinging failed.</summary>
        public static int PingWhenFailed = Attempts * MaxMillisecondsPerPing;

        /// <summary>Current ping attempt count.</summary>
        public int CurrentAttempt = 0;
        /// <summary>True if all attempts are done or timed out.</summary>
        public bool Done { get; private set; }
        /// <summary>Set to true to abort pining this region.</summary>
        public bool Aborted { get; internal set; }


        private Action<Region> onDoneCall;
        private PhotonPing ping;
        private List<int> rttResults;
        private Region region;
        private string regionAddress;

        #if SUPPORTED_UNITY
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void InitStatic()
        {
            Attempts = 5;
            MaxMillisecondsPerPing = 800;
            PingWhenFailed = Attempts * MaxMillisecondsPerPing;
        }
        #endif

        /// <summary>Initializes a RegionPinger for the given region.</summary>
        public RegionPinger(Region region, Action<Region> onDoneCallback)
        {
            this.region = region;
            this.region.Ping = PingWhenFailed;
            this.Done = false;
            this.onDoneCall = onDoneCallback;
        }

        /// <summary>Selects the best fitting ping implementation or uses the one set in RegionHandler.PingImplementation.</summary>
        /// <returns>PhotonPing instance to use.</returns>
        private PhotonPing GetPingImplementation()
        {
            PhotonPing ping = null;

            // using each type explicitly in the conditional code, makes sure Unity doesn't strip the class / constructor.

            #if NATIVE_SOCKETS || NO_SOCKET
            if (RegionHandler.PingImplementation == null || RegionHandler.PingImplementation == typeof(PingNativeDynamic))
            {
                ping = new PingNativeDynamic();
            }
            #elif UNITY_WEBGL
            if (RegionHandler.PingImplementation == null || RegionHandler.PingImplementation == typeof(PingHttp))
            {
                ping = new PingHttp();
            }
            #else
            if (RegionHandler.PingImplementation == null || RegionHandler.PingImplementation == typeof(PingMono))
            {
                ping = new PingMono();
            }
            #endif

            if (ping == null)
            {
                if (RegionHandler.PingImplementation != null)
                {
                    ping = (PhotonPing)Activator.CreateInstance(RegionHandler.PingImplementation);
                }
            }

            return ping;
        }


        /// <summary>
        /// Starts the ping routine for the assigned region.
        /// </summary>
        /// <remarks>
        /// Pinging runs in a ThreadPool worker item or (if needed) in a Thread.
        /// WebGL runs pinging on the Main Thread as coroutine.
        /// </remarks>
        /// <returns>True unless Aborted.</returns>
        public bool Start()
        {
            this.ping = this.GetPingImplementation();

            this.Done = false;
            this.CurrentAttempt = 0;
            this.rttResults = new List<int>(Attempts);

            if (this.Aborted)
            {
                return false;
            }

            #if PING_VIA_COROUTINE || UNITY_WEBGL
            MonoBehaviourEmpty.BuildInstance("RegionPing_" + this.region.Code).StartCoroutineAndDestroy(this.RegionPingCoroutine());
            #else
            bool queued = false;
            try
            {
                queued = ThreadPool.QueueUserWorkItem(o => this.RegionPingThreaded());
            }
            catch
            {
                queued = false;
            }

            if (!queued)
            {
                Log.Error("RegionPinger.Start() failed. Could not queue region pinging. Please contact us.");
                return false;
            }
            #endif

            return true;
        }

        /// <summary>Calling this will stop pinging the regions and cancel the onComplete callback.</summary>
        protected internal void Abort()
        {
            this.Aborted = true;
            if (this.ping != null)
            {
                this.ping.Dispose();
            }
        }

        /// <summary>Pings the region. To be called by a thread.</summary>
        protected internal bool RegionPingThreaded()
        {
            this.region.Ping = PingWhenFailed;

            int rttSum = 0;
            int replyCount = 0;
            Stopwatch sw = new Stopwatch();

            try
            {
                // all addresses for Photon region servers will contain a :port ending. this needs to be removed first.
                // PhotonPing.StartPing() requires a plain (IP) address without port or protocol-prefix (on all but Windows 8.1 and WebGL platforms).
                string address = this.region.HostAndPort;
                int indexOfColon = address.LastIndexOf(':');
                if (indexOfColon > 1)
                {
                    address = address.Substring(0, indexOfColon);
                }

                sw.Start();
                this.regionAddress = ResolveHost(address);
                sw.Stop();
                if (sw.ElapsedMilliseconds > 100)
                {
                    Log.Debug($"RegionPingThreaded.ResolveHost() took: {sw.ElapsedMilliseconds}ms");
                }
            }
            catch (Exception e)
            {
                Log.Info($"RegionPingThreaded ResolveHost failed for {this.region}. Caught: {e}");
                this.Aborted = true;
            }

            for (this.CurrentAttempt = 0; this.CurrentAttempt < Attempts; this.CurrentAttempt++)
            {
                if (this.Aborted)
                {
                    break;
                }

                sw.Reset();
                sw.Start();

                try
                {
                    this.ping.StartPing(this.regionAddress);
                }
                catch (Exception e)
                {
                    Log.Info("RegionPinger.RegionPingThreaded() caught exception for ping.StartPing(). Exception: " + e + " Source: " + e.Source + " Message: " + e.Message);
                    break;
                }


                while (!this.ping.Done())
                {
                    if (sw.ElapsedMilliseconds >= MaxMillisecondsPerPing)
                    {
                        // if ping.Done() did not become true in MaxMillisecondsPerPing, ping.Successful is false and we apply MaxMillisecondsPerPing as rtt below
                        break;
                    }

                    System.Threading.Thread.Sleep(1);
                }


                sw.Stop();
                int rtt = this.ping.Successful ? (int)sw.ElapsedMilliseconds : MaxMillisecondsPerPing;   // if the reply didn't match the sent ping
                this.rttResults.Add(rtt);

                rttSum += rtt;
                replyCount++;
                this.region.Ping = (int)((rttSum) / replyCount);

                int i = 4;
                while (!this.ping.Done() && i > 0)
                {
                    i--;
                    System.Threading.Thread.Sleep(100);
                }
                System.Threading.Thread.Sleep(10);
            }


            //Debug.Log("Done: "+ this.region.Code);
            this.Done = true;
            this.ping.Dispose();

            if (this.rttResults.Count > 1 && replyCount > 0)
            {
                int bestRtt = this.rttResults.Min();
                int worstRtt = this.rttResults.Max();
                int weighedRttSum = rttSum - worstRtt + bestRtt;
                this.region.Ping = (int)(weighedRttSum / replyCount); // now, we can create a weighted ping value
            }

            this.onDoneCall(this.region);
            return false;
        }


        #if SUPPORTED_UNITY

        /// <remarks>
        /// Affected by frame-rate of app, as this Coroutine checks the socket for a result once per frame.
        /// </remarks>
        protected internal IEnumerator RegionPingCoroutine()
        {
            this.region.Ping = PingWhenFailed;

            int rttSum = 0;
            int replyCount = 0;
            Stopwatch sw = new Stopwatch();

            try
            {
                // all addresses for Photon region servers will contain a :port ending. this needs to be removed first.
                // PhotonPing.StartPing() requires a plain (IP) address without port or protocol-prefix (on all but Windows 8.1 and WebGL platforms).
                string address = this.region.HostAndPort;
                int indexOfColon = address.LastIndexOf(':');
                if (indexOfColon > 1)
                {
                    address = address.Substring(0, indexOfColon);
                }

                sw.Start();
                this.regionAddress = ResolveHost(address);
                sw.Stop();
                if (sw.ElapsedMilliseconds > 100)
                {
                    Log.Info($"RegionPingCoroutine.ResolveHost() took: {sw.ElapsedMilliseconds}ms");
                }
            }
            catch (Exception e)
            {
                Log.Info($"RegionPingCoroutine ResolveHost failed for {this.region}. Caught: {e}");
                this.Aborted = true;
            }

            for (this.CurrentAttempt = 0; this.CurrentAttempt < Attempts; this.CurrentAttempt++)
            {
                if (this.Aborted)
                {
                    yield return null;
                }

                sw.Reset();
                sw.Start();

                try
                {
                    this.ping.StartPing(this.regionAddress);
                }
                catch (Exception e)
                {
                    Log.Info("RegionPinger.RegionPingCoroutine() caught exception for ping.StartPing(). Exception: " + e + " Source: " + e.Source + " Message: " + e.Message);
                    break;
                }


                while (!this.ping.Done())
                {
                    if (sw.ElapsedMilliseconds >= MaxMillisecondsPerPing)
                    {
                        // if ping.Done() did not become true in MaxMilliseconsPerPing, ping.Successful is false and we apply MaxMilliseconsPerPing as rtt below
                        break;
                    }

                    yield return new WaitForSecondsRealtime(0.01f); // keep this loop tight, to avoid adding local lag to rtt.
                }


                sw.Stop();
                int rtt = this.ping.Successful ? (int)sw.ElapsedMilliseconds : MaxMillisecondsPerPing; // if the reply didn't match the sent ping
                this.rttResults.Add(rtt);


                rttSum += rtt;
                replyCount++;
                this.region.Ping = (int)((rttSum) / replyCount);

                int i = 4;
                while (!this.ping.Done() && i > 0)
                {
                    i--;
                    yield return new WaitForSeconds(0.1f);
                }

                yield return new WaitForSeconds(0.1f);
            }


            //Debug.Log("Done: "+ this.region.Code);
            this.Done = true;
            this.ping.Dispose();

            if (this.rttResults.Count > 1 && replyCount > 0)
            {
                int bestRtt = this.rttResults.Min();
                int worstRtt = this.rttResults.Max();
                int weighedRttSum = rttSum - worstRtt + bestRtt;
                this.region.Ping = (int)(weighedRttSum / replyCount); // now, we can create a weighted ping value
            }

            this.onDoneCall(this.region);
            yield return null;
        }
        #endif


        /// <summary>Gets this region's results as string summary.</summary>
        public string GetResults()
        {
            return string.Format("{0}: {1} ({2})", this.region.Code, this.region.Ping.ToString(), this.rttResults.ToStringFull());
        }

        /// <summary>
        /// Attempts to resolve a hostname into an IP string or returns empty string if that fails.
        /// </summary>
        /// <remarks>
        /// To be compatible with most platforms, the address family is checked like this:<br/>
        /// if (ipAddress.AddressFamily.ToString().Contains("6")) // ipv6...
        /// </remarks>
        /// <param name="hostName">Hostname to resolve.</param>
        /// <returns>IP string or empty string if resolution fails</returns>
        public static string ResolveHost(string hostName)
        {

			if (hostName.StartsWith("wss://"))
			{
				hostName = hostName.Substring(6);
			}
			if (hostName.StartsWith("ws://"))
			{
				hostName = hostName.Substring(5);
			}

            string ipv4Address = string.Empty;

            try
            {
                #if UNITY_WSA || NETFX_CORE || UNITY_WEBGL
                return hostName;
                #else

                IPAddress[] address = Dns.GetHostAddresses(hostName);
                if (address.Length == 1)
                {
                    return address[0].ToString();
                }

                // if we got more addresses, try to pick a IPv6 one
                // checking ipAddress.ToString() means we don't have to import System.Net.Sockets, which is not available on some platforms (Metro)
                for (int index = 0; index < address.Length; index++)
                {
                    IPAddress ipAddress = address[index];
                    if (ipAddress != null)
                    {
                        if (ipAddress.ToString().Contains(":"))
                        {
                            return ipAddress.ToString();
                        }
                        if (string.IsNullOrEmpty(ipv4Address))
                        {
                            ipv4Address = address.ToString();
                        }
                    }
                }
                #endif
            }
            catch (System.Exception e)
            {
                System.Diagnostics.Debug.WriteLine("RegionPinger.ResolveHost() caught an exception for Dns.GetHostAddresses(). Exception: " + e + " Source: " + e.Source + " Message: " + e.Message);
            }

            return ipv4Address;
        }
    }

    #if SUPPORTED_UNITY
    internal class MonoBehaviourEmpty : MonoBehaviour
    {
        internal Action<RegionHandler> onCompleteCall;
        private RegionHandler obj;

        public static MonoBehaviourEmpty BuildInstance(string id = null)
        {
            GameObject go = new GameObject(id ?? nameof(MonoBehaviourEmpty));
            DontDestroyOnLoad(go);

            return go.AddComponent<MonoBehaviourEmpty>();
        }

        public void SelfDestroy()
        {
            Destroy(this.gameObject);
        }

        void Update()
        {
            if (this.obj != null)
            {
                this.onCompleteCall(obj);
                this.obj = null;
                this.onCompleteCall = null;
                this.SelfDestroy();
            }
        }

        public void CompleteOnMainThread(RegionHandler obj)
        {
            this.obj = obj;
        }

        public void StartCoroutineAndDestroy(IEnumerator coroutine)
        {
            StartCoroutine(Routine());

            IEnumerator Routine()
            {
                yield return coroutine;
                this.SelfDestroy();
            }
        }
    }
    #endif
}


#endregion


#region Assets/Photon/Quantum/Runtime/Realtime/Code/Room.cs

// ----------------------------------------------------------------------------
// <copyright file="Room.cs" company="Exit Games GmbH">
// Photon Realtime API - Copyright (C) 2022 Exit Games GmbH
// </copyright>
// <summary>
// Resembles the properties and operations for a room.
// </summary>
// <author>developer@photonengine.com</author>
// ----------------------------------------------------------------------------



namespace Photon.Realtime
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using Photon.Client;

    #if SUPPORTED_UNITY
    using SupportClass = Photon.Client.SupportClass;
    #endif


    /// <summary>
    /// This class represents a room a client joins/joined.
    /// </summary>
    /// <remarks>
    /// Contains a list of current players, their properties and those of this room, too.
    /// A room instance has a number of "well known" properties like IsOpen, MaxPlayers which can be changed.
    /// Your own, custom properties can be set via SetCustomProperties() while being in the room.
    ///
    /// Typically, this class should be extended by a game-specific implementation with logic and extra features.
    /// </remarks>
    public class Room : RoomInfo
    {
        /// <summary>
        /// A reference to the RealtimeClient which is currently keeping the connection and state.
        /// </summary>
        public RealtimeClient RealtimeClient { get; set; }

        /// <summary>The name of a room. Unique identifier (per region and virtual appid) for a room/match.</summary>
        /// <remarks>The name can't be changed once it's set by the server.</remarks>
        public new string Name
        {
            get
            {
                return this.name;
            }

            internal set
            {
                this.name = value;
            }
        }

        private bool isOffline;

        /// <summary>True if this is an offline room (special case for PUN).</summary>
        public bool IsOffline
        {
            get
            {
                return isOffline;
            }

            private set
            {
                isOffline = value;
            }
        }

        /// <summary>
        /// Defines if the room can be joined.
        /// </summary>
        /// <remarks>
        /// This does not affect listing in a lobby but joining the room will fail if not open.
        /// If not open, the room is excluded from random matchmaking.
        /// Due to racing conditions, found matches might become closed while users are trying to join.
        /// Simply re-connect to master and find another.
        /// Use property "IsVisible" to not list the room.
        ///
        /// As part of RoomInfo this can't be set.
        /// As part of a Room (which the player joined), the setter will update the server and all clients.
        /// </remarks>
        public new bool IsOpen
        {
            get
            {
                return this.isOpen;
            }

            set
            {
                if (value != this.isOpen)
                {
                    if (!this.isOffline)
                    {
                        this.RealtimeClient.OpSetPropertiesOfRoom(new PhotonHashtable() { { GamePropertyKey.IsOpen, value } });
                    }
                }

                this.isOpen = value;
            }
        }

        /// <summary>
        /// Defines if the room is listed in its lobby.
        /// </summary>
        /// <remarks>
        /// Rooms can be created invisible, or changed to invisible.
        /// To change if a room can be joined, use property: open.
        ///
        /// As part of RoomInfo this can't be set.
        /// As part of a Room (which the player joined), the setter will update the server and all clients.
        /// </remarks>
        public new bool IsVisible
        {
            get
            {
                return this.isVisible;
            }

            set
            {
                if (value != this.isVisible)
                {
                    if (!this.isOffline)
                    {
                        this.RealtimeClient.OpSetPropertiesOfRoom(new PhotonHashtable() { { GamePropertyKey.IsVisible, value } });
                    }
                }

                this.isVisible = value;
            }
        }

        /// <summary>
        /// Sets a limit of players to this room. This property is synced and shown in lobby, too.
        /// If the room is full (players count == maxplayers), joining this room will fail.
        /// </summary>
        /// <remarks>
        /// As part of RoomInfo this can't be set.
        /// As part of a Room (which the player joined), the setter will update the server and all clients.
        /// </remarks>
        public new int MaxPlayers
        {
            get
            {
                return this.maxPlayers;
            }

            set
            {
                if (value >= 0 && value != this.maxPlayers)
                {
                    // the following code is for compatibility with old and new servers. old use MaxPlayers, which has to be byte typed. MaxPlayersInt is available on new servers to allow int typed MaxPlayer values.
                    // added to server 5.0.19.xyz / 6.0.19.xyz respectively
                    this.maxPlayers = value;
                    byte maxPlayersAsByte = value <= byte.MaxValue ? (byte)value : (byte)0;
                    if (!this.isOffline)
                    {
                        this.RealtimeClient.OpSetPropertiesOfRoom(new PhotonHashtable() { { GamePropertyKey.MaxPlayers, maxPlayersAsByte }, { GamePropertyKey.MaxPlayersInt, this.maxPlayers } });
                    }
                }
            }
        }

        /// <summary>The count of players in this Room (using this.Players.Count).</summary>
        public new int PlayerCount
        {
            get
            {
                if (this.Players == null)
                {
                    return 0;
                }

                return (byte)this.Players.Count;
            }
        }

        /// <summary>While inside a Room, this is the list of players who are also in that room.</summary>
        private Dictionary<int, Player> players = new Dictionary<int, Player>();

        /// <summary>While inside a Room, this is the list of players who are also in that room.</summary>
        public Dictionary<int, Player> Players
        {
            get
            {
                return this.players;
            }

            private set
            {
                this.players = value;
            }
        }

        /// <summary>
        /// List of users who are expected to join this room. In matchmaking, Photon blocks a slot for each of these UserIDs out of the MaxPlayers.
        /// </summary>
        /// <remarks>
        /// The corresponding feature in Photon is called "Slot Reservation" and can be found in the doc pages.
        /// Define expected players in the methods: <see cref="RealtimeClient.OpCreateRoom"/>, <see cref="RealtimeClient.OpJoinRoom"/> and <see cref="RealtimeClient.OpJoinRandomRoom"/>.
        /// </remarks>
        public string[] ExpectedUsers
        {
            get { return this.expectedUsers; }
        }

        /// <summary>Player Time To Live. How long any player can be inactive (due to disconnect or leave) before the user gets removed from the player list (freeing a slot).</summary>
        /// /// <remarks>If room.isOffline is true, no property will be set and there is no property-changed callback.</remarks>
        public int PlayerTtl
        {
            get { return this.playerTtl; }

            set
            {
                if (value != this.playerTtl)
                {
                    if (!this.isOffline)
                    {
                        this.RealtimeClient.OpSetPropertyOfRoom(GamePropertyKey.PlayerTtl, value);
                    }
                }

                this.playerTtl = value;
            }
        }

        /// <summary>Room Time To Live. How long a room stays available (and in server-memory), after the last player becomes inactive. After this time, the room gets persisted or destroyed.</summary>
        /// <remarks>If room.isOffline is true, no property will be set and there is no property-changed callback.</remarks>
        public int EmptyRoomTtl
        {
            get { return this.emptyRoomTtl; }

            set
            {
                if (value != this.emptyRoomTtl)
                {
                    if (!this.isOffline)
                    {
                        this.RealtimeClient.OpSetPropertyOfRoom(GamePropertyKey.EmptyRoomTtl, value);
                    }
                }

                this.emptyRoomTtl = value;
            }
        }

        /// <summary>
        /// The ID (actorNumber, actorNumber) of the player who's the master of this Room.
        /// Note: This changes when the current master leaves the room.
        /// </summary>
        public int MasterClientId {
            get { return this.masterClientId; }
            protected internal set { this.masterClientId = value; }
        }

        /// <summary>
        /// Gets a list of custom properties that are in the RoomInfo of the Lobby.
        /// This list is defined when creating the room and can't be changed afterwards. Compare: RealtimeClient.OpCreateRoom()
        /// </summary>
        /// <remarks>You could name properties that are not set from the beginning. Those will be synced with the lobby when added later on.</remarks>
        public object[] PropertiesListedInLobby
        {
            get
            {
                return this.propertiesListedInLobby;
            }

            private set
            {
                this.propertiesListedInLobby = value;
            }
        }

        /// <summary>
        /// Gets if this room cleans up the event cache when a player (actor) leaves.
        /// </summary>
        /// <remarks>
        /// This affects which events joining players get.
        ///
        /// Set in room creation via RoomOptions.CleanupCacheOnLeave.
        ///
        /// Within PUN, auto cleanup of events means that cached RPCs and instantiated networked objects are deleted from the room.
        /// </remarks>
        public bool AutoCleanUp
        {
            get
            {
                return this.autoCleanUp;
            }
        }

        /// <summary>Define if the client who calls SetProperties should receive the properties update event or not. </summary>
        public bool BroadcastPropertiesChangeToAll { get; private set; }
        /// <summary>Define if Join and Leave events should not be sent to clients in the room. </summary>
        public bool SuppressRoomEvents { get; private set; }
        /// <summary>Extends SuppressRoomEvents: Define if Join and Leave events but also the actors' list and their respective properties should not be sent to clients. </summary>
        public bool SuppressPlayerInfo { get; private set; }
        /// <summary>Define if UserIds of the players are broadcast in the room. Useful for FindFriends and reserving slots for expected users.</summary>
        public bool PublishUserId { get; private set; }
        /// <summary>Define if actor or room properties with null values are removed on the server or kept.</summary>
        public bool DeleteNullProperties { get; private set; }
        /// <summary>The room's lobby (derived/tracked by the parameters of join, join random and create room operations).</summary>
        public TypedLobby Lobby { get; internal set; }

        #if SERVERSDK
        /// <summary>Define if rooms should have unique UserId per actor and that UserIds are used instead of actor number in rejoin.</summary>
        public bool CheckUserOnJoin { get; private set; }
        #endif


        /// <summary>Creates a Room (representation) with given name and properties and the "listing options" as provided by parameters.</summary>
        /// <param name="roomName">Name of the room (can be null until it's actually created on server).</param>
        /// <param name="options">Room options.</param>
        /// <param name="isOffline">True when using the special case for offline rooms in PUN.</param>
        public Room(string roomName, RoomOptions options, bool isOffline = false) : base(roomName, options != null ? options.CustomRoomProperties : null)
        {
            // base() sets name and (custom)properties. here we set "well known" properties
            if (options != null)
            {
                this.isVisible = options.IsVisible;
                this.isOpen = options.IsOpen;
                this.maxPlayers = options.MaxPlayers;
                this.propertiesListedInLobby = options.CustomRoomPropertiesForLobby;
                //this.playerTtl = options.PlayerTtl;       // set via well known properties
                //this.emptyRoomTtl = options.EmptyRoomTtl; // set via well known properties
            }

            this.isOffline = isOffline;
        }


        /// <summary>Read (received) room option flags into related bool parameters.</summary>
        /// <remarks>This is for internal use. The operation response for join and create room operations is read this way.</remarks>
        /// <param name="roomFlags"></param>
        internal void InternalCacheRoomFlags(int roomFlags)
        {
            this.BroadcastPropertiesChangeToAll = (roomFlags & (int)RoomOptionBit.BroadcastPropsChangeToAll) != 0;
            this.SuppressRoomEvents = (roomFlags & (int)RoomOptionBit.SuppressRoomEvents) != 0;
            this.SuppressPlayerInfo = (roomFlags & (int)RoomOptionBit.SuppressPlayerInfo) != 0;
            this.PublishUserId = (roomFlags & (int)RoomOptionBit.PublishUserId) != 0;
            this.DeleteNullProperties = (roomFlags & (int)RoomOptionBit.DeleteNullProps) != 0;
            #if SERVERSDK
            this.CheckUserOnJoin = (roomFlags & (int)RoomOptionBit.CheckUserOnJoin) != 0;
            #endif
            this.autoCleanUp = (roomFlags & (int)RoomOptionBit.DeleteCacheOnLeave) != 0;
        }

        /// <summary>Internal method to read properties from a PhotonHashtable to individual fields of the room (e.g. isOpen, maxPlayers etc.).</summary>
        /// <param name="propertiesToCache">Set of properties to read and apply to fields.</param>
        protected internal void InternalCacheProperties(PhotonHashtable propertiesToCache)
        {
            int oldMasterId = this.masterClientId;

            this.InternalCachePropertiesRoomInfo(propertiesToCache);    // important: updating the properties fields has no way to do callbacks on change

            if (oldMasterId != 0 && this.masterClientId != oldMasterId)
            {
                this.RealtimeClient.InRoomCallbackTargets.OnMasterClientSwitched(this.GetPlayer(this.masterClientId));
            }
        }

        /// <summary>
        /// Updates and synchronizes this Room's Custom Properties. Optionally, expectedProperties can be provided as condition.
        /// </summary>
        /// <remarks>
        /// Custom Properties are a set of string keys and arbitrary values which is synchronized
        /// for the players in a Room. They are available when the client enters the room, as
        /// they are in the response of OpJoin and OpCreate.
        ///
        /// Custom Properties either relate to the (current) Room or a Player (in that Room).
        ///
        /// Both classes locally cache the current key/values and make them available as
        /// property: CustomProperties. This is provided only to read them.
        /// You must use the method SetCustomProperties to set/modify them.
        ///
        /// Any client can set any Custom Properties anytime (when in a room).
        /// It's up to the game logic to organize how they are best used.
        ///
        /// You should call SetCustomProperties only with key/values that are new or changed. This reduces
        /// traffic and performance.
        ///
        /// Unless you define some expectedProperties, setting key/values is always permitted.
        /// In this case, the property-setting client will not receive the new values from the server but
        /// instead update its local cache in SetCustomProperties.
        ///
        /// If you define expectedProperties, the server will skip updates if the server property-cache
        /// does not contain all expectedProperties with the same values.
        /// In this case, the property-setting client will get an update from the server and update it's
        /// cached key/values at about the same time as everyone else.
        ///
        /// The benefit of using expectedProperties can be only one client successfully sets a key from
        /// one known value to another.
        /// As example: Store who owns an item in a Custom Property "ownedBy". It's 0 initally.
        /// When multiple players reach the item, they all attempt to change "ownedBy" from 0 to their
        /// actorNumber. If you use expectedProperties {"ownedBy", 0} as condition, the first player to
        /// take the item will have it (and the others fail to set the ownership).
        ///
        /// Properties get saved with the game state for Turnbased games (which use IsPersistent = true).
        /// </remarks>
        /// <param name="propertiesToSet">PhotonHashtable of Custom Properties that changes.</param>
        /// <param name="expectedValues">Provide some keys/values to use as condition for setting the new values. Client must be in room.</param>
        /// <returns>
        /// False if propertiesToSet is null or empty or have no keys (of allowed types).
        /// True in offline mode even if expectedProperties are used.
        /// Otherwise, returns if this operation could be sent to the server.
        /// </returns>
        public virtual bool SetCustomProperties(PhotonHashtable propertiesToSet, PhotonHashtable expectedValues = null)
        {
            if (!propertiesToSet.CustomPropKeyTypesValid())
            {
                Log.Error("Room.SetCustomProperties() failed. Parameter propertiesToSet must be non-null, not empty and contain only int or string keys.", this.RealtimeClient.LogLevel);
                return false;
            }

            if (expectedValues != null && !expectedValues.CustomPropKeyTypesValid())
            {
                Log.Error("Room.SetCustomProperties() failed. Parameter expectedValues  must contain only int or string keys if it is not null.", this.RealtimeClient.LogLevel);
                return false;
            }

            if (this.isOffline)
            {
                // Merge and delete values.
                this.CustomProperties.MergeValidCustomProperties(propertiesToSet);
                this.CustomProperties.StripKeysWithNullValues();

                // invoking callbacks
                this.RealtimeClient.InRoomCallbackTargets.OnRoomPropertiesUpdate(propertiesToSet);
            }
            else
            {
                // send (sync) these new values if in online room
                return this.RealtimeClient.OpSetPropertiesOfRoom(propertiesToSet, expectedValues);
            }

            return true;
        }

        /// <summary>
        /// Enables you to define the properties available in the lobby if not all properties are needed to pick a room.
        /// </summary>
        /// <remarks>
        /// Limit the amount of properties sent to users in the lobby to improve speed and stability.
        /// </remarks>
        /// <param name="lobbyProps">An array of custom room property names to forward to the lobby.</param>
        /// <returns>If the operation could be sent to the server.</returns>
        public bool SetPropertiesListedInLobby(object[] lobbyProps)
        {
            if (this.isOffline)
            {
                return false;
            }

            if (!lobbyProps.CustomPropKeyTypesValid(true))
            {
                Log.Error("Room.SetPropertiesListedInLobby() failed. Parameter lobbyProps can be null, have zero items or all items must be int or string.", this.RealtimeClient.LogLevel);
                return false;
            }

            PhotonHashtable customProps = new PhotonHashtable();
            customProps[GamePropertyKey.PropsListedInLobby] = lobbyProps;
            return this.RealtimeClient.OpSetPropertiesOfRoom(customProps);
        }


        /// <summary>Removes a player from this room's Players Dictionary.</summary>
        /// <remarks>
        /// This is internally used by the Realtime API. There is usually no need to remove players yourself.
        /// This is not a way to "kick" players.
        /// </remarks>
        protected internal virtual void RemovePlayer(Player player)
        {
            this.Players.Remove(player.ActorNumber);
            player.RoomReference = null;
        }

        /// <summary>
        /// Removes a player from this room's Players Dictionary.
        /// </summary>
        protected internal virtual void RemovePlayer(int id)
        {
            this.RemovePlayer(this.GetPlayer(id));
        }

        /// <summary>
        /// Asks the server to assign another player as Master Client of your current room.
        /// </summary>
        /// <remarks>
        /// RaiseEvent has the option to send messages only to the Master Client of a room.
        /// SetMasterClient affects which client gets those messages.
        ///
        /// This method calls an operation on the server to set a new Master Client, which takes a roundtrip.
        /// In case of success, this client and the others get the new Master Client from the server.
        ///
        /// SetMasterClient tells the server which current Master Client should be replaced with the new one.
        /// It will fail, if anything switches the Master Client moments earlier. There is no callback for this
        /// error. All clients should get the new Master Client assigned by the server anyways.
        ///
        /// See also: MasterClientId
        /// </remarks>
        /// <param name="masterClientPlayer">The player to become the next Master Client.</param>
        /// <returns>False when this operation couldn't be done currently. Requires a v4 Photon Server.</returns>
        public bool SetMasterClient(Player masterClientPlayer)
        {
            if (this.isOffline)
            {
                return false;
            }
            PhotonHashtable newProps = new PhotonHashtable() { { GamePropertyKey.MasterClientId, masterClientPlayer.ActorNumber } };
            PhotonHashtable prevProps = new PhotonHashtable() { { GamePropertyKey.MasterClientId, this.MasterClientId } };
            return this.RealtimeClient.OpSetPropertiesOfRoom(newProps, prevProps);
        }

        /// <summary>
        /// Checks if the player is in the room's list already and calls StorePlayer() if not.
        /// </summary>
        /// <param name="player">The new player - identified by ID.</param>
        /// <returns>False if the player could not be added (cause it was in the list already).</returns>
        public virtual bool AddPlayer(Player player)
        {
            if (!this.Players.ContainsKey(player.ActorNumber))
            {
                this.StorePlayer(player);
                return true;
            }

            return false;
        }

        /// <summary>
        /// Updates a player reference in the Players dictionary (no matter if it existed before or not).
        /// </summary>
        /// <param name="player">The Player instance to insert into the room.</param>
        public virtual Player StorePlayer(Player player)
        {
            this.Players[player.ActorNumber] = player;
            player.RoomReference = this;

            //// while initializing the room, the players are not guaranteed to be added in-order
            //if (this.MasterClientId == 0 || player.ActorNumber < this.MasterClientId)
            //{
            //    this.masterClientId = player.ActorNumber;
            //}

            return player;
        }

        /// <summary>
        /// Tries to find the player with given actorNumber (a.k.a. ID).
        /// Only useful when in a Room, as IDs are only valid per Room.
        /// </summary>
        /// <param name="id">ID to look for.</param>
        /// <param name="findMaster">If true, the Master Client is returned for ID == 0.</param>
        /// <returns>The player with the ID or null.</returns>
        public virtual Player GetPlayer(int id, bool findMaster = false)
        {
            int idToFind = (findMaster && id == 0) ? this.MasterClientId : id;

            Player result = null;
            this.Players.TryGetValue(idToFind, out result);

            return result;
        }

        /// <summary>
        /// Attempts to remove all current expected users from the server's Slot Reservation list.
        /// </summary>
        /// <remarks>
        /// Note that this operation can conflict with new/other users joining. They might be
        /// adding users to the list of expected users before or after this client called ClearExpectedUsers.
        ///
        /// This room's expectedUsers value will update, when the server sends a successful update.
        ///
        /// Internals: This methods wraps up setting the ExpectedUsers property of a room.
        /// </remarks>
        /// <returns>If the operation could be sent to the server.</returns>
        public bool ClearExpectedUsers()
        {
            if (this.ExpectedUsers == null || this.ExpectedUsers.Length == 0)
            {
                return false;
            }
            return this.SetExpectedUsers(new string[0], this.ExpectedUsers);
        }

        /// <summary>
        /// Attempts to update the expected users from the server's Slot Reservation list.
        /// </summary>
        /// <remarks>
        /// Note that this operation can conflict with new/other users joining. They might be
        /// adding users to the list of expected users before or after this client called SetExpectedUsers.
        ///
        /// This room's expectedUsers value will update, when the server sends a successful update.
        ///
        /// Internals: This methods wraps up setting the ExpectedUsers property of a room.
        /// </remarks>
        /// <param name="newExpectedUsers">The new array of UserIDs to be reserved in the room.</param>
        /// <returns>If the operation could be sent to the server.</returns>
        public bool SetExpectedUsers(string[] newExpectedUsers)
        {
            if (newExpectedUsers == null || newExpectedUsers.Length == 0)
            {
                Log.Error("SetExpectedUsers() failed. Parameter newExpectedUsers array is null or empty. To set no expected users, call Room.ClearExpectedUsers() instead.", this.RealtimeClient.LogLevel);
                return false;
            }
            return this.SetExpectedUsers(newExpectedUsers, this.ExpectedUsers);
        }

        private bool SetExpectedUsers(string[] newExpectedUsers, string[] currentKnownExpectedUsers)
        {
            if (this.isOffline)
            {
                return false;
            }
            PhotonHashtable gameProperties = new PhotonHashtable(1);
            gameProperties.Add(GamePropertyKey.ExpectedUsers, newExpectedUsers);

            PhotonHashtable expectedProperties = new PhotonHashtable(1);
            expectedProperties.Add(GamePropertyKey.ExpectedUsers, currentKnownExpectedUsers);

            return this.RealtimeClient.OpSetPropertiesOfRoom(gameProperties, expectedProperties);
        }

        /// <summary>Returns a summary of this Room instance as string.</summary>
        /// <returns>Summary of this Room instance.</returns>
        public override string ToString()
        {
            return $"Room: '{this.name}' {(this.isVisible ? "visible" : "hidden")},{(this.isOpen ? "open" : "closed")} {this.PlayerCount}/{this.maxPlayers} players {(this.Lobby == null ? "DefaultLobby" : this.Lobby.ToString())}.";
        }

        /// <summary>Returns a summary of this Room instance as longer string, including Custom Properties.</summary>
        /// <returns>Summary of this Room instance.</returns>
        public new string ToStringFull()
        {
            return $"Room: '{this.name}' {(this.isVisible ? "visible" : "hidden")},{(this.isOpen ? "open" : "closed")} {this.PlayerCount}/{this.maxPlayers} players {(this.Lobby == null ? "DefaultLobby" : this.Lobby.ToString())}.\n  customProps: {this.CustomProperties.ToStringFull()}";
        }
    }
}

#endregion


#region Assets/Photon/Quantum/Runtime/Realtime/Code/RoomInfo.cs

// ----------------------------------------------------------------------------
// <copyright file="RoomInfo.cs" company="Exit Games GmbH">
// Photon Realtime API - Copyright (C) 2022 Exit Games GmbH
// </copyright>
// <summary>
// Defines which info is available about rooms via the lobby.
// </summary>
// <author>developer@photonengine.com</author>
// ----------------------------------------------------------------------------



namespace Photon.Realtime
{
    using System;
    using System.Collections;
    using Photon.Client;

    #if SUPPORTED_UNITY
    using SupportClass = Photon.Client.SupportClass;
    #endif


    /// <summary>
    /// A simplified room with just the info required to list and join, used for the room listing in the lobby.
    /// The properties are not settable (IsOpen, MaxPlayers, etc).
    /// </summary>
    /// <remarks>
    /// This class resembles info about available rooms, as sent by the Master server's lobby.
    /// Consider all values as readonly. None are synced (only updated by events by server).
    /// </remarks>
    public class RoomInfo
    {
        /// <summary>Used in lobby, to mark rooms that are no longer listed (for being full, closed or hidden).</summary>
        public bool RemovedFromList;

        /// <summary>Backing field for property.</summary>
        private PhotonHashtable customProperties = new PhotonHashtable();

        /// <summary>Backing field for property.</summary>
        protected int maxPlayers = 0;

        /// <summary>Backing field for property.</summary>
        protected int emptyRoomTtl = 0;

        /// <summary>Backing field for property.</summary>
        protected int playerTtl = 0;

        /// <summary>Backing field for property.</summary>
        protected string[] expectedUsers;

        /// <summary>Backing field for property.</summary>
        protected bool isOpen = true;

        /// <summary>Backing field for property.</summary>
        protected bool isVisible = true;

        /// <summary>Backing field for property. False unless the GameProperty is set to true (else it's not sent).</summary>
        protected bool autoCleanUp = true;

        /// <summary>Backing field for property.</summary>
        protected string name;

        /// <summary>Backing field for master client id (actorNumber). defined by server in room props and ev leave.</summary>
        protected int masterClientId;

        /// <summary>Backing field for property.</summary>
        protected object[] propertiesListedInLobby;

        /// <summary>Read-only "cache" of custom properties of a room. Set via Room.SetCustomProperties (not available for RoomInfo class!).</summary>
        /// <remarks>All keys are string-typed and the values depend on the game/application.</remarks>
        /// <see cref="Room.SetCustomProperties"/>
        public PhotonHashtable CustomProperties
        {
            get
            {
                return this.customProperties;
            }
        }

        /// <summary>The name of a room. Unique identifier for a room/match (per AppId + game-Version).</summary>
        public string Name
        {
            get
            {
                return this.name;
            }
        }

        /// <summary>
        /// Count of players currently in room. This property is overwritten by the Room class (used when you're in a Room).
        /// </summary>
        public int PlayerCount { get; private set; }

        /// <summary>
        /// The limit of players for this room. This property is shown in lobby, too.
        /// If the room is full (players count == maxplayers), joining this room will fail.
        /// </summary>
        /// <remarks>
        /// As part of RoomInfo this can't be set.
        /// As part of a Room (which the player joined), the setter will update the server and all clients.
        /// </remarks>
        public int MaxPlayers
        {
            get
            {
                return this.maxPlayers;
            }
        }

        /// <summary>
        /// Defines if the room can be joined.
        /// This does not affect listing in a lobby but joining the room will fail if not open.
        /// If not open, the room is excluded from random matchmaking.
        /// Due to racing conditions, found matches might become closed even while you join them.
        /// Simply re-connect to master and find another.
        /// Use property "IsVisible" to not list the room.
        /// </summary>
        /// <remarks>
        /// As part of RoomInfo this can't be set.
        /// As part of a Room (which the player joined), the setter will update the server and all clients.
        /// </remarks>
        public bool IsOpen
        {
            get
            {
                return this.isOpen;
            }
        }

        /// <summary>
        /// Defines if the room is listed in its lobby.
        /// Rooms can be created invisible, or changed to invisible.
        /// To change if a room can be joined, use property: open.
        /// </summary>
        /// <remarks>
        /// As part of RoomInfo this can't be set.
        /// As part of a Room (which the player joined), the setter will update the server and all clients.
        /// </remarks>
        public bool IsVisible
        {
            get
            {
                return this.isVisible;
            }
        }

        /// <summary>
        /// Constructs a RoomInfo to be used in room listings in lobby.
        /// </summary>
        /// <param name="roomName">Name of the room and unique ID at the same time.</param>
        /// <param name="roomProperties">Properties for this room.</param>
        protected internal RoomInfo(string roomName, PhotonHashtable roomProperties)
        {
            this.InternalCachePropertiesRoomInfo(roomProperties);

            this.name = roomName;
        }

        /// <summary>
        /// Makes RoomInfo comparable (by name).
        /// </summary>
        public override bool Equals(object other)
        {
            RoomInfo otherRoomInfo = other as RoomInfo;
            return (otherRoomInfo != null && this.Name.Equals(otherRoomInfo.name));
        }

        /// <summary>
        /// Accompanies Equals, using the name's HashCode as return.
        /// </summary>
        /// <returns></returns>
        public override int GetHashCode()
        {
            return this.name.GetHashCode();
        }


        /// <summary>Returns most interesting room values as string.</summary>
        /// <returns>Summary of this RoomInfo instance.</returns>
        public override string ToString()
        {
            return string.Format("Room: '{0}' {1},{2} {4}/{3} players.{5}", this.name, this.isVisible ? "visible" : "hidden", this.isOpen ? "open" : "closed", this.maxPlayers, this.PlayerCount, this.RemovedFromList ? " removed!":"");
        }

        /// <summary>Returns most interesting room values as string, including custom properties.</summary>
        /// <returns>Summary of this RoomInfo instance.</returns>
        public string ToStringFull()
        {
            return string.Format("Room: '{0}' {1},{2} {4}/{3} players.\ncustomProps: {5}", this.name, this.isVisible ? "visible" : "hidden", this.isOpen ? "open" : "closed", this.maxPlayers, this.PlayerCount, this.customProperties.ToStringFull());
        }

        /// <summary>Copies "well known" properties to fields (IsVisible, etc) and caches the custom properties (string-keys only) in a local hashtable.</summary>
        /// <param name="propertiesToCache">New or updated properties to store in this RoomInfo.</param>
        protected internal void InternalCachePropertiesRoomInfo(PhotonHashtable propertiesToCache)
        {
            if (propertiesToCache == null || propertiesToCache.Count == 0 || this.customProperties.Equals(propertiesToCache))
            {
                return;
            }

            // check of this game was removed from the list. in that case, we don't
            // need to read any further properties
            // list updates will remove this game from the game listing
            if (propertiesToCache.ContainsKey(GamePropertyKey.Removed))
            {
                this.RemovedFromList = (bool)propertiesToCache[GamePropertyKey.Removed];
                if (this.RemovedFromList)
                {
                    return;
                }
            }

            // fetch the "well known" properties of the room, if available
            if (propertiesToCache.ContainsKey(GamePropertyKey.MaxPlayersInt))
            {
                this.maxPlayers = Convert.ToInt32(propertiesToCache[GamePropertyKey.MaxPlayersInt]);
            }
            else if (propertiesToCache.ContainsKey(GamePropertyKey.MaxPlayers))
            {
                this.maxPlayers = Convert.ToInt32(propertiesToCache[GamePropertyKey.MaxPlayers]);
            }


            if (propertiesToCache.ContainsKey(GamePropertyKey.IsOpen))
            {
                this.isOpen = (bool)propertiesToCache[GamePropertyKey.IsOpen];
            }

            if (propertiesToCache.ContainsKey(GamePropertyKey.IsVisible))
            {
                this.isVisible = (bool)propertiesToCache[GamePropertyKey.IsVisible];
            }

            if (propertiesToCache.ContainsKey(GamePropertyKey.PlayerCount))
            {
                this.PlayerCount = Convert.ToInt32(propertiesToCache[GamePropertyKey.PlayerCount]);
            }

            if (propertiesToCache.ContainsKey(GamePropertyKey.CleanupCacheOnLeave))
            {
                this.autoCleanUp = (bool)propertiesToCache[GamePropertyKey.CleanupCacheOnLeave];
            }

            if (propertiesToCache.ContainsKey(GamePropertyKey.MasterClientId))
            {
                this.masterClientId = (int)propertiesToCache[GamePropertyKey.MasterClientId];
            }

            if (propertiesToCache.ContainsKey(GamePropertyKey.PropsListedInLobby))
            {
                this.propertiesListedInLobby = propertiesToCache[GamePropertyKey.PropsListedInLobby] as object[];
            }

            if (propertiesToCache.ContainsKey((byte)GamePropertyKey.ExpectedUsers))
            {
                this.expectedUsers = (string[])propertiesToCache[GamePropertyKey.ExpectedUsers];
            }

            if (propertiesToCache.ContainsKey((byte)GamePropertyKey.EmptyRoomTtl))
            {
                this.emptyRoomTtl = (int)propertiesToCache[GamePropertyKey.EmptyRoomTtl];
            }

            if (propertiesToCache.ContainsKey((byte)GamePropertyKey.PlayerTtl))
            {
                this.playerTtl = (int)propertiesToCache[GamePropertyKey.PlayerTtl];
            }

            // merge the custom properties (from your application) to the cache (only string-typed keys will be kept)
            this.customProperties.MergeValidCustomProperties(propertiesToCache);
            this.customProperties.StripKeysWithNullValues();
        }
    }
}


#endregion


#region Assets/Photon/Quantum/Runtime/Realtime/Code/RoomOptions.cs

// -----------------------------------------------------------------------------
// <copyright company="Exit Games GmbH">
// Photon Realtime API - Copyright (C) 2022 Exit Games GmbH
// </copyright>
// <summary>Room creation options.</summary>
// <author>developer@photonengine.com</author>
// -----------------------------------------------------------------------------


namespace Photon.Realtime
{
    using Photon.Client;


    /// <summary>Wraps up common room properties needed when you create rooms. Read the individual entries for more details.</summary>
    /// <remarks>This directly maps to the fields in the Room class.</remarks>
    public class RoomOptions
    {
        /// <summary>Defines if this room is listed in the lobby. If not, it also is not joined randomly.</summary>
        /// <remarks>
        /// A room that is not visible will be excluded from the room lists that are sent to the clients in lobbies.
        /// An invisible room can be joined by name but is excluded from random matchmaking.
        ///
        /// Use this to "hide" a room and simulate "private rooms". Players can exchange a roomname and create it
        /// invisible to avoid anyone else joining it.
        /// </remarks>
        public bool IsVisible { get { return this.isVisible; } set { this.isVisible = value; } }
        private bool isVisible = true;

        /// <summary>Defines if this room can be joined at all.</summary>
        /// <remarks>
        /// If a room is closed, no player can join this. As example this makes sense when 3 of 4 possible players
        /// start their gameplay early and don't want anyone to join during the game.
        /// The room can still be listed in the lobby (set isVisible to control lobby-visibility).
        /// </remarks>
        public bool IsOpen { get { return this.isOpen; } set { this.isOpen = value; } }
        private bool isOpen = true;

        /// <summary>Max number of players that can be in the room at any time. 0 means "no limit".</summary>
        public int MaxPlayers;

        /// <summary>Time To Live (TTL) for an 'actor' in a room. If a client disconnects, this actor is inactive first and removed after this timeout. In milliseconds.</summary>
        /// <remarks>
        /// A non-zero value is required to enable rejoin: a positive value keeps the actor inactive for that many
        /// milliseconds, after which they are removed; -1 keeps the actor in the room for the lifetime of the room.
        /// 0 (default) removes a disconnected actor immediately and no rejoin is possible.
        /// </remarks>
        public int PlayerTtl;

        /// <summary>Time To Live (TTL) for a room when the last player leaves. Keeps room in memory for case a player re-joins soon. Useful together with PlayerTtl &gt; 0 so inactive players can rejoin an otherwise empty room. In milliseconds.</summary>
        public int EmptyRoomTtl;

        /// <summary>Removes a user's events and properties from the room when a user leaves.</summary>
        /// <remarks>
        /// This makes sense when in rooms where players can't place items in the room and just vanish entirely.
        /// When you disable this, the event history can become too long to load if the room stays in use indefinitely.
        /// Default: true. Cleans up the cache and props of leaving users.
        /// </remarks>
        public bool CleanupCacheOnLeave { get { return this.cleanupCacheOnLeave; } set { this.cleanupCacheOnLeave = value; } }
        private bool cleanupCacheOnLeave = true;

        /// <summary>The room's custom properties to set. Use string keys!</summary>
        /// <remarks>
        /// Custom room properties are any key-values you need to define the game's setup.
        /// The shorter your keys are, the better.
        /// Example: Map, Mode (could be "m" when used with "Map"), TileSet (could be "t").
        /// </remarks>
        public PhotonHashtable CustomRoomProperties;

        /// <summary>Defines the custom room properties that get listed in the lobby.</summary>
        /// <remarks>
        /// Name the custom room properties that should be available to clients that are in a lobby.
        /// Use with care. Unless a custom property is essential for matchmaking or user info, it should
        /// not be sent to the lobby, which causes traffic and delays for clients in the lobby.
        ///
        /// Default: No custom properties are sent to the lobby.
        /// </remarks>
        public object[] CustomRoomPropertiesForLobby;

        /// <summary>Informs the server of the expected plugin setup.</summary>
        /// <remarks>
        /// The operation will fail in case of a plugin mismatch returning error code PluginMismatch 32757(0x7FFF - 10).
        /// Setting string[]{} means the client expects no plugin to be setup.
        /// Note: for backwards compatibility null omits any check.
        /// </remarks>
        public string[] Plugins;

        /// <summary>
        /// Tells the server to skip room events for joining and leaving players.
        /// </summary>
        /// <remarks>
        /// Using this makes the client unaware of the other players in a room.
        /// That can save some traffic if you have some server logic that updates players
        /// but it can also limit the client's usability.
        ///
        /// Not fully supported in v5. Do not enable in production without consulting Photon support.
        /// </remarks>
        public bool SuppressRoomEvents { get; set; }

        /// <summary>Disables events join and leave from the server as well as property broadcasts in a room (to minimize traffic)</summary>
        /// <remarks>
        /// Stricter than SuppressRoomEvents: also suppresses player property updates and the player list itself,
        /// so the client does not learn about other players at all.
        ///
        /// Not fully supported in v5. Do not enable in production without consulting Photon support.
        /// </remarks>
        public bool SuppressPlayerInfo { get; set; }

        /// <summary>
        /// Defines if the UserIds of players get "published" in the room. Useful for FindFriends, if players want to play another game together.
        /// </summary>
        /// <remarks>
        /// When you set this to true, Photon will publish the UserIds of the players in that room.
        /// In that case, you can use PhotonPlayer.userId, to access any player's userID.
        /// This is useful for FindFriends and to set "expected users" to reserve slots in a room.
        /// </remarks>
        public bool PublishUserId { get; set; }

        /// <summary>Optionally, properties get deleted, when null gets assigned as value. Defaults to off / false.</summary>
        /// <remarks>
        /// When Op SetProperties is setting a key's value to null, the server and clients should remove the key/value from the Custom Properties.
        /// By default, the server keeps the keys (and null values) and sends them to joining players.
        ///
        /// Important: Only when SetProperties does a "broadcast", the change (key, value = null) is sent to clients to update accordingly.
        /// This applies to Custom Properties for rooms and actors/players.
        /// </remarks>
        public bool DeleteNullProperties { get; set; }

        /// <summary>By default, property changes are sent back to the client that's setting them to avoid de-sync when properties are set concurrently.</summary>
        /// <remarks>
        /// This option is enabled by default to fix this scenario:
        ///
        /// 1) On server, room property ABC is set to value FOO, which triggers notifications to all the clients telling them that the property changed.
        /// 2) While that notification is in flight, a client sets the ABC property to value BAR.
        /// 3) Client receives notification from the server and changes it�s local copy of ABC to FOO.
        /// 4) Server receives the set operation and changes the official value of ABC to BAR, but never notifies the client that sent the set operation that the value is now BAR.
        ///
        /// Without this option, the client that set the value to BAR never hears from the server that the official copy has been updated to BAR, and thus gets stuck with a value of FOO.
        /// </remarks>
        public bool BroadcastPropsChangeToAll { get { return this.broadcastPropsChangeToAll; } set { this.broadcastPropsChangeToAll = value; } }
        private bool broadcastPropsChangeToAll = true;

        #if SERVERSDK
        public bool CheckUserOnJoin { get; set; }
        #endif
    }
}

#endregion

#endif

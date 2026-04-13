using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;

using ServiceStack.Text;
using WebSocket4Net;

using Interfaces = Alchemy.Common.Interfaces;
using System.Globalization;

namespace Alchemy.Client.Async
{
    public class AlchemyClient : Interfaces.ISocketClient
    {
        static readonly Dictionary<string, Action<AlchemyClient, Common.Message, string>> _handlers = new Dictionary<string, Action<AlchemyClient, Common.Message, string>>(StringComparer.OrdinalIgnoreCase)
        {
            {"JOBS", JobsClient.Handle},
            {"LOCKS", SystemClient.Handle},
            {"KEYVALUES", KeyValuesClient.Handle},
        };

        WebSocket socket;
        internal readonly BaseClient Base;

        public event EventHandler<EventArgs> Opened;
        public event EventHandler<EventArgs> Closed;

        public Guid Id { get; private set; }
        public string Host { get; private set; }
        public string Path { get; private set; }
        public string SubProtocol { get; private set; }
        public bool IsAvailable { get { return socket.State == WebSocketState.Open; } }
        public bool IsStateful { get { return true; } }
        public Common.SocketType Type { get { return Common.SocketType.WebSocket; } }
        public string Domain { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }

        public JobsClient Jobs { get; private set; }
        public LocksClient Locks { get; private set; }
        public KeyValuesClient KeyValues { get; private set; }
        public SystemClient System { get; private set; }

        public bool Send(string message)
        {
            if (socket.State == WebSocketState.Open)
            {
                socket.Send(message);
                return true;
            }
            return false;
        }
        public bool Send(byte[] message)
        {
            if (socket.State == WebSocketState.Open && socket.SupportBinary && message != null)
            {
                socket.Send(message, 0, message.Length);
                return true;
            }
            return false;
        }

        public void Open()
        {
            socket.Open();
        }
        public void Close()
        {
            if (socket.State == WebSocketState.Connecting || socket.State == WebSocketState.Open)
                try
                {
                    socket.Close();
                }
                catch (Exception)
                {
                }
        }

        string BuildUri()
        {
            if (Host.EndsWith("/", StringComparison.OrdinalIgnoreCase))
                if (Path.StartsWith("/", StringComparison.OrdinalIgnoreCase))
                    return string.Format(CultureInfo.InvariantCulture, "{0}{1}", Host, Path.Substring(1));
                else
                    return string.Format(CultureInfo.InvariantCulture, "{0}{1}", Host, Path);
            else
                if (Path.StartsWith("/", StringComparison.OrdinalIgnoreCase))
                    return string.Format(CultureInfo.InvariantCulture, "{0}{1}", Host, Path);
                else
                    return string.Format(CultureInfo.InvariantCulture, "{0}/{1}", Host, Path);
        }

        void socket_Opened(object sender, EventArgs e)
        {
        }
        void socket_DataReceived(object sender, WebSocket4Net.DataReceivedEventArgs e)
        {

        }
        void socket_MessageReceived(object sender, MessageReceivedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(e.Message))
            {
                try
                {
                    var message = JsonSerializer.DeserializeFromString<Common.Message>(e.Message);
                    Action<AlchemyClient, Common.Message, string> action;
                    if (!_handlers.TryGetValue(message.Application, out action))
                        action = BaseClient.Handle;
                    action(this, message, e.Message);
                }

#if DEBUG
                catch (Exception ex)
                {
                    Debugger.Log(0, "Error", ex.Message);
                }
#else
                catch (Exception)
                {
                    throw;
                }
#endif
            }
        }
        void socket_Error(object sender, SuperSocket.ClientEngine.ErrorEventArgs e)
        {

        }
        void socket_Closed(object sender, EventArgs e)
        {
            if (this.Closed != null)
                this.Closed(this, e);
        }

        void Base_ConnectedUpdate(object sender, MessageReceivedEventArgs<Common.Payloads.Updates.Base.Connected> e)
        {
            Guid _contextId;
            if (Guid.TryParse(e.Message.Payload.ContextId, out _contextId))
            {
                this.Path = e.Message.Payload.Path;
                this.Id = _contextId;
                Base.Version();
            }
        }
        void Base_VersionResponse(object sender, MessageReceivedEventArgs<Common.Payloads.Responses.VersionResponse> e)
        {
            if (!string.IsNullOrWhiteSpace(Domain) && !string.IsNullOrWhiteSpace(Username))
                Base.Authenticate(Domain, Username, Password);
        }
        void Base_AuthenticateResponse(object sender, MessageReceivedEventArgs<Common.Payloads.Responses.AuthenticateResponse> e)
        {
            if (e.Message.Payload.Status == Common.ResponseStatus.Success)
                Opened(this, new EventArgs());
        }

        public AlchemyClient(string host, string path, Guid? id, string domain, string username, string password)
        {
            Base = new BaseClient(this);
            Jobs = new JobsClient(this);
            Locks = new LocksClient(this);
            KeyValues = new KeyValuesClient(this);
            System = new SystemClient(this);

            SubProtocol = "Jobs";
            Id = id.GetValueOrDefault(Guid.Empty);
            Host = host;
            Path = path;
            Domain = domain;
            Username = username;
            Password = password;

            socket = new WebSocket(BuildUri(), SubProtocol, WebSocketVersion.Rfc6455);
            socket.EnableAutoSendPing = false;
            socket.Opened += socket_Opened;
            socket.MessageReceived += socket_MessageReceived;
            socket.DataReceived += socket_DataReceived;
            socket.Closed += socket_Closed;
            socket.Error += socket_Error;

            Base.ConnectedUpdate += Base_ConnectedUpdate;
            Base.AuthenticateResponse += Base_AuthenticateResponse;
            Base.VersionResponse += Base_VersionResponse;
        }
    }
}

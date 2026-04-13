using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using ServiceStack.Text;

using Interfaces = Alchemy.Common.Interfaces;
using Requests = Alchemy.Common.Payloads.Requests;
using Responses = Alchemy.Common.Payloads.Responses;
using Updates = Alchemy.Common.Payloads.Updates.Base;

namespace Alchemy.Client.Async
{
    public class BaseClient
    {
        const decimal CLIENTVERSION = 1.9M;
        const string application = "Base";
        readonly Interfaces.ISocketClient _socket;
        readonly static Dictionary<string, Action<AlchemyClient, Common.Message, string>> _handlers = new Dictionary<string, Action<AlchemyClient, Common.Message, string>>(StringComparer.OrdinalIgnoreCase)
        {
            {"CONNECTED", HandleConnected},
            {"AUTHENTICATE", HandleAuthenticate},
            {"VERSION", HandleVersion}
        };

        public event EventHandler<MessageReceivedEventArgs<Updates.Connected>> ConnectedUpdate;
        public event EventHandler<MessageReceivedEventArgs<Responses.AuthenticateResponse>> AuthenticateResponse;
        public event EventHandler<MessageReceivedEventArgs<Responses.VersionResponse>> VersionResponse;

        static void HandleConnected(AlchemyClient client, Common.Message message, string data)
        {
            if (message.Type == Common.MessageType.Update && client.Base.ConnectedUpdate != null)
                client.Base.ConnectedUpdate(client, new MessageReceivedEventArgs<Updates.Connected>(data));
        }
        static void HandleAuthenticate(AlchemyClient client, Common.Message message, string data)
        {
            if (message.Type == Common.MessageType.Response && client.Base.AuthenticateResponse != null)
                client.Base.AuthenticateResponse(client, new MessageReceivedEventArgs<Responses.AuthenticateResponse>(data));
        }
        static void HandleVersion(AlchemyClient client, Common.Message message, string data)
        {
            if (message.Type == Common.MessageType.Response && client.Base.VersionResponse != null)
                client.Base.VersionResponse(client, new MessageReceivedEventArgs<Responses.VersionResponse>(data));
        }
        static internal void Handle(AlchemyClient client, Common.Message message, string data)
        {
            Action<AlchemyClient, Common.Message, string> action;
            if (_handlers.TryGetValue(message.Command, out action))
                action(client, message, data);
        }

        public void Authenticate(string domain, string username, string hashedPassword)
        {
            const string command = nameof(Authenticate);
            _socket.Send(new Common.Message<Requests.AuthenticateRequest>
            {
                Type = Common.MessageType.Request,
                Application = application,
                Command = command,
                Payload = new Requests.AuthenticateRequest
                {
                    Domain = domain,
                    User = username,
                    Password = hashedPassword
                }
            });
        }
        public void Version(decimal clientVersion = CLIENTVERSION)
        {
            const string command = nameof(Version);
            _socket.Send(new Common.Message<Requests.VersionRequest>
            {
                Type = Common.MessageType.Request,
                Application = application,
                Command = command,
                Payload = new Requests.VersionRequest
                {
                    ClientVersion = clientVersion
                }
            });
        }

        public BaseClient(Interfaces.ISocketClient socket)
        {
            _socket = socket;
        }
    }
}

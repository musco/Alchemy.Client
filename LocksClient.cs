using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using ServiceStack.Text;

using Interfaces = Alchemy.Common.Interfaces;
using Requests = Alchemy.Common.Payloads.Requests;
using Responses = Alchemy.Common.Payloads.Responses;
using Updates = Alchemy.Common.Payloads.Updates.Locks;

namespace Alchemy.Client.Async
{
    public class LocksClient
    {
        const string application = "Locks";
        readonly Interfaces.ISocketClient _socket;
        readonly static Dictionary<string, Action<AlchemyClient, Common.Message, string>> _handlers = new Dictionary<string, Action<AlchemyClient, Common.Message, string>>(StringComparer.OrdinalIgnoreCase)
        {
            {"ACQUIRED", HandleAcquired},
            {"STATUS", HandleStatus},
            {"LOCK", HandleLock},
            {"UNLOCK", HandleUnlock}
        };

        public event EventHandler<MessageReceivedEventArgs<Updates.Acquired>> AcquiredUpdate;
        public event EventHandler<MessageReceivedEventArgs<Updates.Status>> StatusUpdate;
        public event EventHandler<MessageReceivedEventArgs<Responses.LockResponse>> LockResponse;
        public event EventHandler<MessageReceivedEventArgs<Responses.UnlockResponse>> UnlockResponse;

        static void HandleAcquired(AlchemyClient client, Common.Message message, string data)
        {
            if (message.Type == Common.MessageType.Update && client.Locks.AcquiredUpdate != null)
                client.Locks.AcquiredUpdate(client, new MessageReceivedEventArgs<Updates.Acquired>(data));
        }
        static void HandleStatus(AlchemyClient client, Common.Message message, string data)
        {
            if (message.Type == Common.MessageType.Update && client.Locks.StatusUpdate != null)
                client.Locks.StatusUpdate(client, new MessageReceivedEventArgs<Updates.Status>(data));
        }
        static void HandleLock(AlchemyClient client, Common.Message message, string data)
        {
            if (message.Type == Common.MessageType.Response && client.Locks.LockResponse != null)
                client.Locks.LockResponse(client, new MessageReceivedEventArgs<Responses.LockResponse>(data));
        }
        static void HandleUnlock(AlchemyClient client, Common.Message message, string data)
        {
            if (message.Type == Common.MessageType.Response && client.Locks.UnlockResponse != null)
                client.Locks.UnlockResponse(client, new MessageReceivedEventArgs<Responses.UnlockResponse>(data));
        }
        static internal void Handle(AlchemyClient client, Common.Message message, string data)
        {
            Action<AlchemyClient, Common.Message, string> action;
            if (_handlers.TryGetValue(message.Command, out action))
                action(client, message, data);
        }

        public void Lock(string key)
        {
            const string command = nameof(Lock);
            _socket.Send(new Common.Message<Requests.LockRequest>
            {
                Type = Common.MessageType.Request,
                Application = application,
                Command = command,
                Payload = new Requests.LockRequest
                {
                    Key = key
                }
            });
        }
        public void Unlock(string key)
        {
            const string command = nameof(Unlock);
            _socket.Send(new Common.Message<Requests.UnlockRequest>
            {
                Type = Common.MessageType.Request,
                Application = application,
                Command = command,
                Payload = new Requests.UnlockRequest
                {
                    Key = key
                }
            });
        }

        internal LocksClient(Interfaces.ISocketClient socket)
        {
            _socket = socket;
        }
    }
}

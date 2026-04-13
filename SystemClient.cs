using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using ServiceStack.Text;

using Interfaces = Alchemy.Common.Interfaces;
using Requests = Alchemy.Common.Payloads.Requests.System;
using Responses = Alchemy.Common.Payloads.Responses.System;
//using Updates = Alchemy.Common.Payloads.Updates.Locks.System;

namespace Alchemy.Client.Async
{
    public class SystemClient
    {
        const string application = "System";
        readonly Interfaces.ISocketClient _socket;
        readonly static Dictionary<string, Action<AlchemyClient, Common.Message, string>> _handlers = new Dictionary<string, Action<AlchemyClient, Common.Message, string>>(StringComparer.OrdinalIgnoreCase)
        {
            {"STATISTICS", HandleStatistics}
        };

        public event EventHandler<MessageReceivedEventArgs<Responses.Statistics>> StatisticsResponse;

        static void HandleStatistics(AlchemyClient client, Common.Message message, string data)
        {
            if (message.Type == Common.MessageType.Response && client.System.StatisticsResponse != null)
                client.System.StatisticsResponse(client, new MessageReceivedEventArgs<Responses.Statistics>(data));
        }
        static internal void Handle(AlchemyClient client, Common.Message message, string data)
        {
            Action<AlchemyClient, Common.Message, string> action;
            if (_handlers.TryGetValue(message.Command, out action))
                action(client, message, data);
        }

        public void Statistics()
        {
            const string command = nameof(Statistics);
            _socket.Send(new Common.Message<Requests.Statistics>
            {
                Type = Common.MessageType.Request,
                Application = application,
                Command = command,
                Payload = new Requests.Statistics
                {
                }
            });
        }

        internal SystemClient(Interfaces.ISocketClient socket)
        {
            _socket = socket;
        }
    }
}

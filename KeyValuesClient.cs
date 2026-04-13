using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using ServiceStack.Text;

using Interfaces = Alchemy.Common.Interfaces;
using Requests = Alchemy.Common.Payloads.Requests;
using Responses = Alchemy.Common.Payloads.Responses;
using Updates = Alchemy.Common.Payloads.Updates.KeyValues;

namespace Alchemy.Client.Async
{
    public class KeyValuesClient
    {
        const string application = "KeyValues";
        readonly Interfaces.ISocketClient _socket;
        readonly static Dictionary<string, Action<AlchemyClient, Common.Message, string>> _handlers = new Dictionary<string, Action<AlchemyClient, Common.Message, string>>(StringComparer.OrdinalIgnoreCase)
        {
            {"CHANGE", HandleChange},
            {"GETORSET", HandleGetOrSet},
            {"SETORGET", HandleSetOrGet}
        };

        public event EventHandler<MessageReceivedEventArgs<Updates.Change>> ChangeUpdate;
        public event EventHandler<MessageReceivedEventArgs<Responses.GetOrSetResponse>> GetOrSetResponse;
        public event EventHandler<MessageReceivedEventArgs<Responses.SetOrGetResponse>> SetOrGetResponse;

        static void HandleChange(AlchemyClient client, Common.Message message, string data)
        {
            if (message.Type == Common.MessageType.Update && client.KeyValues.ChangeUpdate != null)
                client.KeyValues.ChangeUpdate(client, new MessageReceivedEventArgs<Updates.Change>(data));
        }
        static void HandleGetOrSet(AlchemyClient client, Common.Message message, string data)
        {
            if (message.Type == Common.MessageType.Response && client.KeyValues.GetOrSetResponse != null)
                client.KeyValues.GetOrSetResponse(client, new MessageReceivedEventArgs<Responses.GetOrSetResponse>(data));
        }
        static void HandleSetOrGet(AlchemyClient client, Common.Message message, string data)
        {
            if (message.Type == Common.MessageType.Response && client.KeyValues.SetOrGetResponse != null)
                client.KeyValues.SetOrGetResponse(client, new MessageReceivedEventArgs<Responses.SetOrGetResponse>(data));
        }
        static internal void Handle(AlchemyClient client, Common.Message message, string data)
        {
            Action<AlchemyClient, Common.Message, string> action;
            if (_handlers.TryGetValue(message.Command, out action))
                action(client, message, data);
        }

        /// <summary>
        /// This method is used to get the value of the key. If the <paramref name="key">key</paramref> does not exist it will be created with the
        /// <paramref name="newValue">newValue</paramref> as its initial value.
        /// </summary>
        /// <param name="key">Unique key of the KeyValue pair</param>
        /// <param name="newValue">The initial value that should be associated the <paramref name="key">key</paramref> if a new <paramref name="key">key</paramref> must be created.</param>
        public void GetOrSet(string key, string newValue)
        {
            GetOrSet(key, newValue, null);
        }

        /// <summary>
        /// This method is used to get the value of the key. If the <paramref name="key">key</paramref> does not exist it will be created with the
        /// <paramref name="newValue">newValue</paramref> as its initial value.
        /// </summary>
        /// <param name="key">Unique key of the KeyValue pair</param>
        /// <param name="newValue">The initial value that should be associated the <paramref name="key">key</paramref> if a new <paramref name="key">key</paramref> must be created.</param>
        /// <param name="timestamp">The timestamp of when the <paramref name="newValue">newValue</paramref> was calculated</param>
        public void GetOrSet(string key, string newValue, DateTime? timestamp)
        {
            const string command = nameof(GetOrSet);
            _socket.Send(new Common.Message<Requests.GetOrSetRequest>
            {
                Type = Common.MessageType.Request,
                Application = application,
                Command = command,
                Payload = new Requests.GetOrSetRequest
                {
                    Key = key,
                    Value = newValue,
                    Timestamp = timestamp.GetValueOrDefault(DateTime.Now).ToUniversalTime()
                }
            });
        }

        /// <summary>
        /// This method is used to Set the value of the key and assumes that the value of <paramref name="newValue">newValue</paramref>
        /// is the absolute value and will take precedence over any other value.
        /// </summary>
        /// <param name="key">Unique key of the KeyValue pair</param>
        /// <param name="newValue">The value that should be associated with the <paramref name="key">key</paramref></param>
        public void SetOrGet(string key, string newValue)
        {
            SetOrGet(key, newValue, null, null);
        }
        /// <summary>
        /// This method is used to Set the value of the key if the <paramref name="oldValue">oldValue</paramref> is the current
        /// value in the database. If <paramref name="oldValue">oldValue</paramref> does not match the current value in the database
        /// the update will fail and the newest database value will be returned.
        /// </summary>
        /// <param name="key">A unique key representing that serves as a link to the value</param>
        /// <param name="newValue">The updated value that should be associated with the <paramref name="key">key</paramref></param>
        /// <param name="oldValue">The seed value the database used to derive the <paramref name="newValue">newValue</paramref></param>
        public void SetOrGet(string key, string newValue, string oldValue)
        {
            SetOrGet(key, newValue, oldValue, null);
        }
        /// <summary>
        /// This method is used to Set the value of the key if the <paramref name="oldValue">oldValue</paramref> is the current
        /// value in the database. If <paramref name="oldValue">oldValue</paramref> does not match the current value in the database
        /// the update will fail and the newest database value will be returned.
        /// </summary>
        /// <param name="key">A unique key representing that serves as a link to the value</param>
        /// <param name="newValue">The updated value that should be associated with the <paramref name="key">key</paramref></param>
        /// <param name="oldValue">The seed value the database used to derive the <paramref name="newValue">newValue</paramref></param>
        /// <param name="timestamp">The timestamp of when the <paramref name="newValue">newValue</paramref> was calculated</param>
        public void SetOrGet(string key, string newValue, string oldValue, DateTime? timestamp)
        {
            const string command = nameof(SetOrGet);
            _socket.Send(new Common.Message<Requests.SetOrGetRequest>
            {
                Type = Common.MessageType.Request,
                Application = application,
                Command = command,
                Payload = new Requests.SetOrGetRequest
                {
                    Key = key,
                    OldValue = oldValue,
                    Value = newValue,
                    Timestamp = timestamp.GetValueOrDefault(DateTime.Now).ToUniversalTime()
                }
            });
        }

        internal KeyValuesClient(Interfaces.ISocketClient socket)
        {
            _socket = socket;
        }
    }
}

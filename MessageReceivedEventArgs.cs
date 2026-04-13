using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using ServiceStack.Text;

namespace Alchemy.Client.Async
{
    public class MessageReceivedEventArgs<T> : EventArgs
    {
        public string Data { get; private set; }
        public Common.Message<T> Message { get; private set; }

        internal MessageReceivedEventArgs(string data)
        {
            Data = data;
            Message = JsonSerializer.DeserializeFromString<Common.Message<T>>(data);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using ServiceStack.Text;

using Interfaces = Alchemy.Common.Interfaces;

namespace Alchemy.Client.Async
{
    internal static class Extensions
    {
        public static bool Send<T>(this Interfaces.ISocket client, T message) where T : Interfaces.IMessage
        {
            return client != null && message != null && client.Send(message.ToJson());
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using ServiceStack.Text;

using Interfaces = Alchemy.Common.Interfaces;
using Requests = Alchemy.Common.Payloads.Requests;
using Responses = Alchemy.Common.Payloads.Responses;
using Updates = Alchemy.Common.Payloads.Updates.Jobs;

namespace Alchemy.Client.Async
{
    public class JobsClient
    {
        const string APPLICATION = "Jobs";
        readonly Interfaces.ISocketClient _socket;
        readonly static Dictionary<string, Action<AlchemyClient, Common.Message, string>> _handlers = new Dictionary<string, Action<AlchemyClient, Common.Message, string>>(StringComparer.OrdinalIgnoreCase)
        {
            {"ASSIGNED", HandleAssigned},
            {"COUNT", HandleCount},
            {"EVENT", HandleEvent},
            {"ADD", HandleAdd},
            {"DONE", HandleDone},
            {"EXISTS", HandleExists},
            {"LIST", HandleList},
            {"MOVE", HandleMove},
            {"NEXT", HandleNext},
            {"POSTPONE", HandlePostpone},
            {"PRIORITIZE", HandlePrioritize},
            {"SWITCH", HandleSwitch},
            {"RESET", HandleReset},
            {"FIND", HandleFind},
            {"BAN", HandleBan},
            {"UNBAN", HandleUnban},
            {"SUBSCRIBE", HandleSubscribe},
            {"UNSUBSCRIBE", HandleUnsubscribe},
            {"LINK", HandleLink},
            {"UNLINK", HandleUnlink},
            {"FLAG", HandleFlag}
        };

        public event EventHandler<MessageReceivedEventArgs<Updates.Assigned>> AssignedUpdate;
        public event EventHandler<MessageReceivedEventArgs<Updates.Count>> CountUpdate;
        public event EventHandler<MessageReceivedEventArgs<Updates.Event>> EventUpdate;
        public event EventHandler<MessageReceivedEventArgs<Responses.AddResponse>> AddResponse;
        public event EventHandler<MessageReceivedEventArgs<Responses.BanResponse>> BanResponse;
        public event EventHandler<MessageReceivedEventArgs<Responses.CountJobsResponse>> CountJobsResponse;
        public event EventHandler<MessageReceivedEventArgs<Responses.CountPathsResponse>> CountPathsResponse;
        public event EventHandler<MessageReceivedEventArgs<Responses.DoneResponse>> DoneResponse;
        public event EventHandler<MessageReceivedEventArgs<Responses.ExistsResponse>> ExistsResponse;
        public event EventHandler<MessageReceivedEventArgs<Responses.FindResponse>> FindResponse;
        public event EventHandler<MessageReceivedEventArgs<Responses.ListBansResponse>> ListBansResponse;
        public event EventHandler<MessageReceivedEventArgs<Responses.ListJobsResponse>> ListJobsResponse;
        public event EventHandler<MessageReceivedEventArgs<Responses.Jobs.ListFlagsResponse>> ListFlagsResponse;
        public event EventHandler<MessageReceivedEventArgs<Responses.ListPathsResponse>> ListPathsResponse;
        public event EventHandler<MessageReceivedEventArgs<Responses.Jobs.ListLinksResponse>> ListLinksResponse;
        public event EventHandler<MessageReceivedEventArgs<Responses.MoveResponse>> MoveResponse;
        public event EventHandler<MessageReceivedEventArgs<Responses.NextResponse>> NextResponse;
        public event EventHandler<MessageReceivedEventArgs<Responses.PostponeResponse>> PostponeResponse;
        public event EventHandler<MessageReceivedEventArgs<Responses.PrioritizeResponse>> PrioritizeResponse;
        public event EventHandler<MessageReceivedEventArgs<Responses.ResetResponse>> ResetResponse;
        public event EventHandler<MessageReceivedEventArgs<Responses.SubscribeJobResponse>> SubscribeJobResponse;
        public event EventHandler<MessageReceivedEventArgs<Responses.SubscribePathResponse>> SubscribePathResponse;
        public event EventHandler<MessageReceivedEventArgs<Responses.SwitchResponse>> SwitchResponse;
        public event EventHandler<MessageReceivedEventArgs<Responses.UnbanResponse>> UnbanResponse;
        public event EventHandler<MessageReceivedEventArgs<Responses.UnsubscribePathResponse>> UnsubscribePathResponse;
        public event EventHandler<MessageReceivedEventArgs<Responses.UnsubscribeJobResponse>> UnsubscribeJobResponse;
        public event EventHandler<MessageReceivedEventArgs<Responses.Jobs.LinkResponse>> LinkResponse;
        public event EventHandler<MessageReceivedEventArgs<Responses.Jobs.UnlinkResponse>> UnlinkResponse;
        public event EventHandler<MessageReceivedEventArgs<Responses.Jobs.FlagResponse>> FlagResponse;

        static void HandleAssigned(AlchemyClient client, Common.Message message, string data)
        {
            if (message.Type == Common.MessageType.Update && client.Jobs.AssignedUpdate != null)
                client.Jobs.AssignedUpdate(client, new MessageReceivedEventArgs<Updates.Assigned>(data));
        }
        static void HandleCount(AlchemyClient client, Common.Message message, string data)
        {
            if (message.Type == Common.MessageType.Update)
            {
                if (client.Jobs.CountUpdate != null) client.Jobs.CountUpdate(client, new MessageReceivedEventArgs<Updates.Count>(data));
            }
            else if (message.Type == Common.MessageType.Response)
            {
                var countMessage = JsonSerializer.DeserializeFromString<Common.Message<Responses.CountResponse>>(data);
                switch (countMessage.Payload.Type)
                {
                    case Common.CountType.Jobs:
                        if (client.Jobs.CountJobsResponse != null) client.Jobs.CountJobsResponse(client, new MessageReceivedEventArgs<Responses.CountJobsResponse>(data));
                        break;
                    case Common.CountType.Paths:
                        if (client.Jobs.CountPathsResponse != null) client.Jobs.CountPathsResponse(client, new MessageReceivedEventArgs<Responses.CountPathsResponse>(data));
                        break;
                }
            }
        }
        static void HandleEvent(AlchemyClient client, Common.Message message, string data)
        {
            if (message.Type == Common.MessageType.Update && client.Jobs.EventUpdate != null)
                client.Jobs.EventUpdate(client, new MessageReceivedEventArgs<Updates.Event>(data));
        }
        static void HandleAdd(AlchemyClient client, Common.Message message, string data)
        {
            if (message.Type == Common.MessageType.Response && client.Jobs.AddResponse != null)
                client.Jobs.AddResponse(client, new MessageReceivedEventArgs<Responses.AddResponse>(data));
        }
        static void HandleDone(AlchemyClient client, Common.Message message, string data)
        {
            if (message.Type == Common.MessageType.Response && client.Jobs.DoneResponse != null)
                client.Jobs.DoneResponse(client, new MessageReceivedEventArgs<Responses.DoneResponse>(data));
        }
        static void HandleExists(AlchemyClient client, Common.Message message, string data)
        {
            if (message.Type == Common.MessageType.Response && client.Jobs.ExistsResponse != null)
                client.Jobs.ExistsResponse(client, new MessageReceivedEventArgs<Responses.ExistsResponse>(data));
        }
        static void HandleList(AlchemyClient client, Common.Message message, string data)
        {
            if (message.Type == Common.MessageType.Response)
            {
                var listMessage = JsonSerializer.DeserializeFromString<Common.Message<Responses.ListResponse>>(data);
                switch (listMessage.Payload.Type)
                {
                    case Common.ListType.Jobs:
                        if (client.Jobs.ListJobsResponse != null) client.Jobs.ListJobsResponse(client, new MessageReceivedEventArgs<Responses.ListJobsResponse>(data));
                        break;
                    case Common.ListType.Paths:
                        if (client.Jobs.ListPathsResponse != null) client.Jobs.ListPathsResponse(client, new MessageReceivedEventArgs<Responses.ListPathsResponse>(data));
                        break;
                    case Common.ListType.Bans:
                        if (client.Jobs.ListBansResponse != null) client.Jobs.ListBansResponse(client, new MessageReceivedEventArgs<Responses.ListBansResponse>(data));
                        break;
                    case Common.ListType.Links:
                        if (client.Jobs.ListLinksResponse != null) client.Jobs.ListLinksResponse(client, new MessageReceivedEventArgs<Responses.Jobs.ListLinksResponse>(data));
                        break;
                    case Common.ListType.Flags:
                        if (client.Jobs.ListFlagsResponse != null) client.Jobs.ListFlagsResponse(client, new MessageReceivedEventArgs<Responses.Jobs.ListFlagsResponse>(data));
                        break;
                }
            }
        }
        static void HandleMove(AlchemyClient client, Common.Message message, string data)
        {
            if (message.Type == Common.MessageType.Response && client.Jobs.MoveResponse != null)
                client.Jobs.MoveResponse(client, new MessageReceivedEventArgs<Responses.MoveResponse>(data));
        }
        static void HandleNext(AlchemyClient client, Common.Message message, string data)
        {
            if (message.Type == Common.MessageType.Response && client.Jobs.NextResponse != null)
                client.Jobs.NextResponse(client, new MessageReceivedEventArgs<Responses.NextResponse>(data));
        }
        static void HandlePostpone(AlchemyClient client, Common.Message message, string data)
        {
            if (message.Type == Common.MessageType.Response && client.Jobs.PostponeResponse != null)
                client.Jobs.PostponeResponse(client, new MessageReceivedEventArgs<Responses.PostponeResponse>(data));
        }
        static void HandlePrioritize(AlchemyClient client, Common.Message message, string data)
        {
            if (message.Type == Common.MessageType.Response && client.Jobs.PrioritizeResponse != null)
                client.Jobs.PrioritizeResponse(client, new MessageReceivedEventArgs<Responses.PrioritizeResponse>(data));
        }
        static void HandleSwitch(AlchemyClient client, Common.Message message, string data)
        {
            if (message.Type == Common.MessageType.Response && client.Jobs.SwitchResponse != null)
                client.Jobs.SwitchResponse(client, new MessageReceivedEventArgs<Responses.SwitchResponse>(data));
        }
        static void HandleReset(AlchemyClient client, Common.Message message, string data)
        {
            if (message.Type == Common.MessageType.Response && client.Jobs.ResetResponse != null)
                client.Jobs.ResetResponse(client, new MessageReceivedEventArgs<Responses.ResetResponse>(data));
        }
        static void HandleFind(AlchemyClient client, Common.Message message, string data)
        {
            if (message.Type == Common.MessageType.Response && client.Jobs.FindResponse != null)
                client.Jobs.FindResponse(client, new MessageReceivedEventArgs<Responses.FindResponse>(data));
        }
        static void HandleBan(AlchemyClient client, Common.Message message, string data)
        {
            if (message.Type == Common.MessageType.Response && client.Jobs.BanResponse != null)
                client.Jobs.BanResponse(client, new MessageReceivedEventArgs<Responses.BanResponse>(data));
        }
        static void HandleUnban(AlchemyClient client, Common.Message message, string data)
        {
            if (message.Type == Common.MessageType.Response && client.Jobs.UnbanResponse != null)
                client.Jobs.UnbanResponse(client, new MessageReceivedEventArgs<Responses.UnbanResponse>(data));
        }
        static void HandleLink(AlchemyClient client, Common.Message message, string data)
        {
            if (message.Type == Common.MessageType.Response && client.Jobs.LinkResponse != null)
                client.Jobs.LinkResponse(client, new MessageReceivedEventArgs<Responses.Jobs.LinkResponse>(data));
        }
        static void HandleUnlink(AlchemyClient client, Common.Message message, string data)
        {
            if (message.Type == Common.MessageType.Response && client.Jobs.UnlinkResponse != null)
                client.Jobs.UnlinkResponse(client, new MessageReceivedEventArgs<Responses.Jobs.UnlinkResponse>(data));
        }
        static void HandleSubscribe(AlchemyClient client, Common.Message message, string data)
        {
            if (message.Type == Common.MessageType.Response)
            {
                var subscribeMessage = JsonSerializer.DeserializeFromString<Common.Message<Responses.SubscribeResponse>>(data);
                switch (subscribeMessage.Payload.Type)
                {
                    case Common.SubscriptionType.Jobs:
                        if (client.Jobs.SubscribeJobResponse != null) client.Jobs.SubscribeJobResponse(client, new MessageReceivedEventArgs<Responses.SubscribeJobResponse>(data));
                        break;
                    case Common.SubscriptionType.Paths:
                        if (client.Jobs.SubscribePathResponse != null) client.Jobs.SubscribePathResponse(client, new MessageReceivedEventArgs<Responses.SubscribePathResponse>(data));
                        break;
                }
            }
        }
        static void HandleUnsubscribe(AlchemyClient client, Common.Message message, string data)
        {
            if (message.Type == Common.MessageType.Response)
            {
                var unsubscribeMessage = JsonSerializer.DeserializeFromString<Common.Message<Responses.UnsubscribeResponse>>(data);
                switch (unsubscribeMessage.Payload.Type)
                {
                    case Common.SubscriptionType.Jobs:
                        if (client.Jobs.UnsubscribeJobResponse != null) client.Jobs.UnsubscribeJobResponse(client, new MessageReceivedEventArgs<Responses.UnsubscribeJobResponse>(data));
                        break;
                    case Common.SubscriptionType.Paths:
                        if (client.Jobs.UnsubscribePathResponse != null) client.Jobs.UnsubscribePathResponse(client, new MessageReceivedEventArgs<Responses.UnsubscribePathResponse>(data));
                        break;
                }
            }
        }
        static void HandleFlag(AlchemyClient client, Common.Message message, string data)
        {
            if (message.Type == Common.MessageType.Response && client.Jobs.FlagResponse != null)
                client.Jobs.FlagResponse(client, new MessageReceivedEventArgs<Responses.Jobs.FlagResponse>(data));
        }

        internal static void Handle(AlchemyClient client, Common.Message message, string data)
        {
            Action<AlchemyClient, Common.Message, string> action;
            if (_handlers.TryGetValue(message.Command, out action))
                action(client, message, data);
        }

        public void Add(string path, string key)
        {
            Add(path, key, null, null, null);
        }
        public void Add(string path, string key, DateTime? expires, long? priority, DateTime? postpone, IEnumerable<Common.Payloads.Link> links)
        {
            const string command = nameof(Add);
            _socket.Send(new Common.Message<Requests.AddRequest>
            {
                Type = Common.MessageType.Request,
                Application = APPLICATION,
                Command = command,
                Payload = new Requests.AddRequest
                {
                    Path = path,
                    Key = key,
                    Expires = expires,
                    Priority = priority,
                    Postpone = postpone,
                    Links = (links == null) ? (List<Common.Payloads.Link>)null : links.ToList()
                }
            });
        }
        public void Add(string path, string key, DateTime? expires, long? priority, DateTime? postpone)
        {
            Add(path, key, expires, priority, postpone, Enumerable.Empty<Common.Payloads.Link>());
        }

        public void Ban(string path, string key)
        {
            Ban(path, key, null);
        }
        public void Ban(string path, string key, DateTime? expires)
        {
            const string command = nameof(Ban);
            _socket.Send(new Common.Message<Requests.BanRequest>
            {
                Type = Common.MessageType.Request,
                Application = APPLICATION,
                Command = command,
                Payload = new Requests.BanRequest
                {
                    Path = path,
                    Key = key,
                    Expires = expires,
                }
            });
        }

        public void CountJobs(string path)
        {
            const string command = "Count";
            _socket.Send(new Common.Message<Requests.CountRequest>
            {
                Type = Common.MessageType.Request,
                Application = APPLICATION,
                Command = command,
                Payload = new Requests.CountRequest
                {
                    Type = Common.CountType.Jobs,
                    Path = path
                }
            });
        }
        public void CountPaths(string path)
        {
            const string command = "Count";
            _socket.Send(new Common.Message<Requests.CountRequest>
            {
                Type = Common.MessageType.Request,
                Application = APPLICATION,
                Command = command,
                Payload = new Requests.CountRequest
                {
                    Type = Common.CountType.Paths,
                    Path = path
                }
            });
        }

        public void Done(string path, string key)
        {
            Done(path, key, null, null, null);
        }
        public void Done(string path, string key, string state)
        {
            Done(path, key, state, null, null);
        }
        public void Done(string path, string key, string state, bool? ban)
        {
            Done(path, key, state, ban, null);
        }
        public void Done(string path, string key, string state, bool? ban, DateTime? banExpiration)
        {
            const string command = nameof(Done);
            _socket.Send(new Common.Message<Requests.DoneRequest>
            {
                Type = Common.MessageType.Request,
                Application = APPLICATION,
                Command = command,
                Payload = new Requests.DoneRequest
                {
                    Path = path,
                    Key = key,
                    State = state,
                    Ban = ban,
                    BanExpiration = banExpiration
                }
            });
        }

        public void Exists(string path, string key)
        {
            const string command = nameof(Exists);
            _socket.Send(new Common.Message<Requests.ExistsRequest>
            {
                Type = Common.MessageType.Request,
                Application = APPLICATION,
                Command = command,
                Payload = new Requests.ExistsRequest
                {
                    Path = path,
                    Key = key
                }
            });
        }

        public void Find(string path, string key)
        {
            const string command = nameof(Find);
            _socket.Send(new Common.Message<Requests.FindRequest>
            {
                Type = Common.MessageType.Request,
                Application = APPLICATION,
                Command = command,
                Payload = new Requests.FindRequest
                {
                    Path = path,
                    Key = key
                }
            });
        }

        public void Flag(string key, Common.FlagType type, string note)
        {
            const string command = nameof(Flag);
            _socket.Send(new Common.Message<Requests.Jobs.FlagRequest>
            {
                Type = Common.MessageType.Request,
                Application = APPLICATION,
                Command = command,
                Payload = new Requests.Jobs.FlagRequest
                {
                    Key = key,
                    Type = type,
                    Note = note
                }
            });
        }

        public void ListUserFlags(string user)
        {
            ListFlags(null, user, null, null, null);
        }
        public void ListUserFlags(string user, Common.FlagType type)
        {
            ListFlags(null, user, type, null, null);
        }
        public void ListUserFlags(string user, DateTime startDate, DateTime endDate)
        {
            ListFlags(null, user, null, startDate, endDate);
        }
        public void ListUserFlags(string user, Common.FlagType type, DateTime startDate, DateTime endDate)
        {
            ListFlags(null, user, type, startDate, endDate);
        }

        public void ListJobFlags(string key)
        {
            ListFlags(key, null, null, null, null);
        }
        public void ListJobFlags(string key, Common.FlagType type)
        {
            ListFlags(key, null, type, null, null);
        }
        public void ListJobFlags(string key, DateTime startDate, DateTime endDate)
        {
            ListFlags(key, null, null, startDate, endDate);
        }
        public void ListJobFlags(string key, Common.FlagType type, DateTime startDate, DateTime endDate)
        {
            ListFlags(key, null, type, startDate, endDate);
        }

        public void ListFlags(string key, string user, Common.FlagType? type, DateTime? startDate, DateTime? endDate)
        {
            const string command = "List";
            _socket.Send(new Common.Message<Requests.Jobs.ListFlagsRequest>
            {
                Type = Common.MessageType.Request,
                Application = APPLICATION,
                Command = command,
                Payload = new Requests.Jobs.ListFlagsRequest
                {
                    Type = Common.ListType.Flags,
                    Filter = new Common.ListFlagsFilter
                    {
                        Key = key,
                        User = user,
                        Type = type,
                        StartDate = startDate,
                        EndDate = endDate
                    }
                }
            });
        }

        public void ListJobs(string path)
        {
            const string command = "List";
            _socket.Send(new Common.Message<Requests.Jobs.ListJobsRequest>
            {
                Type = Common.MessageType.Request,
                Application = APPLICATION,
                Command = command,
                Payload = new Requests.Jobs.ListJobsRequest
                {
                    Type = Common.ListType.Jobs,
                    IncludeChildren = false,
                    IncludeAssigned = true,
                    IncludeUnassigned = true,
                    Path = path
                }
            });
        }
        public void ListJobs(string path, bool includeChildren, bool includeAssigned, bool includeUnassigned)
        {
            const string command = "List";
            _socket.Send(new Common.Message<Requests.Jobs.ListJobsRequest>
            {
                Type = Common.MessageType.Request,
                Application = APPLICATION,
                Command = command,
                Payload = new Requests.Jobs.ListJobsRequest
                {
                    Type = Common.ListType.Jobs,
                    IncludeChildren  = includeChildren,
                    IncludeAssigned = includeAssigned,
                    IncludeUnassigned  = includeUnassigned,
                    Path = path
                }
            });
        }
        public void ListLinks(string key)
        {
            const string command = "List";
            _socket.Send(new Common.Message<Requests.Jobs.ListLinksRequest>
            {
                Type = Common.MessageType.Request,
                Application = APPLICATION,
                Command = command,
                Payload = new Requests.Jobs.ListLinksRequest
                {
                    Type = Common.ListType.Links,
                    Key = key
                }
            });
        }
        public void ListPaths(string path)
        {
            ListPaths(path, false);
        }
        public void ListPaths(string path, bool recursive)
        {
            const string command = "List";
            _socket.Send(new Common.Message<Requests.ListRequest>
            {
                Type = Common.MessageType.Request,
                Application = APPLICATION,
                Command = command,
                Payload = new Requests.ListRequest
                {
                    Type = Common.ListType.Paths,
                    Path = path,
                    Recursive = recursive
                }
            });
        }
        public void ListBans()
        {
            const string command = "List";
            _socket.Send(new Common.Message<Requests.ListRequest>
            {
                Type = Common.MessageType.Request,
                Application = APPLICATION,
                Command = command,
                Payload = new Requests.ListRequest
                {
                    Type = Common.ListType.Bans
                }
            });
        }

        public void Move(string oldPath, string key, string newPath)
        {
            Move(oldPath, key, newPath, false, false, null);
        }
        public void Move(string oldPath, string key, string newPath, bool done)
        {
            Move(oldPath, key, newPath, done, false, null);
        }
        public void Move(string oldPath, string key, string newPath, bool done, bool ban)
        {
            Move(oldPath, key, newPath, done, ban, null);
        }
        public void Move(string oldPath, string key, string newPath, bool done, bool ban, DateTime? banExpiration)
        {
            const string command = nameof(Move);
            _socket.Send(new Common.Message<Requests.MoveRequest>
            {
                Type = Common.MessageType.Request,
                Application = APPLICATION,
                Command = command,
                Payload = new Requests.MoveRequest
                {
                    OldPath = oldPath,
                    NewPath = newPath,
                    Key = key,
                    Done = done,
                    Ban = ban,
                    BanExpiration = banExpiration
                }
            });
        }

        public void Next(string path)
        {
            const string command = nameof(Next);
            _socket.Send(new Common.Message<Requests.NextRequest>
            {
                Type = Common.MessageType.Request,
                Application = APPLICATION,
                Command = command,
                Payload = new Requests.NextRequest
                {
                    Path = path
                }
            });
        }
        public void Next(string path, string key)
        {
            const string command = nameof(Next);
            _socket.Send(new Common.Message<Requests.NextRequest>
            {
                Type = Common.MessageType.Request,
                Application = APPLICATION,
                Command = command,
                Payload = new Requests.NextRequest
                {
                    Path = path,
                    Key = key
                }
            });
        }

        public void Postpone(string path, string key)
        {
            Postpone(path, key, null);
        }
        public void Postpone(string path, string key, DateTime? date)
        {
            const string command = nameof(Postpone);
            _socket.Send(new Common.Message<Requests.PostponeRequest>
            {
                Type = Common.MessageType.Request,
                Application = APPLICATION,
                Command = command,
                Payload = new Requests.PostponeRequest
                {
                    Path = path,
                    Key = key,
                    Date = date
                }
            });
        }

        public void Prioritize(string key, long? priority)
        {
            const string command = nameof(Prioritize);
            _socket.Send(new Common.Message<Requests.PrioritizeRequest>
            {
                Type = Common.MessageType.Request,
                Application = APPLICATION,
                Command = command,
                Payload = new Requests.PrioritizeRequest
                {
                    Key = key,
                    Priority = priority.GetValueOrDefault(0)
                }
            });
        }

        public void Reset()
        {
            const string command = nameof(Reset);
            _socket.Send(new Common.Message<Requests.ResetRequest>
            {
                Type = Common.MessageType.Request,
                Application = APPLICATION,
                Command = command,
                Payload = new Requests.ResetRequest { }
            });
        }

        public void SubscribeJob(string path, string key)
        {
            const string command = "Subscribe";
            _socket.Send(new Common.Message<Requests.SubscribeJobRequest>
            {
                Type = Common.MessageType.Request,
                Application = APPLICATION,
                Command = command,
                Payload = new Requests.SubscribeJobRequest
                {
                    Type = Common.SubscriptionType.Jobs,
                    Path = path,
                    Key = key
                }
            });
        }
        public void SubscribePath(string path)
        {
            const string command = "Subscribe";
            _socket.Send(new Common.Message<Requests.SubscribePathRequest>
            {
                Type = Common.MessageType.Request,
                Application = APPLICATION,
                Command = command,
                Payload = new Requests.SubscribePathRequest
                {
                    Type = Common.SubscriptionType.Paths,
                    Path = path
                }
            });
        }

        public void Switch(string oldPath, string newPath)
        {
            Switch(oldPath, newPath, false);
        }
        public void Switch(string oldPath, string newPath, bool reset)
        {
            const string command = nameof(Switch);
            _socket.Send(new Common.Message<Requests.SwitchRequest>
            {
                Type = Common.MessageType.Request,
                Application = APPLICATION,
                Command = command,
                Payload = new Requests.SwitchRequest
                {
                    OldPath = oldPath,
                    NewPath = newPath,
                    Reset = reset
                }
            });
        }

        public void Unban(string path, string key)
        {
            Unban(path, key, false);
        }
        public void Unban(string path, string key, bool all)
        {
            const string command = nameof(Unban);
            _socket.Send(new Common.Message<Requests.UnbanRequest>
            {
                Type = Common.MessageType.Request,
                Application = APPLICATION,
                Command = command,
                Payload = new Requests.UnbanRequest
                {
                    Path = path,
                    Key = key,
                    All = all
                }
            });
        }

        public void Link(string key, string linkPath, string linkKey, string linkGroup)
        {
            Link(key, new List<Common.Payloads.Link> { new Common.Payloads.Link { Path = linkPath, Key = linkKey, Group = linkGroup } });
        }
        public void Link(string key, string linkPath, string linkKey)
        {
            Link(key, linkPath, linkKey, linkKey);
        }
        public void Link(string key, string linkPath, string linkKey, string linkGroup, DateTime? expiresDate)
        {
            Link(key, new List<Common.Payloads.Link> { new Common.Payloads.Link { Path = linkPath, Key = linkKey, ExpiresDate = expiresDate, Group = linkGroup } });
        }
        public void Link(string key, string linkPath, string linkKey, DateTime? expiresDate)
        {
            Link(key, linkPath, linkKey, linkKey, expiresDate);
        }
        public void Link(string key, IEnumerable<Common.Payloads.Link> links)
        {
            const string command = nameof(Link);
            _socket.Send(new Common.Message<Requests.Jobs.LinkRequest>
            {
                Type = Common.MessageType.Request,
                Application = APPLICATION,
                Command = command,
                Payload = new Requests.Jobs.LinkRequest
                {
                    Key = key,
                    Links = links.ToList()
                }
            });
        }

        public void Unlink(string path, string key, string linkPath, string linkKey, string linkGroup)
        {
            Unlink(path, key, new List<Common.Payloads.Link> { new Common.Payloads.Link { Path = linkPath, Key = linkKey, Group = linkGroup } });
        }
        public void Unlink(string path, string key, string linkPath, string linkKey)
        {
            Unlink(path, key, linkPath, linkKey, linkKey);
        }
        public void Unlink(string path, string key, IEnumerable<Common.Payloads.Link> links)
        {
            const string command = nameof(Unlink);
            _socket.Send(new Common.Message<Requests.Jobs.LinkRequest>
            {
                Type = Common.MessageType.Request,
                Application = APPLICATION,
                Command = command,
                Payload = new Requests.Jobs.LinkRequest
                {
                    Key = key,
                    Links = links.ToList()
                }
            });
        }

        public void UnsubscribePath(string path)
        {
            const string command = "Unsubscribe";
            _socket.Send(new Common.Message<Requests.UnsubscribePathRequest>
            {
                Type = Common.MessageType.Request,
                Application = APPLICATION,
                Command = command,
                Payload = new Requests.UnsubscribePathRequest
                {
                    Type = Common.SubscriptionType.Paths,
                    Path = path
                }
            });
        }
        public void UnsubscribeJob(string path, string key)
        {
            const string command = "Unsubscribe";
            _socket.Send(new Common.Message<Requests.UnsubscribeJobRequest>
            {
                Type = Common.MessageType.Request,
                Application = APPLICATION,
                Command = command,
                Payload = new Requests.UnsubscribeJobRequest
                {
                    Type = Common.SubscriptionType.Jobs,
                    Path = path,
                    Key = key
                }
            });
        }

        internal JobsClient(Interfaces.ISocketClient socket)
        {
            _socket = socket;
        }
    }
}
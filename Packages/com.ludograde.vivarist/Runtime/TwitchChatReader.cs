#if !UNITY_WEBGL || UNITY_EDITOR
using System;
using System.Collections.Concurrent;
using System.Net.WebSockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

namespace LudoGrade.Vivarist
{
    /// <summary>
    /// Reads a Twitch channel's chat anonymously (read-only, no account or token) over Twitch's secure WebSocket IRC
    /// endpoint, and raises each chat line on the main thread. Pair it with a ChatBetDesk.
    /// </summary>
    public sealed class TwitchChatReader : MonoBehaviour
    {
        private const string Endpoint = "wss://irc-ws.chat.twitch.tv:443";

        [SerializeField] private string _channel = string.Empty;
        [SerializeField] private bool _connectOnEnable = true;

        private readonly ConcurrentQueue<ChatLine> _incoming = new();
        private ClientWebSocket _socket;
        private CancellationTokenSource _cancel;

        /// <summary>Raised on the main thread for every chat message.</summary>
        public event Action<ChatLine> MessageReceived;

        public bool Connected => _socket != null && _socket.State == WebSocketState.Open;

        public string Channel
        {
            get => _channel;
            set => _channel = value ?? string.Empty;
        }

        private void OnEnable()
        {
            if (_connectOnEnable && !string.IsNullOrWhiteSpace(_channel))
                Connect();
        }

        private void OnDisable() => Disconnect();

        private void Update()
        {
            while (_incoming.TryDequeue(out ChatLine line))
                MessageReceived?.Invoke(line);
        }

        public void Connect()
        {
            Disconnect();
            _cancel = new CancellationTokenSource();
            _ = RunAsync(_channel.Trim().TrimStart('#').ToLowerInvariant(), _cancel.Token);
        }

        public void Disconnect()
        {
            _cancel?.Cancel();
            _cancel = null;
            _socket?.Dispose();
            _socket = null;
        }

        private async Task RunAsync(string channel, CancellationToken token)
        {
            try
            {
                _socket = new ClientWebSocket();
                await _socket.ConnectAsync(new Uri(Endpoint), token);
                await SendAsync("CAP REQ :twitch.tv/tags", token);
                await SendAsync("NICK justinfan" + UnityEngine.Random.Range(10000, 99999), token);
                await SendAsync("JOIN #" + channel, token);

                byte[] buffer = new byte[8192];
                StringBuilder pending = new();
                while (!token.IsCancellationRequested && _socket.State == WebSocketState.Open)
                {
                    WebSocketReceiveResult result = await _socket.ReceiveAsync(new ArraySegment<byte>(buffer), token);
                    if (result.MessageType == WebSocketMessageType.Close)
                        break;

                    pending.Append(Encoding.UTF8.GetString(buffer, 0, result.Count));
                    if (!result.EndOfMessage)
                        continue;

                    foreach (string line in pending.ToString().Split(new[] { "\r\n" }, StringSplitOptions.RemoveEmptyEntries))
                    {
                        if (TwitchIrc.IsPing(line, out string pong))
                            await SendAsync(pong, token);
                        else if (TwitchIrc.TryParsePrivmsg(line, out ChatLine chat))
                            _incoming.Enqueue(chat);
                    }

                    pending.Clear();
                }
            }
            catch (OperationCanceledException)
            {
            }
            catch (WebSocketException exception)
            {
                Debug.LogWarning("[Vivarist] Twitch chat disconnected: " + exception.Message);
            }
            catch (ObjectDisposedException)
            {
            }
        }

        private Task SendAsync(string line, CancellationToken token)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(line + "\r\n");
            return _socket.SendAsync(new ArraySegment<byte>(bytes), WebSocketMessageType.Text, true, token);
        }
    }
}
#endif

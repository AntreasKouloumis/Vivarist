using System;
using System.Collections.Generic;
using System.Globalization;

namespace LudoGrade.Vivarist
{
    public enum ChatCommandKind
    {
        None,
        Bet,
        Balance,
    }

    /// <summary>A parsed chat command. Side is the entrant index; Amount is -1 for "all".</summary>
    public readonly struct ChatCommand
    {
        public ChatCommand(ChatCommandKind kind, int side = -1, long amount = 0)
        {
            Kind = kind;
            Side = side;
            Amount = amount;
        }

        public ChatCommandKind Kind { get; }
        public int Side { get; }
        public long Amount { get; }
    }

    /// <summary>
    /// Reads "!bet &lt;entrant&gt; &lt;amount|all&gt;" and "!balance" from chat. Entrants match by name (any case) or by their
    /// 1-based number, so "!bet red 50" and "!bet 1 50" both work.
    /// </summary>
    public static class ChatCommandParser
    {
        public static ChatCommand Parse(string message, IReadOnlyList<string> entrantNames)
        {
            if (string.IsNullOrWhiteSpace(message))
                return default;

            string[] parts = message.Trim().Split((char[])null, StringSplitOptions.RemoveEmptyEntries);
            string verb = parts[0].ToLowerInvariant();

            if (verb == "!balance" || verb == "!bal")
                return new ChatCommand(ChatCommandKind.Balance);

            if (verb != "!bet" || parts.Length < 3)
                return default;

            int side = FindEntrant(parts[1], entrantNames);
            if (side < 0)
                return default;

            if (parts[2].Equals("all", StringComparison.OrdinalIgnoreCase))
                return new ChatCommand(ChatCommandKind.Bet, side, -1);

            if (!long.TryParse(parts[2], NumberStyles.None, CultureInfo.InvariantCulture, out long amount) || amount <= 0)
                return default;

            return new ChatCommand(ChatCommandKind.Bet, side, amount);
        }

        private static int FindEntrant(string token, IReadOnlyList<string> names)
        {
            if (int.TryParse(token, NumberStyles.None, CultureInfo.InvariantCulture, out int number) && number >= 1 && number <= names.Count)
                return number - 1;

            for (int i = 0; i < names.Count; i++)
                if (string.Equals(names[i], token, StringComparison.OrdinalIgnoreCase))
                    return i;

            return -1;
        }
    }

    /// <summary>
    /// Connects chat to a betting window: parses each message, places bets on the open pool, and returns a short reply for
    /// the on-screen feed (an anonymous chat connection is read-only, so replies are shown in the game, not in chat).
    /// </summary>
    public sealed class ChatBetDesk
    {
        private readonly Wallets _wallets;
        private readonly IReadOnlyList<string> _entrantNames;

        public ChatBetDesk(Wallets wallets, IReadOnlyList<string> entrantNames)
        {
            _wallets = wallets ?? throw new ArgumentNullException(nameof(wallets));
            _entrantNames = entrantNames ?? throw new ArgumentNullException(nameof(entrantNames));
        }

        /// <summary>The pool bets go into. Set a new one for each run; null means betting is closed.</summary>
        public BettingPool Pool { get; set; }

        /// <summary>Handles one chat line. Returns the reply to show, or null if the line was not a command.</summary>
        public string Handle(string viewer, string message)
        {
            ChatCommand command = ChatCommandParser.Parse(message, _entrantNames);
            switch (command.Kind)
            {
                case ChatCommandKind.Balance:
                    return $"{viewer}: {_wallets.Balance(viewer)}";

                case ChatCommandKind.Bet:
                    if (Pool == null || !Pool.Open)
                        return $"{viewer}: betting is closed";

                    long amount = command.Amount < 0 ? _wallets.Balance(viewer) : command.Amount;
                    return Pool.Place(viewer, command.Side, amount)
                        ? $"{viewer} bet {amount} on {_entrantNames[command.Side]}"
                        : $"{viewer}: bet refused (one bet per run, within your balance)";

                default:
                    return null;
            }
        }
    }

    /// <summary>One chat line from Twitch IRC.</summary>
    public readonly struct ChatLine
    {
        public ChatLine(string viewer, string message)
        {
            Viewer = viewer;
            Message = message;
        }

        public string Viewer { get; }
        public string Message { get; }
    }

    /// <summary>Parses raw Twitch IRC lines (with or without IRCv3 tags) into chat messages and PINGs.</summary>
    public static class TwitchIrc
    {
        public static bool IsPing(string line, out string pong)
        {
            pong = null;
            if (line == null || !line.StartsWith("PING", StringComparison.Ordinal))
                return false;

            pong = "PONG" + line.Substring(4);
            return true;
        }

        public static bool TryParsePrivmsg(string line, out ChatLine chat)
        {
            chat = default;
            if (string.IsNullOrEmpty(line))
                return false;

            string rest = line;
            string displayName = null;
            if (rest[0] == '@')
            {
                int tagsEnd = rest.IndexOf(' ');
                if (tagsEnd < 0)
                    return false;

                displayName = Tag(rest.Substring(1, tagsEnd - 1), "display-name");
                rest = rest.Substring(tagsEnd + 1);
            }

            if (rest.Length == 0 || rest[0] != ':')
                return false;

            int prefixEnd = rest.IndexOf(' ');
            if (prefixEnd < 0)
                return false;

            string prefix = rest.Substring(1, prefixEnd - 1);
            string command = rest.Substring(prefixEnd + 1);
            if (!command.StartsWith("PRIVMSG ", StringComparison.Ordinal))
                return false;

            int textStart = command.IndexOf(" :", StringComparison.Ordinal);
            if (textStart < 0)
                return false;

            int bang = prefix.IndexOf('!');
            string login = bang > 0 ? prefix.Substring(0, bang) : prefix;
            chat = new ChatLine(string.IsNullOrEmpty(displayName) ? login : displayName, command.Substring(textStart + 2).TrimEnd('\r', '\n'));
            return true;
        }

        private static string Tag(string tags, string key)
        {
            foreach (string pair in tags.Split(';'))
            {
                if (pair.StartsWith(key + "=", StringComparison.Ordinal))
                    return pair.Substring(key.Length + 1);
            }

            return null;
        }
    }
}

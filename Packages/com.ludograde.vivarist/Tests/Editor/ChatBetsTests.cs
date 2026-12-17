using NUnit.Framework;

namespace LudoGrade.Vivarist.Tests
{
    public sealed class ChatBetsTests
    {
        private static readonly string[] Names = { "Red", "Blue", "Green" };

        [Test]
        public void Parse_BetByNameAndByNumber()
        {
            ChatCommand byName = ChatCommandParser.Parse("!bet blue 50", Names);
            Assert.AreEqual(ChatCommandKind.Bet, byName.Kind);
            Assert.AreEqual(1, byName.Side);
            Assert.AreEqual(50L, byName.Amount);

            ChatCommand byNumber = ChatCommandParser.Parse("  !BET 3 all ", Names);
            Assert.AreEqual(2, byNumber.Side);
            Assert.AreEqual(-1L, byNumber.Amount);
        }

        [Test]
        public void Parse_RejectsBadInput()
        {
            Assert.AreEqual(ChatCommandKind.None, ChatCommandParser.Parse("!bet purple 50", Names).Kind);
            Assert.AreEqual(ChatCommandKind.None, ChatCommandParser.Parse("!bet red -5", Names).Kind);
            Assert.AreEqual(ChatCommandKind.None, ChatCommandParser.Parse("!bet red", Names).Kind);
            Assert.AreEqual(ChatCommandKind.None, ChatCommandParser.Parse("!bet 4 10", Names).Kind);
            Assert.AreEqual(ChatCommandKind.None, ChatCommandParser.Parse("hello chat", Names).Kind);
            Assert.AreEqual(ChatCommandKind.Balance, ChatCommandParser.Parse("!balance", Names).Kind);
        }

        [Test]
        public void Desk_PlacesBetsAndRefusesSecondOrClosed()
        {
            Wallets wallets = new(100);
            ChatBetDesk desk = new(wallets, Names) { Pool = new BettingPool(wallets) };

            StringAssert.Contains("bet 40 on Red", desk.Handle("ana", "!bet red 40"));
            Assert.AreEqual(60L, wallets.Balance("ana"));
            StringAssert.Contains("refused", desk.Handle("ana", "!bet blue 10"));
            StringAssert.Contains("bet 100 on Green", desk.Handle("bo", "!bet green all"));

            desk.Pool.Close();
            StringAssert.Contains("closed", desk.Handle("cy", "!bet red 5"));
            Assert.IsNull(desk.Handle("cy", "gg"));
            StringAssert.Contains("cy: 100", desk.Handle("cy", "!balance"));
        }

        [Test]
        public void Irc_ParsesTaggedAndPlainPrivmsg()
        {
            Assert.IsTrue(TwitchIrc.TryParsePrivmsg("@badge-info=;color=#FF0000;display-name=Ana_B;mod=0 :ana_b!ana_b@ana_b.tmi.twitch.tv PRIVMSG #chan :!bet red 10", out ChatLine tagged));
            Assert.AreEqual("Ana_B", tagged.Viewer);
            Assert.AreEqual("!bet red 10", tagged.Message);

            Assert.IsTrue(TwitchIrc.TryParsePrivmsg(":bo!bo@bo.tmi.twitch.tv PRIVMSG #chan :hi :) there", out ChatLine plain));
            Assert.AreEqual("bo", plain.Viewer);
            Assert.AreEqual("hi :) there", plain.Message);

            Assert.IsFalse(TwitchIrc.TryParsePrivmsg(":tmi.twitch.tv 001 justinfan1 :Welcome, GLHF!", out _));
            Assert.IsFalse(TwitchIrc.TryParsePrivmsg(":bo!bo@bo.tmi.twitch.tv JOIN #chan", out _));
        }

        [Test]
        public void Irc_EmptyDisplayName_FallsBackToLogin()
        {
            Assert.IsTrue(TwitchIrc.TryParsePrivmsg("@display-name=;mod=0 :cy!cy@cy.tmi.twitch.tv PRIVMSG #chan :yo", out ChatLine line));
            Assert.AreEqual("cy", line.Viewer);
        }

        [Test]
        public void Irc_AnswersPing()
        {
            Assert.IsTrue(TwitchIrc.IsPing("PING :tmi.twitch.tv", out string pong));
            Assert.AreEqual("PONG :tmi.twitch.tv", pong);
            Assert.IsFalse(TwitchIrc.IsPing(":tmi.twitch.tv PRIVMSG #a :PING", out _));
        }
    }
}

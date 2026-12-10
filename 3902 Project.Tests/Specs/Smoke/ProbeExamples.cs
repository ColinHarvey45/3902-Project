using System;
using System.Linq;
using GameStates;
using Interfaces;
using Player;
using Rooms;
using Tests.Support;
using Tests.Support.Probe;
using Xunit;

namespace Tests.Specs.Smoke
{
    // Examples of recording a run with the probe (RunLog, Snapshot) and of a spec marked as one that will change
    public sealed class ProbeExamples
    {
        private const int TwoSeconds = 120; // frames
        private const int OtherSeed = 2;
        private const string StalfosRoom = "Room03_StalfosEast";

        // Every kind of thing a snapshot shows
        private static readonly Type[] RecordedKinds =
        [
            typeof(IGameState), typeof(ILinkState), typeof(ILinkHealthState), typeof(IEnemy), typeof(INpc),
            typeof(IProjectile), typeof(IItem), typeof(IBlock)
        ];

        // Recorded from the game as it was before the refactor: any change to what happens in these two seconds,
        // however small, changes it
        private const string RecordedDigest = "225D8636D8AA1247179DA3D77385E19175E2D53BA9077017961FD0F8A36A21F3";

        [Fact]
        public void TheSameSeedPlaysTheSameGameFrameByFrame()
        {
            string first = DigestOfTwoSecondsWithTheStalfos(TestGame.DefaultSeed);
            string second = DigestOfTwoSecondsWithTheStalfos(TestGame.DefaultSeed);

            Assert.Equal(first, second);
        }

        [Fact]
        public void ADifferentSeedSendsTheStalfosOtherWays()
        {
            string usual = DigestOfTwoSecondsWithTheStalfos(TestGame.DefaultSeed);
            string other = DigestOfTwoSecondsWithTheStalfos(OtherSeed);

            Assert.NotEqual(usual, other);
        }

        // Each snapshot shows the B slot, which the NES item rules will start empty
        [Fact]
        [Trait("WillChange", "NesItemRules")]
        public void TwoSecondsWithTheStalfosAreExactlyAsRecorded()
        {
            Assert.Equal(RecordedDigest, DigestOfTwoSecondsWithTheStalfos(TestGame.DefaultSeed));
        }

        // A new class the probe has no label for would stop every snapshot of a room it is in
        [Fact]
        public void EveryKindOfThingInTheGameHasALabel()
        {
            Type[] kinds = typeof(Room).Assembly.GetTypes()
                .Where(type => type.IsClass && !type.IsAbstract && RecordedKinds.Any(kind => kind.IsAssignableFrom(type)))
                .ToArray();

            Assert.NotEmpty(kinds);
            Assert.All(kinds, kind => Assert.True(Labels.Knows(kind), kind.FullName));
        }

        // As in the NES, Link will start with nothing in his B slot
        [Fact]
        [Trait("WillChange", "NesItemRules")]
        public void LinkStartsWithBombsInHisBSlot()
        {
            using TestGame game = TestGame.Start();

            Assert.Equal(SecondaryItem.Bomb, game.Link.EquippedItem);
        }

        // Room 3's five Stalfos wander at random once they have appeared
        private static string DigestOfTwoSecondsWithTheStalfos(int seed)
        {
            using TestGame game = TestGame.Start(seed);
            game.JumpTo(StalfosRoom).WaitForRoomToAppear();
            RunLog log = new(game);

            game.Step(TwoSeconds);

            return log.Digest();
        }
    }
}

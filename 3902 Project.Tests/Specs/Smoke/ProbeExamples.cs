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

        // Recorded from the game as it was before the refactor, and again once the B slot started empty: any change
        // to what happens in these two seconds, however small, changes it
        private const string RecordedDigest = "E640E930CBA01BFEC76781EF13DAB3BEE7E4580C08ED2DE49C055F3C937E9B3E";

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

        // Each snapshot shows the B slot, which starts empty, as in the NES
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

        // As in the NES, Link starts with nothing in his B slot
        [Fact]
        [Trait("WillChange", "NesItemRules")]
        public void LinkStartsWithNothingInHisBSlot()
        {
            using TestGame game = TestGame.Start();

            Assert.Null(game.Link.EquippedItem);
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

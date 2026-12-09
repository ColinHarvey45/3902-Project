using System.Collections.Generic;
using System.Linq;
using Audio;
using Player;
using Rooms;
using static System.FormattableString;

namespace Tests.Support.Probe
{
    // One frame of a TestGame written out as text, which comes out the same every time the same game is played the
    // same way. One line each for the game, Link, what he carries and the rooms he has been in, then everything in
    // his room (see RoomSnapshot), then each sound asked for this frame. The low-hearts alarm, which the game asks
    // about every frame, is shown as on or off on the game line instead. Positions are exact (see Exact)
    internal static class Snapshot
    {
        public static string Of(TestGame game)
        {
            List<string> lines =
            [
                GameLine(game),
                LinkLine(game.LinkBody),
                CarryingLine(game.Link.Inventory),
                VisitedLine(game.Rooms),
                .. RoomSnapshot.Lines(game.Room, game.Projectiles),
                .. SoundLines(game)
            ];

            return string.Join('\n', lines);
        }

        private static string GameLine(TestGame game)
        {
            Room room = game.Room;
            return Invariant($"frame {game.Frame} state={game.State} room={room.Name} ")
                + Invariant($"appearing={PrivateReads.IsAppearing(room)} cleared={room.IsCleared} ")
                + Invariant($"muted={AudioManager.Instance.IsMuted} alarm={game.Sounds.AlarmOn} quits={game.QuitRequests}");
        }

        private static string LinkLine(Link link)
        {
            return Invariant($"link at={Exact.Of(link.Position)} box={Exact.Of(link.Collider)} facing={link.Facing} ")
                + Invariant($"hearts={link.Health}/{link.MaxHealth} doing={Labels.Of(link.State)} ")
                + Invariant($"health={Labels.Of(link.HealthState)} b={link.EquippedItem}");
        }

        private static string CarryingLine(PlayerInventory items)
        {
            return Invariant($"carrying rupees={items.Rupees} keys={items.Keys} bombs={items.Bombs} map={items.HasMap} ")
                + Invariant($"compass={items.HasCompass} magic={items.HasMagicBoomerang} triforce={items.HasTriforce}");
        }

        // In the order the rooms are in, which is file-name order
        private static string VisitedLine(RoomManager rooms)
        {
            return "visited " + string.Join(',', rooms.AllRooms.Where(room => room.Visited).Select(room => room.Name));
        }

        // Every sound asked for this frame, except the alarm (see GameLine)
        private static IEnumerable<string> SoundLines(TestGame game)
        {
            return game.Sounds.InFrame(game.Frame).Where(request => !request.IsAlarm).Select(request => "sound " + request);
        }
    }
}

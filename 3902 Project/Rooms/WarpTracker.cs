using System.Collections.Generic;
using System.IO;
using System.Linq;
using Audio;
using Interfaces;
using Microsoft.Xna.Framework;

namespace Rooms
{
    // Which stairs (or ladder top) Link is standing on. Stepping onto the stairs (Link's middle on them, not just his
    // edge) takes him straight to the room they lead to. Only stepping onto them does: Link who has just come up a
    // ladder onto the stairs, as in the NES, has to walk off them and back on to go down again
    internal sealed class WarpTracker(IPlayer link)
    {
        private Warp warpLinkIsOn;

        // The warp Link has just stepped onto in room, or null
        public Warp SteppedOnIn(Room room)
        {
            Warp warp = WarpUnderLinkIn(room);
            bool steppedOn = warp != null && warp != warpLinkIsOn;
            warpLinkIsOn = warp;
            return steppedOn ? warp : null;
        }

        // Puts Link at the end of warp, once room (where it leads) is the one he is in
        public void Arrive(Warp warp, Room room)
        {
            link.PlaceAt(warp.Arrival);
            warpLinkIsOn = WarpUnderLinkIn(room);
            AudioManager.Instance.Play(Sound.Stairs);
        }

        private Warp WarpUnderLinkIn(Room room)
        {
            Point middle = link.Collider.GetCollider().Center;
            return room.Warps.FirstOrDefault(each => each.Area.Contains(middle));
        }

        // A warp to a room that doesn't exist stops the game when it loads rather than when Link steps on it
        public static void CheckWarpsLeadSomewhere(IReadOnlyList<Room> rooms)
        {
            foreach (Room room in rooms)
            {
                Warp nowhere = room.Warps.FirstOrDefault(warp => !rooms.Any(other => other.Name == warp.Destination));
                if (nowhere != null)
                    throw new InvalidDataException($"{room.Name} has a Warp to {nowhere.Destination}, but there is no room file called that");
            }
        }
    }
}

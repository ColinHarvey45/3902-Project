using System.Collections.Generic;
using Audio;
using Interfaces;
using Microsoft.Xna.Framework.Graphics;
using Player;

namespace Rooms
{
    // The door (or plain wall) filling the gap in each of a room's walls, and the sides that have a doorway (a door,
    // locked or not, or an opening) rather than a plain wall
    internal sealed class RoomDoors
    {
        private readonly Dictionary<Direction, IBlock> doors = [];
        private readonly HashSet<Direction> doorways = [];

        public void Add(Direction side, IBlock door, bool isDoorway)
        {
            doors[side] = door;

            if (isDoorway)
                doorways.Add(side);
        }

        // null if the room has none there, like the underground passage
        public IBlock On(Direction side) => doors.GetValueOrDefault(side);

        // A cracked wall becomes a doorway once it has been blown open
        public bool HasDoorway(Direction side)
        {
            return doorways.Contains(side) || doors.GetValueOrDefault(side) is IBombableWall { IsOpen: true };
        }

        // A door unlocked (or a wall blown open) from one side is open from the other too: otherSide is the same
        // door seen from the room next door
        public void OpenTheOtherSide(Direction side, IBlock otherSide)
        {
            if (On(side) is ILockedDoor { IsLocked: false } && otherSide is ILockedDoor { IsLocked: true } lockedDoor)
                lockedDoor.Unlock();

            if (On(side) is IBombableWall { IsOpen: true } && otherSide is IBombableWall { IsOpen: false } crackedWall)
                crackedWall.BlowOpen();
        }

        // True if the shutter on side opened
        public bool OpenShutterOn(Direction side)
        {
            if (On(side) is not IShutterDoor { IsOpen: false } shutter)
                return false;

            shutter.Open();
            return true;
        }

        // Unless stayOpen, because the room is ready to open its shutters anyway
        public void ShutShutterOn(Direction side, bool stayOpen)
        {
            if (stayOpen || On(side) is not IShutterDoor { IsOpen: true } shutter)
                return;

            shutter.Close();
            AudioManager.Instance.Play(Sound.DoorUnlock);
        }

        // With the door sound, if any of them was shut
        public void OpenShutters()
        {
            bool opened = false;
            foreach (IBlock door in doors.Values)
            {
                if (door is IShutterDoor { IsOpen: false } shutter)
                {
                    shutter.Open();
                    opened = true;
                }
            }

            if (opened)
                AudioManager.Instance.Play(Sound.DoorUnlock);
        }

        // The arches over the doorways, drawn after Link and his weapons so they go under them (see IDoor)
        public void DrawArches(SpriteBatch spriteBatch)
        {
            foreach (IBlock door in doors.Values)
            {
                if (door is IDoor withArch)
                    withArch.DrawArch(spriteBatch);
            }
        }
    }
}

namespace Interfaces
{
    // A door that stays shut until the room lets it open, e.g. once every enemy in the room is gone. It can shut
    // again, behind Link as he comes in (see RoomDoors)
    internal interface IShutterDoor : IDoor
    {

        public bool IsOpen { get; }

        public void Open();

        public void Close();

    }
}

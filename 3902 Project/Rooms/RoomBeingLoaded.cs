namespace Rooms
{
    // A room while its file is being read, with the two grids its Floor lines or its Tiles lines fill in
    internal sealed class RoomBeingLoaded(string name)
    {
        public Room Room { get; } = new(name);
        public TileGrid Floor { get; } = new("Floor", RoomLayout.FloorColumns, RoomLayout.FloorRows, RoomLayout.TilePosition);
        public TileGrid WholeRoom { get; } = new("Tiles", RoomLayout.RoomColumns, RoomLayout.RoomRows, RoomLayout.RoomTilePosition);

        // Once every line has been read
        public void CheckComplete()
        {
            Floor.CheckComplete();
            WholeRoom.CheckComplete();
        }
    }
}

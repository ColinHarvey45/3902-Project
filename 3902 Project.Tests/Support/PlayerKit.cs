namespace Tests.Support
{
    // Rooms for the specs about Link, and Link set up in them as a player would have him by then: having picked up
    // the bow, the boomerang and a pack of bombs, with rupees to spare. Picking up the bow and the boomerang does
    // nothing yet, but the specs that fire arrows and throw the boomerang keep meaning the same once Link can only use
    // what he has found and each arrow costs a rupee (see the "WillChange" specs)
    internal static class PlayerKit
    {
        // Where Link starts in a spec room: the floor tile just inside the bottom wall, as in TestGame.InRoom
        private const float StartColumn = 5.5f;
        private const float StartRow = 6;

        // More than any spec fires arrows
        private const int Rupees = 20;

        // A plain wall in every door gap, so nothing Link walks, fires or throws gets out through a gap
        public static readonly string[] ClosedRoom =
            ["Door,Up,Wall", "Door,Down,Wall", "Door,Left,Wall", "Door,Right,Wall"];

        // Rows of square blocks above and below the floor's middle row (row 3), so an enemy put in it can only go
        // along it, and can't wander out of the way of what Link fires down it
        public static readonly string[] Corridor =
        [
            "Floor,............", "Floor,............", "Floor,QQQQQQQQQQQQ", "Floor,............",
            "Floor,QQQQQQQQQQQQ", "Floor,............", "Floor,............"
        ];

        // Lying where Link starts, so he picks them all up in the first frame
        private static readonly string[] Kit =
        [
            RoomBuilder.Line("Item", "Bow", StartColumn, StartRow),
            RoomBuilder.Line("Item", "BoomerangItem", StartColumn, StartRow),
            RoomBuilder.Line("Item", "BombItem", StartColumn, StartRow)
        ];

        // Link in a closed room made of these lines too, once its enemies have appeared
        public static TestGame InClosedRoom(params string[] lines)
        {
            return TestGame.InRoom([.. ClosedRoom, .. lines]);
        }

        // The same, once Link has picked up the bow, the boomerang and four bombs (one frame later), with rupees
        public static TestGame InClosedRoomWithKit(params string[] lines)
        {
            TestGame game = TestGame.InRoom([.. ClosedRoom, .. Kit, .. lines]);
            return game.GiveRupees(Rupees).Step();
        }
    }
}

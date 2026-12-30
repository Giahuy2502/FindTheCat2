namespace MyNamespace
{
    public enum GameState { OnMain, Loading, Playing, EndGame }

    public enum PoolType { SideA, SideB, Key, FoundFly, Sparkle, FloatText, Confetti, HintRing, Flash }

    public enum FxID { Found, Collect, Combo, Call, Tap, Miss, Tick, Count, CountGo, Hint, Shutter, Jingle, Lose, Hop }

    // thu bay trong nen Home
    public enum HomeAirType { Fly, Leaf, Rise, Glow }

    public enum SoundID { None, Music }

    // so nam trong save (seenFeatures), chi them vao cuoi
    public enum FeatureType { Wheel = 0, Daily = 1, KeyHunt = 2, Tasks = 3, SideA = 10, SideB = 11, Key = 12 }

    public enum TutorialAction { Found, Drag, Zoom, Hint }

    public enum UILayer { Screen, Popup, Cover }

    public enum ThemeRole
    {
        Card, Panel, Slot, Cell, CellOff, DotOff, PillCream, Tag, TabOff,
        TextMain, TextSub, TextCount, TextDock, TextDockLock, Box, BoxDone, Dock, HomeBackground /* het dung, giu cho cho thu tu */, Cover, HudBar, HudBarHard, HudBarDaily
    }

    public static class Variables
    {
        public const string GAME_SCENE = "Game";
        public const string UI_PATH = "UI/";
        public const string LEVEL_ADDRESS = "Level";
        public const string SAVE_KEY = "PlayerData";
        public const string SAVE_BACKUP_KEY = "PlayerDataBackup";
        public const string DATE_FORMAT = "yyyy-MM-dd";
        public const float SCENE_SIZE = 1254f;          // canh rong bao nhieu pixel
        public const float PIXELS_PER_UNIT = 100f;
        public const float TOP_BAR_HEIGHT = 117f;       // theo don vi canvas, man chuan 1080 x 1920
    }
}

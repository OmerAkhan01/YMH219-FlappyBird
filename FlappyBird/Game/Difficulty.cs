namespace FlappyBird.Game
{
    /// <summary>Oyunun zorluk seviyesi.</summary>
    public enum Difficulty
    {
        Kolay,
        Normal,
        Zor
    }

    /// <summary>
    /// Zorluk seviyesine göre değişen oyun ayarları.
    /// Değerler tek yerde toplandığı için oyun dengesi kolayca değiştirilebilir.
    /// </summary>
    public class GameSettings
    {
        public float Gravity { get; private set; }        // her tick'te hıza eklenen değer
        public float FlapVelocity { get; private set; }   // zıplamada verilen hız (negatif = yukarı)
        public float MaxFallSpeed { get; private set; }
        public float StartSpeed { get; private set; }     // engellerin başlangıç hızı (px/tick)
        public float SpeedIncrement { get; private set; } // her seviyede eklenen hız
        public float MaxSpeed { get; private set; }
        public int GapSize { get; private set; }          // iki boru arasındaki boşluk
        public int PointsPerLevel { get; private set; }

        public static GameSettings For(Difficulty difficulty)
        {
            switch (difficulty)
            {
                case Difficulty.Kolay:
                    return new GameSettings
                    {
                        Gravity = 0.45f, FlapVelocity = -7.5f, MaxFallSpeed = 10f,
                        StartSpeed = 3f, SpeedIncrement = 0.4f, MaxSpeed = 6f,
                        GapSize = 190, PointsPerLevel = 6
                    };
                case Difficulty.Zor:
                    return new GameSettings
                    {
                        Gravity = 0.6f, FlapVelocity = -8.5f, MaxFallSpeed = 12f,
                        StartSpeed = 4.5f, SpeedIncrement = 0.6f, MaxSpeed = 9f,
                        GapSize = 140, PointsPerLevel = 4
                    };
                default:
                    return new GameSettings
                    {
                        Gravity = 0.5f, FlapVelocity = -8f, MaxFallSpeed = 11f,
                        StartSpeed = 3.5f, SpeedIncrement = 0.5f, MaxSpeed = 7.5f,
                        GapSize = 165, PointsPerLevel = 5
                    };
            }
        }
    }
}

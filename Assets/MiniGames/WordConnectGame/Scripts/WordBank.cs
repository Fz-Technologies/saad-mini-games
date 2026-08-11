namespace MiniGame_WordConnect
{
    using System.Collections.Generic;
    using System.Linq;
    using UnityEngine;

    public static class WordBank
    {
        private static readonly List<string> allWords = new List<string>
        {
            // 3-letter words (30+)
            "CAT", "DOG", "SUN", "RUN", "BAT", "HAT", "RAT", "MAT", "SAT", "FAT",
            "HOT", "POT", "COT", "LOT", "NOT", "GOT", "BIG", "DIG", "FIG", "PIG",
            "WIG", "JIG", "BAG", "TAG", "RAG", "WAG", "LAG", "SAG", "NAG", "GAG",
            "BED", "RED", "LED", "FED", "WED", "PEN", "TEN", "HEN", "DEN", "MEN",
            
            // 4-letter words (60+)
            "WORD", "GAME", "PLAY", "TIME", "LIFE", "LOVE", "HOPE", "FIRE", "WIND", "RAIN",
            "SNOW", "MOON", "STAR", "TREE", "BIRD", "FISH", "BEAR", "WOLF", "LION", "DEER",
            "BOOK", "PAGE", "READ", "WRITE", "TALK", "WALK", "JUMP", "SWIM", "SING", "DANCE",
            "BLUE", "GREEN", "BLACK", "WHITE", "BROWN", "PINK", "GOLD", "GRAY", "DARK", "LIGHT",
            "FAST", "SLOW", "HIGH", "DEEP", "WIDE", "LONG", "SHORT", "TALL", "SMALL", "LARGE",
            "HAND", "FOOT", "HEAD", "FACE", "BACK", "SIDE", "BODY", "MIND", "SOUL", "HEART",
            "HOME", "DOOR", "WALL", "ROOF", "ROOM", "HALL", "PATH", "ROAD", "LANE", "PARK",
            
            // 5-letter words (60+)
            "HOUSE", "WATER", "EARTH", "PLANT", "STONE", "METAL", "GLASS", "PAPER", "CLOTH", "BREAD",
            "FRUIT", "GRAPE", "APPLE", "PEACH", "LEMON", "MELON", "BERRY", "CREAM", "SUGAR", "HONEY",
            "MUSIC", "SOUND", "VOICE", "NOISE", "QUIET", "PEACE", "STORM", "CLOUD", "RIVER", "OCEAN",
            "BEACH", "MOUNT", "FIELD", "GRASS", "FLOWER", "BLOOM", "SHADE", "LIGHT", "SHINE", "GLOW",
            "HAPPY", "SMILE", "LAUGH", "CHEER", "BRAVE", "SMART", "QUICK", "SHARP", "CLEAR", "FRESH",
            "CLEAN", "DIRTY", "ROUGH", "SMOOTH", "SOLID", "EMPTY", "FULL", "OPEN", "CLOSE", "START",
            "FINISH", "BEGIN", "ENTER", "LEAVE", "REACH", "TOUCH", "GRASP", "THROW", "CATCH", "BREAK",
            
            // 6-letter words (30+)
            "GARDEN", "FOREST", "DESERT", "ISLAND", "VALLEY", "CANYON", "BRIDGE", "CASTLE", "TEMPLE", "PALACE",
            "MARKET", "SCHOOL", "CHURCH", "OFFICE", "STREET", "SQUARE", "CIRCLE", "CORNER", "CENTER", "BORDER",
            "SPRING", "SUMMER", "AUTUMN", "WINTER", "SEASON", "CHANGE", "GROWTH", "ENERGY", "POWER", "FORCE",
            "STRONG", "GENTLE", "SIMPLE", "COMPLEX", "BRIGHT", "SHADOW", "MIRROR", "WINDOW", "CANDLE", "FLAME",
            
            // 7-letter words (15+)
            "RAINBOW", "THUNDER", "MORNING", "EVENING", "SUNRISE", "SUNSET", "DIAMOND", "CRYSTAL", "EMERALD", "SAPPHIRE",
            "FREEDOM", "JUSTICE", "COURAGE", "WISDOM", "HARMONY", "BALANCE", "JOURNEY", "ADVENTURE", "MYSTERY", "TREASURE",
            
            // 8-letter words (5+)
            "MOUNTAIN", "WATERFALL", "BUTTERFLY", "STARLIGHT", "MOONLIGHT", "SUNSHINE", "PARADISE", "UNIVERSE", "INFINITY", "ETERNITY"
        };

        public static List<string> GetRandomWords(int count, List<string> excludeList)
        {
            List<string> availableWords = allWords.Where(w => !excludeList.Contains(w)).ToList();
            
            if (availableWords.Count < count)
            {
                Debug.LogWarning($"Not enough unique words available. Requested: {count}, Available: {availableWords.Count}");
                count = availableWords.Count;
            }

            List<string> selectedWords = new List<string>();
            System.Random random = new System.Random();

            while (selectedWords.Count < count && availableWords.Count > 0)
            {
                int index = random.Next(availableWords.Count);
                selectedWords.Add(availableWords[index]);
                availableWords.RemoveAt(index);
            }

            return selectedWords;
        }

        public static bool IsValidWord(string word)
        {
            return allWords.Contains(word.ToUpper());
        }

        public static int GetTotalWordCount()
        {
            return allWords.Count;
        }
    }
}

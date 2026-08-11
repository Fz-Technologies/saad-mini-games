namespace MiniGame_Chess
{
    using UnityEngine;
    using UnityEngine.Networking;
    using System.Collections;
    using System.Threading.Tasks;

    /// <summary>
    /// Stockfish engine using web API for mobile compatibility
    /// </summary>
    public class StockfishWebAPI : MonoBehaviour
    {
        private const string API_URL = "https://stockfish.online/api/s/v2.php";
        
        /// <summary>
        /// Get best move from Stockfish web API
        /// </summary>
        public async Task<string> GetBestMoveAsync(string fen, AIDifficulty difficulty)
        {
            int depth = GetDepthForDifficulty(difficulty);
            Debug.Log($"StockfishWebAPI: Getting best move for FEN: {fen}, depth: {depth}");
            
            string url = $"{API_URL}?fen={UnityWebRequest.EscapeURL(fen)}&depth={depth}";
            Debug.Log($"API URL: {url}");
            
            UnityWebRequest request = UnityWebRequest.Get(url);
            
            var operation = request.SendWebRequest();
            
            while (!operation.isDone)
            {
                await Task.Yield();
            }
            
            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError($"Stockfish API error: {request.error}");
                return null;
            }
            
            string response = request.downloadHandler.text;
            Debug.Log($"API Response: {response}");
            
            // Parse JSON response - try multiple formats
            try
            {
                // Try parsing as StockfishResponse
                var json = JsonUtility.FromJson<StockfishResponse>(response);
                if (json != null && !string.IsNullOrEmpty(json.bestmove))
                {
                    Debug.Log($"Parsed bestmove from JSON: {json.bestmove}");
                    
                    // Handle different formats:
                    // Format 1: "e2e4" (just the move)
                    // Format 2: "bestmove e2e4" (UCI format)
                    string move = json.bestmove.Trim();
                    
                    if (move.StartsWith("bestmove "))
                    {
                        string[] parts = move.Split(' ');
                        if (parts.Length >= 2)
                        {
                            move = parts[1];
                            Debug.Log($"Extracted move from 'bestmove' prefix: {move}");
                        }
                    }
                    
                    // Validate move format (should be 4-5 characters like "e2e4" or "e7e8q")
                    if (move.Length >= 4 && move.Length <= 5)
                    {
                        // Additional validation: check if it looks like a valid UCI move
                        char fromFile = move[0];
                        char fromRank = move[1];
                        char toFile = move[2];
                        char toRank = move[3];
                        
                        if (fromFile >= 'a' && fromFile <= 'h' &&
                            fromRank >= '1' && fromRank <= '8' &&
                            toFile >= 'a' && toFile <= 'h' &&
                            toRank >= '1' && toRank <= '8')
                        {
                            Debug.Log($"Valid UCI move format: {move}");
                            return move;
                        }
                        else
                        {
                            Debug.LogError($"Invalid UCI move format: {move} - characters out of range");
                            return null;
                        }
                    }
                    else
                    {
                        Debug.LogError($"Unexpected bestmove length: {move} (length: {move.Length})");
                        return null;
                    }
                }
                else
                {
                    Debug.LogError("JSON parsing returned null or empty bestmove");
                }
            }
            catch (System.Exception e)
            {
                Debug.LogError($"Failed to parse Stockfish response: {e.Message}");
                Debug.LogError($"Response was: {response}");
            }
            
            return null;
        }
        
        private int GetDepthForDifficulty(AIDifficulty difficulty)
        {
            switch (difficulty)
            {
                case AIDifficulty.Easy: return 6;      // Minimum allowed, ~1-2 sec
                case AIDifficulty.Hard: return 8;      // Fast, ~2-3 sec
                case AIDifficulty.Extreme: return 12;  // Moderate, ~4-5 sec
                default: return 8;
            }
        }
        
        [System.Serializable]
        private class StockfishResponse
        {
            public bool success;
            public string bestmove;
            public string evaluation;
            public string mate;
        }
    }
}

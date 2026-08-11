namespace MiniGame_Chess
{
    using UnityEngine;
    using System.Diagnostics;
    using System.IO;
    using System.Threading.Tasks;
    using System.Collections.Generic;
    using System;

    /// <summary>
    /// Wrapper for Stockfish chess engine using UCI protocol
    /// </summary>
    public class StockfishEngine : MonoBehaviour
    {
    private Process stockfishProcess;
    private StreamWriter inputWriter;
    private StreamReader outputReader;
    private bool isInitialized = false;
    private string lastBestMove = "";

    public bool IsThinking { get; private set; }

    private void OnDestroy()
    {
        StopEngine();
    }

    /// <summary>
    /// Initialize Stockfish engine
    /// </summary>
    public bool InitializeEngine()
    {
        try
        {
            // Determine the correct Stockfish binary based on platform
            string stockfishFileName;
            
#if UNITY_ANDROID
            stockfishFileName = "stockfish-android";
#elif UNITY_IOS
            stockfishFileName = "stockfish-ios"; // If you add iOS support later
#else
            stockfishFileName = "stockfish.exe"; // Windows/Editor
#endif
            
            string stockfishPath;
            
#if UNITY_ANDROID
            // On Android, StreamingAssets is inside the APK and can't be executed
            // We need to copy it to a writable location first
            string sourcePath = Path.Combine(Application.streamingAssetsPath, "Stockfish", stockfishFileName);
            string destPath = Path.Combine(Application.persistentDataPath, stockfishFileName);
            
            UnityEngine.Debug.Log($"Copying Stockfish from {sourcePath} to {destPath}");
            
            // Copy the file if it doesn't exist or is outdated
            if (!File.Exists(destPath))
            {
                // Use UnityWebRequest to read from StreamingAssets on Android
                UnityEngine.Networking.UnityWebRequest www = UnityEngine.Networking.UnityWebRequest.Get(sourcePath);
                www.SendWebRequest();
                
                while (!www.isDone)
                {
                    System.Threading.Thread.Sleep(10);
                }
                
                if (www.result != UnityEngine.Networking.UnityWebRequest.Result.Success)
                {
                    UnityEngine.Debug.LogError($"Failed to load Stockfish: {www.error}");
                    return false;
                }
                
                File.WriteAllBytes(destPath, www.downloadHandler.data);
                UnityEngine.Debug.Log($"Stockfish copied to {destPath}");
            }
            
            stockfishPath = destPath;
            
            // Make the binary executable
            try
            {
                System.Diagnostics.Process chmodProcess = new System.Diagnostics.Process();
                chmodProcess.StartInfo.FileName = "/system/bin/chmod";
                chmodProcess.StartInfo.Arguments = $"755 \"{stockfishPath}\"";
                chmodProcess.StartInfo.UseShellExecute = false;
                chmodProcess.StartInfo.RedirectStandardOutput = true;
                chmodProcess.StartInfo.RedirectStandardError = true;
                chmodProcess.Start();
                chmodProcess.WaitForExit();
                UnityEngine.Debug.Log($"chmod result: {chmodProcess.ExitCode}");
            }
            catch (System.Exception e)
            {
                UnityEngine.Debug.LogError($"Could not set executable permissions: {e.Message}");
                return false;
            }
#else
            stockfishPath = Path.Combine(Application.streamingAssetsPath, "Stockfish", stockfishFileName);
#endif
            
            UnityEngine.Debug.Log($"Starting Stockfish at: {stockfishPath}");
            
            if (!File.Exists(stockfishPath))
            {
                UnityEngine.Debug.LogError($"Stockfish not found at: {stockfishPath}");
                return false;
            }

            ProcessStartInfo startInfo = new ProcessStartInfo
            {
                FileName = stockfishPath,
                UseShellExecute = false,
                RedirectStandardInput = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };

            stockfishProcess = new Process { StartInfo = startInfo };
            
            UnityEngine.Debug.Log("Attempting to start Stockfish process...");
            bool started = stockfishProcess.Start();
            
            if (!started)
            {
                UnityEngine.Debug.LogError("Failed to start Stockfish process!");
                return false;
            }
            
            UnityEngine.Debug.Log("Stockfish process started successfully!");

            inputWriter = stockfishProcess.StandardInput;
            outputReader = stockfishProcess.StandardOutput;

            // Initialize UCI
            SendCommand("uci");
            WaitForResponse("uciok");

            // Set options for maximum strength
            SendCommand("setoption name Hash value 256");        // Increased hash table (256 MB)
            SendCommand("setoption name Threads value 4");       // Use 4 threads for faster calculation
            SendCommand("setoption name Contempt value 24");     // Play aggressively, avoid draws
            SendCommand("setoption name Ponder value false");    // Don't ponder (think on opponent's time)
            SendCommand("setoption name UCI_AnalyseMode value false");
            SendCommand("ucinewgame");
            SendCommand("isready");
            WaitForResponse("readyok");

            isInitialized = true;
            UnityEngine.Debug.Log("Stockfish initialized successfully!");
            return true;
        }
        catch (Exception e)
        {
            UnityEngine.Debug.LogError($"Failed to initialize Stockfish: {e.Message}");
            return false;
        }
    }

    /// <summary>
    /// Get best move from Stockfish for current position
    /// </summary>
    public async Task<string> GetBestMoveAsync(string fen, AIDifficulty difficulty)
    {
        if (!isInitialized)
        {
            UnityEngine.Debug.LogError("Stockfish not initialized!");
            return null;
        }

        IsThinking = true;
        lastBestMove = "";

        try
        {
            // Set position
            SendCommand($"position fen {fen}");

            // Calculate move time and depth based on difficulty
            int moveTime = 0;
            int depth = 0;
            int skillLevel = 20; // Max skill

            switch (difficulty)
            {
                case AIDifficulty.Easy:
                    moveTime = 800;   // 0.8 seconds - quick but challenging
                    depth = 12;       // Good tactical depth
                    skillLevel = 10;  // Intermediate level - makes some mistakes but plays solid
                    break;
                case AIDifficulty.Hard:
                    moveTime = 1000;  // 1 second - strong and fast
                    depth = 18;       // Deep tactical calculation
                    skillLevel = 18;  // Near-maximum strength - very few mistakes
                    break;
                case AIDifficulty.Extreme:
                    moveTime = 1000;  // 1 second - maximum strength but fast
                    depth = 25;       // Extremely deep calculation
                    skillLevel = 20;  // Maximum strength - plays perfectly
                    break;
            }

            // Set skill level (0-20, where 20 is strongest)
            SendCommand($"setoption name Skill Level value {skillLevel}");
            
            // Enable MultiPV for better move selection at lower difficulties
            if (difficulty == AIDifficulty.Easy)
            {
                SendCommand("setoption name MultiPV value 3"); // Consider top 3 moves
            }
            else
            {
                SendCommand("setoption name MultiPV value 1"); // Only best move
            }

            // Start search with both time and depth limits
            SendCommand($"go movetime {moveTime} depth {depth}");

            // Wait for best move asynchronously
            string bestMove = await Task.Run(() => WaitForBestMove());

            IsThinking = false;
            return bestMove;
        }
        catch (Exception e)
        {
            UnityEngine.Debug.LogError($"Error getting best move: {e.Message}");
            IsThinking = false;
            return null;
        }
    }

    /// <summary>
    /// Send command to Stockfish
    /// </summary>
    private void SendCommand(string command)
    {
        if (inputWriter != null)
        {
            inputWriter.WriteLine(command);
            inputWriter.Flush();
        }
    }

    /// <summary>
    /// Wait for specific response from Stockfish
    /// </summary>
    private void WaitForResponse(string expectedResponse)
    {
        while (true)
        {
            string line = outputReader.ReadLine();
            if (line != null && line.Contains(expectedResponse))
            {
                break;
            }
        }
    }

    /// <summary>
    /// Wait for best move from Stockfish
    /// </summary>
    private string WaitForBestMove()
    {
        while (true)
        {
            string line = outputReader.ReadLine();
            if (line != null)
            {
                if (line.StartsWith("bestmove"))
                {
                    string[] parts = line.Split(' ');
                    if (parts.Length >= 2)
                    {
                        return parts[1]; // Return the move in UCI format (e.g., "e2e4")
                    }
                }
            }
        }
    }

    /// <summary>
    /// Stop the Stockfish engine
    /// </summary>
    public void StopEngine()
    {
        if (stockfishProcess != null && !stockfishProcess.HasExited)
        {
            SendCommand("quit");
            stockfishProcess.WaitForExit(1000);
            if (!stockfishProcess.HasExited)
            {
                stockfishProcess.Kill();
            }
            stockfishProcess.Dispose();
        }

        isInitialized = false;
    }

    /// <summary>
    /// Convert board state to FEN notation
    /// </summary>
    public static string BoardStateToFEN(BoardState state, PieceColor currentTurn, int halfMoveClock = 0, int fullMoveNumber = 1)
    {
        string fen = "";

        // 1. Piece placement
        for (int row = 7; row >= 0; row--)
        {
            int emptyCount = 0;
            for (int col = 0; col < 8; col++)
            {
                ChessPiece piece = state.GetPieceAt(col, row);
                if (piece == null)
                {
                    emptyCount++;
                }
                else
                {
                    if (emptyCount > 0)
                    {
                        fen += emptyCount.ToString();
                        emptyCount = 0;
                    }
                    fen += GetFENChar(piece);
                }
            }
            if (emptyCount > 0)
            {
                fen += emptyCount.ToString();
            }
            if (row > 0)
            {
                fen += "/";
            }
        }

        // 2. Active color
        fen += currentTurn == PieceColor.White ? " w " : " b ";

        // 3. Castling availability
        string castling = GetCastlingRights(state);
        fen += castling.Length > 0 ? castling : "-";
        fen += " ";

        // 4. En passant target
        if (state.EnPassantTarget.HasValue)
        {
            int col = state.EnPassantTarget.Value.x;
            int row = state.EnPassantTarget.Value.y;
            fen += $"{(char)('a' + col)}{row + 1}";
        }
        else
        {
            fen += "-";
        }

        // 5. Halfmove clock and fullmove number
        fen += $" {halfMoveClock} {fullMoveNumber}";

        return fen;
    }

    private static char GetFENChar(ChessPiece piece)
    {
        char c = ' ';
        switch (piece.pieceType)
        {
            case PieceType.Pawn: c = 'p'; break;
            case PieceType.Rook: c = 'r'; break;
            case PieceType.Knight: c = 'n'; break;
            case PieceType.Bishop: c = 'b'; break;
            case PieceType.Queen: c = 'q'; break;
            case PieceType.King: c = 'k'; break;
        }
        return piece.pieceColor == PieceColor.White ? char.ToUpper(c) : c;
    }

    private static string GetCastlingRights(BoardState state)
    {
        string rights = "";

        // White kingside
        ChessPiece whiteKing = state.GetPieceAt(4, 0);
        ChessPiece whiteKingsideRook = state.GetPieceAt(7, 0);
        if (whiteKing != null && !whiteKing.HasMoved && whiteKingsideRook != null && !whiteKingsideRook.HasMoved)
        {
            rights += "K";
        }

        // White queenside
        ChessPiece whiteQueensideRook = state.GetPieceAt(0, 0);
        if (whiteKing != null && !whiteKing.HasMoved && whiteQueensideRook != null && !whiteQueensideRook.HasMoved)
        {
            rights += "Q";
        }

        // Black kingside
        ChessPiece blackKing = state.GetPieceAt(4, 7);
        ChessPiece blackKingsideRook = state.GetPieceAt(7, 7);
        if (blackKing != null && !blackKing.HasMoved && blackKingsideRook != null && !blackKingsideRook.HasMoved)
        {
            rights += "k";
        }

        // Black queenside
        ChessPiece blackQueensideRook = state.GetPieceAt(0, 7);
        if (blackKing != null && !blackKing.HasMoved && blackQueensideRook != null && !blackQueensideRook.HasMoved)
        {
            rights += "q";
        }

        return rights;
    }

    /// <summary>
    /// Parse UCI move format (e.g., "e2e4") to board coordinates
    /// </summary>
    public static bool ParseUCIMove(string uciMove, out int fromCol, out int fromRow, out int toCol, out int toRow, out PieceType promotion)
    {
        fromCol = fromRow = toCol = toRow = -1;
        promotion = PieceType.Queen;

        if (string.IsNullOrEmpty(uciMove) || uciMove.Length < 4)
        {
            return false;
        }

        fromCol = uciMove[0] - 'a';
        fromRow = uciMove[1] - '1';
        toCol = uciMove[2] - 'a';
        toRow = uciMove[3] - '1';

        // Check for promotion
        if (uciMove.Length == 5)
        {
            char promChar = uciMove[4];
            switch (promChar)
            {
                case 'q': promotion = PieceType.Queen; break;
                case 'r': promotion = PieceType.Rook; break;
                case 'b': promotion = PieceType.Bishop; break;
                case 'n': promotion = PieceType.Knight; break;
            }
        }

        return true;
    }
    }
}

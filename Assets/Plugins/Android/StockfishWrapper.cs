using System;
using System.Runtime.InteropServices;
using UnityEngine;

namespace MiniGame_Chess
{
    /// <summary>
    /// Native wrapper for Stockfish on Android
    /// </summary>
    public class StockfishNativeWrapper
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        [DllImport("stockfish")]
        private static extern IntPtr stockfish_init();
        
        [DllImport("stockfish")]
        private static extern void stockfish_send_command(IntPtr engine, string command);
        
        [DllImport("stockfish")]
        private static extern IntPtr stockfish_get_response(IntPtr engine);
        
        [DllImport("stockfish")]
        private static extern void stockfish_destroy(IntPtr engine);
#endif

        private IntPtr enginePtr = IntPtr.Zero;
        
        public bool Initialize()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                enginePtr = stockfish_init();
                return enginePtr != IntPtr.Zero;
            }
            catch (Exception e)
            {
                Debug.LogError($"Failed to initialize native Stockfish: {e.Message}");
                return false;
            }
#else
            return false;
#endif
        }
        
        public void SendCommand(string command)
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            if (enginePtr != IntPtr.Zero)
            {
                stockfish_send_command(enginePtr, command);
            }
#endif
        }
        
        public string GetResponse()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            if (enginePtr != IntPtr.Zero)
            {
                IntPtr responsePtr = stockfish_get_response(enginePtr);
                if (responsePtr != IntPtr.Zero)
                {
                    return Marshal.PtrToStringAnsi(responsePtr);
                }
            }
#endif
            return "";
        }
        
        public void Destroy()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            if (enginePtr != IntPtr.Zero)
            {
                stockfish_destroy(enginePtr);
                enginePtr = IntPtr.Zero;
            }
#endif
        }
    }
}

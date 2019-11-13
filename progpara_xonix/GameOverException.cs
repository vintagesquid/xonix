using System;
using System.Runtime.Serialization;

namespace progpara_xonix {
    [Serializable]
    internal class GameOverException : Exception {
        public GameOverException() {
        }
    }
}
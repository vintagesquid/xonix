using System;
using System.Runtime.Serialization;

namespace progpara_xonix {
    [Serializable]
    public class GameOverException : Exception {
        public GameOverException() : base() {
           
        }
    }
}
using System;
using System.Runtime.Serialization;
using System.Windows.Forms;

namespace progpara_xonix {
    [Serializable]
    public class GameOverException : Exception {
        public GameOverException() : base() {
        }
    }
}
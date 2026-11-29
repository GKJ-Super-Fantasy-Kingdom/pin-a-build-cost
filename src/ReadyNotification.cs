using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json;
using SuperFantasyKingdom;

namespace PinABuildCost
{
    internal sealed class ReadyNotification
    {
        private readonly string receipts;
        private bool wasBlocked, handled;

        internal ReadyNotification(string receipts) => this.receipts = receipts;

        internal void Reset() => wasBlocked = handled = false;

        internal bool ReachedReady(CostChecklist checklist)
        {
            if (handled || checklist == CostChecklist.Unavailable) return false;
            if (checklist.Status != CostChecklist.Ready)
            {
                wasBlocked = true;
                return false;
            }
            if (!wasBlocked) return false;
            handled = true;
            return true;
        }

        internal bool TryRecord(string run, Races kingdom, CheckpointOffer offer)
        {
            if (string.IsNullOrEmpty(run) || offer == null) return false;
            // Keep this independent of rewindable checkpoint data. An atomic, empty file
            // records the first alert for this purchase, even after restarting the game.
            var identity = JsonConvert.SerializeObject(new { run, kingdom, offer });
            using var hash = SHA256.Create();
            string key = BitConverter.ToString(hash.ComputeHash(Encoding.UTF8.GetBytes(identity))).Replace("-", "");
            Directory.CreateDirectory(receipts);
            string path = Path.Combine(receipts, key);
            try
            {
                using var receipt = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.Read);
                return true;
            }
            catch (IOException) when (File.Exists(path)) { return false; }
        }
    }
}

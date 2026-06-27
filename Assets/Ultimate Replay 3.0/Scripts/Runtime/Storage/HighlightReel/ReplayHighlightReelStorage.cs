using System;
using System.Collections.Generic;
using UnityEngine;

namespace UltimateReplay.Storage
{
    /// <summary>
    /// A special storage target that can combine multiple other storage sources into a single replay to create a highlight reel/montage.
    /// Useful for showing action replays in sequence or similar.
    /// </summary>
    public sealed class ReplayHighlightReelStorage : ReplayStorage
    {
        // Private
        private List<ReplayStorage> highlights = new List<ReplayStorage>();
        private bool disposeHighlights = true;
        private float duration = -1f;
        private int memorySize = -1;
        private int snapshotCount = -1;
        private int identitySize = sizeof(ushort);

        // Properties
        /// <summary>
        /// Does the storage target support read operations for playback mode.
        /// </summary>
        public override bool CanRead
        {
            get
            {
                CheckDisposed();
                return true;
            }
        }

        /// <summary>
        /// Does the storage target support write operations for record mode.
        /// </summary>
        public override bool CanWrite
        {
            get
            {
                CheckDisposed();
                return false;
            }
        }

        /// <summary>
        /// Get the duration in seconds that the stored recording lasts.
        /// </summary>
        public override float Duration
        {
            get
            {
                CheckDisposed();

                // Check for duration initialized
                if(duration < 0)
                {
                    // Get total duration
                    duration = 0f;
                    foreach(ReplayStorage storage in highlights)
                        duration += storage.Duration;
                }
                return duration;
            }
        }

        /// <summary>
        /// Get the amount of bytes that have been stored for the current recording.
        /// The number of bytes represents only the data recorded by the replay system and not actual memory usage.
        /// </summary>
        public override int MemorySize
        {
            get
            {
                CheckDisposed();

                // Check for memory size initialized
                if (memorySize < 0)
                {
                    // Get total memory size
                    memorySize = 0;
                    foreach (ReplayStorage storage in highlights)
                        memorySize += storage.MemorySize;
                }
                return memorySize;
            }
        }

        /// <summary>
        /// Get the total number of <see cref="ReplaySnapshot"/> stored in the current recording.
        /// </summary>
        public override int SnapshotSize
        {
            get
            {
                CheckDisposed();

                // Check for snapshot size initialized
                if (snapshotCount < 0)
                {
                    // Get total snapshot size
                    snapshotCount = 0;
                    foreach (ReplayStorage storage in highlights)
                        snapshotCount += storage.SnapshotSize;
                }
                return snapshotCount;
            }
        }

        /// <summary>
        /// Get the size in bytes of all <see cref="ReplayIdentity"/> stored in this recording.
        /// The byte size of <see cref="ReplayIdentity"/> may be changed for better storage size vs max number of possible replay objects.
        /// </summary>
        public override int IdentitySize
        {
            get
            {
                CheckDisposed();
                return identitySize;
            }
        }

        // Constructor
        /// <summary>
        /// Create a new instance with the specified storage inputs to combine into a highlights reel.
        /// </summary>
        /// <param name="highlights">A number of storage targets used to form a montage in the order specified</param>
        /// <param name="disposeHighlights">True if all provided storage targets should also be disposed when this <see cref="ReplayHighlightReelStorage"/> is disposed</param>
        /// <exception cref="ArgumentNullException">One or more storage targets in the specified <see cref="IEnumerable{T}"/> are null</exception>
        public ReplayHighlightReelStorage(IEnumerable<ReplayStorage> highlights, bool disposeHighlights = true)
        {
            identitySize = ReplayIdentity.byteSize;

            this.highlights.AddRange(highlights);
            this.disposeHighlights = disposeHighlights;

            // Update values
            foreach(ReplayStorage storage in highlights)
            {
                // Check for null
                if (storage == null)
                    throw new ArgumentNullException("highlights", "One or more elements in the collection are null");

                
            }
        }

        // Methods
        /// <summary>
        /// Called by the replay system when a lock should be created on this storage target, typically when a record or playback operation is started.
        /// Used to prevent other replay operations from accessing the same storage target.
        /// </summary>
        /// <param name="operation">The <see cref="ReplayOperation"/> that claimed the storage target</param>
        protected internal override void Lock(ReplayOperation operation)
        {
            base.Lock(operation);

            // Lock all targets
            foreach(ReplayStorage storage in highlights)
            {
                storage.Lock(operation);
            }
        }

        /// <summary>
        /// Called by the replay system when a lock should be released on this storage target, typically when a record or playback operation is ended.
        /// </summary>
        /// <param name="operation">The <see cref="ReplayOperation"/> that created the lock</param>
        protected internal override void Unlock(ReplayOperation operation)
        {
            base.Unlock(operation);

            // Unlock all targets
            foreach (ReplayStorage storage in highlights)
            {
                storage.Unlock(operation);
            }
        }

        public override ReplaySnapshot FetchSnapshot(float timeStamp)
        {
            float correctedTimestamp = -1f;
            int highlightIndex = -1;
            ReplayStorage storage = null;

            // Get the storage target
            if (GetActualStorageTarget(timeStamp, out correctedTimestamp, out highlightIndex, out storage) == true)
            {
                // Get the snapshot
                ReplaySnapshot snapshot = storage.FetchSnapshot(correctedTimestamp);

                // Check for null
                if (snapshot == null)
                    return null;

                // Need to copy to a reusable
                ReplaySnapshot highlightSnapshot = ReplaySnapshot.pool.GetReusable();
                snapshot.CopyTo(highlightSnapshot);

                // Correct the time stamp
                CorrectSnapshot(highlightSnapshot, highlightIndex);
                return highlightSnapshot;
            }

            return null;
        }

        public override ReplaySnapshot FetchSnapshot(int sequenceID)
        {
            int correctedSequenceId = -1;
            int highlightIndex = -1;
            ReplayStorage storage = null;

            // Get the storage target
            if (GetActualStorageTarget(sequenceID, out correctedSequenceId, out highlightIndex, out storage) == true)
            {
                // Get the snapshot
                ReplaySnapshot snapshot = storage.FetchSnapshot(correctedSequenceId);

                // Check for null
                if (snapshot == null)
                    return null;

                // Need to copy to a reusable
                ReplaySnapshot highlightSnapshot = ReplaySnapshot.pool.GetReusable();
                snapshot.CopyTo(highlightSnapshot);

                // Correct the sequence id
                CorrectSnapshot(highlightSnapshot, highlightIndex);
                return highlightSnapshot;
            }

            return null;
        }

        public override void Prepare(ReplayStorageAction mode)
        {
            // Prepare all storage
            foreach (ReplayStorage storage in highlights)
            {
                storage.Prepare(mode);
            }
        }

        public override void StoreSnapshot(ReplaySnapshot state)
        {
            throw new NotSupportedException("Highlight reel is read only");
        }

        protected override void OnDispose()
        {
            if (disposeHighlights == true)
            {
                // Dispose of all targets
                foreach (ReplayStorage storage in highlights)
                    storage.Dispose();
            }

            // Clear items
            highlights.Clear();
        }

        private bool GetActualStorageTarget(float timestamp, out float correctedTimestamp, out int highlightIndex, out ReplayStorage storage)
        {
            // Check for end of duration
            if(Mathf.Approximately(timestamp, Duration) == true && highlights.Count > 0)
            {
                highlightIndex = highlights.Count - 1;
                storage = highlights[highlightIndex];
                correctedTimestamp = highlights[highlightIndex].Duration;
                return true;
            }

            float tempTimestamp = timestamp;

            // Check all storage
            for(int i = 0; i < highlights.Count; i++)
            {
                // Check for too high
                if(timestamp < Duration && tempTimestamp > highlights[i].Duration)
                {
                    // Skip to next storage
                    tempTimestamp -= highlights[i].Duration;
                }
                else
                {
                    correctedTimestamp = tempTimestamp;
                    highlightIndex = i;
                    storage = highlights[i];
                    return true;
                }
            }
            correctedTimestamp = -1f;
            highlightIndex = -1;
            storage = null;
            return false;
        }

        private bool GetActualStorageTarget(int sequenceId, out int correctedSequenceId, out int highlightIndex, out ReplayStorage storage)
        {
            int tempSequenceId = sequenceId;

            // Check all storage
            for(int i = 0; i < highlights.Count; i++)
            {
                // Check for too high
                if(sequenceId < SnapshotSize && tempSequenceId > highlights[i].SnapshotSize)
                {
                    // Skip to next storage
                    tempSequenceId -= highlights[i].SnapshotSize;                    
                }
                else
                {
                    correctedSequenceId = tempSequenceId;
                    highlightIndex = i;
                    storage = highlights[i];
                    return true;
                }
            }
            correctedSequenceId = -1;
            highlightIndex = -1;
            storage = null;
            return false;
        }

        private void CorrectSnapshot(ReplaySnapshot snapshot, int highlightIndex)
        {
            // Update offsets
            for (int i = 0; i < highlightIndex && i < highlights.Count; i++)
            {
                snapshot.CorrectTimestamp(highlights[i].Duration);
                snapshot.CorrectSequenceID(highlights[i].SnapshotSize);
            }
        }
    }
}

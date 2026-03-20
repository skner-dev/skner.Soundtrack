using skner.Soundtrack.Services.Interfaces;
using System.Collections.Generic;
using System.Linq;

namespace skner.Soundtrack.Models
{
    /// <summary>
    /// Holds <see cref="ISoundtrackPlaybackEvent"/> previously registered by <see cref="ISoundtrackPlaybackEventCollector"/>.
    /// </summary>
    public readonly struct SoundtrackPlaybackEventContainer
    {

        private readonly IReadOnlyList<ISoundtrackPlaybackEvent> _events;

        public SoundtrackPlaybackEventContainer(IReadOnlyList<ISoundtrackPlaybackEvent> events)
        {
            _events = events;
        }

        public readonly bool Has<T>() where T : ISoundtrackPlaybackEvent
        {
            return _events.Any(e => e is T);
        }

        public readonly bool HasAny<T1, T2>() 
            where T1 : ISoundtrackPlaybackEvent
            where T2 : ISoundtrackPlaybackEvent
        {
            return _events.Any(e => e is T1 || e is T2);
        }

        public readonly bool HasAny<T1, T2, T3>()
            where T1 : ISoundtrackPlaybackEvent
            where T2 : ISoundtrackPlaybackEvent
            where T3 : ISoundtrackPlaybackEvent
        {
            return _events.Any(e => e is T1 || e is T2 || e is T3);
        }

        public readonly bool TryGet<T>(out T result) where T : class, ISoundtrackPlaybackEvent
        {
            foreach (var e in _events)
            {
                if (e is T typed)
                {
                    result = typed;
                    return true;
                }
            }
            result = null;
            return false;
        }

        public readonly IEnumerable<T> GetAll<T>() where T : class, ISoundtrackPlaybackEvent
        {
            return _events.OfType<T>();
        }

        public readonly IEnumerable<ISoundtrackPlaybackEvent> GetAll()
        {
            return _events;
        }
    }
}

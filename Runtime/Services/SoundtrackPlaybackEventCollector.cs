using skner.Soundtrack.Models;
using skner.Soundtrack.Services.Interfaces;
using System.Collections.Generic;

namespace skner.Soundtrack.Services
{
    public class SoundtrackPlaybackEventCollector : ISoundtrackPlaybackEventCollector
    {

        private readonly List<ISoundtrackPlaybackEvent> _events = new();

        public void AddEvent(ISoundtrackPlaybackEvent e) => _events.Add(e);

        public IReadOnlyList<ISoundtrackPlaybackEvent> Flush()
        {
            var snapshot = _events.ToArray();
            _events.Clear();
            return snapshot;
        }
    }
}

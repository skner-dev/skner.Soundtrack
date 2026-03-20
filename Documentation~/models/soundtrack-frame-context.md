# Soundtrack Frame Context

A Soundtrack Frame Context snapshot is generated every FixedUpdate by each active Soundtrack Channel. It contains rich information about the current state of the playback. 

In this page, detailed instructions on how to use this context and the full list of information included in each snapshot.

## How to use

Each channel exposes an event that can publishes an updated snapshot. This occurs within the Unity's Update cycle.

``` c#
public class CurrentPlaybackLogger : MonoBehaviour
{
    [SerializeField]
    private SoundtrackChannel _soundtrackChannel;

    private void OnEnable()
    {
        _soundtrackChannel.OnAudioFrame += LogPlaybackToConsole;
    }

    private void OnDisable()
    {
        _soundtrackChannel.OnAudioFrame -= LogPlaybackToConsole;
    }

    private void LogPlaybackToConsole(SoundtrackFrameContext context)
    {
        Debug.Log($"Current playback seconds: {context.CurrentLocalSeconds}");
    }
}
```

By adding this new component and assigning some Soundtrack Channel, the console displays the seconds for every FixedUpdate:

![](../images/soundtrack-frame-context-example-1.png)

## Structure

| Field Name | Description |
| ---------- | ----------- |
| SoundtrackClip | A reference to the respective Soundtrack Clip |
| SoundtrackLayer | A reference to the respective Soundtrack Layer |
| EventsContainer | A container with the [Soundtrack Playback Events](#soundtrack-playback-events) that occurred in the frame |
| CurrentLocalSamples | The current PCM Samples of the active Audio Source |
| StandbyLocalSamples | The current PCM Samples of the standby Audio Source |
| OffsetLocalSamples | Current samples, with the configured offset applied |
| CurrentLocalSeconds | The current seconds of the active Audio Source | 
| StandbyLocalSeconds | The current seconds of the standby Audio Source |
| CurrentVolume | The current volume of the active Audio Source | 
| StandbyVolume | The current volume of the standby Audio Source |
| CurrentDspTime | The current time of the Unity DSP Audio Engine (_AudioSettings.dspTime_) |
| IsAudioClipLoaded | If the channel has an Audio Clip loaded | 
| IsPlaybackPlaying | If the Audio Clip is being played | 
| IsPlaybackPaused | If the Audio Clip is currently paused |
| HasPlaybackStarted | If the playback has started | 
| HasPlaybackFinished | If the Audio Clip has reached the end |
| CurrentBeat | The number of total beats |
| CurrentMeasure | The number of total measures |
| CurrentMetronome | The metronome count |
| SamplesForNextSecond | The PCM samples of the next full second | 
| SamplesForNextBeat | The PCM samples of the next beat |
| SamplesForNextMeasure | The PCM samples of the next measure | 
| SamplesUntilNextSecond | The PCM samples until the next full second |
| SamplesUntilNextBeat | The PCM samples until the next beat |
| SamplesUntilNextMeasure | The PCM samples until the next measure |

## Soundtrack Playback Events

During playback, certain events are registered in a container that can be consumed by any interested component. These events are included in the Soundtrack Frame Context snapshot from the frame in which they occured. 

Here's the current list of available events:

| Event Name | When is it invoked? | Included Data |
| ---------- | ----------- | ------------- |
| PlaybackStartedEvent | When playback starts | |
| PlaybackResumedEvent | When playback resumes | |
| PlaybackPausedEvent | When playback pauses | |
| PlaybackStoppedEvent | When playback stops | |
| PlaybackFinishedEvent | When playback reaches the end | |
| PlaybackSamplesSetEvent | When playback has its samples changed | |
| RhythmMetronomeEvent | When the metronome ticks | The metronome number |
| RhythmBeatEvent | When a beat occurs | The beat number |
| RhythmMeasureEvent | When a measure occurs | The measure number |
| SoundtrackSequenceScheduledEvent | When a sequence is scheduled | The scheduled Soundtrack Sequence |
| SoundtrackSequenceEngagedEvent | When a sequence is engaged | The engaged Soundtrack Sequence |
| SoundtrackSequenceDisengagedEvent | When a sequence is disengaged | The disengaged Soundtrack Sequence |
| SoundtrackJumpScheduledEvent | When a jump is scheduled | The scheduled Soundtrack Jump |
| SoundtrackJumpEngagedEvent | When a jump is engaged | The engaged Soundtrack Jump |
| SoundtrackJumpExecutedEvent | When a jump is executed | The executed Soundtrack Jump |
| SoundtrackJumpDisengagedEvent | When a jump is disengaged | The disengaged Soundtrack Jump |
| NoNextSoundtrackJumpEvent | When a jump is executed and there's no next jump to be engaged | |
| NextSoundtrackJumpEvent | When a jump is executed and there's a next jump ready to be engaged | The next Soundtrack Jump |
| AudioJumpDisengagedEvent | When an audio jump is disengaged | |
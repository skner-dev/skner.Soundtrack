# Rhythm with skner's Soundtrack

## Rhythm Game Sample

Let's explore a super common use case - how can this package help a rhythm game? 

We will make a very simple one using skner's Soundtrack to explore what features we can and should use when interfacing with the Soundtrack Player's rhythm logic.

Our small sample will have the following features:

- Piano Tiles style rhythm game:
    - Approaching icons from the top going downwards
    - 4 tracks, matching 4 possible inputs
    - Scoring based on hit precision

### Creating the Soundtrack Clip

For this, we will re-use an audio track made for another sample, but this time we won't configure any transitions since we won't be needed them. It will look something like this in the Soundtrack Editor:

![](../images/soundtrack-rhythm-guide/rhythm-game-sample-clip-editor.png)

### Creating the level information

We need to create a representation of a "note". This must be a new object because we need to define two fields for each note: the track and when it should be played in the level.

```c#
[Serializable]
public struct GameNote
{
    [Range(0, 3)]
    public int Track;
    public float BeatPosition;
}
```

Then, we need to define a way to represent how many "notes" will show during the clip. For this, we can create a simple ScriptableObject that defines this in a list:

``` c#
[CreateAssetMenu(fileName = "GameMap", menuName = "ScriptableObjects/GameMap", order = 1)]
public class GameMap : ScriptableObject
{
    public SoundtrackClip SoundtrackClip;
    public List<GameNote> Notes;
}
```

We can create now create the scriptable object instance that will be used in this sample. It is quite long, but I just added some notes in places that made sense to me.

![](../images/soundtrack-rhythm-guide/sample-game-map.png)

### Creating the Game Manager

Now we can create the game manager - the component responsible for interpreting player input and matching it with the notes, calculating the score.

It will need to be able to do many things. Let's tackle each main one and discover how it uses the package's code.

#### Input Detection

Let's keep it simple: we add direct Input calls in the Update method:

```c#
private void HandleInput()
{
    if (Input.GetKeyDown(KeyCode.D)) RegisterHit(0);
    if (Input.GetKeyDown(KeyCode.F)) RegisterHit(1);
    if (Input.GetKeyDown(KeyCode.J)) RegisterHit(2);
    if (Input.GetKeyDown(KeyCode.K)) RegisterHit(3);
}
```

#### Matching input timing with beat timing

We could achieve this in many ways, but for this example, we will do a simple and __inneficient__ (_for the sake of being a simple to follow example_) lookup in the list of Notes based on the timing of the key press.

The algorithm will be the following:

1. Get the key press timing
2. Get the closest note to the press timing
3. Check the hit accuracy and score points

Apart from this, we can have the Game Manager load the Soundtrack Clip of the Game Map into a Soundtrack Player and play it instantly when the game starts.

Here's the relevant code for this step:

```c#
private void RegisterHit(int track)
{
    var currentSeconds = _soundtrackPlayer.MainSoundtrackChannel.Playback.CurrentLocalTime;

    var minimumHitSeconds = currentSeconds - _minimumHitThreshold;
    var maximumHitSeconds = currentSeconds + _minimumHitThreshold;

    var wasNoteFound = TryGetNoteInRange(minimumHitSeconds, maximumHitSeconds, track, out var gameNote);

    if (wasNoteFound)
    {
        var hitError = currentSeconds - gameNote.Value.BeatPosition * _soundtrackPlayer.MainSoundtrackChannel.SoundtrackLayer.SecondsPerBeat;

        ActiveNotes.Remove(gameNote.Value);
        HitNotes.Add(gameNote.Value);

        OnHit?.Invoke(new GameHit() { NoteHit = gameNote.Value, HitError = hitError });
    }
    else
    {
        Misses++;
        OnMiss?.Invoke();
    }
}

private bool TryGetNoteInRange(float minimumHitSeconds, float maximumHitSeconds, int track, out GameNote? gameNote)
{
    foreach (var candidateNote in ActiveNotes.Where(note => note.Track == track))
    {
        var candidateNoteSeconds = _soundtrackPlayer.MainSoundtrackChannel.SoundtrackLayer.SecondsPerBeat * candidateNote.BeatPosition;

        var isWithinRange = candidateNoteSeconds >= minimumHitSeconds && candidateNoteSeconds <= maximumHitSeconds;

        if (isWithinRange)
        {
            gameNote = candidateNote;
            return true;
        }
    }

    gameNote = null;
    return false;
}
```

Noteworthy comments:

- We use a direct access to ``_soundtrackPlayer.MainSoundtrackChannel.Playback.CurrentLocalTime`` to get the current playback seconds of the main channel.
- We also used ``_soundtrackPlayer.MainSoundtrackChannel.SoundtrackLayer.SecondsPerBeat`` to know how many seconds there are in a beat to calculate the seconds of where a note would be.

#### Handle notes that are never hit

We will call these expired notes - notes that have passed the available hit window and are no longer hittable. For the sake of this example, we will just count them seperately. We will keep this logic in the Update cycle.

```c#
private void HandleExpiredNotes()
{
    foreach (var expiredNote in ActiveNotes.Where(note => IsNoteExpired(note)).ToList())
    {
        ActiveNotes.Remove(expiredNote);
        ExpiredNotes.Add(expiredNote);

        OnNoteExpire?.Invoke(expiredNote);
    }
}

private bool IsNoteExpired(GameNote note)
{
    var currentSeconds = _soundtrackPlayer.MainSoundtrackChannel.Playback.CurrentLocalTime;
    var noteSeconds = _soundtrackPlayer.MainSoundtrackChannel.SoundtrackLayer.SecondsPerBeat * note.BeatPosition;

    return noteSeconds < currentSeconds - _minimumHitThreshold;
}
```

Noteworthy comments:
- We once again make use of the CurrentLocalTime and the SecondsPerBeat to get our calculations consistent.

#### Play the soundtrack with a delay

We want to play the Soundtrack with a small delay as soon as the game starts. 

```c#
private void Start()
{
    _soundtrackPlayer.LoadSoundtrackClip(_gameMap.SoundtrackClip);
    _soundtrackPlayer.PlaySoundtrack(startSamples: 0, delaySeconds: 2f);
}
```

Noteworthy comments:
- When we provide a delay in a PlaySoundtrack call, the Soundtrack Player will display the negative time in relation to the scheduled play time. For example, if we play with a 2 second delay and we check the current time of the soundtrack exactly one second afterwards (and 1 second before it starts playing) we will see that the time is -1:00. This will be used by our visuals to display the first incoming note right before the song starts.

#### Conclusion

By using the available information from the SoundtrackPlayer, we are able to easily calculate when a note should be, how much error there is from a hit and if a note is no longer hittable.

### Visuals

We can quickly make a script that can draw the approaching objects on the screen based on some information that the Game Manager exposes such as the active Game Notes and the Soundtrack Player. We can achieve this by knowing the current playback time and the time of each note and adjust their position based on that distance. 

#### Visual MonoBehaviour for each Game Note

Let's add a script that updates the position of the visual Game Note based on the current playback time and the track of the game note:

```c#
public class GameNoteVisuals : MonoBehaviour
{
    private readonly float[] _trackYPositions = { -3, -1, 1, 3 };
    private readonly float _spacingMultiplier = 7f;
    private readonly float _spacingOffset = -3f;

    public SoundtrackPlayer SoundtrackPlayer { get; set; }
    public GameNote GameNote { get; set; }

    private void Update()
    {
        var currentSeconds = SoundtrackPlayer.MainSoundtrackChannel.Playback.CurrentLocalTime;
        var gameNoteSeconds = GameNote.BeatPosition * SoundtrackPlayer.MainSoundtrackChannel.SoundtrackLayer.SecondsPerBeat;
        var distanceSeconds = gameNoteSeconds - currentSeconds;

        transform.position = new Vector2(_trackYPositions[GameNote.Track], (distanceSeconds * _spacingMultiplier) + _spacingOffset);
    }
}
```

#### Spawn and despawn the visual game notes

Now we need to spawn these GameNoteVisuals correctly. We will use a separate script for this:

```c#
public class GameVisualsManager : MonoBehaviour
{
    private void Start()
    {
        foreach (var activeGameNote in _gameManager.ActiveNotes)
        {
            var spawnedGameNoteVisuals = Instantiate(_gameNoteVisualPrefab, _gameNoteVisualsContainer);

            spawnedGameNoteVisuals.GameNote = activeGameNote;
            spawnedGameNoteVisuals.SoundtrackPlayer = _soundtrackPlayer;

            _activeGameNotes.Add(spawnedGameNoteVisuals);
        }
    }

    private void HandleNoteHit(GameHit hit)
    {
        HitGameNote(hit.NoteHit);
    }

    private void HandleNoteExpire(GameNote gameNote)
    {
        DestroyGameNote(gameNote);
    }

    private void HitGameNote(GameNote gameNote)
    {
        var noteToHit = _activeGameNotes.SingleOrDefault(activeNote => activeNote.GameNote.Equals(gameNote));

        if (noteToHit != null) noteToHit.Hit();
    }

    private void DestroyGameNote(GameNote gameNote)
    {
        var noteToHit = _activeGameNotes.SingleOrDefault(activeNote => activeNote.GameNote.Equals(gameNote));
        
        if (noteToHit != null) Destroy(noteToHit.gameObject);
    }
}
```

#### Game UI

We can create a very simple UI to display the current score and a script to manage it by updating it from the Game Manager:

```c#
public class GameUiManager : MonoBehaviour
{
    [SerializeField] private GameManager _gameManager;
    [SerializeField] private TMP_Text _scoreText;

    private void Update()
    {
        _scoreText.text = $"Score: {_gameManager.Score}";
    }
}
```

#### Polish

We will add some lines to the level to increase readibility of the game, some particles when a note is hit and also some hitsounds.

### Result

Here's the final result:

<video controls src="../videos/soundtrack-rhythmic-guide/rhythm-game-result.mp4" title="Rhythm Game Result"></video>

Remember that you will be able to find this example in its entirety in the package samples. There, you will find some code and setup that is not shown in this guide.

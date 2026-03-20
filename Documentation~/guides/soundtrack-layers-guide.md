# A guide to Soundtrack Layers

This page will demonstrate a practical way to configure Soundtrack Layers. It can serve as an advanced tutorial on how to use them.

The example in this guide will have the final result as a sample in the package - be sure to check it out.

## Volume modulation

### Introduction

Each Soundtrack Layer is loaded into a single Soundtrack Channel and each Soundtrack Channel allows us to adjust its volume on the fly. With this, we can easily create scripts to manage the volume of the channels.

This can lead to very practical and real-life use cases. Take the following as examples:

- Day / night cycles
- Indoors / outdoors 
- Battle song adjustments if player is choosing an action
- Additional instruments depending on player's actions (running vs sneaking)
- More intense music based on player performance (rhythm game)

We'll recreate the indoors / outdoors use case. For this, we'll have a very simple 2D environment where the soundtrack should react to whether the player is indoors or outdoors.

### Preparation

We'll start by having a very basic character controller in a 2D platformer and a level with very basic geometry.

![](../images/soundtrack-layers-guide/volume-modulation/sample-scene.png)

### Implementation

#### Soundtrack Clip

Let's setup the Soundtrack Clip for this example. We will use a basic sample song made specifically for this example. We will also use the Soundtrack Editor to achieve this.

There are three distinct layers in this sample song:

| File name | Description |
| --------- | ----------- |
| layer-volume-modulation-sample-base.wav | The base track that will always play |
| layer-volume-modulation-sample-indoors.wav | The melody layer that should only play indoors |
| layer-volume-modulation-sample-outdoors.wav | The melody layer that should only play outdoors |

We will setup the three layers accordingly and setup a sequence that loops the track indefinitely.

![](../images/soundtrack-layers-guide/volume-modulation/soundtrack-editor-setup.png)

If you haven't seen the Soundtrack Editor before, check out the [Soundtrack Editor Guide](soundtrack-editor-guide.md) or [its section](../getting-started.md#soundtrack-editor) in the [Getting Started](../getting-started.md) page.

#### Support scripts

We must create some simple scripts to simulate the example.

First, we'll create a simple indoor detection zone. This script will detect when the player enters the indoor area.

```c#
[RequireComponent(typeof(Collider2D))]
public class IndoorZone : MonoBehaviour
{
    [SerializeField] private UnityEvent OnEnter;
    [SerializeField] private UnityEvent OnExit;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        OnEnter?.Invoke();
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        OnExit?.Invoke();
    }
}
```

And we set the collider's area to be in the covered area of the scene.

![](../images/soundtrack-layers-guide/volume-modulation/indoor-zone.png)

Next, we'll get a script to control the volume ratio of the two Soundtrack Channels that we will be manipulating: the indoor and outdoor channel. Something simple like this will do:

```c#
public class SoundtrackVolumeModulator : MonoBehaviour
{
    [SerializeField] private SoundtrackPlayer _soundtrackPlayer;

    private bool _isIndoors;
    private float _indoorOutdoorRatio = 0f;

    private void Update()
    {
        var targetRatio = _isIndoors ? 1 : -1;
        _indoorOutdoorRatio = Mathf.Clamp01(_indoorOutdoorRatio + (targetRatio * Time.deltaTime));

        var indoorChannel = _soundtrackPlayer.Channels.ElementAt(1);
        var outdoorChannel = _soundtrackPlayer.Channels.ElementAt(2);

        indoorChannel.AudioSourceContainer.Volume = _indoorOutdoorRatio; 
        outdoorChannel.AudioSourceContainer.Volume = 1 - _indoorOutdoorRatio; 
    }

    public void SetIndoors(bool isIndoors)
    {
        _isIndoors = isIndoors;
    }
}
```

We now link both scripts with the Unity Inspector, by routing the Unity Event on the Indoor Zone script to the Modulator script:

![](../images/soundtrack-layers-guide/volume-modulation/indoor-zone-script.png)

Finally, let's create a simple script to instantly start the Soundtrack Player with our Soundtrack Clip, and instantly load the infinite loop:

```c#
public class SoundtrackStarter : MonoBehaviour
{
    [SerializeField] private SoundtrackPlayer _soundtrackPlayer;

    [SerializeField] private SoundtrackClip _soundtrackClip;

    private void Start()
    {
        _soundtrackPlayer.LoadSoundtrackClip(_soundtrackClip);
        _soundtrackPlayer.ScheduleSoundtrackSequence(_soundtrackClip.SoundtrackSequences.First());
        _soundtrackPlayer.PlaySoundtrack();
    }
}
```

![](../images/soundtrack-layers-guide/volume-modulation/soundtrack-starter.png)

#### Result

When the scene starts, the Soundtrack Player will begin playing the Soundtrack Clip with the infinite loop engaged. Then, if the player walks into the indoor area, the volume will smoothly change to switch between the Outdoor into the Indoor one.

<video controls src="../videos/soundtrack-layers-guide/volume-modulation-result.mp4" title="Volume Modulation Results"></video>
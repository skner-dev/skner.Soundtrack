# Soundtrack Editor Guide

This page will have a step by step guide on creating a complex Soundtrack Clip, using the Soundtrack Editor. It will configure all the available features of a Soundtrack Clip and also a tutorial on how to use the available features in the test mode of the Soundtrack Editor.

For the basics, read the [Soundtrack Editor section](../getting-started.md#soundtrack-editor) of the [Getting Started](../getting-started.md) page.

## Introduction

We will create a fully fledged soundtrack clip, with several layers and transitions.

For this example, we will separate the Soundtrack Layers by the different instruments in the sample Audio Track. We will have the following:

| File name | Description |
| --------- | ----------- |
| soundtrack-editor-sample-drums.wav | The drums |
| soundtrack-editor-sample-chords-1.wav | Backing instruments for the chords |
| soundtrack-editor-sample-chords-2.wav | An additional layer of backing instruments |
| soundtrack-editor-sample-melody.wav | The melody instruments |

When it comes to the transitions we must have the aggregated audio track planned for these transitions. The following diagram displays the planned sections and the planned transitions:

![](../images/soundtrack-editor-guide/soundtrack-editor-audio-track-sections.png)

This audio track will be comprised of an intro and outro; two parts and a bridge between them. This format is very standard for two phased fights for example.

We will plan the following jumps:

| Sequence Name | Description |
| ------------- | ----------- |
| Loop 1 | Infinite loop over Part 1 |
| Transition 1 | The smooth transition from Part 1 into Part 2 |
| Loop 2 | Infinite loop over Part 2 |

## Implementation

In Unity, with the package installed, we can open the Soundtrack Editor by going into Window > skner's Soundtrack > Soundtrack Editor. This opens an empty editor window.

![](../images/soundtrack-editor-guide/soundtrack-editor-empty.png)

To get started, let's drop the 4 audio clips in the empty editor. A popup will appear requesting us to save the new asset. We'll save it under Resources with the name 'soundtrack-editor-sample.asset'.

Now, with a created Soundtrack Clip, we get the first glimpse at the Soundtrack Editor. 

![](../images/soundtrack-editor-guide/soundtrack-editor-new.png)

For a complete breakdown of the panels in the Soundtrack Editor and an explanation on what each button does, check out the [Soundtrack Editor Layout section](../getting-started.md#soundtrack-editor) in the [Getting Started](../getting-started.md) page.

Now we need to setup our new Soundtrack Layers. We will give them adequate names and set the rhythmic information in the inspector panel on the right side.

To replicate the planned transitions, we will create the necessary Soundtrack Sequences and subsequent Soundtrack Jumps.

### Loop 1 

Since this is the first loop, we only need a single Soundtrack Jump. 

For this particular audio track, we want a loop between measure 2 and 6. We will add a new Soundtrack Sequence, name it and turn on the Loop Settings with the value of 0 - which means it should loop from the position 0 of the Soundtrack Jump list.

The Soundtrack Jump will simply configure it like this:

- From: At Measure 6
- To: At Measure 2

We don't really need any fade in the transition for this particular jump.

The result should look like this:

![](../images/soundtrack-editor-guide/soundtrack-editor-loop-1.png)

### Bridge 1 and Loop 2

To transition to Loop 2, we could just transition directly into it, but for it to be a little smarter, we created this Bridge section. The idea is to let the Bridge 1 play out and then Loop the Part 2 of the track.

We can achieve this by setting up a Soundtrack Sequence with two Soundtrack Jumps, but only loop the last Soundtrack Jump:

- Soundtrack Jump 1#:
    - From: Next Measure
    - To: At Measure 6

- Soundtrack Jump 2#:
    - From: At Measure 14
    - To: At Measure 10

We setup a small fade in the first Soundtrack Jump to give out a smoother effect since the loop is not perfectly alligned in the Audio Tracks.

Here's the result:

![](../images/soundtrack-editor-guide/soundtrack-editor-loop-2.png)

## Test

We can test the Soundtrack Clip directly in the Soundtrack Editor. By clicking on the EDIT / TEST toggle on the top right corner of the timeline panel, we can test the Soundtrack Sequences and Soundtrack Layers also.

By clicking on the schedule button, in each Soundtrack Sequence card, we can test the transitions. Load up the sample (or your created replica) and give it a try!

We can also adjust the volume of each layer in real time. This only takes effect during testing and does not change the volume during runtime.

![](../images/soundtrack-editor-guide/soundtrack-editor-test.png)

Note: If you find any stutters or weird gaps when transitions are being executed, don't worry too much - this is typically because of the Editor's update cycle skipping a few frames, which impacts the underlying Soundtrack Player. During runtime, no such issues will occur (but if they do, let me know, of course).
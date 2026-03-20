# Getting started

This page will contain basic explanations on the concepts, components and mechanisms of skner's Soundtrack, with links to dedicated pages for further reading. Hopefully, this page will be sufficient for most users to learn how to use most that the package has to offer without further reading.

## Overview

skner's Soundtrack is able to provide its features by closely managing Unity's audio system. Here's what it can do:

- ▶️ Centralized playback controls
- 📋 Rich real-time audio context
- 🔄 Synchronizing many audio sources / layers in a single track
- 🕓 Strongly defined time marks and durations
- 🔀 Flexible audio transitions
- 🛠️ Custom editor for creating, editing and testing Soundtrack Clips

Let's explore these features and the discover the components that provide them. We'll go through the basics with some examples.

## Structure

This package introduces __a new way to define a soundtrack__ that goes beyond just having a _Unity Audio Clip_. It first defines a soundtrack with a Scriptable Object called __Soundtrack Clip__. Each Soundtrack Clip can define several:

- <img src="images/soundtrack-layer-icon.png" height="15"> __Soundtrack Layers__: An individual audio layer, represented mainly by a single AudioClip and musical metadata.
- <img src="images/soundtrack-sequence-icon.png" height="15"> __Soundtrack Sequences__: A sequence of _Soundtrack Jumps_ that can be flexibly executed within the same clip.
- <img src="images/soundtrack-jump-icon.png" height="15"> __Soundtrack Jumps__: An audio transition within the same Audio Clip.

![](images/soundtrack-clip-diagram.png)

### Soundtrack Layers

Soundtrack Layers are the backbone of a Soundtrack Clip - it defines many musical layers and they can be configured to have a single layer or many to achieve a particular effect.

Let's represent this in a practical example. Let's say we want to have a track that plays in a particular region, but has subtle differences between day and night. We could have the following layers:

| Soundtrack Layer Name | When does it play |
| --------------------- | ----------------- |
| 🥁 Drums | Always |
| 🎻 Backing intstruments | Always |
| ☀️ Day melody | During day time |
| 🌙 Night melody | During night time |

With this structure, we could have a custom script that interacts with the Soundtrack Player that manages the volumes of these layers. 

Read more about Soundtrack Layers and find an implementation example [here](./guides/soundtrack-layers-guide.md).

### Soundtrack Sequences

Soundtrack Sequences contain an ordered list of [Soundtrack Jumps](#soundtrack-jumps) and looping options. This allows for the creation of flexible transitions for many useful and practical use cases.

The simplest example for this feature would be an infinite loop of a particular section of a song. A more complex example could be a transition into the second part of the track for a 2 stage boss fight.

### Soundtrack Jumps

These are always used in a sequence, but they can be one-shot (executed once and not looped). They are very powerful because of the ability to strongly define time representations (see [Time Marks](#time-marks--duration-marks) below), whether they are relative (in the next beat) or absolute (second 14). 

---

Let's say we want to create a loopable jump that always repeats a section of a song. We define a Jump with the following conditions:
- __From:__ beat 32
- __To:__ beat 12

This way, we would be repeating the section from beat 12 to 32 and it would be static - useful for infinite loops.

---

But reactivity is important in games. What about a transition to a more intense part of the song as soon as possible, without breaking the rhythm? We could define a jump like this:
- __From:__ next measure
- __To:__ measure 16

By preparing a soundtrack to be ready for these transitions, we can leverage reactivity by applying carefully planned jumps (or sequences) depending on what the player is doing.

---

A practical example on these implementations is available in the [Soundtrack Editor Guide](guides/soundtrack-editor-guide.md).

### Time Marks / Duration Marks

This package also introduces strongly defined ways to represent time - which is fundamental in anything musical.

---

How can we reference a point in time in a particular song? If we want an absolute point in time, we could say: at the 30 second mark or even at beat 30. Both of these, despite using different words, could point to the exact same time if the BPM is 60. What about a relative time? We could say in 10 seconds or on the next beat. 

We can represent this in code if we deconstruct most ways to describe time in separate components:
- 🚩 __Time Reference:__ Answers the relation in which the time pointer is based on.
- 📏 __Time Unit:__ Answers the unit that we are using.
- ✏️ __Value:__ The numeric value quantifying the used unit.

Let's deconstruct the previous examples:

| Sentence | Time Reference | Time Unit | Value |
| -------- | -------------- | --------- | ----- |
| at 30 seconds | At (absolute point) | seconds | 30 |
| at beat 30 | At (absolute point) | beats | 30 |
| in 10 seconds | In (relative point) | seconds | 10 |
| next beat | Next (relative point) | beats | 1 |

This is represented by a ```struct``` called Time Mark and is used mostly by Soundtrack Jumps to determine when should the Jump occur and to where it should transition into. For example, jump from the next measure into beat 32 (see [Soundtrack Jumps](#soundtrack-jumps) above)

---

Durations follow a very similar pattern, but they cannot overlap with the same definition. Durations don't have a particular point in time, but mark a range of time, that can be effectively placed anywhere. Because of this different definition, durations have only two references type: Over or None.

Here are examples on how we can describe time durations, deconstructed by their chosen components:

| Sentence | Duration Reference | Time Unit | Value |
| -------- | ------------------ | --------- | ----- |
| during 10 seconds | Over | seconds | 10 |
| for 4 beats | Over | beats | 4 |

## Playback

The structure of a Soundtrack Clip is the only first part, next we answer what to do with it. 

### Soundtrack Player

This is the main component that is responsible for playing Soundtrack Clips. It acts as a central player for all the individual Soundtrack Layers within a Soundtrack Clip, ensuring each one is syncronized when played or paused. Expectedly, each Soundtrack Layer is distributed to a dedicated Soundtrack Channel.

### Soundtrack Channel

A Soundtrack Channel handles everything for an individual Soundtrack Layer. It contains several modules that handle different matters:
- ▶️ __Playback Module__: Handles the playback of the internal Audio Clip
- 🎵 __Rhythm Module__: Keeps track of soundtrack clip's rhythm.
- 📅 __Scheduler Module__: Handles Soundtrack Sequences and Soundtrack Jumps.

## Soundtrack Frame Context

A powerful feature of this soundtrack is the information that is available during playback, such as the current metronome or what time is the playback at. This is handled by an internal system that publishes a contextual snapshot of the Soundtrack Player every single frame.

Each channel exposes a way to subscribe in order to update automatically for every Audio Frame or to generate an up-to-date Soundtrack Frame Context on demand.

Find how to use it and the list of available metrics in each snapshot in the dedicated [page](./models/soundtrack-frame-context.md).

## Scripting

Most of the time, you will want to reference and use an instance of the Soundtrack Player. It exposes methods that allow you to load a particular Soundtrack Clip; controls its playback; schedule Soundtrack Sequences; and check the underlying Soundtrack Channels.

By accessing any Soundtrack Channel, you can inspect and obtain some information from all the respective Soundtrack Channel Modules or obtain an updated Soundtrack Frame Context. Beware that although it's possible to modify and interact with the Soundtrack Channel Modules directly, often this can result in unintended side effects, especially if you have several Soundtrack Channels that are synchronized. 

The Soundtrack Playback Events that are included in the each Soundtrack Frame Context originate from each of the Soundtrack Channel Modules. Each channel also provides a dedicated event that can be subscribed to, so that you don't need to check this snapshot and iterate through the events when you're waiting for some particular one.

## Soundtrack Editor

The Soundtrack Editor is a powerful tool that you can use to create, manage and test Soundtrack Clips. 

![](images/soundtrack-editor.png)

### Introduction

In this section, we'll explore each section and panel. Feel free to visit the dedicated [Soundtrack Editor page]() for a full fledged tutorial on creating a complex Soundtrack Clip.

### Layout

#### Timeline Panel

The timeline panel displays the Waveform of the selected Soundtrack Layer's Audio Clip, the playhead of the playback and a timeline displaying the location of the selected Soundtrack Jump.

The panel contains a toolbar that provides a few simple functionalities: 

- Two toggles to view unselected Soundtrack Jumps within the selected Soundtrack Sequence
- A toggle to snap the playhead to specific timings (seconds, beats or measures)

It also contains playback controls that unlock in the TEST mode:

- Full rewind: sets the playhead at the start of the clip
- Rewind: rewinds the playhead 
- Play / Pause: plays or pauses the playback
- Forward: fowards the playhead

Last but not least, the EDIT / TEST toggle switches the editor between EDIT mode and TEST mode. The EDIT mode allows you to edit the Soundtrack Clip whilst the TEST blocks edits, but allows you to test what you created, including the configured Soundtrack Sequences and Soundtrack Jumps.

Changing between EDIT and TEST mode, the Editor changes with it. Noteworthy changes are:

- The [Timeline Panel](#timeline-panel)'s playback buttons unlocks to allow playback
- The [Lists Panel](#lists-panel) switch the Soundtrack Sequences and Soundtrack Jump's selection logic to follow the scheduled items
- The [Inspector Panel](#inspector-panel) locks most configuration fields and displays the Soundtrack Playback Events list

#### Lists Panel

The lists panel contains three lists of all the three main components of a Soundtrack Clip. You are able to select each card to display its information in the Inspector panel.

##### Soundtrack Layers

When selecting a Soundtrack Layer, the waveform of the underlying Audio Clip is displayed in the Timeline. It also updates the [Inspector](#inspector-panel) so you can change its name, BPM and Audio Clip.

It's important to notice that a Soundtrack Clip must always have at least one Soundtrack Layer, hence you won't be able to delete the first layer.

##### Soundtrack Sequences

Selecting a Soundtrack Sequence, the Soundtrack Jump list is updated to show the jumps in the selected Soundtrack Sequence. It also allows you to configure the loop settings in the [Inspector Panel](#inspector-panel).

##### Soundtrack Jumps

This list displays the Soundtrack Jumps in the selected Soundtrack Sequence. Selecting a jump updates the jump timeline to display the location of the jump points. 

It also supports re-ordering.

#### Inspector Panel

This panel allows the user to view and edit the details of selected entities in the Lists and other generic configurations of the Soundtrack Clip.

##### Soundtrack Frame Context

It tracks the information extracted from the playhead's location within the timeline, based off of the selected Soundtrack Layer.

##### Soundtrack Playback Events

This section is only visible in the TEST mode. 

It shows a list of events that are invoked during playback. A button to filter the possible events is also available. 

##### Soundtrack Layer 

Inspector section for the selected Soundtrack Layer.

##### Soundtrack Sequence

Inspector section for the selected Soundtrack Sequence.

##### Soundtrack Jump

Inspector section for the selected Soundtrack Jump.

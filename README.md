[![License](https://img.shields.io/github/license/SkyCD/SkyCD.Plugin.Metadata.Sequencer?style=flat-square)](LICENSE)
[![Latest release](https://img.shields.io/github/v/release/SkyCD/SkyCD.Plugin.Metadata.Sequencer?style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.Metadata.Sequencer/releases)
[![Build status](https://img.shields.io/github/actions/workflow/status/SkyCD/SkyCD.Plugin.Metadata.Sequencer/nuget.yml?branch=main&style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.Metadata.Sequencer/actions/workflows/nuget.yml?branch=main)
[![Downloads](https://img.shields.io/github/downloads/SkyCD/SkyCD.Plugin.Metadata.Sequencer/total?style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.Metadata.Sequencer/releases)
[![SkyCD v3.0+](https://img.shields.io/badge/SkyCD-v3.0%2B-blue?style=flat-square)](https://github.com/SkyCD/SkyCD/releases)

# Sequencer Metadata

Adds song information and thumbnail previews to music files in your SkyCD catalog.
Three families are covered: MIDI files (recordings of musical performances), tracker
modules (songs composed in music trackers, programs where musicians arrange notes
channel by channel), and project files of music production programs (saved sessions
and songs). You see song titles, authors, tempos and track counts of your music
files next to the rest of your catalog data. The plugin is read-only: it never
modifies the files and does not play them.

## What this plugin supports

Every file is recognized by its contents rather than by its extension alone, so
mislabeled files are skipped instead of reported with wrong data. Collected values
appear in the file's properties (Alt+Enter) after SkyCD scans the file. Each entry
also carries a `Kind` (`Project`, `Midi` or `Module`) and a `Format` key naming the
file family.

### MIDI files

Extensions `.mid`, `.midi`, `.kar` and RIFF MIDI `.rmi` are supported.

Reported values: `MidiFormat`, `DeclaredTrackCount`, `Division`, `TrackCount`,
`Tempo` (beats per minute), `TimeSignature` (such as `4/4`), `KeySignature` (such
as `C major`), `Title`, `Copyright`, `InstrumentNames`, `NoteCount` and `duration`.
Karaoke `.kar` files additionally report `LyricsPresent`.

Files with more than 250,000 events are only partially scanned. Header facts
(format, track count, title, tempo) are kept, a `Truncated` property is set, and
`NoteCount` and `duration` are omitted.

### Tracker modules

Extensions `.mod`, `.nst`, `.wow`, `.xm`, `.s3m`, `.it`, `.mptm`, `.mo3` and
[Renoise](https://www.renoise.com/) `.xrns` songs are supported.

- MOD-family files (`.mod`, `.nst`, `.wow`) report `Title`, `Tracker` (the sample
  signature such as `M.K.`), `ChannelCount`, `OrderCount`, `PatternCount`,
  `SampleCount`, `Tempo`, `Speed`.
- `.xm`, `.s3m`, `.it` and `.mptm` report the same core facts plus
  `InstrumentCount` and `SampleCount`. The `Tracker` field names the program that
  saved the file; `.mptm` files are [OpenMPT](https://openmpt.org/) multi-track
  patterns.
- `.xrns` songs report `Application`, `ApplicationVersion`, `Title`, `Artist`,
  `Genre`, `Tempo`, `TrackCount`, `InstrumentCount` and `PatternCount`.
- `.mo3` files store the song compressed. Only the tracker name and format version
  are reported; the song data is not decoded.

### Music production project files

All of these files report `Application`, and `ApplicationVersion` when the file
records one. The table lists the remaining values.

| Extension | Program | Reported values |
| --- | --- | --- |
| `.als` | [Ableton Live](https://www.ableton.com/en/live/) | `Tempo`, `TrackCount`, `AudioTrackCount`, `MidiTrackCount`, `ReturnTrackCount`, `SceneCount`, `ClipCount`, `MediaFileCount` |
| `.flp` | [FL Studio](https://www.image-line.com/fl-studio/) | `Title`, `ChannelCount`, `Division`, `PatternCount`, `MediaFileCount`, `Tempo`, `Truncated` when the event data ends early |
| `.rpp` | [REAPER](https://www.reaper.fm/) | `Tempo`, `TrackCount`, `ClipCount`, `MarkerCount`, `sample_rate`, `Truncated` when the project ends abruptly |
| `.ardour` | [Ardour](https://ardour.org/) | `Tempo`, `TrackCount` |
| `.mmp`, `.mmpz` | [LMMS](https://lmms.io/) | `Tempo`, `TrackCount`, `InstrumentTrackCount`; `.mmpz` is decompressed first |
| `.rg` | [Rosegarden](https://www.rosegardenmusic.com/) | `Tempo`, `TrackCount` |
| `.qtr` | [Qtractor](https://qtractor.org/) | `Tempo`, `TrackCount` |
| `.tracktionedit` | [Tracktion](https://www.tracktion.com/) | `Tempo`, `TrackCount` |
| `.h2song` | [Hydrogen](https://hydrogen-music.org/) | `Title`, `Artist`, `Tempo` |

Track and instrument names collected from these files appear in the preview image,
not as separate properties.

### Previews

MIDI, module and project files render a 512 by 384 pixel PNG structure thumbnail
stored as the file thumbnail. MIDI previews list the available format, division,
tempo, time and key signatures, track count, instrument names, note count and
duration. Track and instrument names appear below the facts, with at most 30 names
of 120 characters each. No notes are drawn or played; MIDI parsing is capped at
250,000 events and honors cancellation. Event-limited scans show the available
facts without note count or duration; malformed or physically truncated files may
be skipped without a preview. Module and project previews list the title,
application, collected values and up to 30 names.

### Not supported

- No playback, no export of notes or tracks, and no writing to the original files.
- Files larger than 16 MB are skipped.
- Decompressed XML project data is limited to 32 MiB (64 MiB for `.als`); files that
  expand beyond that are skipped. Document type definitions are rejected.
- Files whose signature does not match their contents are skipped, including broken
  tracker modules whose pattern or instrument tables overflow the file.

## Opening music files

Install the plugin, then scan or rescan the folders that hold your music files.
Open an entry's properties with Alt+Enter to see the collected values, and find the
generated thumbnail in the preview pane.

## Installation

### From the SkyCD marketplace (recommended)

1. Open SkyCD and go to **Options → Plugins**.
2. Search for "Sequencer Metadata" in the marketplace and choose **Install**.
3. SkyCD activates the plugin; restart is not required.

### Manual installation

1. Download the latest `SkyCD.Plugin.Metadata.Sequencer.<version>.nupkg` from the
   [releases page](https://github.com/SkyCD/SkyCD.Plugin.Metadata.Sequencer/releases).
2. Rename it to `.zip`, extract it, and copy the contents of `lib/net10.0` into a
   new folder under your SkyCD plugin folder (set under **Options → Plugins → Plugin
   folder**).
3. In **Options → Plugins**, rescan the plugin folder if SkyCD does not pick the
   plugin up.

## Contributing

- Report bugs and request features through
  [GitHub Issues](https://github.com/SkyCD/SkyCD.Plugin.Metadata.Sequencer/issues).
- To fix a bug or add a feature, fork the repository and open a pull request against
  `main`.
- Development setup: the current .NET SDK (pinned by `global.json`) and read access
  to the SkyCD GitHub Packages feed configured in `NuGet.Config`. There is no
  solution file; build and test each project directly:

      dotnet build src/SkyCD.Plugin.Metadata.Sequencer/SkyCD.Plugin.Metadata.Sequencer.csproj -c Release
      dotnet test tests/SkyCD.Plugin.Metadata.Sequencer.Tests/SkyCD.Plugin.Metadata.Sequencer.Tests.csproj -c Release

- The test project builds all fixtures in code: minimal byte-level MIDI, MOD, XM,
  S3M, IT, MPTM, MO3, XRNS, RPP and compressed LMMS documents. No external fixture
  files are needed.
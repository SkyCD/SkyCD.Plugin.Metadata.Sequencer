# Sequencer Metadata for SkyCD

Browse music projects, MIDI files and tracker modules by their metadata and structure previews.

## Install and use

Open **Options → Plugins → Browse** in SkyCD 3. Search for **Sequencer Metadata**, install it, and restart SkyCD. Scan or rescan the media you want the plugin to inspect.

## Supported formats

- [Ableton Live Set (`.als`)](https://www.ableton.com/en/live-manual/12/managing-files-and-sets/)
- [FL Studio Project (`.flp`)](https://www.image-line.com/fl-studio-learning/fl-studio-online-manual/html/fformats_open_flp.htm)
- [REAPER Project (`.rpp`)](https://www.reaper.fm/userguide.php)
- [Ardour Session (`.ardour`)](https://manual.ardour.org/working-with-sessions/)
- [LMMS Project (`.mmp`, `.mmpz`)](https://docs.lmms.io/user-manual/)
- [Rosegarden Project (`.rg`)](https://www.rosegardenmusic.com/wiki/doc:manual-en)
- [Qtractor Session (`.qtr`)](https://qtractor.org/)
- [Tracktion Waveform Edit (`.tracktionedit`)](https://assets.tracktion.com/pdf/2024/waveform-user-guide-2024.pdf)
- [Hydrogen Song (`.h2song`)](https://hydrogen-music.org/documentation/manual_1.1/manual_en_chunked/ch20.html)
- [Standard MIDI (`.mid`, `.midi`), KAR karaoke (`.kar`), and RIFF MIDI (`.rmi`)](https://www.loc.gov/preservation/digital/formats/fdd/fdd000119.shtml)
- [Tracker modules (`.mod`, `.nst`, `.wow`, `.xm`, `.s3m`, `.it`, `.mptm`, `.mo3`)](https://wiki.openmpt.org/Manual%3A_Module_formats)
- [Renoise Song (`.xrns`)](https://tutorials.renoise.com/wiki/Disk_Browser)

## Run the tests

With the .NET 10 SDK and read access to the SkyCD GitHub Packages NuGet source, run:

    dotnet test tests/SkyCD.Plugin.Metadata.Sequencer.Tests/SkyCD.Plugin.Metadata.Sequencer.Tests.csproj -c Release

## License

[MIT](LICENSE). The [original SkyCD notice](NOTICE-SkyCD-BSD-2-Clause.txt) applies to code extracted from SkyCD. Bundled dependencies retain their own licenses.

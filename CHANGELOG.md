# MilfTV - Release notes

[English](CHANGELOG.md) | [Français](CHANGELOG.fr.md) | [Español](CHANGELOG.es.md) | [Deutsch](CHANGELOG.de.md) | [Italiano](CHANGELOG.it.md) | [Português](CHANGELOG.pt.md)

All notable changes to MilfTV, newest first.

## 1.0.0-beta.5

*Released on 2026-12-17*

Previous and Next buttons in the player: switch channel on live TV, or episode in a series, from one season to the next.

### New

- Previous and Next buttons in the player, on either side of Back / Forward: on live TV they switch to the neighbouring channel in the current list; in a series, to the neighbouring episode, including at the start or end of a season. Shortcuts: Page Up / Page Down, and the previous / next track keys of media keyboards and remote controls.

### Changes

- At the end of the last episode of a season, the next episode offered is the first one of the following season.
- The button that returns to the channel you were watching before (Z key) is now called "Last channel watched", so it is not confused with the new buttons.

## 1.0.0-beta.4

*Released on 2026-12-05*

Report a problem or suggest an idea from the app: a form prepares the report on GitHub, with technical information and a log in which your addresses and credentials are masked; on Android TV, a QR code to scan with your phone.

### New

- Report a problem and Suggest an idea (Settings › Data and about): title, description and technical information (version, system, device, video settings, source types, never an address or credentials), shown before sending. "Open on GitHub" opens the pre-filled report in the browser: you only need to sign in and submit.
- Log to attach: "Save the log" prepares a copy of the end of the log in which server addresses, IP and MAC addresses, e-mails, profile and source names and credentials are masked. It also works on Android, where the log could not be reached.
- Android TV and devices without a browser: a QR code opens the pre-filled report on your phone. On the "Playback failed" screen, the Report button fills in the content type and the error message; and if MilfTV closed because of an error, a notification offers to report it at the next start.

### Changes

- The free "TV gratuite France" playlist is no longer added automatically to profiles without a source: MilfTV is only a player and does not provide any channel. A profile without a source opens on the welcome screen, which offers to add one. Profiles that already have this playlist keep it: delete it in Settings › IPTV sources if you do not use it.
- Licence clarified: MilfTV is released under the GPL, version 3 or any later version (GPL-3.0-or-later). The licence notices now give the exact versions of libmpv shipped on Windows and Android, and where to find their source code. The complete source code of libmpv for Windows is attached to this release.

### Fixes

- A finished series now leaves "Series you're watching" on the home screen as soon as its last episode ends, even when started from the home screen; before, you had to open its page and then restart MilfTV. Likewise, a series marked as watched (or in progress again) from its page is updated on the home screen right away.

## 1.0.0-beta.3

*Released on 2026-11-29*

Remote configuration: share your sources, profiles, history and lists between your devices, encrypted with a password. Complete themes and a theme studio: menu, background, fonts, effects, style sheet, and a home screen you arrange by drag and drop. Plus MilfTV on Android, for phones, tablets and TVs (Android TV, driven with the remote), casting to a Chromecast or DLNA TV, season and episode of your series on the home screen, and a link to the source code on GitHub.

### New

- Remote configuration (Settings › Data and about): share your IPTV sources, profiles, preferences, parental control, history, My List and favourites between your devices. It is kept wherever you like: a local or network folder (NAS, SMB share, mounted NFS), a folder synced by OneDrive, Google Drive or Dropbox, a WebDAV server (Nextcloud, Synology…), FTP/FTPS or SFTP (password or private key).
- End-to-end encrypted with a password chosen when it is created, and asked every time MilfTV opens, once per device, or every 7 or 30 days, as you choose. Each device keeps a local copy, used when the storage does not respond, and changes made on several devices are merged.
- Cast to a TV: in the player, the Cast button sends the channel, movie or episode to a Chromecast, a Google TV or a DLNA smart TV (Samsung, LG, Sony, Philips…) on the same network. MilfTV then acts as the remote: play, pause, skip, volume and resume where you left off. While casting, everything you start goes to the TV. On Windows and Android.
- Android version for phones and tablets (Android 8.0 or later): the same catalogue, player, profiles, TV guide, recordings, casting and remote configuration as on Windows, in a touch interface with a bottom navigation bar. Video plays full screen in landscape, passwords are encrypted with the Android Keystore, and backup and restore use the system file picker. The APK is installed from the project's Releases page.
- Android TV version: a separate app designed for the remote, installed alongside the phone version with its own data. It appears in the TV's app row; the side menu expands when you go back to it, the selected item is clearly highlighted, and the arrow keys move through rows, grids, detail pages and the guide. In the player, with the controls hidden: Left rewinds 10 s, Right skips ahead 30 s, Up and Down change live channel, OK shows the controls; Back first closes panels and controls, then the player. The source and the profile are chosen in a remote-friendly window.
- Program guide with the keyboard and the remote: Up and Down change channel, Left and Right move to the previous or next program, Enter selects the program and, pressed again, starts the channel if it is on now.
- Eleven interface styles (Settings › Appearance and language › Theme): Cinema, Glass, Constellation, Horizon, Neon, Electric, Citrus, Studio, Mosaic, Retro and Paper. Each one changes much more than colours: menu position (on the left, icons only or at the top), gradient background, fonts, poster hover effects and home layout. Some take after the general look of the big video platforms, under their own names and colours; Mosaic, Retro and Paper show what else a theme can do.
- Theme studio: build a complete theme, tab by tab — colours of the dark and light versions, fonts and interface size, background (gradient or embedded image, darkened and blurred), effects (hover, shadows, animations), menu (position, order, names, hidden entries) — with a live preview across the whole app. To go further, a CSS-like style sheet adjusts every element (posters, banner, buttons, menu…), with a built-in reference, examples to insert and errors reported line by line. Export the theme to a .milftv-theme file, import other people's themes and share your creations on MilfTV's GitHub page.
- Your own home screen: “Customize home” turns the home screen into a grid of blocks you move by drag and drop, with the mouse or a finger. Place blocks side by side and set their width, add or remove them (spotlight, continue watching, series in progress, My list, suggestions, favourite or recent channels, new arrivals, shortcuts…) and choose for each one its title, cards (posters, wide or small), size and layout (row or grid). The layout is saved in the theme and travels with it.
- Series in progress: the home screen shows where you are — “S2 · E5” on the poster, “Season 2 · Episode 5” below it, with the time left or “Episode finished” — in Continue watching as well as in Your series in progress.
- Smooth theme changes: switching between the dark and light themes, and changing the colour theme, now cross-fade instead of switching abruptly. No fade when animation effects are turned off in Windows.
- Link to the MilfTV source code on GitHub in Settings › Data and about.
- Watched at a glance: on detail pages, the check box of a watched movie turns green, as do the buttons of a series, season or episode marked as watched. With a green theme (Emerald…), it is exactly the theme's green.
- Previous channel and channel numbers: the Z key (or the new player button) takes you back to the channel you were watching just before, and typing a number on the keyboard or the remote switches to that channel ("No channel number 99" if there is none).
- Movies and series: a new "In progress" filter, next to "Watched" and "Not watched yet", to find what you started but did not finish.
- Android: HLS streams can be recorded too, from the player or the TV guide, including AES-128 encrypted ones, in the quality chosen in Settings › Recordings. DRM-protected streams, fMP4 segments and streams with separate audio cannot: a message explains why.

### Fixes

- Much smoother navigation, especially with a large catalog: pages you have already opened (Home, Movies, Series, Live TV, TV Guide, Settings) reappear at once instead of being rebuilt, posters are about 5 times lighter, home rows only create the visible thumbnails, scrolling the movie and series grid no longer stutters, and searching within a list waits until you stop typing. On Windows, the app code is now precompiled: the window is ready twice as fast at startup.
- Under posters in rows (home screen, detail pages), the last line of text — year, season and episode, time left — is no longer cut off.
- You can move the window by grabbing anywhere in the top bar, not just the logo, as during playback; a double-click maximizes or restores it.
- Android: the player's back arrow now closes the video. It used to leave it frozen on screen with no controls, and the app had to be force-closed.
- Player: the top and bottom bars and the pointer now hide reliably when the mouse stops moving, in full screen as in a window (they could stay visible for the whole playback). The delay is set in Settings › Playback and video (3 s by default); they stay visible while the pointer rests on a button.
- Android: backup and restore now work (choosing the file did nothing), as does choosing an M3U playlist stored on the device; recordings can be played back.
- Android TV: during playback, pressing Back no longer closes both the video and the page. On phones and TVs, going back to the system home screen always pauses playback, even while loading.
- Security: the certificate of https streams is now verified, on Windows and Android (a source set to accept an invalid certificate keeps that choice). A tampered backup or remote configuration can no longer make the app contact a network share, delete a file or crash with a malformed theme.
- TV guide with the keyboard and remote: no more error after changing category or day. Pages you leave now release their resources: less background work after moving around.
- Remote configuration: an older copy put back in the storage is refused (it would have brought back the old parental PIN and profiles), and the file can no longer loosen the password rule. History, My List and favourites coming from another device show up at once, without restarting.
- Player, home screen and recordings: after a quick channel change, the programme shown is the one of the channel you are watching; the home screen updates without rebuilding everything (smoother); Cancel stops a recording started from the player, and a cancellation is no longer marked as a failure.
- Android: recordings keep going with the app in the background or the screen off (a "Recording" notification is shown), and recording from the player finally writes a file (MPEG-TS and HLS streams). Video pauses during a call, when another app takes the sound or when headphones are unplugged. Back first closes an open menu, and live pause gets its full configured length.
- Android: compatible with Android 16 devices that use 16 KB memory pages (updated drawing library, as Google Play requires).
- Security, continued: with SFTP, the server key fingerprint is shown on first contact and must be confirmed before the password is sent; in passive FTP, MilfTV only connects to the server's address; TV discovery ignores answers pointing to another device or to an address outside the local network; a password-protected backup also encrypts server addresses; an oversized background or avatar image is refused.
- Android: when saved passwords can no longer be decrypted (data copied from another device, encryption key reset), MilfTV says so, so you can enter them again; the app's data is excluded from Google backup and from transfer to a new device, where it would be unreadable; "Component licences" opens in Settings › Data and about; the "Folder" storage of the remote configuration, unusable on Android, is no longer offered.
- Player and casting: when the video is stopped from the TV, the casting bar goes away and the position is saved (marked as watched only near the end); "Are you still watching?" no longer stays on screen when another video opens; in English, dates follow the English order (Monday, March 3).

## 1.0.0-beta.2

*Released on 2026-11-24*

Security update following a full audit of the application, with new features: media information on detail pages and previews, programme sheet when hovering channels, whole season or series marked as watched in one go, an optional desktop shortcut, and a native version for Windows on ARM PCs. Updating is recommended for everyone.

### New

- In the player's channel list, leave the mouse on a channel for a moment to see its programme sheet: what is on now (times, progress, time left, genre, episode, synopsis and picture when the guide provides them) and the next programmes. It follows the "Hover preview" setting and its delay, like the posters.
- Series: mark a whole season or the whole series as watched (or unwatched) in one go, with the buttons on the series page. The right-click menu of a series poster also offers "Mark the whole series as watched". The play button then starts from the first unwatched episode.
- Installation: the desktop shortcut is no longer forced. On first launch, MilfTV asks whether you want one, and you can add or remove it at any time in Settings › Data and about. It is removed when MilfTV is uninstalled. The Start menu shortcut is still created.
- Home: the horizontal rows are easier to scroll. Their scroll bar has been redesigned in the app's colours (a handle in the accent colour that thickens on hover) and is always shown, arrows appear on hover to move one screen at a time, and you can drag a row sideways with the mouse (hold the left button, even on a poster). The same goes for Cast and In the same category on the detail pages.
- Mini player: set the volume right there, with a slider next to the sound button (and the percentage when there is room), or with the mouse wheel over the mini player.
- Movie and series pages: media information. Badges under the title (4K, HDR, HEVC, 5.1, languages) and a Media information section: resolution, video, audio, audio languages, subtitles, duration, bitrate, format and original language. Your provider supplies them, and the first playback completes them (all audio languages and subtitles). On series, each episode gets its own technical line and the page sums up the season.
- All the scroll bars in the app now share the new look: a discreet track and a handle in the accent colour that thickens on hover.
- Poster hover preview: it also shows the media information (resolution, HDR, codec, sound, languages) and, for series, the length of an episode.
- Autoplay: choose when the next-episode countdown starts (Settings › Autoplay): at the end of the episode, as before, or before the end, during the credits, so that the next episode begins as soon as this one ends. The countdown can now last up to 60 seconds.
- Windows on ARM: a native ARM64 version for PCs with Snapdragon processors and other ARM chips, with its own installer and its own automatic updates.

### Security

- Stream addresses from playlists and portals are now checked: network shares and the video engine's internal protocols are refused. A malicious playlist can no longer make Windows send a hash of your account password to an unknown server.
- HTTPS certificates of IPTV servers are now verified. If your provider uses an invalid certificate, tick "Accept an invalid certificate" in the source's advanced options (not recommended).
- Usernames, passwords and tokens are masked in the log, so it can be attached to a bug report.
- The parental PIN is stored with a salted hash, and repeated wrong PINs or profile passwords now impose an increasing wait (from 5 seconds to 5 minutes).
- Oversized playlists, catalogues or TV guides are rejected instead of filling the memory.
- The trailer player refuses downloads and requests for the camera, microphone, location or notifications.
- Test tools are no longer included in published versions.
- Before a restore, the backup's source servers and, if any, its network recordings folder are shown.

### Fixes

- The "Who's watching?" title follows a change of language.
- In My List, "Mark as watched" did nothing on a series: it now marks all its episodes.

## 1.0.0-beta.1

*Released on 2026-11-23*

First public beta of MilfTV, an IPTV player for Windows. This version brings together everything built so far; here is a complete tour of what it can do. As a beta, it may still contain bugs: please report them in the Issues tab on GitHub.

### IPTV sources

- Xtream Codes accounts (server, username, password), M3U/M3U8 playlists (web link or local file) and MAC/Stalker portals (beta).
- Each profile has its own sources, private or shared with the other profiles; only the profile that added a source can edit it.
- A profile without any source automatically gets the free "TV gratuite France" playlist (about 230 free French channels from the iptv-org project).
- Source passwords are encrypted with your Windows account.

### Live TV and TV guide

- Channels by category, with the current programme and its progress; channel page with what's on now and next.
- TV guide (XMLTV) as a grid, from the source or from an address of your choice.
- Timeshift: pause, rewind and catch up with live (60-minute buffer by default).
- Favourite channels and recently watched channels.

### Films and series

- Poster grids with categories, sorting and an All / Not watched yet / Watched filter, plus a "Watched" badge and a progress bar.
- Detail pages with synopsis, cast, rating and trailer, enriched by TMDB (free key to enter in Settings).
- Series: seasons and episodes with thumbnails; the next episode starts on its own, with a countdown and a "Still watching?" check.
- Hover a poster for a moment to see a preview with its trailer, a sound button and a volume slider.
- Playback resumes where you left off; history and My List for each profile.

### Player

- mpv engine: hardware decoding, 4K and HDR sources, "High quality picture" mode with gradient debanding.
- Smooth display that follows the screen refresh rate, with an automatic fallback to a compatible mode on PCs where it does not work.
- Audio track, subtitles, audio output device, aspect ratio, speed and volume up to 150 %.
- Right-click menu on the video and a live playback information panel (codec, resolution, bitrate, dropped frames…).
- Drag the video to move the window, double-click for full screen, keyboard shortcuts (Space, arrows, F, M, R…).
- Live streams that drop are reopened automatically.

### Mini player

- The video keeps playing in a floating window while you browse the app.
- Move it anywhere and resize it from its edges and corners; hover it to show the controls (play/pause, jumps, sound, back to full player, stop).

### Recordings

- Instant recording from the player and scheduled recordings from the TV guide.
- TS, MKV or MP4 format, quality choice for multi-bitrate streams, file names you define, automatic stop at the end of the programme.
- Safeguards: minimum free disk space, limit of simultaneous recordings (the next ones wait their turn), PC kept awake, confirmation before closing, alert when the file stops growing.

### Profiles and parental control

- Several profiles, each with an avatar (emoji or picture), a colour, an optional password and its own preferences (theme, language, home dashboard, history…).
- Kids profiles: adult content hidden, parental PIN required to change protected settings or the profile type.
- Locked categories, automatic locking of adult categories, settings protected by the PIN.
- Profile menu at the bottom left: edit the profile, switch profile, sign out.

### Interface

- Available in 6 languages: French, English, Spanish, German, Italian and Portuguese.
- Light and dark themes with a choice of colour; customisable home dashboard.
- Search across channels, films, series and programmes (Ctrl+F).
- Settings organised in sections, with a search box.

### Installation, updates and backup

- One-click installer, without administrator rights; a portable version is also available.
- Automatic updates from GitHub, installed when MilfTV closes so nothing is interrupted; Stable and Beta channels, with a way back to Stable at any time.
- Backup and restore of the configuration (profiles, sources, settings, history, My List…), with an optional password to move it to another PC.
- Release notes in the app (Settings › Data and about › Release notes).

### Known limitations

- Windows 10 and 11, 64-bit only.
- HDR content is displayed in SDR (tone-mapped).
- The installer is not signed yet: on first launch, Windows SmartScreen may show a warning (click "More info", then "Run anyway").
- Recordings only run while MilfTV is open.

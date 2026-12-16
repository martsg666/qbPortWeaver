namespace qbPortWeaver;

/// <summary>Displays a summary of what changed in the current version. Shown automatically on first run after an upgrade.</summary>
public partial class WhatsNewForm : Form
{
    // Update these constants each release. They live here (not in Designer.cs) so the designer
    // cannot overwrite them, and content changes never touch layout code.
    private const string CommunityText =
        "If you find qbPortWeaver useful, please star it on GitHub.";

    private const string ReleaseFeaturesText =
        "New in 2.7.3\n\n" +
        "PLACEHOLDER - replace before release\n" +
        "Summarise this version's user-facing changes here, in the same voice as the sections below: " +
        "a short title line, then a plain-language paragraph saying what it does for the user. The " +
        "Debug.Assert in the constructor only checks that a 'New in <version>' section exists, not " +
        "that it has been written, so this text will ship if it is not replaced.\n\n" +
        "Previously released\n\n" +
        "New in 2.7.2\n\n" +
        "A maintenance release to keep everything up to date\n" +
        "Nothing changes in how you use qbPortWeaver. The components it is built with, and the tools that build " +
        "it and its installer, are now on their latest versions.\n\n" +
        "Changed: latest .NET security updates included\n" +
        "qbPortWeaver now ships with the December 2026 .NET update, which also brings in the security fixes " +
        "from November.\n\n" +
        "New in 2.7.1\n\n" +
        "Fixed: switching VPN protocol or provider no longer leaves qBittorrent on the old adapter\n" +
        "ProtonVPN and PIA use a different network adapter for each protocol, and each provider has its own, " +
        "so after a switch the client stayed bound to the old adapter, which is down, and the port stayed " +
        "closed. qbPortWeaver now re-points qBittorrent at the active adapter and restarts it, since without " +
        "a restart its DHT may not recover. This is part of the qBittorrent setting \"Fix the network interface " +
        "binding when it goes stale\", now called \"Fix the interface binding when it goes stale or the VPN " +
        "adapter changes\". With it off you are warned instead, as you are for Nicotine+, when the interface " +
        "warning is on. Diagnostics reports it too.\n\n" +
        "Fixed: later parts of a multi-part movie\n" +
        "A part that finished after the earlier ones were already imported (and, in Move mode, taken out of " +
        "the source folder) was imported as the whole movie. It now joins the earlier parts in the library. " +
        "A part that finishes while the next one is still being written under a temporary name (\".!qB\", " +
        "\".!ut\", \".part\") is recognised too, and a source folder that cannot be listed holds its parts " +
        "back until the next cycle instead of importing them alone.\n\n" +
        "Fixed: Re-match of a TV episode corrected to just the show name\n" +
        "Correcting a red TV row to \"Show Name (Year)\" without the episode code now keeps the episode number " +
        "from the source file instead of skipping the row, and rows that have no episode number anywhere are " +
        "counted in the status message.\n\n" +
        "Fixed: Scan Now with only one library set\n" +
        "With only a Movies or only a TV shows library set, Scan Now said \"All files already imported.\" for " +
        "source files of the other type. It now says how many were skipped and which library to set.\n\n" +
        "Fixed: Media Manager no longer imports sample clips\n" +
        "A short sample clip next to a movie or episode could be imported in its place, leaving the real file " +
        "stuck on a conflict. Files in a folder named \"Sample\", or whose name ends with \"sample\", are now " +
        "skipped.\n\n" +
        "Fixed: an interrupted import no longer leaves a partial file in the library\n" +
        "If qbPortWeaver exited or updated while copying a file into the library, a partial file was left " +
        "under the final name and the real one was then never imported. Copies now go to a temporary " +
        "name first and take the final name only once complete. A temporary file an interrupted copy left " +
        "behind is removed after an hour if that import is not retried.\n\n" +
        "Fixed: several smaller issues\n" +
        "The helper service now reads the settings of the Windows user who asks for a recovery, so auto-recovery " +
        "also works for a second user signed in on the same PC. Clear Logs says so when a log file could not be deleted, instead of reporting it cleared. A " +
        "problem updating the Windows startup entry now shows on the tray. Transmission running as a service " +
        "is given time to answer after a restart, so the next sync does not fail. A hardlink into a folder " +
        "whose name ends in a dot no longer falls back to a full copy, and a Proposed name made only of dots " +
        "is ignored instead of importing outside the library. The Nicotine+ plugin's port test now finishes " +
        "within the time qbPortWeaver waits for it; to get it, click Update Plugin on the Nicotine+ tab in " +
        "Settings, then restart Nicotine+.\n\n" +
        "Changed: a client that does not answer after a restart is reported\n" +
        "When qbPortWeaver starts or restarts your client and its Web UI does not answer within 30 seconds, " +
        "the log now says so with a warning, instead of only showing the connection errors that follow.\n\n" +
        "Changed: Static port examples in the README\n" +
        "The README now names VPN providers that keep a forwarded port for good, such as AirVPN, Windscribe " +
        "with a static IP and TorGuard, so you can tell whether Static port fits yours.\n\n" +
        "Changed: the VPN exit address check now covers PIA\n" +
        "With PIA, qbPortWeaver now also checks that your traffic leaves from the VPN address PIA reports, " +
        "as it does for NAT-PMP and ProtonVPN, with the same messages, Diagnostics row and reconnects.\n\n" +
        "New in 2.7.0\n\n" +
        "ProtonVPN: use Proton WireGuard (UDP) for a reachable port\n" +
        "Testing for this release found that ProtonVPN's OpenVPN connections can forward your port on one " +
        "address while sending your traffic out on another, so peers are given an address with no forward " +
        "and the port stays closed whatever you do. On the same servers, every Proton WireGuard connection " +
        "sent traffic out on the forwarded address and the port was reachable. If you use OpenVPN, switch " +
        "ProtonVPN to Proton WireGuard (UDP) under Proton Protocols, then reselect the VPN adapter, now " +
        "named ProTUN, wherever you set it.\n\n" +
        "Tells you when a VPN sends your traffic out on the wrong address\n" +
        "With NAT-PMP or ProtonVPN, qbPortWeaver now checks that your traffic leaves from the address the " +
        "port is forwarded on, when the port reads closed or the client cannot test its port, and names " +
        "both addresses in the log, the notification, the Status panel and Diagnostics. With port-closed " +
        "recovery on, it then reconnects the VPN for a new exit address, up to 3 times, and if none " +
        "matches it asks you to connect to a different server instead of restarting the VPN over and " +
        "over. On ProtonVPN's OpenVPN protocol the messages also suggest switching to Proton WireGuard. " +
        "The notification script example and the status file report both addresses too.\n\n" +
        "Works with VPN providers that give you a permanent port\n" +
        "Choose Static port as the VPN provider in Settings, pick your VPN's network adapter and enter " +
        "the port. The network interface checks, the open-port check, auto-recovery and the default " +
        "port all work as they do with the other providers. The NAT-PMP adapter setting is now called " +
        "VPN adapter, since both providers use it; your choice is kept.\n\n" +
        "Changed: clearer status when something needs fixing\n" +
        "A missing setting, or a default port that could not be applied, now shows the tray red with " +
        "the reason instead of orange \"VPN not connected\". Hover over Last sync in the Status panel " +
        "to see the same reason, and click a warning notification to open the log at the latest warning.\n\n" +
        "Changed: stricter NAT-PMP checks and better advice\n" +
        "The network interface check now needs the exact adapter, so a client bound to \"Ethernet\" " +
        "no longer passes for a VPN on \"Ethernet 2\". Diagnostics gives advice that fits the adapter " +
        "or gateway instead of telling you to pick a P2P server.\n\n" +
        "Changed: Nicotine+ says when a new port is not live yet\n" +
        "The log now says when Nicotine+ saved the port but could not switch over straight away, or " +
        "may have left an old router mapping in place, and /qbpw-port says so too, including when it " +
        "turned UPnP off. The plugin's Address setting now accepts an IPv6 address such as ::1.\n\n" +
        "Changed: latest .NET security update included\n" +
        "qbPortWeaver now ships with the October 2026 .NET update, which fixes a flaw in its " +
        "decompression code. qbPortWeaver never used that code, but you get the fix anyway.\n\n" +
        "Fixed: auto-recovery\n" +
        "A recovery that could not relaunch the VPN client app, or an adapter cycle that failed, is no " +
        "longer logged as completed. An adapter with a short name such as \"VPN\" is no longer " +
        "mistaken for ProtonVPN, and a WireGuard tunnel named after ProtonVPN or PIA without their app " +
        "installed is cycled instead of skipped. An adapter cycle whose disable step hangs re-enables the " +
        "adapter instead of leaving it disabled. A Windows service that shares its process with others is never " +
        "force-stopped, a VPN service that is slow to start is no longer reported as a failed restart, and " +
        "a recovery that worked no longer shows the warning badge. Port-closed recovery now also waits until " +
        "the port has stayed closed for as long as its checks normally take, so the quick checks that follow " +
        "a reconnect no longer restart the VPN while the client is still reconnecting; the Status panel " +
        "shows it holding rather than a count past its target. Switching VPN provider or adapter also ends " +
        "a run of recoveries, so the new one is not suspended for restarts it never had, and starts the " +
        "closed-port checks again, so its first closed check cannot trigger a restart, while port-closed " +
        "recovery that already ran for the previous one can trigger again. A closed port is " +
        "confirmed only by a check at least half a sync interval after the first, so the quick re-check after " +
        "a reconnect no longer reports the client still settling as an outage. A VPN client or service " +
        "that could not be closed during a recovery is now reported as such, and the fallback ways of " +
        "closing it are tried, instead of the recovery going on as if it had closed.\n\n" +
        "Fixed: multi-part movies and subtitles in the Media Manager\n" +
        "Movies split into several files, named only by part (cd1, Part.1, CD_2) or each carrying the title and year, " +
        "are now recognised, also when the parts finish at different times while the earlier parts are still in " +
        "the source folder, keep their part numbers on Re-match " +
        "and import into one folder. Import " +
        "Now brings subtitles along, and every import moves subtitles only with a video it placed. Season 0 " +
        "episodes, where Plex and TMDB put a show's specials, are now imported too.\n\n" +
        "Fixed: Media Manager status messages\n" +
        "An unreachable library or source folder is reported instead of \"All files already imported\", a slow TMDB " +
        "answer no longer stops Re-match, the Import Now result stays on screen, and errors are " +
        "written to the log. When TMDB rejects the API key, or cannot be reached or times out twice in a row, " +
        "the rest of that run's lookups are skipped with one warning, instead of a warning and a wait for " +
        "every title, and Scan Now, Re-match and Import Now say so rather than listing the files as unmatched. " +
        "A network share that drops while it is being scanned is reported as unreadable instead of as already imported.\n\n" +
        "Fixed: Media Manager scans with other library folders\n" +
        "Scan Now, Import Now (including its cleanup of empty folders) and Clear Cache wait for the import running on the sync cycle instead of " +
        "disturbing it, which could fill the log with warnings about files already in the library. A scan also " +
        "no longer forgets what it knew about the configured library, so the next import does not " +
        "re-read every library file, and closing the Media Manager during a scan no longer leaves the " +
        "next imports using an out-of-date view of the library. The library is now read while the source " +
        "folders are listed rather than before, so a scan over network shares finishes sooner. A source folder " +
        "listed inside another is scanned once with it, and empty-folder cleanup no longer deletes it, nor a library folder kept inside a source folder. Import Now " +
        "skips a file the sync cycle imported while you were reviewing the scan, instead of adding it to the library a second time.\n\n" +
        "Fixed: Nicotine+ /qbpw-test and other Windows accounts\n" +
        "/qbpw-test now shows its result in the chat you typed it in, and a closed port is checked again " +
        "instead of repeated from an earlier answer, so a short sync interval no longer reports it closed " +
        "by mistake. A portable Nicotine+ running under another Windows account is now found. When qbPortWeaver " +
        "starts Nicotine+ and the plugin comes up on a different port than before, the start is no longer " +
        "reported as failed. A port change " +
        "no longer logs Nicotine+ back in after you disconnected it yourself; the new port applies when you " +
        "connect, and a port check while you have Nicotine+ disconnected no longer counts as a closed port. To get the " +
        "plugin fixes in this release, click Update Plugin on the Nicotine+ tab in Settings, then restart " +
        "Nicotine+.\n\n" +
        "Fixed: several smaller issues\n" +
        "Pausing while a sync is running shows Paused once that sync ends, instead of its result until the next " +
        "interval, and switching VPN provider or adapter no longer carries the previous one's failed cycles " +
        "into auto-recovery. An unexpected sync error no longer resets the sync interval to 3 minutes, and a network change " +
        "during a sync, such as a VPN reconnect by auto-recovery, keeps its quick re-check. A port change " +
        "after two recoveries in a row is still marked \"after recovery\" in the port history. Warnings that " +
        "repeat every sync now appear once, and debug entries no longer appear with debug logging off. " +
        "The ProtonVPN port is no longer missed for a sync right after ProtonVPN starts a new log file. " +
        "With NAT-PMP, the default port is now applied when qbPortWeaver starts while the VPN adapter is " +
        "down, instead of only after the adapter had come up once. " +
        "Start Automatically shows the real state, the Media Manager keeps the file extension and shows " +
        "an & in a title as itself, and no longer takes a different file of the same size for one already " +
        "in the library when a network share cannot be read, nor saves its settings when you click OK during " +
        "a scan or import and then choose to keep the window open, " +
        "Nicotine+ commands no longer print \"None\", the Nicotine+ plugin shows as not enabled when " +
        "Nicotine+ has plugins turned off, and a failed Transmission settings check is no longer " +
        "reported as passed. When qbPortWeaver restarts Transmission after a port change, Transmission " +
        "now has time to close normally, so a password or other setting changed in it is no longer lost, " +
        "unless Transmission is set to stay in the notification area when its window closes; the log then " +
        "says so. A port change whose client restart fails is now still recorded in the port history and " +
        "notified, and the post-update command still runs, with the failure in the status file. In " +
        "confirmation dialogs Enter now answers Yes or OK, and No when the action deletes something, and " +
        "Tab moves left to right. Enter no longer opens a link in the update, What's New and About windows. " +
        "Buttons in message boxes and other small dialogs no longer cut off their text at high display " +
        "scaling, the Status panel, Diagnostics, Media Manager, log viewer and help windows no longer run past the screen there, Escape closes the log viewer and help from an empty search box (an open drop-down first), and tooltips stay up long enough to read the longer ones. Run Diagnostics greys out in the tray menu and the Status panel while a run is in progress. " +
        "Diagnostics now warns when the helper service is from a different version than the app. The " +
        "Nicotine+ plugin moves to a free port only when its port is taken, and otherwise says to check " +
        "its Address setting. Closing qbPortWeaver during a sync no longer writes errors to the log.\n\n" +
        "New in 2.6.9\n\n" +
        "Your settings can be backed up and restored\n" +
        "Settings now has Back Up and Restore buttons. Back Up writes your whole configuration to a " +
        "file, Restore reads it back, so reinstalling or moving to a new PC no longer means setting " +
        "everything up again by hand. Passwords, the Nicotine+ token and the TMDB API key are not in " +
        "the file: Windows encrypts those for one user account on one machine, so they cannot " +
        "travel. A restore leaves " +
        "them exactly as they were and reminds you to enter them again if the backup came from " +
        "another PC.\n\n" +
        "One file with everything a support request needs\n" +
        "Run Diagnostics has a new Save Support Bundle button that collects the report, your settings, the " +
        "log and its older copies, and the port history into a single zip. The log rotates as it " +
        "fills, so the part that explains a problem has often moved into an older file by the time " +
        "anyone asks for it, and that is easy to miss when sending logs by hand. Passwords and keys " +
        "are hidden, but check the files before sharing them.\n\n" +
        "Fixed: the app could close as soon as it started\n" +
        "With the color theme set to System while Windows was in dark mode, qbPortWeaver could close " +
        "immediately on startup without showing anything. It now starts normally with every theme " +
        "setting.\n\n" +
        "New in 2.6.8\n\n" +
        "Diagnostics now checks your internet connection\n" +
        "Run Diagnostics reports whether this machine gets a reply when it pings the internet. That is " +
        "the same check qbPortWeaver uses to decide whether to retry a VPN restart straight away or " +
        "space its attempts further apart, and this is the only place you can see the answer without " +
        "waiting for a problem to happen. A warning here does not always mean something is broken: a " +
        "network that blocks ping, or a VPN killswitch while the tunnel is down, both cause it with " +
        "everything else working normally.\n\n" +
        "The log no longer promises things it then does not do\n" +
        "When your VPN reconnects and its address changes, qbPortWeaver used to say it would move " +
        "qBittorrent onto the new address if the forwarded port stopped answering. Often it then did " +
        "not, because updating the port had already fixed the same thing, or because you had that " +
        "repair switched off - and nothing said so. The log read as though a feature had failed when " +
        "it had actually done the right thing. It now says what it will do, says when it no longer " +
        "needs to, and explains the two cases where it wanted to move qBittorrent and could not.\n\n" +
        "Nicotine+ tells you when its saved connection details have drifted\n" +
        "The bridge plugin picks a different port for itself if its usual one is busy, which leaves " +
        "the address saved in Settings pointing at the wrong place. Everything still works, because " +
        "qbPortWeaver finds the plugin again on its own, but it wastes a failed attempt on every " +
        "cycle. Settings now shows this in amber instead of green and says the details differ, on the " +
        "same screen that has the button to correct them.\n\n" +
        "New in 2.6.7\n\n" +
        "Port forwarding that is switched off no longer restarts your VPN\n" +
        "When your VPN reports that port forwarding is switched off in its own settings, or that the " +
        "server region you are connected to does not offer it, qbPortWeaver now says so in the log and " +
        "waits for you to change it. It used to treat that the same as a VPN fault and restart your VPN " +
        "to try to fix it, again and again on a timer - which could never work, and briefly dropped your " +
        "connection every single time. This mainly affected PIA, which is the provider that reports the " +
        "reason clearly enough to tell the two apart.\n\n" +
        "qBittorrent is nudged back into listening after a VPN reconnect\n" +
        "When a VPN reconnects, the adapter usually keeps its name but is given a new address, and " +
        "qBittorrent can be left listening on the previous one. Everything looks healthy from the " +
        "outside while no one can actually connect to you. If the forwarded port stops answering after " +
        "an address change, qbPortWeaver now nudges qBittorrent into listening again before trying " +
        "anything heavier like restarting your VPN, and your qBittorrent settings are left exactly as " +
        "you had them. It also corrects an address that no longer exists as soon as it sees one. Both " +
        "need the port check and the binding fix switched on, which they are by default.\n\n" +
        "Auto-recovery stops repeating itself\n" +
        "Auto-recovery restarts your VPN when it stops providing a working forwarded port. If three " +
        "restarts in a row do not produce one, it now stops and says so in the log, rather than carrying " +
        "on indefinitely. It starts again by itself the moment a port comes through. A recovery you run " +
        "yourself with the Test button is never held back.\n\n" +
        "Auto-recovery reports both of its triggers\n" +
        "Auto-recovery has two triggers that work independently: repeated failed cycles, and a " +
        "forwarded port that stays closed. Until now the Status window's Auto-recovery line only " +
        "described the first of them, so a closed port could be counting toward a recovery with " +
        "nothing on screen to show for it. The line now covers both. It also reads Disabled only " +
        "when you have switched both triggers off - with one of them still on it used to say " +
        "Disabled while the app could still restart your VPN.\n\n" +
        "Says when recovery has already run\n" +
        "The port-closed trigger runs once, then waits for a scheduled check to report the port open before " +
        "it can run a second time. The warning that repeats while the port stays closed used to stop " +
        "mentioning recovery at exactly that point, which read as though nothing had been done about " +
        "it. It now says the recovery has already run, and what it is waiting for.\n\n" +
        "Problems that used to fail quietly now say so\n" +
        "A few things could go wrong with nothing on screen to show for it: the log file being " +
        "impossible to write to, the Windows startup entry not being updated after the app moved, the " +
        "recent port changes list failing to save, or an older helper service being left behind by an " +
        "upgrade. Each of these now reports itself. The log one arrives as a tray message, since by " +
        "definition it cannot be written to the log.\n\n" +
        "Updates are checked before they are installed\n" +
        "When you install an update from inside the app, the downloaded installer is now checked " +
        "against the checksum published with the release before it is run. If it does not match, the " +
        "file is deleted and the release page opens instead, so a download that arrived damaged or " +
        "incomplete is never launched. You will not notice this unless something is wrong.\n\n" +
        "Nicotine+ plugin updates are offered when the plugin changes\n" +
        "Settings used to decide whether a plugin update was available by comparing version numbers, " +
        "and the plugin's version follows the app's - so a fix to the plugin alone was never offered " +
        "unless the app version happened to move as well. It now compares the installed files with " +
        "the ones this build carries, so an update is offered whenever there is genuinely something " +
        "new to install.\n\n" +
        "Multi-line log entries stay together\n" +
        "A log entry can run to more than one line. The Log Viewer now keeps those lines with the " +
        "entry they belong to, so filtering by level, subsystem or time range never shows part of an " +
        "entry on its own, or leaves a stray line sitting under an unrelated one.\n\n" +
        "The next-sync countdown is accurate after a slow cycle\n" +
        "The Status window counts down to the next sync. It used to start that countdown from the " +
        "moment a cycle began rather than the moment it finished, so after a slow cycle - one that " +
        "restarted your client, or ran a recovery - it could sit on Due now for a minute or two " +
        "before anything actually happened. It now counts down to the real time.\n\n" +
        "Your network adapter is always switched back on\n" +
        "One kind of auto-recovery switches your network adapter off and straight back on again. If " +
        "Windows shut down or the app was stopped in the moment between the two, the adapter could be " +
        "left switched off, and it stayed that way after a restart. It is now always switched back on, " +
        "whatever interrupts the recovery. This affected NAT-PMP setups using a router or gateway "  +
        "rather than ProtonVPN or PIA.\n\n" +
        "New in 2.6.6\n\n" +
        "See what auto-recovery is doing\n" +
        "The Status window has a new Auto-recovery line. It counts the failed cycles building up " +
        "toward a recovery attempt, and when something is holding that attempt back it says what " +
        "and for how long - whether it is waiting for the failures to persist, so a brief blip does " +
        "not force a restart, or waiting because your connection itself is down. A pause now reads " +
        "as deliberate rather than the app having given up.\n\n" +
        "Narrow the log to a time range\n" +
        "The Log Viewer has a new time filter beside the subsystem and file pickers: show everything, " +
        "or just the last 15 minutes, hour or 24 hours, or a start and end time you pick " +
        "yourself. Useful when you know roughly " +
        "when something went wrong and do not want to scroll through everything around it.\n\n" +
        "An icon on every window\n" +
        "Settings, About, Status and the other dialogs now carry the qbPortWeaver icon, so they are " +
        "easy to pick out when you switch windows with Alt+Tab. Until now they appeared there with " +
        "no icon at all.\n\n" +
        "Stops repeating the same warning\n" +
        "A problem that stays until you fix it - a setting left blank, a library folder that is " +
        "offline - used to be logged again on every sync cycle, pushing the tray warning count up " +
        "and burying everything else. It is now reported once when it appears, again only if it " +
        "changes, and once more if it comes back after clearing.\n\n" +
        "New in 2.6.5\n\n" +
        "Spots client settings that undo your forwarded port\n" +
        "Some options in your client work against the port you are forwarding: a randomised listening " +
        "port, or the client doing its own router forwarding. qbPortWeaver already turns these off " +
        "whenever it sets the port, and now tells you if one has been switched back on, naming it as " +
        "your client labels it. Diagnostics reports it too. This matters most for Transmission and " +
        "Nicotine+, where such a setting shows no symptom at all until the client is next restarted - " +
        "so you are told about it rather than left to find it.\n\n" +
        "Tells you when your VPN does not come back\n" +
        "When qbPortWeaver restarts your VPN service to recover the connection, it now checks that the " +
        "service really did start again, instead of assuming it worked. If it did not, you get a clear " +
        "message rather than a quiet note saying it was restarted. Worth having if you use a killswitch: " +
        "a VPN service that fails to come back can leave you with no connection at all.\n\n" +
        "Calmer behaviour when your internet goes down\n" +
        "If the connection itself drops, restarting your VPN cannot bring it back, so qbPortWeaver no " +
        "longer keeps trying at full speed. It checks whether anything is reachable, then spaces its " +
        "attempts out to 5, 10 and then 15 minutes for as long as the outage lasts, and returns to " +
        "normal on its own once the connection is back. It never stops retrying entirely, so a VPN " +
        "that is genuinely stuck still gets restarted.\n\n" +
        "Finds your VPN provider for you\n" +
        "Settings can now detect which VPN provider is installed on your machine and select it, the " +
        "same way the Client row already fills itself in. Gateways that use NAT-PMP have nothing to " +
        "detect, so pick NAT-PMP yourself if that is what you use.\n\n" +
        "New in 2.6.4\n\n" +
        "Nicotine+ support\n" +
        "qbPortWeaver can now keep Nicotine+ (Soulseek) on your VPN's forwarded port, alongside " +
        "qBittorrent, Transmission and Deluge. Nicotine+ has no remote control of its own, so " +
        "Settings has an Install Plugin button that sets up a small bridge plugin for you - and " +
        "enables it too, if Nicotine+ is closed at the time. The port then changes while " +
        "Nicotine+ keeps running: no restart, no interrupted transfers.\n\n" +
        "Auto-Recovery settings on their own tab\n" +
        "The port-verification and auto-recovery options have moved to a dedicated Auto-Recovery tab " +
        "in Settings, so the General tab is less crowded and the recovery options are easier to find.\n\n" +
        "qBittorrent keeps listening after a VPN reconnect\n" +
        "qBittorrent remembers its network interface as an internal identifier, and when a VPN " +
        "recreates its adapter that identifier stops working while the adapter name still looks " +
        "right. qBittorrent then listens on nothing, and restarting it does not help. qbPortWeaver " +
        "now spots this and puts it right for you, restoring the adapter you selected. Diagnostics " +
        "reports it too, instead of passing every check while nothing is listening. You can turn the " +
        "fix off in Settings if you would rather just be warned about it.\n\n" +
        "Fewer pointless restarts\n" +
        "When restarting a disconnected client does not help, qbPortWeaver now stops after three " +
        "tries and explains why, rather than restarting it every cycle and interrupting your " +
        "transfers each time. It resumes on its own once the client reconnects.\n\n" +
        "Steadier port forwarding\n" +
        "Port mappings on NAT-PMP gateways now cover both TCP and UDP, so gateways that treat the two " +
        "separately forward everything your client needs. A port your VPN reports that cannot be used " +
        "is now ignored instead of being passed to your client, which previously could leave it on a " +
        "random port while everything still looked healthy. Auto-recovery also always restores your " +
        "network adapter now, even if it is interrupted part-way through cycling it.\n\n" +
        "Clearing statistics asks first\n" +
        "Clear Statistics on the Status window now confirms before it resets, the way Clear History " +
        "and Clear Logs already did. The counters run from when the app started, so on a machine " +
        "left running they can cover weeks, and there is no way to get them back.\n\n" +
        "Tidier settings storage\n" +
        "Every client's settings are now stored under the same names, so they are easier to compare " +
        "and any client added later stays consistent. Your existing settings move across on their " +
        "own the first time you run this version. Only worth knowing if you read qbPortWeaver's " +
        "settings from your own scripts.\n\n" +
        "New in 2.6.3\n\n" +
        "Pop-up messages match your theme\n" +
        "Confirmation and alert pop-ups now follow your chosen theme, so in dark mode they no " +
        "longer appear in bright white.\n\n" +
        "Waits for your VPN at startup\n" +
        "If the app starts before your VPN has finished connecting, it now waits quietly for a " +
        "short time instead of reporting the VPN as disconnected, and syncs your port as soon as " +
        "the connection is up. You can turn this off in Settings.\n\n" +
        "New in 2.6.2\n\n" +
        "Statistics on the Status panel\n" +
        "A new Statistics section on the Status window shows your current port, how many times " +
        "it changed today, and this session's sync and recovery counts - a quick read on whether " +
        "your setup is stable or churning. The Status window now also estimates when the next " +
        "sync is due, how long ago the last one ran, and when the port was last checked, updating " +
        "live, and adds a Pause/Resume button so you can hold and restart syncing without leaving " +
        "the window.\n\n" +
        "Test your auto-recovery\n" +
        "A new Test button next to the Auto-recovery settings runs the recovery action on " +
        "demand, so you can confirm the whole chain works - helper service, VPN restart, " +
        "client relaunch - before a real failure needs it.\n\n" +
        "Port history shows the cause\n" +
        "Port changes in the Status window's history now note what prompted them - a network " +
        "change or a recovery - so you can see at a glance why your port moved.\n\n" +
        "New in 2.6.1\n\n" +
        "Port history on the Status panel\n" +
        "The Status window now lists your recent port changes and recovery events with " +
        "timestamps, kept across restarts - see at a glance when your port last changed and why.\n\n" +
        "Built-in user guide\n" +
        "A new Help item in the tray menu opens the full user guide in its own window - browse " +
        "it by section from a contents list or search it with Ctrl+F. Setup instructions, feature " +
        "descriptions, and recommended configuration are available right in the app, no browser " +
        "or internet connection needed.\n\n" +
        "Media Manager layout\n" +
        "The Media Manager window is now organised into General and Folders tabs, so it fits " +
        "comfortably on smaller screens and higher display scaling.\n\n" +
        "Log viewer fixes\n" +
        "Filtering the log while the window is maximized no longer leaves entries misplaced or " +
        "hidden until you scroll. Switching between log files while a large one is still loading " +
        "no longer mixes or duplicates entries, and a rare crash while drag-selecting was fixed. " +
        "The log file list now refreshes each time you open it, so new backups appear without " +
        "reopening the viewer.\n\n" +
        "Confirmation before clearing\n" +
        "Clearing your logs or your port history now asks you to confirm first, so a stray click " +
        "cannot wipe them.\n\n" +
        "New in 2.6.0\n\n" +
        "One-click diagnostics\n" +
        "A new Run Diagnostics action - on the Status panel and the tray menu - checks your entire " +
        "port-sync setup in one pass and shows a pass, warning, or fail result for each step: VPN " +
        "connected and forwarding a port, client running and reachable, ports in sync, client bound to " +
        "the VPN adapter, and the port reachable from the Internet. Each result includes a short hint on " +
        "how to fix it, a Re-run button refreshes the report, and Copy Report puts it on your clipboard " +
        "for a support request. It is read-only - it never changes your port or restarts anything.\n\n" +
        "In-app update\n" +
        "When a new version is available, the update window can now download and install it for you. " +
        "Click Download & Install and qbPortWeaver fetches the installer and runs it; the update " +
        "relaunches the app when it finishes. The release notes stay one click away, and it falls back " +
        "to the download page if anything goes wrong.\n\n" +
        "Better Transmission support\n" +
        "The port reachability check - port verification, the Status panel's Test Port, and diagnostics - " +
        "now works correctly with recent Transmission versions, which had changed how their built-in port " +
        "test works.\n\n" +
        "Consistent theming across every window\n" +
        "Every window - Settings, Status, Diagnostics, the log viewer, Media Manager, and the tray menu - now " +
        "follows your color theme (System, Dark, or Light) uniformly, using the native Windows colors so text " +
        "and surfaces stay legible in both light and dark mode.\n\n" +
        "A faster log viewer\n" +
        "The log viewer now handles very large logs effortlessly: switching level and subsystem filters " +
        "applies instantly, scrolling and resizing stay smooth, and memory usage stays low even when the " +
        "viewer is left open for days. Selection now works per line - click or drag to select entries and " +
        "copy them.\n\n" +
        "New in 2.5.8\n\n" +
        "Test your port on demand\n" +
        "The Status panel now has a Test Port button that checks whether your listening port is reachable " +
        "from the Internet right then, without waiting for the next scheduled check. The result - open, " +
        "closed, or could not determine - appears next to Reachable.\n\n" +
        "Detect your client\n" +
        "The Settings window can now find your client for you. Click Detect on the General tab and " +
        "qbPortWeaver selects whichever supported client (qBittorrent, Transmission, or Deluge) is running " +
        "or installed and fills in its process and executable details. If more than one is found, it asks " +
        "you to choose. Review the connection settings, use Test, then Save.\n\n" +
        "Support for Proton's new protocols\n" +
        "ProtonVPN 5.1.5 adds the Proton Protocols (Proton WireGuard and Proton Stealth) that " +
        "name their tunnel adapter differently than the earlier protocols. qbPortWeaver now detects them " +
        "automatically, in both log-file and NAT-PMP modes. After switching to one of these protocols, " +
        "reselect the active adapter wherever you have pinned it - the NAT-PMP Adapter setting and your " +
        "client's network interface binding.\n\n" +
        "New in 2.5.7\n\n" +
        "Status panel\n" +
        "A new Status window shows the live state of your port sync at a glance: your VPN provider and " +
        "whether it is connected, the forwarded port, your client and its listening port (with an in-sync " +
        "indicator), whether the port is reachable, and the time and result of the last sync. Colors flag " +
        "anything out of sync, closed, or in error, and a Sync Now button runs an immediate cycle. Open it " +
        "from the tray menu (Show Status), or by double-clicking the tray icon. Double-clicking now opens " +
        "the Status panel instead of the log viewer; the log viewer is still available from Show Logs.\n\n" +
        "Sync on network change\n" +
        "qbPortWeaver can now run a sync the moment a network or VPN connection change is detected, " +
        "so your client follows a VPN reconnect within seconds instead of waiting for the next interval. " +
        "Rapid changes are grouped into a single sync, and pausing still suppresses it. " +
        "Enabled by default - turn it off under Settings → General.\n\n" +
        "Smarter auto-recovery\n" +
        "Auto-recovery now waits until sync failures have persisted, not just counted up, before " +
        "restarting your VPN. A brief network blip - like a router reboot that triggers several quick " +
        "re-syncs - no longer force-restarts the VPN service when it would have reconnected on its own.\n\n" +
        "New in 2.5.6\n\n" +
        "Port verification\n" +
        "After each sync, qbPortWeaver can now check that your port is actually reachable from the Internet, " +
        "not just configured. If the port stays closed, a warning appears in the log and as a tray notification. " +
        "Optionally, auto-recovery can run automatically after a configurable number of closed checks " +
        "(a VPN service restart, or adapter cycle for NAT-PMP gateways) - see Settings → General. " +
        "Verification is enabled by default: Transmission and Deluge use their " +
        "built-in online port checkers, while qBittorrent infers reachability from incoming connections " +
        "(an idle client may report closed).\n\n" +
        "Pause and resume syncing\n" +
        "A new Pause Syncing item in the tray menu temporarily stops sync cycles, including media imports, " +
        "without changing any settings. While paused, the tray icon shows a gray dot and Sync Port Now still runs a single cycle on demand. " +
        "Syncing always resumes when the application restarts.\n\n" +
        "Tabbed Settings\n" +
        "The Settings window is now organised into General, Client and Extra tabs, " +
        "so it fits comfortably on smaller screens.\n\n" +
        "Accurate update check results\n" +
        "If the update check cannot reach GitHub (for example when you are offline), it now tells you " +
        "it could not check instead of reporting that you are up to date.\n\n" +
        "Better guidance when a client does not start\n" +
        "If the client launches but runs under a different process name than the one configured, " +
        "the log now points you directly at the Process name field in Settings instead of showing " +
        "a generic start failure.\n\n" +
        "Consistent Transmission credential errors\n" +
        "A wrong Transmission username or password is now reported with the same clear message " +
        "on every operation.\n\n" +
        "More precise log filtering\n" +
        "Filtering the log viewer by subsystem now matches only the subsystem column, so unrelated " +
        "lines that merely mention a subsystem name in their text no longer appear.\n\n" +
        "New in 2.5.5\n\n" +
        "Test connection from Settings\n" +
        "Each client section in Settings now has a Test button next to the URL. " +
        "Click it to check the connection to qBittorrent, Transmission, or Deluge using the values you have entered, " +
        "without saving first. A message confirms success and shows the current listening port, " +
        "or points you to the log if it does not connect.\n\n" +
        "Check for updates on demand\n" +
        "A new Check for Updates item in the tray menu lets you check for a newer version right away " +
        "instead of waiting for the periodic check. You always get a result, even when you are already up to date.\n\n" +
        "Layered TV libraries\n" +
        "The Media Manager now recognises TV episodes organised in season subfolders with numbered " +
        "filenames (Show Name/Season N/01-Title.mp4) in addition to the existing SxxExx naming pattern. " +
        "The show name comes from the parent folder, the season from the season subfolder, and the episode " +
        "number from the filename prefix. English, French, Spanish and Italian season indicators are recognised.\n\n" +
        "More resilient media import\n" +
        "When a source or library folder is on a network share that is temporarily offline (for example a NAS " +
        "that is rebooting), the Media Manager now detects it quickly and skips that import cycle instead of " +
        "stalling, then resumes automatically once the share is reachable again.\n\n" +
        "Stable log viewer memory\n" +
        "Keeping the log viewer open during a long debugging session used to cause memory usage to grow over time. " +
        "The viewer now keeps a steady footprint regardless of how long it stays open.\n\n" +
        "New in 2.5.4\n\n" +
        "Less intrusive update notifications\n" +
        "The 12-hour background update check no longer interrupts you with a form. " +
        "When a new version is found, an Update available item appears at the top of the tray menu " +
        "and a one-shot tray notification is shown. Click the menu item to open the update form. " +
        "A new setting under Settings → General lets you turn off the update form at startup; " +
        "the tray indicators still appear when an update is available.\n\n" +
        "Lower log viewer memory usage\n" +
        "Opening the log viewer used to leave a noticeable memory footprint after closing it. " +
        "The viewer now releases its content promptly on close so the application returns to its baseline memory usage.\n\n" +
        "New in 2.5.3\n\n" +
        "Log alert notifications\n" +
        "When a warning or error is written to the log, a tray balloon tip appears once to get your attention. " +
        "Clicking the balloon opens the log viewer at the most recent warning or error. " +
        "The Show Logs menu item shows a running count (e.g. Show Logs (2 warnings, 1 error)), and " +
        "hovering over the tray icon shows the same count in plain text (e.g. 2 Warnings, 1 Error). " +
        "Alerts clear automatically when you open the log viewer or clear the logs.\n\n" +
        "Log viewer - issue navigation\n" +
        "Two new buttons in the log viewer let you step directly between warnings and errors " +
        "without affecting your current search. Use Prev Issue / Next Issue to jump through " +
        "problems one at a time.\n\n" +
        "Log viewer - previous log files\n" +
        "A new dropdown in the log viewer lets you browse rotated backup files without leaving the viewer. " +
        "Select Current for the live log or Backup 1-4 for older rotated files.\n\n" +
        "More log history\n" +
        "The number of retained log files has been increased from 3 to 5, and the per-file size limit raised from 5 MB to 20 MB (100 MB total). " +
        "This keeps significantly more history available in the log viewer, especially useful when reviewing warnings and errors over longer periods.\n\n" +
        "New in 2.5.2\n\n" +
        "qBittorrent 5.2.0 compatibility\n" +
        "Authentication now works correctly with qBittorrent 5.2.0, which changed its Web API login response format. " +
        "No configuration changes are required.\n\n" +
        "Port update notification\n" +
        "A tray balloon tip now appears whenever the client's listening port is successfully updated to a new value. " +
        "Enabled by default - toggle it under Settings → General.\n\n" +
        "Media Manager - improved startup reliability\n" +
        "If library folders are temporarily unreachable at startup (for example, a NAS that powers on after the PC), " +
        "the library index is now retried each cycle until the folders become accessible, " +
        "preventing stale results from being carried over.\n\n" +
        "New in 2.5.0\n\n" +
        "Transmission and Deluge support\n" +
        "Automatic port sync for Transmission (RPC) and Deluge (Web JSON-RPC). " +
        "Transmission auto-detects service mode vs Qt desktop client. Configure each client via Settings.\n\n" +
        "Media Manager - TMDB detail panel\n" +
        "Selecting a result row now shows the matched title, poster thumbnail, vote count, and overview.\n\n" +
        "New in 2.4.1\n\n" +
        "VPN Auto-Recovery\n" +
        "After a configurable number of failed sync cycles, automatically restarts the VPN service and client " +
        "(ProtonVPN or PIA) or cycles the network adapter (NAT-PMP). Configure the failure threshold in Settings.\n\n" +
        "Media Manager\n" +
        "Automatically organizes media files into library folders on each sync cycle using TMDB for naming. " +
        "Supports movies and TV shows, with hardlink, copy, or move.\n\n" +
        "Log Viewer\n" +
        "Color-coded live log with level and subsystem filters, search with match highlighting, and theme support.\n\n" +
        "New in 2.4.0\n\n" +
        "NAT-PMP support\n" +
        "Port sync with any NAT-PMP capable VPN gateway or router - no ProtonVPN or PIA account required.\n\n" +
        "New in 2.3.0\n\n" +
        "Restart on disconnect\n" +
        "Optionally restarts qBittorrent when its connection status changes to disconnected. Requires the Executable and Process name to be configured in Settings.\n\n" +
        "New in 2.0.0\n\n" +
        "Tray status indicator\n" +
        "The tray icon shows a colored dot after each sync cycle: green (ports aligned), orange (VPN not connected), red (error), or no dot (port sync disabled). Hover to see the current port and status.\n\n" +
        "Settings dialog\n" +
        "All configuration options moved into a dedicated Settings form (tray menu → Settings), replacing the previous Notepad shortcut. Settings are stored in the Windows Registry with passwords encrypted via Windows DPAPI.\n\n" +
        "VPN interface mismatch warning\n" +
        "Shows a tray warning if qBittorrent's network interface does not match the configured VPN, or if bound to all interfaces (potential traffic leak).\n\n" +
        "New in 1.7.0\n\n" +
        "Last-run status file\n" +
        "Writes a JSON status file after each sync cycle, exposing VPN port, client port, timestamps, and status for external scripts or monitoring.\n\n" +
        "Clear Logs\n" +
        "New tray menu option to delete all log files and start fresh.\n\n" +
        "New in 1.6.0\n\n" +
        "Private Internet Access (PIA) support\n" +
        "Added PIA as a supported VPN provider alongside ProtonVPN, via the piactl CLI.\n\n" +
        "Default port fallback\n" +
        "Optionally sets the client's listening port to a configured default when the VPN is not connected.\n\n" +
        "New in 1.5.0\n\n" +
        "Automatic update checker\n" +
        "Checks GitHub for new releases on startup and every 12 hours, and offers to open the download page.\n\n" +
        "New in 1.4.0\n\n" +
        "Force-start\n" +
        "Optionally launches qBittorrent automatically if it is not running during a sync cycle.\n\n" +
        "New in 1.3.0\n\n" +
        "Post-update command\n" +
        "Optionally runs a custom script or command after a successful port update.\n\n" +
        "v1.0.0 - Initial release\n" +
        "Automatic ProtonVPN port sync for qBittorrent.";

    public WhatsNewForm()
    {
        InitializeComponent();
        // Catches a forgotten release-notes update at development time: the title below is
        // derived from the assembly version, but ReleaseFeaturesText is a hardcoded constant,
        // so nothing else forces the two to agree. Debug builds only - no release impact.
        System.Diagnostics.Debug.Assert(
            ReleaseFeaturesText.Contains($"New in {AppConstants.AppVersion}", StringComparison.Ordinal),
            $"WhatsNewForm: ReleaseFeaturesText has no 'New in {AppConstants.AppVersion}' section - update it for this release");
        lblTitle.Text = $"What's New in {AppConstants.AppVersion}";
        lnkCommunity.Text = CommunityText;
        // rtbFeatures content is rendered with a visual hierarchy in OnLoad (RenderFeatures),
        // once the theme-aware font and colour are known.
        Text = $"{AppIdentity.AppName} | What's New";

        // Set the link region to cover only "star it on GitHub" within the full sentence.
        // Debug.Assert catches a mismatch between linkText and CommunityText at development
        // time; without it, IndexOf returning -1 would silently make the entire label a link.
        const string linkText = "star it on GitHub";
        int linkStart = CommunityText.IndexOf(linkText, StringComparison.Ordinal);
        System.Diagnostics.Debug.Assert(linkStart >= 0, $"WhatsNewForm: link text '{linkText}' not found in CommunityText");
        if (linkStart >= 0) // NOSONAR S2589 - defensive runtime fallback; Debug.Assert only fires in dev builds
            lnkCommunity.LinkArea = new(linkStart, linkText.Length);
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        rtbFeatures.Font = Font;
        rtbFeatures.ForeColor = SystemColors.ControlText; // match the group box (mode-aware, blends in)
        if (ThemeColors.IsDarkModeEnabled())
            lnkCommunity.LinkColor = ThemeColors.LinkDark;
        RenderFeatures();
        // The first tab stop is a link, and a focused LinkLabel takes Enter, which would open the browser
        // instead of pressing Close. Focusing it keeps the tab order as laid out.
        ActiveControl = btnClose;
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        // Shown non-modally on first run by the tray-only app (no foreground window), so it can open
        // behind whatever launched us (e.g. the installer). If the user never sees it they never
        // dismiss it, and the "last seen version" is never recorded - so it keeps reappearing.
        UiHelpers.BringFormToFront(this);
    }

    // Renders ReleaseFeaturesText into the RichTextBox with a visual hierarchy instead of flat text:
    // version dividers ("New in X.Y.Z", "Previously released") in bold and slightly larger, each
    // feature's title line in bold, and body paragraphs in the normal font. ReleaseFeaturesText stays
    // the single editable content source - this method only applies presentation, so the content is
    // reproduced verbatim (blocks split on the blank-line separator, then re-joined with one).
    private void RenderFeatures()
    {
        Color textColor = rtbFeatures.ForeColor;
        Font baseFont = rtbFeatures.Font;
        using var versionFont = new Font(baseFont.FontFamily, baseFont.Size + 1.5f, FontStyle.Bold);
        using var titleFont = new Font(baseFont, FontStyle.Bold);

        rtbFeatures.Clear();
        bool first = true;
        foreach (var block in ReleaseFeaturesText.Split("\n\n", StringSplitOptions.None))
        {
            if (block.Length == 0) continue;
            if (!first) rtbFeatures.AppendText("\n\n");
            first = false;

            int firstBreak = block.IndexOf('\n');
            string headerLine = firstBreak < 0 ? block : block[..firstBreak];
            string body = firstBreak < 0 ? string.Empty : block[(firstBreak + 1)..];

            rtbFeatures.SelectionColor = textColor;
            rtbFeatures.SelectionFont = IsVersionDivider(headerLine) ? versionFont : titleFont;
            rtbFeatures.AppendText(headerLine);

            if (body.Length > 0)
            {
                rtbFeatures.SelectionFont = baseFont;
                rtbFeatures.AppendText("\n" + body);
            }
        }

        // Reset to the top so the dialog opens showing the newest release, not scrolled to the end.
        rtbFeatures.Select(0, 0);
        rtbFeatures.ScrollToCaret();
    }

    // True for the section dividers that should stand out the most: the per-version headers
    // ("New in X.Y.Z") and the "Previously released" break. Everything else (feature titles)
    // gets the lighter bold style.
    private static bool IsVersionDivider(string headerLine) =>
        headerLine.StartsWith("New in ", StringComparison.Ordinal) ||
        headerLine.StartsWith("v1.0.0", StringComparison.Ordinal) || // the lone initial-release header uses the vX.Y.Z form
        headerLine == "Previously released";

    private void btnClose_Click(object? sender, EventArgs e) => Close(); // NOSONAR S2325 - Close() is an instance method, handler cannot be static

    private static void lnkCommunity_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e) =>
        UiHelpers.OpenUrl(AppConstants.GitHubRepoUrl);
}

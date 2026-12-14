# Changelog

## 1.4.3

- Save current settings even if the downgrade backup cannot be updated. WaveWheels shows a separate warning for the backup failure.
- Leave the previous downgrade backup intact when the main settings save fails.
- Added regression coverage for failed writes and downgrade recovery after the backup becomes writable again.

## 1.4.0-beta.5

- Redesigned the Wheels home screen with a compact, color-coded layout list and a larger selected-wheel editor.
- Color presets, valid hex values, and picker changes now apply immediately. Presets also update the custom swatch and hex field.
- Removed redundant helper messages from Wheels, Profiles, Updates, Connection, and Report a problem.

## 1.4.0-beta.4

- Redesigned Appearance into Wheel, Motion, Effects, and Colors tabs with a persistent preview.
- Version history is now shown only on the Beta update channel.
- Slightly thickened the wheel volume bar.
- Updated Windows shortcuts, live window icon responses, and repository images to use the redesigned icon.

## 1.4.0-beta.3

- Redesigned the WaveWheels icon with a symmetrical opening at the bottom.
- The volume arc now starts at the lower left and ends at the lower right. Enable **Legacy wheel style** under **Appearance → Wheel style and size** to restore the original arc.
- WaveWheels now supplies its 256 × 256 icon when Windows apps request the running window's large icon.

## 1.4.0-beta.2

- Kept the overlay on its own display during opening and closing, including when monitors share an edge.
- Added **Wheel stretch intensity** under **Appearance → Animations**. Set it to 0% to turn stretch off, 100% for the default, or up to 200% for stronger feedback.
- Added sharp icon sizes up to 256 × 256 for docks and large shortcuts.

## 1.4.0-beta.1

- Pause and resume screen-edge activation from the tray. Show wheels still opens the overlay manually.
- Wheels stretch slightly in the direction of volume changes, with stronger feedback during faster adjustments.
- Upgraded to .NET 11. The Windows installer bundles the runtime.

## 1.3.3

- Scroll steps stay aligned after hitting 100% or a custom volume limit. With a 3% step, scrolling down from 100% gives 99%, 96%, and 93%.
- Wheel hide delay now lives under **Settings → Controls → Overlay timing**.
- The **Appearance** section on the Wheels page starts collapsed when you open configuration.
- **Remove profile** is now beside **Duplicate layout**.
- Duplicating a profile copies all its saved settings, including app switching rules and per-wheel click actions. Copies can be edited independently.

## 1.3.3-beta.2

- Moved **Remove profile** next to **Duplicate layout**.
- Duplicated layouts now include every saved profile setting, including automatic switching rules and per-wheel click actions. Each copy can be edited independently.

## 1.3.3-beta.1

- Fixed volume scroll steps drifting after hitting 100% or a wheel's volume limit. With a 3% step, scrolling down from 100% now gives 99%, 96%, then 93%.
- Moved Wheel hide delay to Overlay timing under Settings → Controls.
- The Appearance section on the Wheels page now starts collapsed.

## 1.3.2

- Redesigned Profiles with clearer sections for layouts, automatic switching, and import/export, plus improved spacing and direct profile actions.
- Moved wheel size, animations, Shift dots, and output-mute indicators into Appearance. Updated search and Restore defaults to match.
- Fixed the white strip in context menus.
- Release notes now have a styled View/Hide button and only occupy space when open. Added View on GitHub beside it.
- Unified stable and beta install controls with consistent wording, styling, and placement.
- Improved installer upgrades by waiting for app files to be released before replacing them.

## 1.3.2-beta.3

- Unified stable and beta installation into one Download and install action with consistent placement and styling.
- Matched version-history install labels and placed the beta install action first.
- Added regression coverage for channel switching and the shared install action.

## 1.3.2-beta.2

- Moved wheel size, animation controls, Shift dots, and output-mute indicators to Appearance; updated search and page-scoped resets.
- Redesigned Profiles with separate layout, automatic-switching, and transfer sections, direct actions, and consistent padding.
- Removed the native context-menu gutter responsible for the white strip.

## 1.3.2-beta.1

- Wait for app files to be released during graceful installer upgrades.

- Styled the release notes button and made it toggle the notes section with View/Hide labels. Closed notes no longer occupy space.
- Added View on GitHub beside the release notes button.

## 1.3.1

- Added customizable left- and right-click actions for whole-channel mute, output-specific mute, volume presets, or no action.
- Fixed Wave Link 3 per-output commands and output selection persistence.
- Added live L/R output-mute indicators with a setting to hide them.

## 1.3.1-beta.4

- Show live L/R output-mute indicators on wheels with a Mute output click action. Indicators distinguish muted, unmuted, and unavailable outputs.
- Added Show output mute indicators under Settings > Controls > Mute behavior, enabled by default and included in Restore defaults.

## 1.3.1-beta.3

- Correct Wave Link 3 per-output command identifiers to match the live service, fixing rejected output mute and volume commands.
- Make the protocol simulator reject the incorrect identifier format so tests cover this failure.

## 1.3.1-beta.2

- Save click-action output selections immediately for mouse and keyboard input.
- Initialize an empty mute-output target from the wheel’s selected mix or first available output, including older saved click actions.
- Preserve click-output selections during mixer refreshes.

## 1.3.1-beta.1

- Added separate per-wheel left- and right-click action sections, with whole-channel mute, output-specific mute, volume presets, and no-action options.
- Default left-click mutes the entire channel; right-click defaults to no action.
- Preserve click actions through saves, profile copies, and profile export/import. Volume presets respect configured limits.

## 1.3.0

- Promoted settings search, in-app release notes, and reviewed GitHub problem reports to stable.

## 1.3.0-beta.1

- Search settings by name or keyword with Ctrl+K, with direct navigation to the matching control.
- Read release notes inside Updates, including notes for selected archived beta builds.
- Prepare an editable problem report with app and connection details, then open a GitHub draft or copy the report. Reports are reviewed before submission.

## 1.2.2

- Enable Shift increment dots by default for new installations and settings that omit the option. Existing saved choices are preserved.
- Use the in-app animation controls consistently for wheels, overlay transitions, pages, and buttons. Windows animation effects no longer silently override enabled app animations.
- Preserve performance mode, individual animation switches, and the main animation toggle as ways to disable motion.

## 1.2.1

- Promoted the 1.2.1 beta improvements to stable, including wheel deletion undo, update recovery, window placement, and explicit color application.
- Beta version labels now use a readable format such as 1.2.1 Beta 5 in the app, update history, and notifications.
- Simplified update status text and the Wave Wheels window title.

## 1.2.1-beta.5

- Simplified stable-channel status text and kept the older-beta warning limited to installed stable builds.
- Renamed the configuration window to Wave Wheels, without version or configuration suffixes.

## 1.2.1-beta.4

- Show the latest beta in the normal Updates panel instead of a separate section.
- Display a small warning when the latest beta is older than the installed stable build.
- Allow intentional older-beta installs while preventing automatic downgrades.

## 0.10.0-beta.1

- Added a live Effects editor for bloom, spark density/speed, mute shake/timing, and wheel/muted colors. Original visuals remain the defaults.
- Added opt-in global shortcuts for showing wheels, channel volume/mute, and profile cycling, with validation, conflict recovery, and blacklist support.
- Added page-scoped Restore defaults actions, preserving unrelated settings and wheel bindings.
- Added persistence, rendering, reset isolation, shortcut dispatch/conflict/cleanup, and disposable-runner native registration checks.

## 0.9.1

- Stronger, slower mute shake and an oversized slash that eases to its endpoint, holds for half a second, then fades.
- Render sparks beneath the bar and glow, and keep the label background behind the bar. Hover outlines wrap the unified wheel-and-label silhouette.
- Sparks continue spawning along the remaining bar for 300 ms after leaving maximum; every particle slows near the end of its own lifespan.

## 0.9.1-beta.2

- Removed label-join overlap by painting the surface once and keeping rim effects out of the label area.
- Sparks decelerate during natural fade-out and the fade triggered by lowering volume from maximum.
- Mute hover bloom follows the speaker glyph instead of a central radial glow or dark disc.
- Darker, more saturated red muted surfaces, plus a brief shake and red slash on mute; reduced motion is respected.

## 0.9.1-beta.1

- Added text-sized wheel labels joined flush with the top of the wheel, with matching muted backgrounds.
- Raised mute buttons, removed their outlines, added hover glow, and applied dark reddish muted colors to buttons and wheel surfaces.
- Removed Live/Muted status text below wheel labels.
- Stabilized hover scaling during transient pointer exits and rapid volume changes.
- Stop new spark emission immediately below maximum and fade existing effects over 160 ms.

## 0.9.0

- Promoted the beta update channels, stable rollback, and revised wheel effects to stable.
- Preview wheels now toggles a persistent preview, with an active button state and Stop preview label.
- Added a saved distance-from-screen-edge slider in Placement, defaulting to 32 px instead of the previous 48 px inset.

## 0.9.0-beta.3

- Increased maximum-volume bursts to 180 smaller, faster sparks.
- Rounded both bar stroke layers so the outline wraps around the endpoints.
- Trigger glow and sparks immediately when actual volume reaches 100%, independently of the bar animation.

## 0.9.0-beta.2

- Added an explicit return to the latest stable release from a newer beta, retaining settings and switching future checks to Stable.
- Increased spark speed, kept particles in the wheel accent color, softened bloom, and added transparent drawing space around the overlay.

## 0.9.0-beta.1

- Refined maximum-volume feedback into randomized streaks along the filled arc, moving along the local clockwise tangent, with brighter glow lingering for 1.8 seconds.
- Added a saved Stable/Beta update channel. Beta includes published GitHub prereleases and prerelease version tags; drafts are excluded.
- Compare beta identifiers numerically, notify only about newer versions, and allow stable releases to supersede their betas.
- Added a beta archive with explicit installation of older builds, release-page fallbacks, and the existing installer checksum verification and cancellation flow.
- Discover up to 500 recent GitHub releases. Beta builds should use a version such as `0.9.0-beta.1` in the project, matching release tag and Setup asset filename, so the installed build retains its beta identity.

## 0.8.1

- Persist Windows monitor hardware-interface identities instead of unstable DISPLAYn numbering, with legacy selection migration.
- Keep disconnected or ambiguous saved displays, retry migration on reconnect, and retain All displays behavior.
- Cache identity matching outside the scroll hook and keep placement choices synchronized during enumeration changes.
- Added monitor migration, renumbering, reconnect, native capture, and placement-control regression tests. Physical reboot/unplug testing remains manual.

## 0.8.0

- Added a saved app blacklist in Settings, with executable-name add/browse/remove controls and a global toggle. Empty or disabled lists have no effect.
- Focused blacklisted executables hide the overlay and suppress all volume/mute/preview paths. Exact local matching shares foreground discovery with automatic profiles; window titles are never used.
- Added a skippable two-page first-install intro in Setup, explaining edge activation, the opening-scroll pause, volume/mute controls, tray behavior, initial bindings, and main configuration settings.
- Existing installations, saved settings, in-app upgrades, and silent installs bypass the intro. Onboarding never changes saved preferences.
- Added disposable Windows runner checks for the real intro pages, Next/Skip behavior, cancellation before installation, and upgrade bypass.

## 0.7.0

- Added quick per-digit rolling transitions. Changed digits follow scroll direction together, while unchanged digits stay stationary.
- Added a restrained maximum-volume effect: sparks finish in about 550 ms and glow fades over one second, triggered once when the animated ring visibly reaches its end stop.
- Added Shift snapping with a 180 ms cooldown and a separate persisted increment setting, default 20% and adjustable from 5–50%.
- Added an optional Shift-dot toggle, hidden by default. Enabled dots follow snap positions without percentage labels.
- Normal scrolling accumulates fractional notches into configured steps and consumes clamped state at 0%, 100%, and custom volume limits.
- Fixed initial and refreshed input-channel/mix selection in configuration. Unbound wheels now have an explicit None option.
- Added focused animation, glyph, Shift, boundary, channel-editor, and persistence regressions. UI test startup is isolated from the real tray/mixer/input lifecycle.

## 0.6.1

- The entire noninteractive configuration header now supports dragging, including empty space, title text, and the connection badge.
- Caption buttons, interactive header descendants, navigation, and content controls retain their normal input. Double-click still maximizes/restores the window.
- Added compiled WPF hit-test and drag-dispatch regressions across the header, interactive templates/content, and body exclusion.

## 0.6.0

- Added Download and install on the Updates page, with progress, cancellation, retry, and the existing release-page fallback.
- Accepts only the official versioned Windows installer from this repository, with a bounded download and SHA-256 verification before launch.
- Saves pending settings before handing off to Setup. Download, verification, or launch failures keep the current app running.
- In-app upgrades reopen configuration automatically and retain the installation location, settings, and startup preference. Older versions need a one-time Setup upgrade to gain the button.
- Added updater download/lifecycle regressions and clean-runner upgrade/reopen checks.

## 0.5.0

- Added opt-in automatic profiles based on the focused application's executable, with manual override and fallback behavior.
- Added scroll step, acceleration, and overlay hide-delay controls in Settings.
- Added per-wheel maximum volume limits, including consistent limits for duplicate channel/mix targets.
- Added current-profile and all-profile export, plus validated additive import with independent identities and unique names.
- Added regression checks for foreground rules, scroll accumulation, volume limits, import validation, settings persistence, and compiled UI controls.

## 0.4.0

- Edge activation consumes scroll events, including the physical outermost pixels outside the desktop work area. Cached monitor geometry keeps Windows calls off the low-level hook thread.
- Edge scrolling only reveals or keeps the overlay open; it never changes the last hovered wheel. Only actual wheel bounds select a volume target.
- Added independent wheel profiles with create, duplicate, rename, remove, and quick tray switching. Existing settings migrate into Default.
- Added four-edge and monitor selection, position along the edge, spacing controls, and matching slide/scale direction.
- Added optional GitHub update notifications, manual checking, and trusted release links. No automatic downloads or installation.
- Added regression checks for edge event suppression, profile migration/identity, placement, all-edge motion, and stable update parsing.
## 0.3.1 — first public release

- Per-user Windows installer with bundled runtime, Start menu/configuration shortcuts, graceful upgrades, and an uninstaller that retains preferences.
- Native Windows tray app with optional sign-in startup and a separate configuration studio.
- 1–12 customizable wheels with persistent ordering, names, colors, channel/mix bindings, volume, and mute controls.
- Wave Link 3 and legacy protocol discovery, live updates, and automatic reconnection.
- Transparent overlay with slide-and-grow entrance and slide-and-shrink exit.
- Settings tab with 50–180% wheel sizing and an animation toggle.
- Opening scroll reveals the wheels without changing any volume. A 250 ms quiet gap enables subsequent adjustments.
- Wheel hover tooltips removed.
- Windows build scripts and regression tests for input routing, WPF controls, animation, settings, and both mixer protocols.

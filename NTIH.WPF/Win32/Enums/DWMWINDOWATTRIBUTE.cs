using System;
using System.Collections.Generic;
using System.Text;

namespace NTIH.WPF.Win32.Enums
{
    public enum DWMWINDOWATTRIBUTE
    {
        /// <summary>
        /// [get] Is non-client rendering enabled/disabled
        /// </summary>
        NCRENDERING_ENABLED = 1,
        /// <summary>
        /// [set] DWMNCRENDERINGPOLICY - Non-client rendering policy
        /// </summary>
        NCRENDERING_POLICY,
        /// <summary>
        /// [set] Potentially enable/forcibly disable transitions
        /// </summary>
        TRANSITIONS_FORCEDISABLED,
        /// <summary>
        /// [set] Allow contents rendered in the non-client area to be visible on the DWM-drawn frame.
        /// </summary>
        ALLOW_NCPAINT,
        /// <summary>
        /// [get] Bounds of the caption button area in window-relative space.
        /// </summary>
        CAPTION_BUTTON_BOUNDS,
        /// <summary>
        /// [set] Is non-client content RTL mirrored
        /// </summary>
        NONCLIENT_RTL_LAYOUT,
        /// <summary>
        /// [set] Force this window to display iconic thumbnails.
        /// </summary>
        FORCE_ICONIC_REPRESENTATION,
        /// <summary>
        /// [set] Designates how Flip3D will treat the window.
        /// </summary>
        FLIP3D_POLICY,
        /// <summary>
        /// [get] Gets the extended frame bounds rectangle in screen space
        /// </summary>
        EXTENDED_FRAME_BOUNDS,
        /// <summary>
        /// [set] Indicates an available bitmap when there is no better thumbnail representation.
        /// </summary>
        HAS_ICONIC_BITMAP,
        /// <summary>
        /// [set] Don't invoke Peek on the window.
        /// </summary>
        DISALLOW_PEEK,
        /// <summary>
        /// [set] LivePreview exclusion information
        /// </summary>
        EXCLUDED_FROM_PEEK,
        /// <summary>
        /// [set] Cloak or uncloak the window
        /// </summary>
        CLOAK,
        /// <summary>
        /// [get] Gets the cloaked state of the window
        /// </summary>
        CLOAKED,
        /// <summary>
        /// [set] BOOL, Force this window to freeze the thumbnail without live update
        /// </summary>
        FREEZE_REPRESENTATION,
        /// <summary>
        /// [set] BOOL, Updates the window only when desktop composition runs for other reasons
        /// </summary>
        PASSIVE_UPDATE_MODE,
        /// <summary>
        /// [set] BOOL, Allows the use of host backdrop brushes for the window.
        /// </summary>
        USE_HOSTBACKDROPBRUSH,
        /// <summary>
        /// [set] BOOL, Allows a window to either use the accent color, or dark, according to the user Color Mode preferences.
        /// </summary>
        USE_IMMERSIVE_DARK_MODE = 20,
        /// <summary>
        /// [set] WINDOW_CORNER_PREFERENCE, Controls the policy that rounds top-level window corners
        /// </summary>
        WINDOW_CORNER_PREFERENCE = 33,
        /// <summary>
        /// [set] COLORREF, The color of the thin border around a top-level window
        /// </summary>
        BORDER_COLOR,
        /// <summary>
        /// [set] COLORREF, The color of the caption
        /// </summary>
        CAPTION_COLOR,
        /// <summary>
        /// [set] COLORREF, The color of the caption text
        /// </summary>
        TEXT_COLOR,
        /// <summary>
        /// [get] UINT, width of the visible border around a thick frame window
        /// </summary>
        VISIBLE_FRAME_BORDER_THICKNESS,
        /// <summary>
        /// [get, set] SYSTEMBACKDROP_TYPE, Controls the system-drawn backdrop material of a window, including behind the non-client area.
        /// </summary>
        SYSTEMBACKDROP_TYPE,
        LAST
    };
}

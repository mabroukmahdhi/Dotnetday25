// ---------------------------------------------------------------
// Copyright (c) Mabrouk Mahdhi. All rights reserved.
// Made with love for .NET Day Switzerland 2025.
// ---------------------------------------------------------------

using SharpStyles.Models;
using SharpStyles.Models.Attributes;

namespace DotnetDay.Models.Components.Headers
{
    public class HeaderComponentStyle : SharpStyle
    {
        [CssClass(Selector = ".hd-root")]
        public SharpStyle RootDivision { get; set; }

        [CssClass(Selector = ".hd-left .hd-title")]
        public SharpStyle Title { get; set; }

        [CssClass(Selector = ".hd-left .hd-sub")]
        public SharpStyle Subtitle { get; set; }

        [CssClass(Selector = ".hd-right")]
        public SharpStyle RightDivision { get; set; }

        [CssClass(Selector = ".hd-bell")]
        public SharpStyle Bell { get; set; }

        [CssClass(Selector = ".hd-bell:hover")]
        public SharpStyle BellHover { get; set; }

        [CssClass(Selector = ".hd-bell:active")]
        public SharpStyle BellActive { get; set; }

        [CssClass(Selector = ".hd-bell i")]
        public SharpStyle BellIcon { get; set; }

        [CssClass(Selector = ".hd-dot")]
        public SharpStyle Dot { get; set; }

        [CssClass(Selector = ".hd-user")]
        public SharpStyle User { get; set; }

        [CssClass(Selector = ".hd-avatar")]
        public SharpStyle UserAvatar { get; set; }

        [CssClass(Selector = ".hd-user-text")]
        public SharpStyle UserText { get; set; }

        [CssClass(Selector = ".hd-name")]
        public SharpStyle UserName { get; set; }

        [CssClass(Selector = ".hd-role")]
        public SharpStyle UserRole { get; set; }
    }
}

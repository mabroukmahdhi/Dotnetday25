// ---------------------------------------------------------------
// Copyright (c) Mabrouk Mahdhi. All rights reserved.
// Made with love for .NET Day Switzerland 2025.
// ---------------------------------------------------------------

using DotnetDay.Models.Components.Headers;
using DotnetDay.Views.Bases;
using Microsoft.AspNetCore.Components;
using SharpStyles.Models;

namespace DotnetDay.Views.Components.Headers
{
    public partial class HeaderComponent : ComponentBase
    {
        public StyleBase ComponentStyleBase { get; set; }
        public DivisionBase RootDivisionBase { get; set; }
        public DivisionBase LeftDivisionBase { get; set; }
        public DivisionBase RightDivisionBase { get; set; }
        public ButtonBase NotificationsButtonBase { get; set; }
        public DivisionBase UserDivisionBase { get; set; }
        public HeaderComponentStyle Styles { get; set; }

        protected override void OnInitialized() =>
            this.Styles = SetupComponentStyles();

        private static HeaderComponentStyle SetupComponentStyles()
        {
            return new HeaderComponentStyle
            {
                RootDivision = new SharpStyle
                {
                    Width = "100%",
                    Display = "flex",
                    JustifyContent = "space-between",
                    AlignItems = "center"
                },

                Title = new SharpStyle
                {
                    Margin = "0",
                    Color = "#0f172a",
                    FontSize = "24px",
                    FontWeight = "800",
                    LetterSpacing = ".2px"
                },

                Subtitle = new SharpStyle
                {
                    Margin = "2px 0 0 0",
                    Color = "#6b7280",
                    FontSize = "13px",
                    FontWeight = "600"
                },

                RightDivision = new SharpStyle
                {
                    Display = "flex",
                    AlignItems = "center",
                    Gap = "24px"
                },

                Bell = new SharpStyle
                {
                    Position = "relative",
                    Width = "40px",
                    Height = "40px",
                    BorderRadius = "999px",
                    Border = "1px solid #e5e7eb",
                    Background = "#f3f4f6",
                    Cursor = "pointer",
                    Display = "flex",
                    AlignItems = "center",
                    JustifyContent = "center",
                    Transition = "background .2s, transform .06s"
                },

                BellHover = new SharpStyle
                {
                    Background = "#e5e7eb"
                },

                BellActive = new SharpStyle
                {
                    Transform = "scale(.98)"
                },

                BellIcon = new SharpStyle
                {
                    Color = "#475569"
                },

                Dot = new SharpStyle
                {
                    Position = "absolute",
                    Top = "-2px",
                    Right = "-2px",
                    Width = "10px",
                    Height = "10px",
                    BorderRadius = "999px",
                    Background = "#ef4444",
                    BoxShadow = "0 0 0 2px white"
                },

                User = new SharpStyle
                {
                    Display = "flex",
                    AlignItems = "center",
                    Gap = "12px"
                },

                UserAvatar = new SharpStyle
                {
                    Width = "40px",
                    Height = "40px",
                    BorderRadius = "999px",
                    Border = "2px solid #e5e7eb",
                    ObjectFit = "cover",
                    BoxShadow = "0 1px 3px rgba(0,0,0,0.1)"
                },

                UserText = new SharpStyle
                {
                    LineHeight = "1.1"
                },

                UserName = new SharpStyle
                {
                    Margin = "0",
                    Color = "#111827",
                    FontWeight = "700",
                    FontSize = "14px"
                },

                UserRole = new SharpStyle
                {
                    Margin = "2px 0 0 0",
                    Color = "#6b7280",
                    FontSize = "11px"
                }
            };
        }
    }
}
// ---------------------------------------------------------------
// Copyright (c) Mabrouk Mahdhi. All rights reserved.
// Made with love for .NET Day Switzerland 2025.
// ---------------------------------------------------------------

using Microsoft.AspNetCore.Components;

namespace DotnetDay.Views.Bases
{
    public partial class ButtonBase : ComponentBase
    {
        [Parameter]
        public string Text { get; set; }

        [Parameter]
        public string CssClass { get; set; }

        [Parameter]
        public RenderFragment ChildContent { get; set; }

        [Parameter]
        public EventCallback OnClick { get; set; }

        [Parameter]
        public bool IsDisabled { get; set; }

        private void HandleClick()
        {
            if (IsDisabled is true)
            {
                OnClick.InvokeAsync(null);
            }
        }
    }
}

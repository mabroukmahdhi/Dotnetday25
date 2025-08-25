// ---------------------------------------------------------------
// Copyright (c) Mabrouk Mahdhi. All rights reserved.
// Made with love for .NET Day Switzerland 2025.
// ---------------------------------------------------------------

using Microsoft.AspNetCore.Components;

namespace DotnetDay.Views.Bases
{
    public partial class DivisionBase : ComponentBase
    {
        [Parameter]
        public string CssClass { get; set; }

        [Parameter]
        public RenderFragment ChildContent { get; set; }
    }
}

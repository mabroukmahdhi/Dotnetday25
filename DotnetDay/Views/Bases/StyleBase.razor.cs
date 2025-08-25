// ---------------------------------------------------------------
// Copyright (c) Mabrouk Mahdhi. All rights reserved.
// Made with love for .NET Day Switzerland 2025.
// ---------------------------------------------------------------

using Microsoft.AspNetCore.Components;
using SharpStyles.Models;

namespace DotnetDay.Views.Bases
{
    public partial class StyleBase : ComponentBase
    {
        [Parameter]
        public SharpStyle Style { get; set; }
    }
}

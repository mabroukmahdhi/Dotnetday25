// ---------------------------------------------------------------
// Copyright (c) Mabrouk Mahdhi. All rights reserved.
// Made with love for .NET Day Switzerland 2025.
// ---------------------------------------------------------------

using System;
using System.Threading.Tasks;
using DotnetDay.Models.Foundations.Attendees;
using DotnetDay.Services.Foundations.Attendees;
using DotnetDay.Services.Foundations.Registrations;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace DotnetDay.Views.Components.Attendees
{
    public partial class RegisterAttendeeComponent : ComponentBase
    {
        [Inject]
        IAttendeeService AttendeeService { get; set; }
        [Inject]
        public RegistrationService Registrations { get; set; }
        [Inject]
        IJSRuntime JS { get; set; }
        [Parameter] public EventCallback<string> Register { get; set; }
        [Parameter] public string Placeholder { get; set; } = "Enter attendee full name";
        [Parameter] public string ButtonText { get; set; } = "Register";

        private string fullName;
        private bool isRegistered;

        private bool IsValid =>
            !string.IsNullOrWhiteSpace(fullName) && fullName.Trim().Length >= 2;

        protected async override Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                fullName = await JS.InvokeAsync<string>("localStorage.getItem", "demo_registered");
                isRegistered = string.IsNullOrWhiteSpace(fullName) is false;

                await InvokeAsync(StateHasChanged);
            }
        }

        private async Task OnSubmit()
        {
            if (IsValid)
            {
                DateTimeOffset now = DateTimeOffset.UtcNow;

                var addedAttendee = await AttendeeService.AddAttendeeAsync(new Attendee
                {
                    Id = Guid.NewGuid(),
                    FullName = fullName.Trim(),
                    CreatedDate = now,
                    UpdatedDate = now
                });

                await JS.InvokeVoidAsync("localStorage.setItem", "demo_registered", fullName);
                Registrations.NotifyAttendeeAdded(addedAttendee);
                isRegistered = true;
                await InvokeAsync(StateHasChanged);
            }
        }
    }
}
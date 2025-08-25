// ---------------------------------------------------------------
// Copyright (c) Mabrouk Mahdhi. All rights reserved.
// Made with love for .NET Day Switzerland 2025.
// ---------------------------------------------------------------

using System.Linq;
using Bunit;
using DotnetDay.Views.Components.Sidebars;
using FluentAssertions;

namespace DotnetDay.Tests.Unit.Views.Components.Sidebars
{
    public partial class SidebarComponentTests
    {
        [Fact]
        public void ShouldRenderComponent()
        {
            // given . when
            this.renderedSidebarComponent = RenderComponent<SidebarComponent>();

            // then
            this.renderedSidebarComponent.FindAll(".sb-root").Should().HaveCount(1);
            this.renderedSidebarComponent.FindAll(".sb-header").Should().HaveCount(1);
            this.renderedSidebarComponent.FindAll(".sb-logo").Should().HaveCount(1);
            this.renderedSidebarComponent.FindAll(".sb-title").Should().HaveCount(1);
            this.renderedSidebarComponent.FindAll(".sb-nav").Should().HaveCount(1);
            this.renderedSidebarComponent.FindAll(".sb-footer").Should().HaveCount(1);

            this.renderedSidebarComponent.Find(".sb-title").TextContent.Trim().Should().Be(".NET Day Admin");

            var navLinks = this.renderedSidebarComponent.FindAll(".sb-nav .sb-link");
            navLinks.Should().HaveCount(6);

            var footerLinks = this.renderedSidebarComponent.FindAll(".sb-footer .sb-link");
            footerLinks.Should().HaveCount(1);
            footerLinks[0].TextContent.Should().Contain("Settings");

            var activeLinks = this.renderedSidebarComponent.FindAll(".sb-nav .sb-link.sb-link--active");
            activeLinks.Should().HaveCount(1);
            activeLinks[0].TextContent.Should().Contain("Welcome");

            navLinks.Select(l => l.TextContent.Trim())
                .Should().ContainInOrder("Welcome", "Speakers", "Attendees", "Schedule", "Sponsors", "Tickets");

            this.renderedSidebarComponent.FindAll("i.fa-solid.fa-house").Should().HaveCount(1);
            this.renderedSidebarComponent.FindAll("i.fa-solid.fa-microphone-lines").Should().HaveCount(1);
            this.renderedSidebarComponent.FindAll("i.fa-solid.fa-users").Should().HaveCount(1);
            this.renderedSidebarComponent.FindAll("i.fa-solid.fa-calendar-days").Should().HaveCount(1);
            this.renderedSidebarComponent.FindAll("i.fa-solid.fa-handshake").Should().HaveCount(1);
            this.renderedSidebarComponent.FindAll("i.fa-solid.fa-ticket").Should().HaveCount(1);
            this.renderedSidebarComponent.FindAll("i.fa-solid.fa-gear").Should().HaveCount(1);

            var style = this.renderedSidebarComponent.FindAll("style").FirstOrDefault();
            style.Should().NotBeNull();
            var css = style!.TextContent;

            css.Should().Contain(".sb-root");
            css.Should().Contain("display: flex").And.Contain("flex-direction: column");
            css.Should().Contain(".sb-header");
            css.Should().Contain("background: linear-gradient(135deg, #3B82F6 0%, #7C3AED 100%)");
            css.Should().Contain(".sb-link");
            css.Should().Contain("transition: background .2s, color .2s, transform .08s");
            css.Should().Contain(".sb-link--active");
            css.Should().Contain("box-shadow: 0 8px 18px rgba(0,0,0,0.25)");
        }
    }
}

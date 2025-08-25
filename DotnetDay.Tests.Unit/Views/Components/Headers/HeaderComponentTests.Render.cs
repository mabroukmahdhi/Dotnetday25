// ---------------------------------------------------------------
// Copyright (c) Mabrouk Mahdhi. All rights reserved.
// Made with love for .NET Day Switzerland 2025.
// ---------------------------------------------------------------

using DotnetDay.Views.Components.Headers;
using FluentAssertions;

namespace DotnetDay.Tests.Unit.Views.Components
{
    public partial class HeaderComponentTests
    {
        [Fact]
        public void ShouldRenderDefaultValues()
        {
            // given . when
            var headerComponent = new HeaderComponent();

            // then
            headerComponent.ComponentStyleBase
                .Should().BeNull();

            headerComponent.ComponentStyleBase.Should().BeNull();
            headerComponent.Styles.Should().BeNull();
            headerComponent.RootDivisionBase.Should().BeNull();
            headerComponent.LeftDivisionBase.Should().BeNull();
            headerComponent.RightDivisionBase.Should().BeNull();
            headerComponent.NotificationsButtonBase.Should().BeNull();
            headerComponent.UserDivisionBase.Should().BeNull();
        }

        [Fact]
        public void ShouldRenderComponent()
        {
            // given . when
            this.renderedHeaderComponent =
                base.RenderComponent<HeaderComponent>();

            // then
            this.renderedHeaderComponent
                .Instance.Styles
                    .Should().NotBeNull();

            this.renderedHeaderComponent
                .Instance.ComponentStyleBase
                    .Should().NotBeNull();

            this.renderedHeaderComponent
                .Instance.RootDivisionBase
                    .Should().NotBeNull();

            this.renderedHeaderComponent
                .Instance.LeftDivisionBase
                    .Should().NotBeNull();

            this.renderedHeaderComponent
                .Instance.RightDivisionBase
                    .Should().NotBeNull();

            this.renderedHeaderComponent
                .Instance.NotificationsButtonBase
                    .Should().NotBeNull();

            this.renderedHeaderComponent
                .Instance.UserDivisionBase
                    .Should().NotBeNull();

            var styles = this.renderedHeaderComponent.Instance.Styles;

            styles.RootDivision.Should().NotBeNull();
            styles.RootDivision.Display.Should().Be("flex");
            styles.Title.FontWeight.Should().Be("800");
            styles.Subtitle.Color.Should().Be("#6b7280");
            styles.Bell.Width.Should().Be("40px");
            styles.BellHover.Background.Should().Be("#e5e7eb");
            styles.BellActive.Transform.Should().Be("scale(.98)");
            styles.BellIcon.Color.Should().Be("#475569");
            styles.Dot.Width.Should().Be("10px");
            styles.User.Display.Should().Be("flex");
            styles.UserAvatar.Border.Should().Be("2px solid #e5e7eb");
            styles.UserName.FontSize.Should().Be("14px");
            styles.UserRole.FontSize.Should().Be("11px");
        }
    }
}

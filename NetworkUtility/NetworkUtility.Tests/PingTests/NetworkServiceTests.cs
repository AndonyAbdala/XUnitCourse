using System;
using System.Collections.Generic;
using System.Text;
using NetworkUtility.Ping;
using Xunit;
using FluentAssertions;
using FluentAssertions.Extensions;
using System.Net.NetworkInformation;

namespace NetworkUtility.Tests.PingTests
{
    public class NetworkServiceTests
    {
        private readonly NetworkService _networkService;

        public NetworkServiceTests()
        {
            _networkService = new NetworkService();
        }

        [Fact]
        public void NetworkService_SendPing_ReturnString()
        {
            // Arrange

            // Act
            var result = _networkService.SendPing();

            // Assert
            result.Should().NotBeNullOrEmpty();
            result.Should().NotBeNullOrWhiteSpace();
            result.Should().Be("Success: Ping Sent!");
            result.Should().Contain("Success", Exactly.Once());
        }

        [Theory]
        [InlineData(1, 1, 2)]
        [InlineData(2, 2, 4)]
        public void NetworkService_PingTimeout_ReturnInt(int a, int b, int expected)
        {
            // Arrange

            // Act
            var result = _networkService.PingTimeout(a, b);

            // Assert
            result.Should().Be(expected);
            result.Should().BeGreaterThanOrEqualTo(2);
            result.Should().NotBeInRange(-10000, 0);
        }

        [Fact]
        public void NetworkService_LastPingData_ReturnDate()
        {
            // Arrange

            // Act
            var result = _networkService.LastPingDate();

            // Assert
            result.Should().BeAfter(1.January(2010));
            result.Should().BeBefore(1.January(2030));
        }

        [Fact]
        public void NetworkService_GetPíngOptions_ReturnPingOptions()
        {
            // Arrange
            PingOptions expected = new PingOptions
            {
                DontFragment = true,
                Ttl = 128
            };

            // Act
            var result = _networkService.GetPingOptions();

            // Assert
            result.Should().NotBeNull();
            result.Should().BeOfType<PingOptions>();
            result.Should().BeEquivalentTo(result);
            result.DontFragment.Should().BeTrue();
            result.Ttl.Should().Be(128);
        }

        [Fact]
        public void NetworkService_MostRecentPings_ReturnIEnumerableOfPingOptions()
        {
            // Arrange

            // Act
            IEnumerable<PingOptions> result = _networkService.MostRecentPings();

            // Assert
            result.Should().NotBeNull();
            //result.Should().BeOfType<List<PingOptions>>(); // Assuming the method returns a List<PingOptions>
            result.Should().HaveCount(3);
            result.Should().ContainSingle(p => p.DontFragment == true && p.Ttl == 128);
            result.Should().ContainSingle(p => p.DontFragment == false && p.Ttl == 64);
            result.Should().ContainSingle(p => p.DontFragment == true && p.Ttl == 255);
        }
    }
}

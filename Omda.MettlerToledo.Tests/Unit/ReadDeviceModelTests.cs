using System;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Omda.MettlerToledo.DependencyInjection;
using Omda.MettlerToledo.SICS;
using Omda.MettlerToledo.Tests.DependencyInjection;
using Omda.MettlerToledo.Tests.Emulators;
using Omda.MettlerToledo.Tests.Mocks;
using Xunit;

namespace Omda.MettlerToledo.Tests.Unit
{
    /// <summary>
    /// Unit tests for the ReadDeviceModel (I2) SICS command
    /// </summary>
    public class ReadDeviceModelTests : IDisposable
    {
        private readonly ServiceCollection _services = new ServiceCollection();
        private ServiceProvider _serviceProvider;

        public void Dispose()
        {
            _serviceProvider?.Dispose();
        }

        private MettlerToledoDevice CreateDevice()
        {
            _services.AddMettlerToledo();
            _serviceProvider = _services.BuildServiceProvider();

            return _serviceProvider.GetRequiredService<IMettlerToledoDeviceFactory>()
                .CreateEthernetDevice(ProtocolType.SICS, "127.0.0.1", 8001);
        }

        private static ReadDeviceModelResponse Unpack(ReadDeviceModelRequest request, string response)
        {
            byte[] bytes = Encoding.ASCII.GetBytes(response);
#if NETSTANDARD
            return request.UnpackResponseMessage(bytes);
#else
            return request.UnpackResponseMessage(new Memory<byte>(bytes));
#endif
        }

        [Fact]
        public void ReadDeviceModelRequest_BuildsCorrectMessage()
        {
            var request = ReadDeviceModelRequest.CreateNew(CreateDevice());

#if NETSTANDARD
            byte[] message = request.BuildMessage();
#else
            ReadOnlyMemory<byte> message = request.BuildMessage();
#endif

            Assert.Equal("I2\r\n", Encoding.ASCII.GetString(message.ToArray()));
        }

        [Theory]
        [InlineData("XPR205 220.0000 g", "XPR205 220.0000 g")]
        [InlineData("MS204TS 220.00 g", "MS204TS 220.00 g")]
        [InlineData("  ICS425  ", "ICS425")]
        public void ReadDeviceModelResponse_ParsesValidResponse(string payload, string expectedModel)
        {
            var request = ReadDeviceModelRequest.CreateNew(CreateDevice());

            var response = Unpack(request, $"I2 A \"{payload}\"\r\n");

            Assert.Equal(expectedModel, response.Model);
        }

        [Theory]
        [InlineData("I2 X \"XPR205\"\r\n")]
        [InlineData("I2 A \"\"\r\n")]
        [InlineData("I2 A XPR205\r\n")]
        [InlineData("I2 I\r\n")]
        public void ReadDeviceModelResponse_ThrowsOnInvalidFormat(string response)
        {
            var request = ReadDeviceModelRequest.CreateNew(CreateDevice());

            Assert.Throws<SICSException>(() => Unpack(request, response));
        }

        [Fact]
        public void ReadDeviceModelResponse_ThrowsWhenCommandIsNotSupported()
        {
            var request = ReadDeviceModelRequest.CreateNew(CreateDevice());

            var exception = Assert.Throws<SICSException>(() => Unpack(request, "ES\r\n"));

            Assert.Contains("not Supported", exception.Message);
        }

        [Fact]
        public async Task ReadDeviceModel_WithEmulator_ReturnsPresetModel()
        {
            var emulator = new SICSResponseEmulator();
            emulator.SetDeviceModel("XPR205 220.0000 g");

            var mockChannelFactory = new MockChannelFactory(
                () =>
                {
                    var channel = new MockEthernetChannel();
                    channel.ConfigureResponse("I2", emulator.ProcessCommand("I2").Replace("\r\n", ""));
                    return channel;
                },
                (baudRate) => new MockSerialChannel(baudRate));

            _services.AddMettlerToledoMocks(mockChannelFactory);
            _serviceProvider = _services.BuildServiceProvider();

            var device = _serviceProvider.GetRequiredService<IMettlerToledoDeviceFactory>()
                .CreateEthernetDevice(ProtocolType.SICS, "127.0.0.1", 8001);
            await device.InitializeAsync(CancellationToken.None);

            var result = await device.ReadDeviceModelAsync(CancellationToken.None);

            Assert.Equal("XPR205 220.0000 g", result.Model);
            Assert.True(result.BytesSent > 0);
            Assert.True(result.BytesReceived > 0);
        }
    }
}

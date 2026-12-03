using System;
using System.Text;

namespace Omda.MettlerToledo.SICS
{
    internal class ReadDeviceModelRequest : Request
    {
        protected ReadDeviceModelRequest(string commandCode) : base(commandCode)
        {
        }

#if NETSTANDARD
        public ReadDeviceModelResponse UnpackResponseMessage(byte[] responseMessage)
        {
            return ReadDeviceModelResponse.UnpackResponseMessage(this, responseMessage);
        }
#else
        public ReadDeviceModelResponse UnpackResponseMessage(Memory<byte> responseMessage)
        {
            return ReadDeviceModelResponse.UnpackResponseMessage(this, responseMessage);
        }
#endif

        public static ReadDeviceModelRequest CreateNew(MettlerToledoDevice device)
        {
            return new ReadDeviceModelRequest(Commands.ReadDeviceModel);
        }

        protected override void BuildMessageDetail(ref StringBuilder messageBuilder)
        {
        }
    }
}

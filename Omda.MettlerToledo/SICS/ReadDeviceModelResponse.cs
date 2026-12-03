using System;
using System.Text.RegularExpressions;

namespace Omda.MettlerToledo.SICS
{
    internal class ReadDeviceModelResponse : Response
    {
        // The I2 payload is free text: the balance type, usually followed by its capacity and unit.
        private const string MessageRegex = "^I2 A \"([^\"]*)\"$";

        private string _model;

        public string Model => _model;

#if NETSTANDARD
        protected ReadDeviceModelResponse(Request request, byte[] responseMessage) : base(request, responseMessage)
        {
        }
#else
        protected ReadDeviceModelResponse(Request request, Memory<byte> responseMessage) : base(request, responseMessage)
        {
        }
#endif

#if NETSTANDARD
        public static ReadDeviceModelResponse UnpackResponseMessage(ReadDeviceModelRequest request, byte[] responseMessage)
        {
            return new ReadDeviceModelResponse(request, responseMessage);
        }
#else
        public static ReadDeviceModelResponse UnpackResponseMessage(ReadDeviceModelRequest request, Memory<byte> responseMessage)
        {
            return new ReadDeviceModelResponse(request, responseMessage);
        }
#endif

        protected override void UnpackMessageDetail(Request request, string messageDetail)
        {
            Match match = Regex.Match(messageDetail, MessageRegex);

            if (match.Success == false || string.IsNullOrWhiteSpace(match.Groups[1].Value))
            {
                throw new SICSException("The Read Device Model Response Message Format was Invalid");
            }

            _model = match.Groups[1].Value.Trim();
        }
    }
}

using System;

namespace Omda.MettlerToledo
{
    public class ReadDeviceModelResult : RequestResult
    {
        private readonly string _model;

        /// <summary>
        /// The balance type as reported by the device (SICS I2), usually including its capacity, e.g. "XPR205 220.0000 g"
        /// </summary>
        public string Model => _model;

        internal ReadDeviceModelResult(Channels.ProcessMessageResult result, string model) : base(result)
        {
            _model = model;
        }
    }
}

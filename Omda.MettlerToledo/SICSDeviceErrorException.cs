namespace Omda.MettlerToledo
{
    public class SICSDeviceErrorException : SICSException
    {
        public string ErrorCode { get; }

        internal SICSDeviceErrorException(string message, string errorCode) : base(message)
        {
            ErrorCode = errorCode;
        }
    }
}

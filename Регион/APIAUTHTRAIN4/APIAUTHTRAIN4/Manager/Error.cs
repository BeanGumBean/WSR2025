using Microsoft.AspNetCore.Connections.Features;

namespace APIAUTHTRAIN4.Manager
{
    public class Error
    {
        public Int128 Timestamp { get; set; }
        public string Message { get; set; }
        public string ErrorCode { get; set; }
    }
}

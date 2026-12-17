using Mango.Web.Utility;
using static Mango.Web.Utility.SD;

namespace Mango.Web.Models
{
    public class RequestDto
    {
        public string Url { get; set; } = string.Empty;
        public object? Data { get; set; }
        public ApiType? ApiType { get; set; } = SD.ApiType.GET;
        public ContentType? ContentType { get; set; } = SD.ContentType.Json;

    }
}

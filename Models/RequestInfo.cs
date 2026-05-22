using System;
using System.ComponentModel;
using Titanium.Web.Proxy.EventArguments;

namespace LocalProxyInspector.Models
{
    /// <summary>
    /// Lưu trữ thông tin một request/response để hiển thị trên UI.
    /// Kế thừa INotifyPropertyChanged để UI tự cập nhật khi property thay đổi.
    /// </summary>
    public class RequestInfo : INotifyPropertyChanged
    {
        public SessionEventArgs Session { get; set; } = null!;

        public int Id { get; set; }
        
        public string Method { get; set; } = string.Empty;
        
        public string Host { get; set; } = string.Empty;
        
        private string _pathAndQuery = string.Empty;
        public string PathAndQuery
        {
            get => _pathAndQuery;
            set
            {
                if (_pathAndQuery != value)
                {
                    _pathAndQuery = value;
                    OnPropertyChanged(nameof(PathAndQuery));
                }
            }
        }
        
        public string Url { get; set; } = string.Empty;

        private int _statusCode;
        public int StatusCode
        {
            get => _statusCode;
            set
            {
                if (_statusCode != value)
                {
                    _statusCode = value;
                    OnPropertyChanged(nameof(StatusCode));
                }
            }
        }

        private string _contentType = string.Empty;
        public string ContentType
        {
            get => _contentType;
            set
            {
                if (_contentType != value)
                {
                    _contentType = value;
                    OnPropertyChanged(nameof(ContentType));
                }
            }
        }

        private int _responseTime;
        public int ResponseTime
        {
            get => _responseTime;
            set
            {
                if (_responseTime != value)
                {
                    _responseTime = value;
                    OnPropertyChanged(nameof(ResponseTime));
                }
            }
        }

        private long _bodySize;
        public long BodySize
        {
            get => _bodySize;
            set
            {
                if (_bodySize != value)
                {
                    _bodySize = value;
                    OnPropertyChanged(nameof(BodySize));
                }
            }
        }

        // The raw headers array
        public Titanium.Web.Proxy.Http.HeaderCollection? RequestHeaders { get; set; }
        
        private Titanium.Web.Proxy.Http.HeaderCollection? _responseHeaders;
        public Titanium.Web.Proxy.Http.HeaderCollection? ResponseHeaders
        {
            get => _responseHeaders;
            set
            {
                if (_responseHeaders != value)
                {
                    _responseHeaders = value;
                    OnPropertyChanged(nameof(ResponseHeaders));
                }
            }
        }

        public byte[]? RequestBody { get; set; }

        private byte[]? _responseBody;
        public byte[]? ResponseBody
        {
            get => _responseBody;
            set
            {
                if (_responseBody != value)
                {
                    _responseBody = value;
                    OnPropertyChanged(nameof(ResponseBody));
                }
            }
        }

        public bool IsIntercepted { get; set; }
        public bool IsMocked { get; set; }
        
        public DateTime Timestamp { get; set; } = DateTime.Now;

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}

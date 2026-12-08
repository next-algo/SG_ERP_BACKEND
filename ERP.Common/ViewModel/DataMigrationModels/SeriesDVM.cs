using System.ComponentModel.DataAnnotations;

namespace ERP.Common
{
    //public class SeriesDVM
    //{
    //    [StringLength(4)]
    //    public string Code { get; set; } = string.Empty;
    //    public string Description { get; set; } = string.Empty;
    //    public string? SeriesStatus { get; set; }
    //}

    public class SeriesDVM
    {
        [StringLength(4)]
        public string Code
        {
            get => string.IsNullOrEmpty(_code?.Trim()) ? null : _code?.Trim();
            set => _code = value;
        }
        private string? _code;

        public string Description
        {
            get => string.IsNullOrEmpty(_description?.Trim()) ? null : _description?.Trim();
            set => _description = value;
        }
        private string? _description;

        public string? SeriesStatus
        {
            get => string.IsNullOrEmpty(_seriesStatus?.Trim()) ? null : _seriesStatus?.Trim();
            set => _seriesStatus = value;
        }
        private string? _seriesStatus;
    }

}

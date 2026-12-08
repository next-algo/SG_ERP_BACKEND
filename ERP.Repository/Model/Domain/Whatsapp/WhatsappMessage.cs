using System.ComponentModel.DataAnnotations;

namespace ERP.Repository
{
    public class WhatsappMessage : BaseEntity
    {
        public int Id { get; set; }

        [StringLength(3)]
        public string Direction { get; set; } = string.Empty; // In / Out

        [StringLength(15)]
        public string MobileNumber { get; set; } = string.Empty;

        [StringLength(150)]
        public string? CustomerName { get; set; } // from Meta's contact profile (WhatsApp display name), captured on inbound messages

        [StringLength(4)]
        public string? BranchCode { get; set; }

        [StringLength(128)]
        public string? WamId { get; set; }

        [StringLength(128)]
        public string? ReplyToWamId { get; set; }

        [StringLength(30)]
        public string MessageType { get; set; } = string.Empty; // text/template/image/video/audio/document/sticker/location/contacts/reaction/interactive_button/interactive_list

        [StringLength(120)]
        public string? TemplateName { get; set; }

        public string? Body { get; set; }

        [StringLength(120)]
        public string? MediaId { get; set; }

        [StringLength(150)]
        public string? MediaMimeType { get; set; }

        public string? MediaLocalPath { get; set; }

        [StringLength(32)]
        public string? ReactionEmoji { get; set; }

        [StringLength(128)]
        public string? ReactionTargetWamId { get; set; }

        public double? LocationLat { get; set; }
        public double? LocationLng { get; set; }
        public string? LocationName { get; set; }

        [StringLength(20)]
        public string Status { get; set; } = "Queued"; // Queued/Sent/Delivered/Read/Failed

        public DateTime? SentAt { get; set; }
        public DateTime? DeliveredAt { get; set; }
        public DateTime? ReadAt { get; set; }

        public string? RawPayload { get; set; }
        public string? FailedReason { get; set; }

        // For Direction=In rows only: has ERP staff opened/viewed this reply in the inbox screen yet.
        // (Separate from Status/ReadAt above, which track the CUSTOMER's read-receipt on OUR outbound messages.)
        public bool IsReadByStaff { get; set; } = false;
    }
}

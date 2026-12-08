using System.Security.Cryptography;
using System.Text;

namespace ERP.Common
{
    /// <summary>
    /// One line of the branch document a godown status screen works from (sale, demand, sale return or branch issue).
    /// </summary>
    public record GodownSourceLine(string ItemCode, string StoreCode, int Quantity);

    /// <summary>
    /// Fingerprint of the lines a godown status screen showed (Sale Status, Sale Return Status, Item Receive Auto).
    /// The list sends it with each row; the screen sends it back on save and the server rebuilds it from the
    /// database. A different value means the branch changed the document - an item added or removed, a quantity
    /// changed, a line moved to another godown, or the whole document deleted - after the screen was opened.
    /// </summary>
    public static class GodownSourceStamp
    {
        public static string Compute(IEnumerable<GodownSourceLine> lines)
        {
            // Same item can sit on two lines - compare the total per item and godown, in a fixed order.
            var _canonical = string.Join(";", lines
                .GroupBy(x => new { ItemCode = (x.ItemCode ?? "").Trim().ToUpperInvariant(), StoreCode = (x.StoreCode ?? "").Trim() })
                .Select(x => new { x.Key.ItemCode, x.Key.StoreCode, Quantity = x.Sum(y => y.Quantity) })
                .Where(x => x.Quantity != 0)
                .OrderBy(x => x.ItemCode, StringComparer.Ordinal)
                .ThenBy(x => x.StoreCode, StringComparer.Ordinal)
                .Select(x => $"{x.ItemCode}|{x.StoreCode}|{x.Quantity}"));

            if (_canonical.Length == 0)
                return "EMPTY";

            return Convert.ToHexString(SHA1.HashData(Encoding.UTF8.GetBytes(_canonical)))[..16];
        }
    }

    /// <summary>
    /// The branch document behind a godown status screen changed after the screen loaded it. Controllers return
    /// <see cref="CODE"/> with the message so the screen knows to reload its list.
    /// </summary>
    public class GodownSourceChangedException : Exception
    {
        public const string CODE = "SOURCE_CHANGED";

        public virtual string Code => CODE;

        public GodownSourceChangedException(string message) : base(message) { }
    }

    /// <summary>
    /// The delivery / receive being saved already exists - typically the same document saved a moment earlier from
    /// another tab or by another user. Nothing is written; the screen reloads its list.
    /// </summary>
    public class GodownAlreadySavedException : GodownSourceChangedException
    {
        public new const string CODE = "ALREADY_SAVED";

        public override string Code => CODE;

        public GodownAlreadySavedException(string message) : base(message) { }
    }
}

namespace ERP.Common.Helper
{
    /// <summary>
    /// Next free number code for the maintenance screens (Control, Type, Company and so on).
    /// Normally the highest used code + 1. When that no longer fits in the code length (for example the
    /// highest code is already 999 on a 3-digit field), the lowest unused code is given instead, so the
    /// screen keeps offering a code while free numbers are left.
    /// </summary>
    public static class CodeSequence
    {
        /// <param name="usedCodes">Every code already taken, deleted records included.</param>
        /// <param name="length">Fixed code length; codes are zero-padded to it.</param>
        /// <returns>The next code, or null when every number of that length is taken.</returns>
        public static string? Next(IEnumerable<string?> usedCodes, int length)
        {
            var used = new HashSet<int>();
            foreach (var code in usedCodes)
            {
                if (int.TryParse(code, out var number) && number > 0)
                    used.Add(number);
            }

            var maxAllowed = (int)Math.Pow(10, length) - 1;
            var next = used.Count == 0 ? 1 : used.Max() + 1;

            if (next > maxAllowed)
            {
                next = 1;
                while (next <= maxAllowed && used.Contains(next))
                    next++;

                if (next > maxAllowed)
                    return null;
            }

            return next.ToString().PadLeft(length, '0');
        }
    }
}

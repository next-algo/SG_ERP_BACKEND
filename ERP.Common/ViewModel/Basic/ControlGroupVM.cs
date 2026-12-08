namespace ERP.Common
{
    /// <summary>
    /// Control Group (STM-1431) as the maintenance screen saves it: the group and the control codes in it.
    /// Saving moves each listed code into this group (out of any other) and clears codes left out.
    /// </summary>
    public class ControlGroupVM
    {
        public string? Code { get; set; }
        public string? Name { get; set; }
        public int? Status { get; set; }
        public List<string> ControlCodes { get; set; } = new();
    }
}

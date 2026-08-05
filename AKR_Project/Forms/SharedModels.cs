namespace AKR_Project.Forms
{
    /// <summary>
    /// Shared helper class used by ComboBoxes across all form modules.
    /// </summary>
    public class ComboItem
    {
        public string Name { get; }
        public int Id { get; }
        public ComboItem(string name, int id) { Name = name; Id = id; }
        public override string ToString() => Name;
    }
}

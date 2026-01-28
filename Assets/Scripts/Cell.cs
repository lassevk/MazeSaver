public enum CellKind
{
    Floor,
    Wall,
    Breadcrumb,
    Exit,
}

public struct Cell
{
    public CellKind Kind;
    public bool IsVisible;
}
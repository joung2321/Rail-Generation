namespace RailGeneration;

using Godot;
using RailGeneration.Common;

[Tool]
public partial class EditableTurnout : Turnout
{
    [ExportToolButton("Snap to Approach")]
    private Callable _toolBtn_snapToApproach => Callable.From(SnapToApproach);

    [Export] private TrackPiece _approachPiece;
    [Export] private Terminal _approachTerminal;

    [Export] private TrackPiece _mainPiece;
    [Export] private Terminal _mainTerminal;

    [Export] private TrackPiece _branchPiece;
    [Export] private Terminal _branchTerminal;

    private void SyncWithInspector()
    {
        SetLeg(Leg.Approach, _approachPiece, _approachTerminal);
        SetLeg(Leg.Main, _mainPiece, _mainTerminal);
        SetLeg(Leg.Branch, _branchPiece, _branchTerminal);
    }

    private void SnapToApproach()
    {
        SyncWithInspector();
        Snap();
    }

    public override void _Ready()
    {
        if(!Engine.IsEditorHint())
        {
            SyncWithInspector();
            base._Ready();
        }
    }
}

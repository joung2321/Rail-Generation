namespace RailGeneration;

using Godot;
using Godot.Collections;
using RailGeneration.Common;

public partial class Turnout : Area3D
{
    public enum Leg { None, Approach, Main, Branch };

    private Leg _currentRoute = Leg.None;

    // query
    private bool _shouldQuery = false;
    private Leg _requestedRoute = Leg.None;
    private PhysicsShapeQueryParameters3D query;

    private TrackPiece _a, _m, _b; // approach, main, branch
    private Terminal _aTerminal, _mTerminal, _bTerminal;

    public Leg CurrentRoute => _currentRoute;

    public void SetLeg(Leg leg, TrackPiece track, Terminal terminal)
    {
        switch(leg)
        {
            case Leg.Approach:
            _a = track;
            _aTerminal = terminal;
            break;

            case Leg.Main:
            _m = track;
            _mTerminal = terminal;
            break;

            case Leg.Branch:
            _b = track;
            _bTerminal = terminal;
            break;
        }
    }
    
    public void Snap()
    {
        if(_a == null) { return; }
        else { _a.Bake(); }

        Pose p = (_aTerminal == Terminal.Initial)? _a.InitialPose: _a.FinalPose;
        GlobalBasis = _a.GlobalBasis * p.Axes;
        GlobalPosition = _a.GlobalTransform * p.Position;
    }

    public void RequestSwitching(Leg route)
    {
        if(_a == null || _m == null || _b == null
        || route == Leg.None || route == Leg.Approach
        || route == _currentRoute) { return; }

        _shouldQuery = true;
        _requestedRoute = route;
    }

    /// <summary>
    /// hook method for ProcessSwitching()
    /// </summary>
    protected virtual void _ProcessSwitching(TrackPiece mainTrack, TrackPiece branchTrack, Leg requestedRoute)
    {
        switch(_requestedRoute)
        {
            case Leg.Main:
            mainTrack.Transparency = 0;
            branchTrack.Transparency = 0.64f;
            break;

            case Leg.Branch:
            mainTrack.Transparency = 0.64f;
            branchTrack.Transparency = 0;
            break;
        }
    }

    private void ProcessSwitching()
    {
        _ProcessSwitching(_m, _b, _requestedRoute);

        // unlink all
        _a.Unlink(_aTerminal);
        _m.Unlink(_mTerminal);
        _b.Unlink(_bTerminal);

        // link
        switch(_requestedRoute)
        {
            case Leg.Main:
            _a.Link(_aTerminal, _m, _mTerminal);
            break;

            case Leg.Branch:
            _a.Link(_aTerminal, _b, _bTerminal);
            break;
        }

        _currentRoute = _requestedRoute;
    }

    public override void _Ready()
    {
        Monitoring = false;
        Monitorable = false;

        // find a child CollisionShape3D
        int childCount = GetChildCount();
        CollisionShape3D collisionShape = null;

        for(int i=0; i<childCount; i++)
        {
            Node child = GetChild(i);
            if(child is CollisionShape3D cs3d)
            {
                collisionShape = cs3d;
                cs3d.Disabled = true;
            }
        }

        // prepare query
        if(collisionShape == null) { return; }
        else
        {
            query = new PhysicsShapeQueryParameters3D();

            query.Shape = collisionShape.Shape;
            query.Transform = collisionShape.GlobalTransform;
            query.CollisionMask = CollisionMask;
            query.CollideWithBodies = true;
            query.CollideWithAreas = true;
        }

        // link
        RequestSwitching(Leg.Main);
    }

    public override void _PhysicsProcess(double delta)
    {
        if(query != null && _shouldQuery)
        {
            PhysicsDirectSpaceState3D spaceState = GetWorld3D().DirectSpaceState;

            Array<Dictionary> intersections = spaceState.IntersectShape(query);
            if(intersections.Count == 0) { ProcessSwitching(); }

            // clear query
            _shouldQuery = false;
            _requestedRoute = Leg.None;
        }
    }
}

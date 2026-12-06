using Godot;
using RailGeneration;
using RailGeneration.Common;

public partial class DemoTurnout : Node
{
    private const float _speed = 16f;

    [Export] private TrackPiece _initialTrack;
    [Export] private Node3D _train;

    [Export] private Turnout _turnout1;
    [Export] private Turnout _turnout2;

    [Export] private Label _derailmentMessage;

    private TrackIterator _ti;
    private Reverser _reverser = Reverser.Neutral;

    private void ToggleTurnout(Turnout turnout)
    {
        if(turnout.CurrentRoute == Turnout.Leg.Main) { turnout.RequestSwitching(Turnout.Leg.Branch); }
        else { turnout.RequestSwitching(Turnout.Leg.Main); }
    }

    private void OnDerailed()
    {
        _derailmentMessage.Visible = true;
    }

    public override void _Ready()
    {
        _ti = new TrackIterator();
        _ti.Derailed += OnDerailed;
        _ti.Rerail(_initialTrack, 0, Terminal.Final);

        _derailmentMessage.Visible = false;
    }

    public override void _Process(double delta)
    {
        if(_ti.IsDerailed)
        {
            return;
        }

        Pose p = _ti.GetPose();

        float ds = _speed * (float)delta;
        if(_reverser == Reverser.Neutral) { ds = 0; }
        if(_reverser == Reverser.Reverse) { ds = -ds; }

        _train.GlobalBasis = p.Axes;
        _train.GlobalPosition = p.Position;

        _ti.Move(ds);
    }

    public override void _UnhandledKeyInput(InputEvent @event)
    {
        if(@event is InputEventKey ek && ek.Pressed && !ek.Echo)
        {
            switch(ek.Keycode)
            {
                // reverser
                case Key.Up:
                _reverser = Reverser.Forward;
                break;

                case Key.Left:
                case Key.Right:
                _reverser = Reverser.Neutral;
                break;

                case Key.Down:
                _reverser = Reverser.Reverse;
                break;

                // turnout
                case Key.Key1:
                case Key.Kp1:
                ToggleTurnout(_turnout1);
                break;

                case Key.Key2:
                case Key.Kp2:
                ToggleTurnout(_turnout2);
                break;

                // reload scene
                case Key.R:
                GetTree().ReloadCurrentScene();
                break;
            }
        }
    }
}

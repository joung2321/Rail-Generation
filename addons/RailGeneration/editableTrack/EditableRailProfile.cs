namespace RailGeneration;

using Godot;

[Tool]
public partial class EditableRailProfile : Node
{
    private RailProfile _profile; // null before _Ready() is called

    [ExportToolButton("Apply Changes")]
    private Callable _toolBtn_applyChanges => Callable.From(ApplyChanges);

    // mesh
    [Export] private ArrayMesh _seamlessMesh;
    [Export] private float _targetZ = 0;
    [Export] private float _allowedError = 0;
    [Export] private float _meshLength = 1f;

    // material
    [Export] private StandardMaterial3D _material;
    [Export] private RailProfile.UVAxis _flowAxis = RailProfile.UVAxis.None;
    
    // procedural generation
    [Export] private bool _duplicateProfile = false;
    [Export] private float _gauge_millimeter = 1435f;
    [Export] private float _samplingDistance_meter = 0.5f;
    [Export] private int _fresnelIntegralSize = 4;

    public StandardMaterial3D Material => _material;
    public float Gauge_mm => _gauge_millimeter;
    public float SamplingDistance_m => _samplingDistance_meter;

    /// <summary>
    /// This property is null before _Ready() is called.
    /// </summary>
    public RailProfile Profile => _profile;

    private void ApplyChanges()
    {
        // update profile
        if(_seamlessMesh != null)
        {
            // mesh
            _profile.TargetZ = _targetZ;
            _profile.AllowedError = _allowedError;
            _profile.MeshLength = _meshLength;

            // material
            _profile.FlowAxis = _flowAxis;

            // procedural generation
            _profile.Gauge_mm = _duplicateProfile? _gauge_millimeter: 0;
            FresnelIntegral.Approximate(_fresnelIntegralSize);

            _profile.ExtractProfileFrom(_seamlessMesh.ResourcePath);
        }
        else { _profile.Clear(); }

        // regenerate mesh of child track pieces
        int childCount = GetChildCount();
        for(int i=0; i<childCount; i++)
        {
            if(GetChild(i) is TrackPiece tp)
            {
                tp.Bake();
                tp.GenerateMesh(_profile, _samplingDistance_meter);
                tp.Mesh.SurfaceSetMaterial(0, _material);
            }
        }
    }

    public override void _Ready()
    {
        _profile = new RailProfile();
        ApplyChanges();
    }
}

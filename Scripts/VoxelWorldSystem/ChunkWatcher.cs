using Godot;
using System;
using System.Collections.Generic;

public partial class ChunkWatcher : Node
{
	[Export]
	public byte Radius = 1;
	[Export]
	public Node3D target;
	public event Action<List<Vector3I>, List<Vector3I>> CoordinatesChanged; 
	private bool isOn = false;
	private Vector3I _targetCoordinate;
	private HashSet<Vector3I> _visibleCoordinates = new();
	private List<Vector3I> _coordinatesToAdd = new();
	private List<Vector3I> _coordinatesToRemove = new();

    public override void _Ready()
    {
        SetPhysicsProcess(isOn);
    }

	public void Start()
	{
		SetPhysicsProcess(isOn = true);
	}

	public void Stop()
	{
		SetPhysicsProcess(isOn = false);
	}

	private void TargetChunkCoordinateChanged()
	{
		HashSet<Vector3I> newVisibleCoordinates = new();

		for(int coordX = _targetCoordinate.X - Radius; coordX <= _targetCoordinate.X + Radius; coordX++)
		{
			for(int coordY = _targetCoordinate.Y - Radius; coordY <= _targetCoordinate.Y + Radius; coordY++)
			{
				for(int coordZ = _targetCoordinate.Z - Radius; coordZ <= _targetCoordinate.Z + Radius; coordZ++)
				{
					int dx = coordX - _targetCoordinate.X;
					int dy = coordY - _targetCoordinate.Y;
					int dz = coordZ - _targetCoordinate.Z;

					if (dx * dx + dy * dy + dz * dz <= Radius * Radius)
					{
						newVisibleCoordinates.Add(new Vector3I(coordX,coordY,coordZ));
					}
				}
			}
		}

		foreach (Vector3I coordinate in newVisibleCoordinates)
		{
			if (!_visibleCoordinates.Contains(coordinate))
			{
				// chunks to add
				_coordinatesToAdd.Add(coordinate);
			}
		}

		foreach (Vector3I coordinate in _visibleCoordinates)
		{
			if (!newVisibleCoordinates.Contains(coordinate))
			{
				// chunks to add
				_coordinatesToRemove.Add(coordinate);
			}
		}

		_visibleCoordinates = newVisibleCoordinates;
		
		CoordinatesChanged?.Invoke(_coordinatesToAdd,_coordinatesToRemove);

		_coordinatesToAdd.Clear();
		_coordinatesToRemove.Clear();
	}

    public override void _PhysicsProcess(double delta)
    {
        if (target == null)
			return;

		Vector3 position = target.Position;

		Vector3I newCoordinate = new Vector3I(Mathf.FloorToInt(position.X / 10),
											Mathf.FloorToInt(position.Y / 10),
											Mathf.FloorToInt(position.Z / 10));

		if (_targetCoordinate == newCoordinate)
			return;

		_targetCoordinate = newCoordinate;
		TargetChunkCoordinateChanged();
    }
}

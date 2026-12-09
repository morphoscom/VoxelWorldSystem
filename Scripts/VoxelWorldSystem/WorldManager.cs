using Godot;
using System;
using System.Collections.Generic;

public partial class WorldManager : Node
{
	private ChunkWatcher _chunkWatcher;

	public void Start()
	{
		_chunkWatcher.Start();
	}

	public void OnCoordinatesChanged(List<Vector3I> coordinatesToAdd, List<Vector3I> coordinatesToRemove)
	{
		ChunkManager.AddChunks(coordinatesToAdd);
		ChunkManager.RemoveChunks(coordinatesToRemove);

		
	}

	public override void _Ready()
    {
        _chunkWatcher = GetNode<ChunkWatcher>("ChunkWatcher");
		_chunkWatcher.CoordinatesChanged += OnCoordinatesChanged;
		Start();
    }
}

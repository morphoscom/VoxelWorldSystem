using Godot;
using System;
using System.Collections.Generic;

public partial class WorldManager : Node
{
	private Dictionary<Vector3I,Chunk> _addedChunks = new();
	private readonly Dictionary<Vector3I,Chunk> _removedChunks = new();
	private ChunkWatcher _chunkWatcher;
	private ChunkRender _chunkRender;

	public void Start()
	{
		_chunkWatcher.Start();
	}

	public void OnCoordinatesChanged(List<Vector3I> coordinatesToAdd, List<Vector3I> coordinatesToRemove)
	{
		_addedChunks = ChunkManager.CreateAndReturnChunks(coordinatesToAdd);
		ChunkManager.RemoveChunks(coordinatesToRemove);

		_addedChunks = TerrainGenerator.GenerateTerrain(_addedChunks);

		ChunkManager.AddChunks(_addedChunks);

		Dictionary<Vector3I, (Chunk originChunk, Dictionary<Vector3I,Chunk> neighborChunks)> data = new(); 
		foreach ((Vector3I coordinate, Chunk chunk) in _addedChunks)
		{
			data.Add(coordinate,(chunk, ChunkManager.GetNeighborChunks(coordinate)));
		}

		Dictionary<Vector3I,ArrayMesh> arrayMeshes = ChunkRender.Build(data);

		_chunkRender.CreateChunksMesh(arrayMeshes);
		
	}

	public override void _Ready()
    {
        _chunkWatcher = GetNode<ChunkWatcher>("ChunkWatcher");
		_chunkWatcher.CoordinatesChanged += OnCoordinatesChanged;

		_chunkRender = GetNode<ChunkRender>("ChunkRender");

		Start();
    }
}

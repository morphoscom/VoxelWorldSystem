using Godot;
using System;
using System.Collections.Generic;

public partial class WorldManager : Node
{
	private Dictionary<Vector3I,Chunk> _chunksToAdd = new();
	private List<Vector3I> _chunksToRemove = new();
	private ChunkWatcher _chunkWatcher;
	private ChunkRender _chunkRender;

	public void Start()
	{
		_chunkWatcher.Start();
	}

	public void OnCoordinatesChanged(List<Vector3I> coordinatesToAdd, List<Vector3I> coordinatesToRemove)
	{
		_chunksToAdd = ChunkManager.CreateAndReturnChunks(coordinatesToAdd);
		_chunksToRemove = ChunkManager.RemoveChunks(coordinatesToRemove);

		Dictionary<Vector3I,Chunk> addedChunks = TerrainGenerator.GenerateTerrain(_chunksToAdd);

		ChunkManager.AddChunks(addedChunks);

		Dictionary<Vector3I, (Chunk originChunk, Dictionary<Vector3I,Chunk> neighborChunks)> data = new(); 
		foreach ((Vector3I coordinate, Chunk chunk) in addedChunks)
		{
			data.Add(coordinate,(chunk, ChunkManager.GetNeighborChunks(coordinate)));
		}

		Dictionary<Vector3I,ArrayMesh> arrayMeshes = ChunkRender.Build(data);

		_chunkRender.CreateChunksMesh(arrayMeshes);
		
		_chunkRender.RemoveChunksMesh(_chunksToRemove);
	}

	public override void _Ready()
    {
        _chunkWatcher = GetNode<ChunkWatcher>("ChunkWatcher");
		_chunkWatcher.CoordinatesChanged += OnCoordinatesChanged;

		_chunkRender = GetNode<ChunkRender>("ChunkRender");

		Start();
    }
}
